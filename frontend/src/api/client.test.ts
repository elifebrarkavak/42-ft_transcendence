import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { api } from './client'
import { ApiError, NETWORK_ERROR_CODE, UNKNOWN_ERROR_CODE } from './errors'
import { conflictEvents, unauthorizedEvents } from './events'

type FetchMock = ReturnType<typeof vi.fn<typeof fetch>>

function mockFetch(response: Response | Error): FetchMock {
  const fetchMock = vi.fn<typeof fetch>(() =>
    response instanceof Error ? Promise.reject(response) : Promise.resolve(response),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function jsonResponse(status: number, body: unknown, headers?: Record<string, string>): Response {
  return new Response(JSON.stringify(body), { status, ...(headers && { headers }) })
}

async function catchError(promise: Promise<unknown>): Promise<unknown> {
  try {
    await promise
  } catch (error) {
    return error
  }
  throw new Error('Expected the request to fail')
}

describe('api client', () => {
  const unauthorized = vi.fn()
  const conflict = vi.fn()
  let unsubscribe: Array<() => void> = []

  beforeEach(() => {
    unsubscribe = [unauthorizedEvents.subscribe(unauthorized), conflictEvents.subscribe(conflict)]
  })

  afterEach(() => {
    unsubscribe.forEach((off) => off())
    unauthorized.mockClear()
    conflict.mockClear()
    vi.unstubAllGlobals()
  })

  it('sends credentials and uses the relative /api base', async () => {
    const fetchMock = mockFetch(jsonResponse(200, { ok: true }))

    await api.get('/health')

    const [url, init] = fetchMock.mock.calls[0]!
    expect(url).toBe('/api/health')
    expect(init?.credentials).toBe('include')
    expect(init?.method).toBe('GET')
  })

  it('sends JSON bodies with a content type', async () => {
    const fetchMock = mockFetch(jsonResponse(201, { id: '1' }))

    const result = await api.post<{ id: string }>('/auth/register', { body: { name: 'A' } })

    const [, init] = fetchMock.mock.calls[0]!
    expect(result).toEqual({ id: '1' })
    expect(init?.body).toBe('{"name":"A"}')
    expect((init?.headers as Record<string, string>)['Content-Type']).toBe('application/json')
  })

  it('builds the query string without empty values', async () => {
    const fetchMock = mockFetch(jsonResponse(200, {}))

    await api.get('/tasks', { query: { page: 2, search: '', status: undefined, q: 'a b' } })

    expect(fetchMock.mock.calls[0]![0]).toBe('/api/tasks?page=2&q=a+b')
  })

  it('returns undefined for an empty 204 response', async () => {
    mockFetch(new Response(null, { status: 204 }))

    await expect(api.get('/auth/me')).resolves.toBeUndefined()
  })

  it('turns an error response into an ApiError with field errors', async () => {
    mockFetch(
      jsonResponse(400, { status: 400, code: 'VALIDATION_ERROR', errors: { email: ['REQUIRED'] } }),
    )

    const error = await catchError(api.post('/auth/login'))

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({
      status: 400,
      code: 'VALIDATION_ERROR',
      errors: { email: ['REQUIRED'] },
    })
  })

  it('falls back to UNKNOWN_ERROR for a non-JSON error body', async () => {
    mockFetch(new Response('<html>', { status: 500 }))

    const error = await catchError(api.get('/x'))

    expect(error).toMatchObject({ status: 500, code: UNKNOWN_ERROR_CODE })
  })

  it('reads Retry-After on 429', async () => {
    mockFetch(jsonResponse(429, { status: 429, code: 'RATE_LIMITED' }, { 'Retry-After': '42' }))

    const error = await catchError(api.post('/auth/login'))

    expect(error).toMatchObject({ status: 429, code: 'RATE_LIMITED', retryAfterSeconds: 42 })
  })

  it('reports network failures as status 0', async () => {
    mockFetch(new TypeError('Failed to fetch'))

    const error = await catchError(api.get('/x'))

    expect(error).toMatchObject({ status: 0, code: NETWORK_ERROR_CODE })
  })

  it('does not treat an aborted request as a network error', async () => {
    mockFetch(new DOMException('Aborted', 'AbortError'))

    const error = await catchError(api.get('/x'))

    expect(error).toBeInstanceOf(DOMException)
    expect(unauthorized).not.toHaveBeenCalled()
  })

  it('emits the unauthorized event on 401 unless the request opts out', async () => {
    mockFetch(jsonResponse(401, { status: 401, code: 'UNAUTHENTICATED' }))
    await catchError(api.get('/tasks'))
    expect(unauthorized).toHaveBeenCalledTimes(1)

    mockFetch(jsonResponse(401, { status: 401, code: 'INVALID_CREDENTIALS' }))
    await catchError(api.post('/auth/login', { skipUnauthorizedHandler: true }))
    expect(unauthorized).toHaveBeenCalledTimes(1)
  })

  it('emits the conflict event on a stale update but not on field conflicts', async () => {
    mockFetch(jsonResponse(409, { status: 409, code: 'CONFLICT' }))
    await catchError(api.patch('/tasks/1'))
    expect(conflict).toHaveBeenCalledTimes(1)

    mockFetch(
      jsonResponse(409, {
        status: 409,
        code: 'VALIDATION_ERROR',
        errors: { email: ['EMAIL_ALREADY_USED'] },
      }),
    )
    await catchError(api.post('/auth/register'))
    expect(conflict).toHaveBeenCalledTimes(1)
  })
})

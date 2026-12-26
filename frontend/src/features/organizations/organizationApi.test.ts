import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '@/api/errors'
import {
  createOrganization,
  deleteOrganization,
  getOrganization,
  listOrganizations,
  updateOrganization,
} from './organizationApi'

type FetchMock = ReturnType<typeof vi.fn<typeof fetch>>

function mockFetch(response: Response): FetchMock {
  const fetchMock = vi.fn<typeof fetch>(() => Promise.resolve(response))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

const json = (status: number, body: unknown) => new Response(JSON.stringify(body), { status })

function lastCall(fetchMock: FetchMock) {
  const [url, init] = fetchMock.mock.calls.at(-1) ?? []
  return { url: String(url), method: init?.method, body: init?.body }
}

const org = {
  id: 'o1',
  name: 'Acme',
  ownerId: 'u1',
  myRole: 'ADMIN',
  createdAt: '2026-12-12T10:00:00Z',
  updatedAt: '2026-12-12T10:00:00Z',
}

afterEach(() => vi.unstubAllGlobals())

describe('organization api', () => {
  it('lists organizations with paging in the query string', async () => {
    const page = { items: [], page: 2, pageSize: 10, totalCount: 0 }
    const fetchMock = mockFetch(json(200, page))

    await expect(listOrganizations({ page: 2, pageSize: 10 })).resolves.toEqual(page)
    expect(lastCall(fetchMock)).toMatchObject({
      url: '/api/organizations?page=2&pageSize=10',
      method: 'GET',
    })
  })

  it('lists without a query string when no paging is given', async () => {
    const fetchMock = mockFetch(json(200, { items: [], page: 1, pageSize: 20, totalCount: 0 }))

    await listOrganizations()
    expect(lastCall(fetchMock).url).toBe('/api/organizations')
  })

  it('loads one organization by id', async () => {
    const fetchMock = mockFetch(json(200, org))

    await expect(getOrganization('o1')).resolves.toEqual(org)
    expect(lastCall(fetchMock)).toMatchObject({ url: '/api/organizations/o1', method: 'GET' })
  })

  it('creates an organization with a JSON body', async () => {
    const fetchMock = mockFetch(json(201, org))

    await createOrganization({ name: 'Acme' })
    expect(lastCall(fetchMock)).toMatchObject({
      url: '/api/organizations',
      method: 'POST',
      body: JSON.stringify({ name: 'Acme' }),
    })
  })

  it('updates an organization with PUT', async () => {
    const fetchMock = mockFetch(json(200, org))

    await updateOrganization('o1', { name: 'Acme 2' })
    expect(lastCall(fetchMock)).toMatchObject({
      url: '/api/organizations/o1',
      method: 'PUT',
      body: JSON.stringify({ name: 'Acme 2' }),
    })
  })

  it('deletes an organization and resolves with nothing on 204', async () => {
    const fetchMock = mockFetch(new Response(null, { status: 204 }))

    await expect(deleteOrganization('o1')).resolves.toBeUndefined()
    expect(lastCall(fetchMock)).toMatchObject({ url: '/api/organizations/o1', method: 'DELETE' })
  })

  it('encodes the id so it cannot change the path', async () => {
    const fetchMock = mockFetch(json(200, org))

    await getOrganization('a/b?c')
    expect(lastCall(fetchMock).url).toBe('/api/organizations/a%2Fb%3Fc')
  })

  it('rejects with the backend error code', async () => {
    mockFetch(json(404, { status: 404, code: 'ORGANIZATION_NOT_FOUND' }))

    const error = await getOrganization('missing').catch((e: unknown) => e)
    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ status: 404, code: 'ORGANIZATION_NOT_FOUND' })
  })

  it('exposes field errors for an invalid name', async () => {
    mockFetch(
      json(400, { status: 400, code: 'VALIDATION_ERROR', errors: { name: ['MAX_LENGTH_100'] } }),
    )

    const error = await createOrganization({ name: 'x' }).catch((e: unknown) => e)
    expect(error).toMatchObject({ errors: { name: ['MAX_LENGTH_100'] } })
  })
})

// Central fetch wrapper. All API calls go through here.
// - Relative /api base (same origin via Nginx / Vite dev proxy); no hardcoded backend URL.
// - Auth is the httpOnly cookie set by the backend: credentials are always included and
//   no token is ever read or stored by the frontend.
// NOTE: CSRF protection for cookie auth is not decided with the backend yet; add the header here when it is.

import { toApiError, toNetworkError } from './errors'
import { conflictEvents, unauthorizedEvents } from './events'

export const API_BASE = '/api'

type Method = 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE'

export type RequestOptions = {
  /** Sent as JSON. */
  body?: unknown
  /** Query string values; undefined/null/empty values are skipped. */
  query?: Record<string, string | number | boolean | null | undefined>
  signal?: AbortSignal
  /**
   * Skip the global 401 event. Use for requests where 401 is an expected answer
   * (e.g. login with wrong credentials) so it cannot trigger a redirect loop.
   */
  skipUnauthorizedHandler?: boolean
}

function buildUrl(path: string, query?: RequestOptions['query']): string {
  const url = `${API_BASE}${path.startsWith('/') ? path : `/${path}`}`
  if (!query) return url

  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(query)) {
    if (value !== undefined && value !== null && value !== '') {
      params.set(key, String(value))
    }
  }
  const qs = params.toString()
  return qs ? `${url}?${qs}` : url
}

async function parseBody(response: Response): Promise<unknown> {
  // 204 and other empty responses (e.g. GET /api/auth/me when signed out) have no body.
  const text = await response.text()
  if (text === '') return undefined
  return JSON.parse(text) as unknown
}

export async function request<T>(
  method: Method,
  path: string,
  options: RequestOptions = {},
): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  const init: RequestInit = {
    method,
    headers,
    credentials: 'include',
    ...(options.signal && { signal: options.signal }),
  }

  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json'
    init.body = JSON.stringify(options.body)
  }

  let response: Response
  try {
    response = await fetch(buildUrl(path, options.query), init)
  } catch (error) {
    // Let callers cancel requests (unmount, newer search) without it looking like a failure.
    if (error instanceof DOMException && error.name === 'AbortError') throw error
    throw toNetworkError()
  }

  if (!response.ok) {
    const error = await toApiError(response)
    if (response.status === 401 && !options.skipUnauthorizedHandler) {
      unauthorizedEvents.emit(error)
    }
    // The backend also answers 409 with VALIDATION_ERROR for field conflicts (e.g. email already used);
    // those are shown on the form, not as a stale-record notice.
    if (response.status === 409 && error.code !== 'VALIDATION_ERROR') {
      conflictEvents.emit(error)
    }
    throw error
  }
  return (await parseBody(response)) as T
}

export const api = {
  get: <T>(path: string, options?: Omit<RequestOptions, 'body'>) =>
    request<T>('GET', path, options),
  post: <T>(path: string, options?: RequestOptions) => request<T>('POST', path, options),
  put: <T>(path: string, options?: RequestOptions) => request<T>('PUT', path, options),
  patch: <T>(path: string, options?: RequestOptions) => request<T>('PATCH', path, options),
  delete: <T>(path: string, options?: RequestOptions) => request<T>('DELETE', path, options),
}

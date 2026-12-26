import { vi } from 'vitest'
import type { CurrentUser } from '@/types/api'

export const alice: CurrentUser = {
  id: '1',
  name: 'Alice',
  email: 'alice@example.test',
  avatarUrl: null,
  siteRole: 'USER',
}

export function json(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/json' },
  })
}

export const empty = (status = 204) => new Response(null, { status })

export type FakeRequest = { method: string; path: string; body: unknown }
type Handler = (request: FakeRequest) => Response | Promise<Response>

/**
 * Replaces fetch with a handler keyed by "METHOD /path" (without the /api prefix).
 * Unhandled requests fail the test loudly instead of silently returning nothing.
 * Returns the list of requests that were made.
 */
export function fakeApi(handlers: Record<string, Handler>): FakeRequest[] {
  const requests: FakeRequest[] = []
  vi.stubGlobal(
    'fetch',
    vi.fn((input: RequestInfo | URL, init?: RequestInit) => {
      const method = (init?.method ?? 'GET').toUpperCase()
      const path =
        String(input)
          .replace(/^\/api/, '')
          .split('?')[0] ?? ''
      const body = typeof init?.body === 'string' ? (JSON.parse(init.body) as unknown) : undefined
      const request = { method, path, body }
      requests.push(request)
      const handler = handlers[`${method} ${path}`]
      if (!handler) return Promise.reject(new Error(`Unhandled request: ${method} ${path}`))
      return Promise.resolve(handler(request))
    }),
  )
  return requests
}

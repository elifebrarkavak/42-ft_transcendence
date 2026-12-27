import { act, renderHook, waitFor } from '@testing-library/react'
import { StrictMode } from 'react'
import { describe, expect, it, vi } from 'vitest'
import { fakeApi, json } from '@/test/fakeApi'
import { useOrganization, useOrganizations } from './useOrganizations'

const listPage = (names: string[], page = 1) => ({
  items: names.map((name) => ({ id: name, name, myRole: 'ADMIN', createdAt: '2026-12-12' })),
  page,
  pageSize: 20,
  totalCount: names.length,
})

const org = (id: string) => ({
  id,
  name: id,
  ownerId: 'u1',
  myRole: 'ADMIN',
  createdAt: '2026-12-12',
  updatedAt: '2026-12-12',
})

const notFound = () => json(404, { status: 404, code: 'ORGANIZATION_NOT_FOUND' })

/** A response the test releases by hand, to control the order in which answers arrive. */
function deferred() {
  let resolve!: (response: Response) => void
  const promise = new Promise<Response>((done) => (resolve = done))
  return { promise, resolve }
}

const signalOfCall = (index: number) => vi.mocked(fetch).mock.calls[index]?.[1]?.signal

describe('useOrganizations', () => {
  it('goes from loading to data', async () => {
    fakeApi({ 'GET /organizations': () => json(200, listPage(['Acme'])) })
    const { result } = renderHook(() => useOrganizations())

    expect(result.current).toMatchObject({ isLoading: true, data: null, error: null })
    await waitFor(() => expect(result.current.isLoading).toBe(false))
    expect(result.current.data?.items[0]?.name).toBe('Acme')
    expect(result.current.error).toBeNull()
  })

  it('reports the error and recovers on refetch', async () => {
    let answer = () => json(500, { status: 500, code: 'INTERNAL_ERROR' })
    fakeApi({ 'GET /organizations': () => answer() })
    const { result } = renderHook(() => useOrganizations())

    await waitFor(() => expect(result.current.error?.code).toBe('INTERNAL_ERROR'))
    expect(result.current.isLoading).toBe(false)

    answer = () => json(200, listPage(['Acme']))
    act(() => result.current.refetch())
    expect(result.current).toMatchObject({ isLoading: true, error: null })

    await waitFor(() => expect(result.current.data?.items).toHaveLength(1))
    expect(result.current.error).toBeNull()
  })

  it('keeps the list on screen while refetching and when a refetch fails', async () => {
    let answer = () => json(200, listPage(['Acme']))
    fakeApi({ 'GET /organizations': () => answer() })
    const { result } = renderHook(() => useOrganizations())
    await waitFor(() => expect(result.current.data).not.toBeNull())

    answer = () => json(500, { status: 500, code: 'INTERNAL_ERROR' })
    act(() => result.current.refetch())
    expect(result.current.data?.items).toHaveLength(1)

    await waitFor(() => expect(result.current.error).not.toBeNull())
    expect(result.current.data?.items).toHaveLength(1)
  })

  it('does not show the previous page while the next one loads', async () => {
    const second = deferred()
    let call = 0
    fakeApi({
      'GET /organizations': () => (call++ === 0 ? json(200, listPage(['Acme'])) : second.promise),
    })
    const { result, rerender } = renderHook(({ page }) => useOrganizations({ page }), {
      initialProps: { page: 1 },
    })
    await waitFor(() => expect(result.current.data).not.toBeNull())

    rerender({ page: 2 })
    expect(result.current).toMatchObject({ isLoading: true, data: null })
    expect(String(vi.mocked(fetch).mock.calls[1]?.[0])).toBe('/api/organizations?page=2')

    second.resolve(json(200, listPage(['Beta'], 2)))
    await waitFor(() => expect(result.current.data?.items[0]?.name).toBe('Beta'))
  })

  it('does not reload on an unrelated re-render', async () => {
    const requests = fakeApi({ 'GET /organizations': () => json(200, listPage([])) })
    const { result, rerender } = renderHook(() => useOrganizations({ page: 1, pageSize: 20 }))
    await waitFor(() => expect(result.current.isLoading).toBe(false))

    rerender()
    rerender()
    expect(requests).toHaveLength(1)
  })

  it('aborts the request when the component unmounts', () => {
    fakeApi({ 'GET /organizations': () => new Promise<Response>(() => {}) })
    const { unmount } = renderHook(() => useOrganizations())

    expect(signalOfCall(0)?.aborted).toBe(false)
    unmount()
    expect(signalOfCall(0)?.aborted).toBe(true)
  })

  it('works under StrictMode, where effects run twice', async () => {
    fakeApi({ 'GET /organizations': () => json(200, listPage(['Acme'])) })
    const { result } = renderHook(() => useOrganizations(), { wrapper: StrictMode })

    await waitFor(() => expect(result.current.data?.items).toHaveLength(1))
    expect(result.current.error).toBeNull()
  })

  it('turns an unreadable response into an unknown error', async () => {
    fakeApi({ 'GET /organizations': () => new Response('<html>', { status: 200 }) })
    const { result } = renderHook(() => useOrganizations())

    await waitFor(() => expect(result.current.error?.code).toBe('UNKNOWN_ERROR'))
    expect(result.current.data).toBeNull()
  })
})

describe('useOrganization', () => {
  it('ignores a late answer for a previously requested organization', async () => {
    const first = deferred()
    fakeApi({
      'GET /organizations/a': () => first.promise,
      'GET /organizations/b': () => json(200, org('b')),
    })
    const { result, rerender } = renderHook(({ id }) => useOrganization(id), {
      initialProps: { id: 'a' },
    })

    rerender({ id: 'b' })
    expect(signalOfCall(0)?.aborted).toBe(true)
    await waitFor(() => expect(result.current.data?.id).toBe('b'))

    await act(async () => first.resolve(json(200, org('a'))))
    expect(result.current.data?.id).toBe('b')
  })

  it('drops the old copy when the organization is no longer visible', async () => {
    let answer = () => json(200, org('a'))
    fakeApi({ 'GET /organizations/a': () => answer() })
    const { result } = renderHook(() => useOrganization('a'))
    await waitFor(() => expect(result.current.data).not.toBeNull())

    answer = notFound
    act(() => result.current.refetch())

    await waitFor(() => expect(result.current.error?.code).toBe('ORGANIZATION_NOT_FOUND'))
    expect(result.current.data).toBeNull()
  })
})

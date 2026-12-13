import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { createMemoryRouter, RouterProvider } from 'react-router'
import { describe, expect, it } from 'vitest'
import { api } from '@/api/client'
import AuthProvider from '@/features/auth/AuthProvider'
import { alice, empty, fakeApi, json } from '@/test/fakeApi'
import { routeConfig } from './routeConfig'

function renderApp(path: string) {
  const router = createMemoryRouter(routeConfig, { initialEntries: [path] })
  render(
    <AuthProvider>
      <RouterProvider router={router} />
    </AuthProvider>,
  )
  return router
}

const heading = (name: string) => screen.findByRole('heading', { name })

describe('route guards', () => {
  it('sends a guest from a protected page to login', async () => {
    fakeApi({ 'GET /auth/me': () => empty() })
    const router = renderApp('/tasks')

    expect(await heading('Log in')).toBeInTheDocument()
    expect(router.state.location.pathname).toBe('/login')
  })

  it('lets a guest open the public pages', async () => {
    fakeApi({ 'GET /auth/me': () => empty() })
    renderApp('/privacy')

    expect(await heading('Privacy Policy')).toBeInTheDocument()
  })

  it('keeps a restored session on a protected page after reload', async () => {
    fakeApi({ 'GET /auth/me': () => json(200, alice) })
    const router = renderApp('/organizations')

    expect(await heading('Organizations')).toBeInTheDocument()
    expect(router.state.location.pathname).toBe('/organizations')
  })

  it('does not bounce to login while the session check is still running', async () => {
    fakeApi({ 'GET /auth/me': () => new Promise<Response>(() => undefined) })
    const router = renderApp('/tasks')

    expect(await screen.findByText('Loading…')).toBeInTheDocument()
    expect(router.state.location.pathname).toBe('/tasks')
  })

  it('treats a failing session check as signed out', async () => {
    fakeApi({ 'GET /auth/me': () => json(500, { status: 500, code: 'INTERNAL_ERROR' }) })
    renderApp('/tasks')

    expect(await heading('Log in')).toBeInTheDocument()
  })

  it('redirects a signed-in user away from login and register', async () => {
    fakeApi({ 'GET /auth/me': () => json(200, alice) })
    const router = renderApp('/login')

    expect(await heading('TeamFlow')).toBeInTheDocument()
    expect(router.state.location.pathname).toBe('/')
  })

  it('shows the not-found page for unknown URLs', async () => {
    fakeApi({ 'GET /auth/me': () => empty() })
    renderApp('/does-not-exist')

    expect(await heading('Page not found')).toBeInTheDocument()
  })
})

describe('sign in, log out and expired sessions', () => {
  it('returns to the page the guest first asked for after logging in', async () => {
    fakeApi({ 'GET /auth/me': () => empty(), 'POST /auth/login': () => json(200, alice) })
    const router = renderApp('/tasks')
    const user = userEvent.setup()

    await user.type(await screen.findByLabelText('Email'), 'alice@example.test')
    await user.type(screen.getByLabelText('Password'), 'Password1')
    await user.click(screen.getByRole('button', { name: 'Log in' }))

    expect(await heading('Tasks')).toBeInTheDocument()
    expect(router.state.location.pathname).toBe('/tasks')
  })

  it('logs out to the login page without remembering the page', async () => {
    const requests = fakeApi({
      'GET /auth/me': () => json(200, alice),
      'POST /auth/logout': () => empty(),
    })
    const router = renderApp('/organizations')
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Log out' }))

    expect(await heading('Log in')).toBeInTheDocument()
    expect(requests.some((request) => request.path === '/auth/logout')).toBe(true)
    expect(router.state.location.state).toBeNull()
  })

  it('stays signed in and shows an error when logout fails', async () => {
    fakeApi({
      'GET /auth/me': () => json(200, alice),
      'POST /auth/logout': () => json(500, { status: 500, code: 'INTERNAL_ERROR' }),
    })
    const router = renderApp('/organizations')
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Log out' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Something went wrong.')
    expect(router.state.location.pathname).toBe('/organizations')
  })

  it('sends the user to login with a notice when a request returns 401, then back after login', async () => {
    fakeApi({
      'GET /auth/me': () => json(200, alice),
      'GET /organizations': () => json(401, { status: 401, code: 'UNAUTHENTICATED' }),
      'POST /auth/login': () => json(200, alice),
    })
    const router = renderApp('/organizations')
    await heading('Organizations')

    await api.get('/organizations').catch(() => undefined)

    expect(await screen.findByText('Your session has expired. Please log in again.')).toBeVisible()
    expect(router.state.location.pathname).toBe('/login')

    const user = userEvent.setup()
    await user.type(screen.getByLabelText('Email'), 'alice@example.test')
    await user.type(screen.getByLabelText('Password'), 'Password1')
    await user.click(screen.getByRole('button', { name: 'Log in' }))

    await waitFor(() => expect(router.state.location.pathname).toBe('/organizations'))
  })

  it('ignores a 401 when nobody is signed in', async () => {
    fakeApi({
      'GET /auth/me': () => empty(),
      'GET /organizations': () => json(401, { status: 401, code: 'UNAUTHENTICATED' }),
    })
    renderApp('/login')
    await heading('Log in')

    await api.get('/organizations').catch(() => undefined)

    expect(screen.queryByText('Your session has expired. Please log in again.')).toBeNull()
  })
})

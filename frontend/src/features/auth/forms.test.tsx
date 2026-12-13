import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { createMemoryRouter, RouterProvider } from 'react-router'
import { describe, expect, it } from 'vitest'
import { alice, empty, fakeApi, json } from '@/test/fakeApi'
import AuthProvider from './AuthProvider'
import LoginForm from './LoginForm'
import RegisterForm from './RegisterForm'

function renderForm(element: React.ReactNode, initialEntry = '/form') {
  const router = createMemoryRouter(
    [
      { path: '/form', element },
      { path: '/login', element: <p>Login page</p> },
    ],
    { initialEntries: [initialEntry] },
  )
  render(
    <AuthProvider>
      <RouterProvider router={router} />
    </AuthProvider>,
  )
  return router
}

const me = { 'GET /auth/me': () => empty() }

describe('LoginForm', () => {
  it('shows required and email errors without calling the API', async () => {
    const requests = fakeApi(me)
    renderForm(<LoginForm />)
    const user = userEvent.setup()

    await user.click(screen.getByRole('button', { name: 'Log in' }))
    expect(screen.getAllByText('This field is required.')).toHaveLength(2)

    await user.type(screen.getByLabelText('Email'), 'not-an-email')
    await user.click(screen.getByRole('button', { name: 'Log in' }))
    expect(screen.getByText('Enter a valid email address.')).toBeInTheDocument()
    expect(screen.getByLabelText('Email')).toHaveAttribute('aria-invalid', 'true')
    expect(requests.some((request) => request.path === '/auth/login')).toBe(false)
  })

  it('sends trimmed credentials and signs the user in', async () => {
    const requests = fakeApi({ ...me, 'POST /auth/login': () => json(200, alice) })
    renderForm(<LoginForm />)
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Email'), '  alice@example.test ')
    await user.type(screen.getByLabelText('Password'), 'Password1')
    await user.click(screen.getByRole('button', { name: 'Log in' }))

    await waitFor(() =>
      expect(requests.find((request) => request.path === '/auth/login')?.body).toEqual({
        email: 'alice@example.test',
        password: 'Password1',
      }),
    )
  })

  it('shows a form-level message for wrong credentials and a locked account', async () => {
    let answer = json(401, { status: 401, code: 'INVALID_CREDENTIALS' })
    fakeApi({ ...me, 'POST /auth/login': () => answer })
    renderForm(<LoginForm />)
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Email'), 'alice@example.test')
    await user.type(screen.getByLabelText('Password'), 'wrong')
    await user.click(screen.getByRole('button', { name: 'Log in' }))
    expect(await screen.findByRole('alert')).toHaveTextContent('Email or password is incorrect.')

    answer = json(423, { status: 423, code: 'ACCOUNT_LOCKED' })
    await user.click(screen.getByRole('button', { name: 'Log in' }))
    await waitFor(() =>
      expect(screen.getByRole('alert')).toHaveTextContent('Your account is temporarily locked.'),
    )
  })

  it('puts a server field error on its field', async () => {
    fakeApi({
      ...me,
      'POST /auth/login': () =>
        json(400, { status: 400, code: 'VALIDATION_ERROR', errors: { email: ['INVALID_EMAIL'] } }),
    })
    renderForm(<LoginForm />)
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Email'), 'a@b.co')
    await user.type(screen.getByLabelText('Password'), 'x')
    await user.click(screen.getByRole('button', { name: 'Log in' }))

    expect(await screen.findByText('Enter a valid email address.')).toBeInTheDocument()
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('sends only one request when the form is submitted twice', async () => {
    const requests = fakeApi({
      ...me,
      // Answers slowly, so the second click arrives while the first request is in flight.
      'POST /auth/login': () =>
        new Promise<Response>((resolve) =>
          setTimeout(() => resolve(json(401, { status: 401, code: 'INVALID_CREDENTIALS' })), 100),
        ),
    })
    renderForm(<LoginForm />)
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Email'), 'alice@example.test')
    await user.type(screen.getByLabelText('Password'), 'x')
    // Submitting the form twice (Enter key, double click) must not bypass the busy state.
    const form = screen.getByRole('button', { name: 'Log in' }).closest('form')!
    fireEvent.submit(form)
    fireEvent.submit(form)

    await screen.findByRole('alert')
    expect(requests.filter((request) => request.path === '/auth/login')).toHaveLength(1)
  })
})

describe('RegisterForm', () => {
  async function fill(user: ReturnType<typeof userEvent.setup>, password = 'Abcdefg1') {
    await user.type(screen.getByLabelText('Name'), ' Bob ')
    await user.type(screen.getByLabelText('Email'), 'bob@example.test')
    await user.type(screen.getByLabelText('Password'), password)
  }

  it('shows password rule errors and does not call the API', async () => {
    const requests = fakeApi(me)
    renderForm(<RegisterForm />)
    const user = userEvent.setup()

    await fill(user, 'abcdefgh')
    await user.click(screen.getByRole('button', { name: 'Create account' }))

    expect(screen.getByText('Password must contain a digit.')).toBeInTheDocument()
    expect(requests.some((request) => request.path === '/auth/register')).toBe(false)
  })

  it('sends trimmed values and goes to the login page on success', async () => {
    const requests = fakeApi({
      ...me,
      'POST /auth/register': () => json(201, { id: '2', name: 'Bob', email: 'bob@example.test' }),
    })
    const router = renderForm(<RegisterForm />)
    const user = userEvent.setup()

    await fill(user)
    await user.click(screen.getByRole('button', { name: 'Create account' }))

    await waitFor(() => expect(router.state.location.pathname).toBe('/login'))
    expect(requests.find((request) => request.path === '/auth/register')?.body).toEqual({
      name: 'Bob',
      email: 'bob@example.test',
      password: 'Abcdefg1',
    })
  })

  it('shows a duplicate email on the email field and keeps the user on the form', async () => {
    fakeApi({
      ...me,
      'POST /auth/register': () =>
        json(409, {
          status: 409,
          code: 'VALIDATION_ERROR',
          errors: { email: ['EMAIL_ALREADY_USED'] },
        }),
    })
    const router = renderForm(<RegisterForm />)
    const user = userEvent.setup()

    await fill(user)
    await user.click(screen.getByRole('button', { name: 'Create account' }))

    expect(await screen.findByText('An account with this email already exists.')).toBeVisible()
    expect(screen.getByLabelText('Email')).toHaveAttribute('aria-invalid', 'true')
    expect(router.state.location.pathname).toBe('/form')

    // Editing the field clears its error.
    await user.type(screen.getByLabelText('Email'), 'x')
    expect(screen.queryByText('An account with this email already exists.')).not.toBeInTheDocument()
  })
})

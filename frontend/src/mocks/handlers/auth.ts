import { http, HttpResponse } from 'msw'
import type { CurrentUser } from '@/types/api'
import {
  MOCK_LOCKED_EMAIL,
  MOCK_RATE_LIMITED_EMAIL,
  MOCK_SERVER_ERROR_EMAIL,
  mockAccounts,
  type MockAccount,
} from '../data/users'

// Mirrors the backend AuthController (validation codes, status codes, 204 on /me when signed out).
// The mock "session" lives in sessionStorage so a page reload keeps you signed in.
const SESSION_KEY = 'mock-session-user-id'
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

type Body = Record<string, unknown>

function str(value: unknown): string {
  return typeof value === 'string' ? value : ''
}

function validationError(errors: Record<string, string[]>, status = 400) {
  return HttpResponse.json({ status, code: 'VALIDATION_ERROR', errors }, { status })
}

function toCurrentUser(account: MockAccount): CurrentUser {
  return {
    id: account.id,
    name: account.name,
    email: account.email,
    avatarUrl: account.avatarUrl,
    siteRole: account.siteRole,
  }
}

function sessionUser(): MockAccount | undefined {
  const id = sessionStorage.getItem(SESSION_KEY)
  return mockAccounts.find((account) => account.id === id)
}

function passwordErrors(password: string): string[] {
  const codes: string[] = []
  if (password.length < 8) codes.push('PASSWORD_TOO_SHORT')
  if (!/\d/.test(password)) codes.push('PASSWORD_REQUIRES_DIGIT')
  if (!/[a-z]/.test(password)) codes.push('PASSWORD_REQUIRES_LOWERCASE')
  if (!/[A-Z]/.test(password)) codes.push('PASSWORD_REQUIRES_UPPERCASE')
  return codes
}

export const authHandlers = [
  http.post('/api/auth/register', async ({ request }) => {
    const body = (await request.json()) as Body
    const name = str(body.name).trim()
    const email = str(body.email).trim()
    const password = str(body.password)

    const errors: Record<string, string[]> = {}
    if (!name) errors.name = ['REQUIRED']
    else if (name.length > 100) errors.name = ['MAX_LENGTH_100']
    if (!email) errors.email = ['REQUIRED']
    else if (!EMAIL_PATTERN.test(email)) errors.email = ['INVALID_EMAIL']
    if (!password) errors.password = ['REQUIRED']
    if (Object.keys(errors).length > 0) return validationError(errors)

    const passwordProblems = passwordErrors(password)
    if (passwordProblems.length > 0) return validationError({ password: passwordProblems })

    const taken = mockAccounts.some((a) => a.email?.toLowerCase() === email.toLowerCase())
    if (taken) return validationError({ email: ['EMAIL_ALREADY_USED'] }, 409)

    const account: MockAccount = {
      id: crypto.randomUUID(),
      name,
      email,
      avatarUrl: null,
      siteRole: 'USER',
      password,
    }
    mockAccounts.push(account)
    return HttpResponse.json({ id: account.id, name, email }, { status: 201 })
  }),

  http.post('/api/auth/login', async ({ request }) => {
    const body = (await request.json()) as Body
    const email = str(body.email).trim()
    const password = str(body.password)

    const errors: Record<string, string[]> = {}
    if (!email) errors.email = ['REQUIRED']
    if (!password) errors.password = ['REQUIRED']
    if (Object.keys(errors).length > 0) return validationError(errors)

    if (email === MOCK_SERVER_ERROR_EMAIL) {
      return HttpResponse.json({ status: 500, code: 'INTERNAL_ERROR' }, { status: 500 })
    }
    if (email === MOCK_RATE_LIMITED_EMAIL) {
      return HttpResponse.json(
        { status: 429, code: 'RATE_LIMITED' },
        { status: 429, headers: { 'Retry-After': '30' } },
      )
    }
    if (email === MOCK_LOCKED_EMAIL) {
      return HttpResponse.json({ status: 423, code: 'ACCOUNT_LOCKED' }, { status: 423 })
    }

    const account = mockAccounts.find((a) => a.email?.toLowerCase() === email.toLowerCase())
    if (!account || account.password !== password) {
      return HttpResponse.json({ status: 401, code: 'INVALID_CREDENTIALS' }, { status: 401 })
    }

    sessionStorage.setItem(SESSION_KEY, account.id)
    return HttpResponse.json(toCurrentUser(account))
  }),

  http.get('/api/auth/me', () => {
    const account = sessionUser()
    return account
      ? HttpResponse.json(toCurrentUser(account))
      : new HttpResponse(null, { status: 204 })
  }),

  http.post('/api/auth/logout', () => {
    sessionStorage.removeItem(SESSION_KEY)
    return new HttpResponse(null, { status: 204 })
  }),
]

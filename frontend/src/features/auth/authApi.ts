import { api } from '@/api/client'
import type { CurrentUser, LoginRequest, RegisterRequest, RegisterResponse } from '@/types/api'

// Auth endpoints. A 401 here is an expected answer (wrong credentials, no session),
// so these calls skip the global 401 event to avoid redirect loops.
const expected401 = { skipUnauthorizedHandler: true } as const

/** POST /api/auth/register. The user is not signed in afterwards. */
export function register(payload: RegisterRequest, signal?: AbortSignal) {
  return api.post<RegisterResponse>('/auth/register', {
    body: payload,
    ...expected401,
    ...(signal && { signal }),
  })
}

/** POST /api/auth/login. The backend sets the httpOnly session cookie. */
export function login(payload: LoginRequest, signal?: AbortSignal) {
  return api.post<CurrentUser>('/auth/login', {
    body: payload,
    ...expected401,
    ...(signal && { signal }),
  })
}

/** POST /api/auth/logout (204). Clears the session cookie. */
export function logout(signal?: AbortSignal) {
  return api.post<void>('/auth/logout', { ...expected401, ...(signal && { signal }) })
}

/** GET /api/auth/me. Resolves to null when nobody is signed in (the backend answers 204). */
export async function fetchCurrentUser(signal?: AbortSignal): Promise<CurrentUser | null> {
  const user = await api.get<CurrentUser | undefined>('/auth/me', {
    ...expected401,
    ...(signal && { signal }),
  })
  return user ?? null
}

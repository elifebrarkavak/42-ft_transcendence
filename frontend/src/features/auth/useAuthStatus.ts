export type AuthStatus = 'loading' | 'authenticated' | 'unauthenticated'

/**
 * TEMPORARY stand-in for the real Auth Context (planned in the authentication phase).
 * It is NOT a security control: real access control is enforced by the backend.
 * Only in dev builds with VITE_TEMP_AUTH=true is the user treated as signed in;
 * everywhere else (including production builds) it fails closed.
 */
export function useAuthStatus(): AuthStatus {
  const signedIn = import.meta.env.DEV && import.meta.env.VITE_TEMP_AUTH === 'true'
  return signedIn ? 'authenticated' : 'unauthenticated'
}

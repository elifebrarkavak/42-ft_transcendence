import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import type { CurrentUser } from '@/types/api'
import { fetchCurrentUser } from './authApi'
import { AuthContext, type AuthContextValue, type AuthStatus } from './authContext'

type SessionState = { user: CurrentUser | null; loaded: boolean }

/** Holds the current user for the whole app. The session itself is the backend's httpOnly cookie. */
function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<SessionState>({ user: null, loaded: false })

  const setUser = useCallback((user: CurrentUser | null) => {
    setSession({ user, loaded: true })
  }, [])

  // Restore the session after a page reload by asking the backend who is signed in.
  useEffect(() => {
    const controller = new AbortController()

    fetchCurrentUser(controller.signal)
      .then((user) => setSession({ user, loaded: true }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        // If the check itself fails (network, 5xx) treat the visitor as signed out.
        console.error('Could not restore the session', error)
        setSession({ user: null, loaded: true })
      })

    return () => controller.abort()
  }, [])

  const value = useMemo<AuthContextValue>(() => {
    const status: AuthStatus = !session.loaded
      ? 'loading'
      : session.user
        ? 'authenticated'
        : 'unauthenticated'
    return { status, user: session.user, setUser }
  }, [session, setUser])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export default AuthProvider

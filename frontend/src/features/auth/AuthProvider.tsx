import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import type { CurrentUser } from '@/types/api'
import { fetchCurrentUser } from './authApi'
import { AuthContext, type AuthContextValue, type AuthStatus } from './authContext'

type SessionState = { user: CurrentUser | null; loaded: boolean; signedOutByUser: boolean }

/** Holds the current user for the whole app. The session itself is the backend's httpOnly cookie. */
function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<SessionState>({
    user: null,
    loaded: false,
    signedOutByUser: false,
  })

  const setUser = useCallback((user: CurrentUser | null) => {
    setSession({ user, loaded: true, signedOutByUser: false })
  }, [])

  const endSession = useCallback(() => {
    setSession({ user: null, loaded: true, signedOutByUser: true })
  }, [])

  // Restore the session after a page reload by asking the backend who is signed in.
  useEffect(() => {
    const controller = new AbortController()

    fetchCurrentUser(controller.signal)
      .then((user) => setSession({ user, loaded: true, signedOutByUser: false }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        // If the check itself fails (network, 5xx) treat the visitor as signed out.
        console.error('Could not restore the session', error)
        setSession({ user: null, loaded: true, signedOutByUser: false })
      })

    return () => controller.abort()
  }, [])

  const value = useMemo<AuthContextValue>(() => {
    const status: AuthStatus = !session.loaded
      ? 'loading'
      : session.user
        ? 'authenticated'
        : 'unauthenticated'
    return {
      status,
      user: session.user,
      setUser,
      signedOutByUser: session.signedOutByUser,
      endSession,
    }
  }, [session, setUser, endSession])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export default AuthProvider

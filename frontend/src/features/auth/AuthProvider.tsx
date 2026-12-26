import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { unauthorizedEvents } from '@/api/events'
import type { CurrentUser } from '@/types/api'
import { fetchCurrentUser } from './authApi'
import {
  AuthContext,
  type AuthContextValue,
  type AuthStatus,
  type SessionEndReason,
} from './authContext'

type SessionState = {
  user: CurrentUser | null
  loaded: boolean
  endReason: SessionEndReason | null
}

/** Holds the current user for the whole app. The session itself is the backend's httpOnly cookie. */
function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<SessionState>({
    user: null,
    loaded: false,
    endReason: null,
  })

  const setUser = useCallback((user: CurrentUser | null) => {
    setSession({ user, loaded: true, endReason: null })
  }, [])

  const endSession = useCallback(() => {
    setSession({ user: null, loaded: true, endReason: 'user' })
  }, [])

  // Restore the session after a page reload by asking the backend who is signed in.
  useEffect(() => {
    const controller = new AbortController()

    fetchCurrentUser(controller.signal)
      .then((user) => setSession({ user, loaded: true, endReason: null }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        // If the check itself fails (network, 5xx) treat the visitor as signed out.
        console.error('Could not restore the session', error)
        setSession({ user: null, loaded: true, endReason: null })
      })

    return () => controller.abort()
  }, [])

  // A 401 from any other request means the session expired or was revoked while the app was open.
  // Signing out here lets RequireAuth send the user to the login page and remember where they were.
  useEffect(
    () =>
      unauthorizedEvents.subscribe(() => {
        setSession((current) =>
          current.user ? { user: null, loaded: true, endReason: 'expired' } : current,
        )
      }),
    [],
  )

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
      endReason: session.endReason,
      endSession,
    }
  }, [session, setUser, endSession])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export default AuthProvider

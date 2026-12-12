import { useMemo, useState, type ReactNode } from 'react'
import type { CurrentUser } from '@/types/api'
import { AuthContext, type AuthContextValue } from './authContext'

/** Holds the current user for the whole app. The session itself is the backend's httpOnly cookie. */
function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null)

  const value = useMemo<AuthContextValue>(
    () => ({
      status: user ? 'authenticated' : 'unauthenticated',
      user,
      setUser,
    }),
    [user],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export default AuthProvider

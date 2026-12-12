import { createContext } from 'react'
import type { CurrentUser } from '@/types/api'

export type AuthStatus = 'loading' | 'authenticated' | 'unauthenticated'

export type AuthContextValue = {
  status: AuthStatus
  user: CurrentUser | null
  /** Sets the signed-in user, or null to mark the session as signed out. */
  setUser: (user: CurrentUser | null) => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)

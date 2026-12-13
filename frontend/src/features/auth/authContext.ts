import { createContext } from 'react'
import type { CurrentUser } from '@/types/api'

export type AuthStatus = 'loading' | 'authenticated' | 'unauthenticated'

export type AuthContextValue = {
  status: AuthStatus
  user: CurrentUser | null
  /** Sets the signed-in user, or null to mark the session as signed out. */
  setUser: (user: CurrentUser | null) => void
  /** True after the user chose to log out (not after an expired session). */
  signedOutByUser: boolean
  /** Marks the session as ended by the user's own log out. */
  endSession: () => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)

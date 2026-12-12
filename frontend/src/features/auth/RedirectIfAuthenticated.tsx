import { Navigate, Outlet, useLocation } from 'react-router'
import { paths } from '@/app/paths'
import { useAuth } from './useAuth'

type LocationState = { from?: { pathname?: string; search?: string; hash?: string } } | null

/**
 * Only the original destination saved by RequireAuth is reused, and only when it is an
 * internal path, so a crafted link cannot send a signed-in user to another site.
 */
function safeReturnPath(state: LocationState): string {
  const from = state?.from
  const pathname = from?.pathname
  if (!pathname || !pathname.startsWith('/') || pathname.startsWith('//')) return paths.home
  return `${pathname}${from.search ?? ''}${from.hash ?? ''}`
}

/** Guard for guest-only pages (login, register): signed-in users are sent into the app. */
function RedirectIfAuthenticated() {
  const { status } = useAuth()
  const location = useLocation()

  if (status === 'loading') {
    return (
      <p role="status" className="p-4">
        Loading…
      </p>
    )
  }

  if (status === 'authenticated') {
    return <Navigate to={safeReturnPath(location.state as LocationState)} replace />
  }

  return <Outlet />
}

export default RedirectIfAuthenticated

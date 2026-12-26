import { Navigate, Outlet, useLocation } from 'react-router'
import { paths } from '@/app/paths'
import { useAuth } from './useAuth'

/**
 * Route guard for pages that need a signed-in user. It only decides what to show:
 * the backend still enforces access on every API call.
 */
function RequireAuth() {
  const { status, endReason } = useAuth()
  const location = useLocation()

  // Wait for the session check so a reload on a protected page does not bounce to /login.
  if (status === 'loading') {
    return (
      <p role="status" className="p-4">
        Loading…
      </p>
    )
  }

  if (status === 'unauthenticated') {
    // After an explicit log out there is no page to return to. Otherwise remember the page,
    // and tell the login page when the session expired so it can explain why.
    return (
      <Navigate
        to={paths.login}
        replace
        {...(endReason !== 'user' && {
          state: { from: location, ...(endReason === 'expired' && { expired: true }) },
        })}
      />
    )
  }

  return <Outlet />
}

export default RequireAuth

import { Navigate, Outlet, useLocation } from 'react-router'
import { paths } from '@/app/paths'
import { useAuthStatus } from './useAuthStatus'

/** Route guard for protected routes. Wire it to the Auth Context when that exists. */
function RequireAuth() {
  const status = useAuthStatus()
  const location = useLocation()

  if (status === 'loading') {
    return <p className="p-4">Loading…</p>
  }

  if (status === 'unauthenticated') {
    return <Navigate to={paths.login} replace state={{ from: location }} />
  }

  return <Outlet />
}

export default RequireAuth

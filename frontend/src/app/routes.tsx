import { createBrowserRouter } from 'react-router'
import HomePage from '@/pages/HomePage'
import LoginPage from '@/pages/LoginPage'
import RegisterPage from '@/pages/RegisterPage'
import PlaceholderPage from '@/pages/PlaceholderPage'
import NotFoundPage from '@/pages/NotFoundPage'
import AppLayout from '@/layouts/AppLayout'
import PublicLayout from '@/layouts/PublicLayout'
import RedirectIfAuthenticated from '@/features/auth/RedirectIfAuthenticated'
import RequireAuth from '@/features/auth/RequireAuth'
import { paths } from './paths'

// Central route table. Pages are TEMPORARY placeholders until their feature work lands.
export const router = createBrowserRouter([
  // Public routes: reachable without a session.
  {
    element: <PublicLayout />,
    children: [
      // Guest-only pages: signed-in users are redirected away.
      {
        element: <RedirectIfAuthenticated />,
        children: [
          { path: paths.login, element: <LoginPage /> },
          { path: paths.register, element: <RegisterPage /> },
        ],
      },
      { path: paths.privacy, element: <PlaceholderPage title="Privacy Policy" /> },
      { path: paths.terms, element: <PlaceholderPage title="Terms of Service" /> },
    ],
  },
  // Protected routes: require a signed-in user (see RequireAuth).
  {
    element: <RequireAuth />,
    children: [
      {
        element: <AppLayout />,
        children: [
          { path: paths.home, element: <HomePage /> },
          { path: paths.organizations, element: <PlaceholderPage title="Organizations" /> },
          { path: '/organizations/:orgId', element: <PlaceholderPage title="Organization" /> },
          { path: '/projects/:projectId', element: <PlaceholderPage title="Project" /> },
          { path: paths.tasks, element: <PlaceholderPage title="Tasks" /> },
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
])

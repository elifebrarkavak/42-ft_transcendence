import { createBrowserRouter } from 'react-router'
import HomePage from '@/pages/HomePage'
import PlaceholderPage from '@/pages/PlaceholderPage'
import { paths } from './paths'

// Central route table. Pages are TEMPORARY placeholders until their feature work lands.
export const router = createBrowserRouter([
  { path: paths.home, element: <HomePage /> },
  { path: paths.login, element: <PlaceholderPage title="Login" /> },
  { path: paths.register, element: <PlaceholderPage title="Register" /> },
  { path: paths.privacy, element: <PlaceholderPage title="Privacy Policy" /> },
  { path: paths.terms, element: <PlaceholderPage title="Terms of Service" /> },
  { path: paths.organizations, element: <PlaceholderPage title="Organizations" /> },
  { path: '/organizations/:orgId', element: <PlaceholderPage title="Organization" /> },
  { path: '/projects/:projectId', element: <PlaceholderPage title="Project" /> },
  { path: paths.tasks, element: <PlaceholderPage title="Tasks" /> },
])

// Single source of truth for application URLs.
export const paths = {
  home: '/',
  login: '/login',
  register: '/register',
  privacy: '/privacy',
  terms: '/terms',
  organizations: '/organizations',
  organization: (orgId: string) => `/organizations/${orgId}`,
  project: (projectId: string) => `/projects/${projectId}`,
  tasks: '/tasks',
} as const

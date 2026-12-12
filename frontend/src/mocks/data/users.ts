import type { CurrentUser } from '@/types/api'

// Fictional sample users (no real personal data). The dataset grows with each feature phase.
export const sampleUsers: CurrentUser[] = [
  {
    id: '00000000-0000-4000-8000-000000000001',
    name: 'Alice Admin',
    email: 'alice@example.test',
    avatarUrl: null,
    siteRole: 'SITE_ADMIN',
  },
  {
    id: '00000000-0000-4000-8000-000000000002',
    name: 'Bob Member',
    email: 'bob@example.test',
    avatarUrl: null,
    siteRole: 'USER',
  },
]

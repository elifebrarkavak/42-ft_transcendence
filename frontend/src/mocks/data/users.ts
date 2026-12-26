import type { CurrentUser } from '@/types/api'

// Fictional accounts for the mock API (no real personal data). The password is a mock-only value.
export type MockAccount = CurrentUser & { password: string }

export const MOCK_PASSWORD = 'Password1'

export const mockAccounts: MockAccount[] = [
  {
    id: '00000000-0000-4000-8000-000000000001',
    name: 'Alice Admin',
    email: 'alice@example.test',
    avatarUrl: null,
    siteRole: 'SITE_ADMIN',
    password: MOCK_PASSWORD,
  },
  {
    id: '00000000-0000-4000-8000-000000000002',
    name: 'Bob Member',
    email: 'bob@example.test',
    avatarUrl: null,
    siteRole: 'USER',
    password: MOCK_PASSWORD,
  },
]

/** Special emails that trigger error scenarios on login. */
export const MOCK_LOCKED_EMAIL = 'locked@example.test'
export const MOCK_RATE_LIMITED_EMAIL = 'ratelimit@example.test'
export const MOCK_SERVER_ERROR_EMAIL = 'error@example.test'

// TEMPORARY: key-based text lookup shaped like react-i18next's t(key).
// Replace the import with C's i18n setup (useTranslation) when it lands; keys stay the same.
const en = {
  'notFound.title': 'Page not found',
  'notFound.description': 'The page you are looking for does not exist or has moved.',
  'notFound.backHome': 'Back to home',
  'errors.conflict': 'This record was changed by someone else. Refresh to see the latest version.',
  'login.title': 'Log in',
  'login.email': 'Email',
  'login.password': 'Password',
  'login.submit': 'Log in',
  'login.noAccount': 'No account yet?',
  'login.registerLink': 'Create one',
} as const

export type TextKey = keyof typeof en

export function t(key: TextKey): string {
  return en[key]
}

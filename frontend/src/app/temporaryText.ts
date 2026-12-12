// TEMPORARY: key-based text lookup shaped like react-i18next's t(key).
// Replace the import with C's i18n setup (useTranslation) when it lands; keys stay the same.
const en = {
  'notFound.title': 'Page not found',
  'notFound.description': 'The page you are looking for does not exist or has moved.',
  'notFound.backHome': 'Back to home',
  'errors.conflict': 'This record was changed by someone else. Refresh to see the latest version.',
  'errors.field.REQUIRED': 'This field is required.',
  'errors.field.INVALID_EMAIL': 'Enter a valid email address.',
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

/** Looks up the text for a backend/validation error code; unknown codes are shown as-is. */
export function translateFieldError(code: string): string {
  const key = `errors.field.${code}`
  return key in en ? en[key as TextKey] : code
}

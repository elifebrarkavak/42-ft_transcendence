// TEMPORARY: key-based text lookup shaped like react-i18next's t(key).
// Replace the import with C's i18n setup (useTranslation) when it lands; keys stay the same.
const en = {
  'notFound.title': 'Page not found',
  'notFound.description': 'The page you are looking for does not exist or has moved.',
  'notFound.backHome': 'Back to home',
  'errors.conflict': 'This record was changed by someone else. Refresh to see the latest version.',
  'errors.field.REQUIRED': 'This field is required.',
  'errors.field.INVALID_EMAIL': 'Enter a valid email address.',
  'errors.field.EMAIL_ALREADY_USED': 'An account with this email already exists.',
  'errors.field.MAX_LENGTH_100': 'Use at most 100 characters.',
  'errors.field.PASSWORD_TOO_SHORT': 'Password must be at least 8 characters.',
  'errors.field.PASSWORD_REQUIRES_DIGIT': 'Password must contain a digit.',
  'errors.field.PASSWORD_REQUIRES_LOWERCASE': 'Password must contain a lowercase letter.',
  'errors.field.PASSWORD_REQUIRES_UPPERCASE': 'Password must contain an uppercase letter.',
  'errors.api.INVALID_CREDENTIALS': 'Email or password is incorrect.',
  'errors.api.ACCOUNT_LOCKED': 'Your account is temporarily locked. Try again later.',
  'errors.api.RATE_LIMITED': 'Too many attempts. Please wait a moment and try again.',
  'errors.api.NETWORK_ERROR': 'Cannot reach the server. Check your connection and try again.',
  'errors.api.UNKNOWN_ERROR': 'Something went wrong. Please try again.',
  'register.title': 'Create an account',
  'register.name': 'Name',
  'register.email': 'Email',
  'register.password': 'Password',
  'register.passwordHint':
    'At least 8 characters with an uppercase letter, a lowercase letter and a digit.',
  'register.submit': 'Create account',
  'register.submitting': 'Creating account…',
  'register.haveAccount': 'Already have an account?',
  'register.loginLink': 'Log in',
  'logout.button': 'Log out',
  'logout.pending': 'Logging out…',
  'login.title': 'Log in',
  'login.email': 'Email',
  'login.password': 'Password',
  'login.submit': 'Log in',
  'login.sessionExpired': 'Your session has expired. Please log in again.',
  'login.registered': 'Account created. You can log in now.',
  'login.submitting': 'Logging in…',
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

/** Text for a failed API request code; unknown codes fall back to a generic message. */
export function translateApiError(code: string): string {
  const key = `errors.api.${code}`
  return key in en ? en[key as TextKey] : en['errors.api.UNKNOWN_ERROR']
}

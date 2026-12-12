// Client-side checks that mirror the backend rules. They return error CODES (not texts),
// the same shape as the API's field errors, so one lookup translates both.
// The backend stays the authority; these only give faster feedback.

export type FieldCodes<Field extends string> = Partial<Record<Field, string>>

// Deliberately lenient (the backend does the strict check): something@something.tld, no spaces.
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

export type LoginValues = { email: string; password: string }

/** Backend login rules: email and password are required. */
export function validateLogin(values: LoginValues): FieldCodes<keyof LoginValues> {
  const errors: FieldCodes<keyof LoginValues> = {}

  const email = values.email.trim()
  if (email === '') errors.email = 'REQUIRED'
  else if (!EMAIL_PATTERN.test(email)) errors.email = 'INVALID_EMAIL'

  if (values.password === '') errors.password = 'REQUIRED'

  return errors
}

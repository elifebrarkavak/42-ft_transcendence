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

export type RegisterValues = { name: string; email: string; password: string }

const NAME_MAX_LENGTH = 100
const PASSWORD_MIN_LENGTH = 8

/**
 * Backend register rules: name required (max 100), valid email, password required and
 * at least 8 characters with a digit, a lowercase and an uppercase letter.
 * There is no password confirmation field because the backend does not ask for one.
 */
export function validateRegister(values: RegisterValues): FieldCodes<keyof RegisterValues> {
  const errors: FieldCodes<keyof RegisterValues> = {}

  const name = values.name.trim()
  if (name === '') errors.name = 'REQUIRED'
  else if (name.length > NAME_MAX_LENGTH) errors.name = 'MAX_LENGTH_100'

  const email = values.email.trim()
  if (email === '') errors.email = 'REQUIRED'
  else if (!EMAIL_PATTERN.test(email)) errors.email = 'INVALID_EMAIL'

  const password = values.password
  if (password === '') errors.password = 'REQUIRED'
  else if (password.length < PASSWORD_MIN_LENGTH) errors.password = 'PASSWORD_TOO_SHORT'
  else if (!/\d/.test(password)) errors.password = 'PASSWORD_REQUIRES_DIGIT'
  else if (!/[a-z]/.test(password)) errors.password = 'PASSWORD_REQUIRES_LOWERCASE'
  else if (!/[A-Z]/.test(password)) errors.password = 'PASSWORD_REQUIRES_UPPERCASE'

  return errors
}

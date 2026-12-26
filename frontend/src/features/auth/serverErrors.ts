import { isApiError, UNKNOWN_ERROR_CODE } from '@/api/errors'
import type { FieldCodes } from './validation'

export type ServerFormErrors<Field extends string> = {
  /** First error code per form field, in the same shape as client-side validation. */
  fields: FieldCodes<Field>
  /** Code for a message above the form; set when no error belongs to a known field. */
  form: string | null
}

/**
 * Splits a failed request into per-field errors and a general form error.
 * Backend field keys are matched case-insensitively (email / Email) against the form fields.
 * Errors for fields the form does not have are never shown on a wrong field: if nothing maps
 * to a known field, the request-level code (or a generic error) is shown above the form.
 */
export function mapServerErrors<Field extends string>(
  error: unknown,
  fields: readonly Field[],
): ServerFormErrors<Field> {
  if (!isApiError(error)) return { fields: {}, form: UNKNOWN_ERROR_CODE }

  const mapped: FieldCodes<Field> = {}
  for (const [key, codes] of Object.entries(error.errors ?? {})) {
    const field = fields.find((name) => name.toLowerCase() === key.toLowerCase())
    const first = codes[0]
    if (field !== undefined && first !== undefined) mapped[field] = first
  }

  if (Object.keys(mapped).length > 0) return { fields: mapped, form: null }

  // A field-validation failure with nothing we can place on a field is not a useful message.
  const form = error.code === 'VALIDATION_ERROR' ? UNKNOWN_ERROR_CODE : error.code
  return { fields: {}, form }
}

import { describe, expect, it } from 'vitest'
import { ApiError } from '@/api/errors'
import { mapServerErrors } from './serverErrors'

const fields = ['name', 'email', 'password'] as const

describe('mapServerErrors', () => {
  it('puts the first code of each known field on that field', () => {
    const error = new ApiError({
      status: 400,
      code: 'VALIDATION_ERROR',
      errors: { email: ['INVALID_EMAIL', 'REQUIRED'], password: ['PASSWORD_TOO_SHORT'] },
    })
    expect(mapServerErrors(error, fields)).toEqual({
      fields: { email: 'INVALID_EMAIL', password: 'PASSWORD_TOO_SHORT' },
      form: null,
    })
  })

  it('maps a duplicate email (409) to the email field', () => {
    const error = new ApiError({
      status: 409,
      code: 'VALIDATION_ERROR',
      errors: { email: ['EMAIL_ALREADY_USED'] },
    })
    expect(mapServerErrors(error, fields).fields).toEqual({ email: 'EMAIL_ALREADY_USED' })
  })

  it('matches field names case-insensitively', () => {
    const error = new ApiError({
      status: 400,
      code: 'VALIDATION_ERROR',
      errors: { Email: ['REQUIRED'] },
    })
    expect(mapServerErrors(error, fields).fields).toEqual({ email: 'REQUIRED' })
  })

  it('uses the request code for errors without field details', () => {
    const error = new ApiError({ status: 423, code: 'ACCOUNT_LOCKED' })
    expect(mapServerErrors(error, fields)).toEqual({ fields: {}, form: 'ACCOUNT_LOCKED' })
  })

  it('falls back to a generic error when field errors name unknown fields', () => {
    const error = new ApiError({ status: 400, code: 'VALIDATION_ERROR', errors: { other: ['X'] } })
    expect(mapServerErrors(error, fields)).toEqual({ fields: {}, form: 'UNKNOWN_ERROR' })
  })

  it('treats non-API errors as unknown', () => {
    expect(mapServerErrors(new Error('boom'), fields)).toEqual({
      fields: {},
      form: 'UNKNOWN_ERROR',
    })
  })
})

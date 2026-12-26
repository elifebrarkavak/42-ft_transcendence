// Backend error shape: { status, code, errors? } where errors maps field -> list of error codes.
// Codes (not texts) are returned so the frontend can translate them.

export type FieldErrors = Record<string, string[]>

export class ApiError extends Error {
  readonly status: number
  readonly code: string
  readonly errors: FieldErrors | undefined
  /** Seconds to wait before retrying, from the Retry-After header (429). */
  readonly retryAfterSeconds: number | undefined

  constructor(init: {
    status: number
    code: string
    errors?: FieldErrors
    retryAfterSeconds?: number
  }) {
    super(init.code)
    this.name = 'ApiError'
    this.status = init.status
    this.code = init.code
    this.errors = init.errors
    this.retryAfterSeconds = init.retryAfterSeconds
  }
}

/** Status 0 means the request never reached the server (offline, DNS, CORS, ...). */
export const NETWORK_ERROR_CODE = 'NETWORK_ERROR'
export const UNKNOWN_ERROR_CODE = 'UNKNOWN_ERROR'

export function isApiError(error: unknown): error is ApiError {
  return error instanceof ApiError
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !Array.isArray(value)
}

function parseFieldErrors(value: unknown): FieldErrors | undefined {
  if (!isRecord(value)) return undefined
  const result: FieldErrors = {}
  for (const [field, codes] of Object.entries(value)) {
    if (Array.isArray(codes)) {
      result[field] = codes.filter((code): code is string => typeof code === 'string')
    }
  }
  return result
}

function parseRetryAfter(response: Response): number | undefined {
  const raw = response.headers.get('Retry-After')
  if (raw === null) return undefined
  const seconds = Number(raw)
  return Number.isFinite(seconds) && seconds >= 0 ? seconds : undefined
}

/** Builds an ApiError from a non-2xx response, tolerating non-JSON or empty bodies. */
export async function toApiError(response: Response): Promise<ApiError> {
  let body: unknown
  try {
    const text = await response.text()
    body = text === '' ? undefined : (JSON.parse(text) as unknown)
  } catch {
    body = undefined
  }

  const code = isRecord(body) && typeof body.code === 'string' ? body.code : UNKNOWN_ERROR_CODE
  const errors = isRecord(body) ? parseFieldErrors(body.errors) : undefined

  const retryAfterSeconds = parseRetryAfter(response)

  return new ApiError({
    status: response.status,
    code,
    ...(errors && { errors }),
    ...(retryAfterSeconds !== undefined && { retryAfterSeconds }),
  })
}

export function toNetworkError(): ApiError {
  return new ApiError({ status: 0, code: NETWORK_ERROR_CODE })
}

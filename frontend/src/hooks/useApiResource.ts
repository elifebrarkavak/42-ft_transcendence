import { useCallback, useEffect, useState } from 'react'
import { ApiError, isApiError, UNKNOWN_ERROR_CODE } from '@/api/errors'

export type ApiResource<T> = {
  /** Last loaded value for the current request; kept while it is being refetched. */
  data: T | null
  error: ApiError | null
  isLoading: boolean
  refetch: () => void
}

type Load<T> = (signal: AbortSignal) => Promise<T>

type Result<T> = {
  load: Load<T>
  attempt: number
  data: T | null
  error: ApiError | null
}

/** The record is gone or no longer visible, so an earlier copy must not stay on screen. */
const isGone = (error: ApiError) => error.status === 403 || error.status === 404

/**
 * Loads one API value and reloads it when `load` changes or `refetch` is called.
 * Wrap `load` in useCallback: a new function means a different request.
 * The previous request is aborted, so a slow old answer cannot overwrite a newer one.
 */
export function useApiResource<T>(load: Load<T>): ApiResource<T> {
  const [attempt, setAttempt] = useState(0)
  const [result, setResult] = useState<Result<T> | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    load(controller.signal)
      .then((data) => {
        if (controller.signal.aborted) return
        setResult({ load, attempt, data, error: null })
      })
      .catch((cause: unknown) => {
        if (controller.signal.aborted) return
        const error = isApiError(cause)
          ? cause
          : new ApiError({ status: 0, code: UNKNOWN_ERROR_CODE })
        setResult((previous) => ({
          load,
          attempt,
          data: previous?.load === load && !isGone(error) ? previous.data : null,
          error,
        }))
      })

    return () => controller.abort()
  }, [load, attempt])

  const refetch = useCallback(() => setAttempt((current) => current + 1), [])

  // Derived instead of stored, so a changed request never shows the old one's data or error.
  const sameRequest = result?.load === load
  const isLoading = !sameRequest || result.attempt !== attempt

  return {
    data: sameRequest ? result.data : null,
    error: isLoading ? null : result.error,
    isLoading,
    refetch,
  }
}

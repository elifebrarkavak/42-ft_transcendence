import Button from '@/components/ui/Button'

export type LoadStateProps = {
  loading: boolean
  /** Already translated error message, or null when there is no error. */
  error: string | null
  onRetry: () => void
  loadingLabel: string
  retryLabel: string
}

/** Loading text, or the error with a retry button. Renders nothing when there is data. */
function LoadState({ loading, error, onRetry, loadingLabel, retryLabel }: LoadStateProps) {
  if (error) {
    return (
      <div role="alert" className="flex flex-wrap items-center gap-3 text-sm text-danger-800">
        <p>{error}</p>
        <Button variant="secondary" size="sm" onClick={onRetry}>
          {retryLabel}
        </Button>
      </div>
    )
  }
  return loading ? <p role="status">{loadingLabel}</p> : null
}

export default LoadState

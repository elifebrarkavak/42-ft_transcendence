import { useId, type InputHTMLAttributes, type Ref } from 'react'
import { cn } from './cn'

export type InputProps = InputHTMLAttributes<HTMLInputElement> & {
  label: string
  /** Already translated error message. */
  error?: string | undefined
  /** Helper text linked to the input with aria-describedby. */
  hint?: string
  ref?: Ref<HTMLInputElement>
}

function Input({ id, label, error, hint, className, ...props }: InputProps) {
  const generatedId = useId()
  const inputId = id ?? generatedId
  const errorId = `${inputId}-error`
  const hintId = `${inputId}-hint`
  const describedBy = cn(error && errorId, hint && hintId)

  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={inputId} className="text-sm font-medium text-neutral-700">
        {label}
      </label>
      <input
        id={inputId}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy || undefined}
        className={cn(
          'block h-10 w-full rounded-control border bg-white px-3 text-sm',
          'focus-visible:outline-2 focus-visible:outline-offset-1 focus-visible:outline-primary-600',
          'disabled:cursor-not-allowed disabled:bg-neutral-100',
          error ? 'border-danger-600' : 'border-neutral-300',
          className,
        )}
        {...props}
      />
      {hint && (
        <p id={hintId} className="text-sm text-neutral-600">
          {hint}
        </p>
      )}
      {error && (
        <p id={errorId} className="text-sm text-danger-700">
          {error}
        </p>
      )}
    </div>
  )
}

export default Input

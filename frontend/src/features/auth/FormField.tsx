import type { InputHTMLAttributes } from 'react'
import { translateFieldError } from '@/app/temporaryText'

// TEMPORARY: stands in for C's Input component. Keep the props small so it is easy to swap.
type FormFieldProps = {
  id: string
  label: string
  /** Error code (e.g. REQUIRED); translated here. */
  error?: string | undefined
  /** Helper text shown under the input and linked with aria-describedby. */
  hint?: string
} & Omit<InputHTMLAttributes<HTMLInputElement>, 'id'>

function FormField({ id, label, error, hint, className, ...inputProps }: FormFieldProps) {
  const errorId = `${id}-error`
  const hintId = `${id}-hint`
  const describedBy = [error ? errorId : null, hint ? hintId : null].filter(Boolean).join(' ')
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input
        id={id}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy || undefined}
        className={`mt-1 block w-full rounded-md border px-3 py-2 focus:outline-2 focus:outline-offset-1 focus:outline-slate-900 ${error ? 'border-red-600' : 'border-slate-300'} ${className ?? ''}`}
        {...inputProps}
      />
      {hint && (
        <p id={hintId} className="mt-1 text-sm text-slate-600">
          {hint}
        </p>
      )}
      {error && (
        <p id={errorId} className="mt-1 text-sm text-red-700">
          {translateFieldError(error)}
        </p>
      )}
    </div>
  )
}

export default FormField

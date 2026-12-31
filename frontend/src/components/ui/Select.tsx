import { useId, type SelectHTMLAttributes } from 'react'
import { cn } from './cn'

export type SelectProps = SelectHTMLAttributes<HTMLSelectElement> & {
  label: string
  /** Keeps the label for screen readers only. */
  hideLabel?: boolean
  options: { value: string; label: string }[]
}

function Select({ id, label, hideLabel = false, options, className, ...props }: SelectProps) {
  const generatedId = useId()
  const selectId = id ?? generatedId

  return (
    <div className="flex flex-col gap-1">
      <label
        htmlFor={selectId}
        className={hideLabel ? 'sr-only' : 'text-sm font-medium text-neutral-700'}
      >
        {label}
      </label>
      <select
        id={selectId}
        className={cn(
          'h-10 rounded-control border border-neutral-300 bg-white px-2 text-sm',
          'focus-visible:outline-2 focus-visible:outline-primary-600 disabled:opacity-60',
          className,
        )}
        {...props}
      >
        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </div>
  )
}

export default Select

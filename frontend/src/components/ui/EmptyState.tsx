import type { ReactNode } from 'react'

export type EmptyStateProps = {
  title: string
  description?: string
  /** Optional button or link, e.g. "Add friend". */
  action?: ReactNode
}

/** Shown instead of a list that has no items yet. */
function EmptyState({ title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center gap-2 rounded-card border border-dashed border-neutral-300 p-6 text-center">
      <p className="text-base font-medium">{title}</p>
      {description && <p className="text-sm text-neutral-600">{description}</p>}
      {action}
    </div>
  )
}

export default EmptyState

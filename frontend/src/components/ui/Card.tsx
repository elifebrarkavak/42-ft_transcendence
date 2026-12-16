import type { HTMLAttributes, ReactNode } from 'react'
import { cn } from './cn'

export type CardProps = Omit<HTMLAttributes<HTMLElement>, 'title'> & {
  title?: ReactNode
  actions?: ReactNode
}

function Card({ title, actions, className, children, ...props }: CardProps) {
  return (
    <section
      className={cn('rounded-card border border-neutral-200 bg-white p-4 shadow-card', className)}
      {...props}
    >
      {(title || actions) && (
        <header className="mb-3 flex flex-wrap items-center justify-between gap-2">
          {title && <h2 className="text-lg font-semibold">{title}</h2>}
          {actions}
        </header>
      )}
      {children}
    </section>
  )
}

export default Card

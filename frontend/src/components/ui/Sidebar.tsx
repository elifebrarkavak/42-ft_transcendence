import type { LucideIcon } from 'lucide-react'
import { NavLink } from 'react-router'
import { cn } from './cn'

export type SidebarItem = { to: string; label: string; icon: LucideIcon; end?: boolean }

export type SidebarProps = {
  id: string
  /** Accessible name of the navigation landmark. */
  label: string
  items: SidebarItem[]
  /** Only matters below the md breakpoint; larger screens always show the sidebar. */
  open: boolean
  onNavigate: () => void
}

function Sidebar({ id, label, items, open, onNavigate }: SidebarProps) {
  return (
    <nav
      id={id}
      aria-label={label}
      className={cn(
        'w-full border-b border-neutral-200 bg-white p-3 md:block md:w-56 md:shrink-0 md:border-r md:border-b-0',
        open ? 'block' : 'hidden',
      )}
    >
      <ul className="flex flex-col gap-1">
        {items.map(({ to, label: itemLabel, icon: Icon, end }) => (
          <li key={to}>
            <NavLink
              to={to}
              end={end ?? false}
              onClick={onNavigate}
              className={({ isActive }) =>
                cn(
                  'flex items-center gap-2 rounded-control px-3 py-2 text-sm font-medium focus-visible:outline-2 focus-visible:outline-primary-600',
                  isActive ? 'bg-primary-600 text-white' : 'text-neutral-700 hover:bg-neutral-100',
                )
              }
            >
              <Icon aria-hidden="true" className="size-4" />
              {itemLabel}
            </NavLink>
          </li>
        ))}
      </ul>
    </nav>
  )
}

export default Sidebar

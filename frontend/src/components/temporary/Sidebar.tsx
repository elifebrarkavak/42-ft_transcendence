// TEMPORARY: replaced by C's Sidebar. Only provides the layout slot and basic links.
import { NavLink } from 'react-router'
import { paths } from '@/app/paths'

const links = [
  { to: paths.home, label: 'Dashboard', end: true },
  { to: paths.organizations, label: 'Organizations', end: false },
  { to: paths.tasks, label: 'Tasks', end: false },
]

type SidebarProps = {
  open: boolean
  onNavigate: () => void
}

function Sidebar({ open, onNavigate }: SidebarProps) {
  return (
    <nav
      id="app-sidebar"
      aria-label="Main"
      className={`${open ? 'block' : 'hidden'} w-full border-b border-slate-200 bg-slate-50 p-3 md:block md:w-56 md:shrink-0 md:border-r md:border-b-0`}
    >
      <ul className="flex flex-col gap-1">
        {links.map((link) => (
          <li key={link.to}>
            <NavLink
              to={link.to}
              end={link.end}
              onClick={onNavigate}
              className={({ isActive }) =>
                `block rounded-md px-3 py-2 ${isActive ? 'bg-slate-900 text-white' : 'hover:bg-slate-200'}`
              }
            >
              {link.label}
            </NavLink>
          </li>
        ))}
      </ul>
    </nav>
  )
}

export default Sidebar

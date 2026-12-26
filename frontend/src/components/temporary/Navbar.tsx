// TEMPORARY: replaced by C's Navbar. Only provides the layout slot and a menu toggle.
import { Link } from 'react-router'
import { paths } from '@/app/paths'
import LogoutButton from '@/features/auth/LogoutButton'

type NavbarProps = {
  sidebarOpen: boolean
  onToggleSidebar: () => void
}

function Navbar({ sidebarOpen, onToggleSidebar }: NavbarProps) {
  return (
    <header className="flex h-14 items-center gap-3 border-b border-slate-200 bg-white px-4">
      <button
        type="button"
        onClick={onToggleSidebar}
        aria-label="Toggle navigation menu"
        aria-expanded={sidebarOpen}
        aria-controls="app-sidebar"
        className="rounded-md border border-slate-300 px-2 py-1 md:hidden"
      >
        ☰
      </button>
      <Link to={paths.home} className="text-lg font-semibold">
        TeamFlow
      </Link>
      <LogoutButton />
    </header>
  )
}

export default Navbar

import { Link, Outlet } from 'react-router'
import { paths } from '@/app/paths'
import Footer from '@/components/temporary/Footer'

/** Layout for pages reachable without a session (login, register, legal pages). */
function PublicLayout() {
  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-slate-200 bg-white px-4 py-3">
        <Link to={paths.home} className="text-lg font-semibold">
          TeamFlow
        </Link>
      </header>
      <div className="flex-1">
        <Outlet />
      </div>
      <Footer />
    </div>
  )
}

export default PublicLayout

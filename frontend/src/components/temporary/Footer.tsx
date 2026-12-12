// TEMPORARY: replaced by C's footer styling. Legal links are required on every page layout.
import { Link } from 'react-router'
import { paths } from '@/app/paths'

function Footer() {
  return (
    <footer className="border-t border-slate-200 bg-white px-4 py-3 text-sm">
      <nav aria-label="Legal" className="flex flex-wrap gap-4">
        <Link to={paths.privacy} className="underline">
          Privacy Policy
        </Link>
        <Link to={paths.terms} className="underline">
          Terms of Service
        </Link>
      </nav>
    </footer>
  )
}

export default Footer

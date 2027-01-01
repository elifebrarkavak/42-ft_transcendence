import { Menu } from 'lucide-react'
import type { ReactNode } from 'react'

export type NavbarProps = {
  brand: ReactNode
  /** Right side: language selector, user menu, ... */
  children?: ReactNode
  /** Omit to hide the mobile menu button. */
  menu?: { label: string; open: boolean; onToggle: () => void; controls: string }
}

function Navbar({ brand, children, menu }: NavbarProps) {
  return (
    <header className="flex min-h-14 flex-wrap items-center gap-3 border-b border-neutral-200 bg-white px-4 py-2">
      {menu && (
        <button
          type="button"
          onClick={menu.onToggle}
          aria-label={menu.label}
          aria-expanded={menu.open}
          aria-controls={menu.controls}
          className="cursor-pointer rounded-control border border-neutral-300 p-2 focus-visible:outline-2 focus-visible:outline-primary-600 md:hidden"
        >
          <Menu aria-hidden="true" className="size-4" />
        </button>
      )}
      {brand}
      <div className="ml-auto flex items-center gap-3">{children}</div>
    </header>
  )
}

export default Navbar

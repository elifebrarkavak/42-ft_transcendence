import { X } from 'lucide-react'
import { useEffect, useId, useRef, type KeyboardEvent, type ReactNode } from 'react'
import { createPortal } from 'react-dom'

const FOCUSABLE =
  'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'

export type ModalProps = {
  open: boolean
  title: string
  onClose: () => void
  /** Accessible name of the close button (translated). */
  closeLabel: string
  children: ReactNode
  /** Action buttons, shown at the bottom. */
  footer?: ReactNode
}

function ModalDialog({ title, onClose, closeLabel, children, footer }: Omit<ModalProps, 'open'>) {
  const titleId = useId()
  const dialogRef = useRef<HTMLDivElement>(null)

  // Move focus into the dialog, lock page scroll, and give focus back on close.
  useEffect(() => {
    const previous = document.activeElement as HTMLElement | null
    const overflow = document.body.style.overflow
    document.body.style.overflow = 'hidden'
    dialogRef.current?.focus()
    return () => {
      document.body.style.overflow = overflow
      previous?.focus()
    }
  }, [])

  function handleKeyDown(event: KeyboardEvent) {
    if (event.key === 'Escape') {
      event.stopPropagation()
      onClose()
      return
    }
    if (event.key !== 'Tab') return
    // Focus trap: Tab and Shift+Tab wrap around inside the dialog.
    const items = [...(dialogRef.current?.querySelectorAll<HTMLElement>(FOCUSABLE) ?? [])]
    const first = items[0]
    const last = items.at(-1)
    if (!first || !last) return
    const active = document.activeElement
    if (event.shiftKey && (active === first || active === dialogRef.current)) {
      event.preventDefault()
      last.focus()
    } else if (!event.shiftKey && active === last) {
      event.preventDefault()
      first.focus()
    }
  }

  return (
    <div
      className="fixed inset-0 z-40 flex items-center justify-center bg-neutral-900/50 p-4"
      onMouseDown={(event) => event.target === event.currentTarget && onClose()}
    >
      <div
        ref={dialogRef}
        role="dialog"
        aria-modal="true"
        aria-labelledby={titleId}
        tabIndex={-1}
        onKeyDown={handleKeyDown}
        className="max-h-full w-full max-w-md overflow-y-auto rounded-card bg-white p-4 shadow-overlay"
      >
        <header className="mb-3 flex items-center justify-between gap-2">
          <h2 id={titleId} className="text-lg font-semibold">
            {title}
          </h2>
          <button
            type="button"
            onClick={onClose}
            aria-label={closeLabel}
            className="cursor-pointer rounded-control p-1 text-neutral-600 hover:bg-neutral-100 focus-visible:outline-2 focus-visible:outline-primary-600"
          >
            <X aria-hidden="true" className="size-5" />
          </button>
        </header>
        {children}
        {footer && <footer className="mt-4 flex flex-wrap justify-end gap-2">{footer}</footer>}
      </div>
    </div>
  )
}

function Modal({ open, ...props }: ModalProps) {
  return open ? createPortal(<ModalDialog {...props} />, document.body) : null
}

export default Modal

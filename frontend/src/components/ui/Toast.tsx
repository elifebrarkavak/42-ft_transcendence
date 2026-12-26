import { CircleAlert, CircleCheck, Info, TriangleAlert, X } from 'lucide-react'
import { useCallback, useEffect, useRef, useState, type ReactNode } from 'react'
import { cn } from './cn'
import { ToastContext, type ToastTone } from './toastContext'

const DURATION_MS = 6000

const tones = {
  success: { icon: CircleCheck, className: 'border-success-600 bg-success-50 text-success-900' },
  danger: { icon: CircleAlert, className: 'border-danger-600 bg-danger-50 text-danger-800' },
  warning: { icon: TriangleAlert, className: 'border-warning-600 bg-warning-50 text-warning-900' },
  neutral: { icon: Info, className: 'border-neutral-300 bg-white text-neutral-900' },
}

type ToastItem = { id: number; message: string; tone: ToastTone }

type ToastProps = {
  item: ToastItem
  closeLabel: string
  onDismiss: (id: number) => void
}

function Toast({ item, closeLabel, onDismiss }: ToastProps) {
  const { icon: Icon, className } = tones[item.tone]

  useEffect(() => {
    const timer = setTimeout(() => onDismiss(item.id), DURATION_MS)
    return () => clearTimeout(timer)
  }, [item.id, onDismiss])

  return (
    <div
      className={cn(
        'pointer-events-auto flex items-start gap-2 rounded-card border p-3 text-sm shadow-overlay',
        className,
      )}
    >
      <Icon aria-hidden="true" className="mt-0.5 size-4 shrink-0" />
      <p className="flex-1">{item.message}</p>
      <button
        type="button"
        onClick={() => onDismiss(item.id)}
        aria-label={closeLabel}
        className="cursor-pointer rounded-control focus-visible:outline-2 focus-visible:outline-primary-600"
      >
        <X aria-hidden="true" className="size-4" />
      </button>
    </div>
  )
}

type ToastProviderProps = {
  /** Accessible name of the close button (translated). */
  closeLabel: string
  children: ReactNode
}

export function ToastProvider({ closeLabel, children }: ToastProviderProps) {
  const [items, setItems] = useState<ToastItem[]>([])
  const nextId = useRef(0)

  const show = useCallback((message: string, tone: ToastTone = 'neutral') => {
    nextId.current += 1
    const id = nextId.current
    setItems((current) => [...current, { id, message, tone }])
  }, [])

  const dismiss = useCallback((id: number) => {
    setItems((current) => current.filter((item) => item.id !== id))
  }, [])

  return (
    <ToastContext.Provider value={show}>
      {children}
      {/* The live region stays mounted so screen readers announce new toasts. */}
      <div
        role="status"
        className="pointer-events-none fixed inset-x-4 bottom-4 z-50 flex flex-col gap-2 sm:left-auto sm:w-80"
      >
        {items.map((item) => (
          <Toast key={item.id} item={item} closeLabel={closeLabel} onDismiss={dismiss} />
        ))}
      </div>
    </ToastContext.Provider>
  )
}

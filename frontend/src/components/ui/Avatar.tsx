import { User } from 'lucide-react'
import { useState } from 'react'
import { cn } from './cn'

const sizes = { sm: 'size-8', md: 'size-10', lg: 'size-24' }

export type AvatarProps = {
  name: string
  /** null shows the default avatar. */
  src: string | null
  size?: keyof typeof sizes
  /** Omit to hide the status dot. */
  online?: boolean
  /** Screen reader text for the status dot, e.g. "Online". */
  statusLabel?: string
}

function Avatar({ name, src, size = 'md', online, statusLabel }: AvatarProps) {
  // Remember which URL failed, so a new upload gets a new chance.
  const [failedSrc, setFailedSrc] = useState<string | null>(null)

  return (
    <span className={cn('relative inline-block shrink-0', sizes[size])}>
      {src && src !== failedSrc ? (
        <img
          src={src}
          alt={name}
          onError={() => setFailedSrc(src)}
          className="size-full rounded-full object-cover"
        />
      ) : (
        <span
          role="img"
          aria-label={name}
          className="flex size-full items-center justify-center rounded-full bg-neutral-200 text-neutral-600"
        >
          <User aria-hidden="true" className="size-3/5" />
        </span>
      )}
      {online !== undefined && (
        <span
          role="img"
          aria-label={statusLabel}
          className={cn(
            'absolute right-0 bottom-0 size-3 rounded-full border-2 border-white',
            online ? 'bg-success-600' : 'bg-neutral-300',
          )}
        />
      )}
    </span>
  )
}

export default Avatar

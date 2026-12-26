import { useEffect, useRef, useState } from 'react'
import { isApiError } from '@/api/errors'
import { t, translateApiError } from '@/app/temporaryText'
import { logout } from './authApi'
import { useAuth } from './useAuth'

/** Signs the user out. Reusable in any navbar; shows nothing unless someone is signed in. */
function LogoutButton() {
  const { status, endSession } = useAuth()
  const [pending, setPending] = useState(false)
  const [errorCode, setErrorCode] = useState<string | null>(null)
  const mountedRef = useRef(true)
  // A ref (not state) so two clicks before the next render still send one request.
  const busyRef = useRef(false)

  useEffect(() => {
    mountedRef.current = true
    return () => {
      mountedRef.current = false
    }
  }, [])

  if (status !== 'authenticated') return null

  async function handleClick() {
    if (busyRef.current) return // ignore double clicks
    busyRef.current = true
    setPending(true)
    setErrorCode(null)
    try {
      await logout()
    } catch (error) {
      // A 401 means the session was already gone, which is what the user wanted anyway.
      // Any other failure may have left the cookie in place, so stay signed in and say so.
      if (!(isApiError(error) && error.status === 401)) {
        if (mountedRef.current) {
          setErrorCode(isApiError(error) ? error.code : 'UNKNOWN_ERROR')
          setPending(false)
        }
        busyRef.current = false
        return
      }
    }
    // RequireAuth then sends the user to the login page.
    endSession()
  }

  return (
    <div className="ml-auto flex items-center gap-3">
      {errorCode && (
        <p role="alert" className="text-sm text-red-800">
          {translateApiError(errorCode)}
        </p>
      )}
      <button
        type="button"
        onClick={() => void handleClick()}
        disabled={pending}
        className="rounded-md border border-slate-300 px-3 py-1 text-sm disabled:opacity-60 focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {pending ? t('logout.pending') : t('logout.button')}
      </button>
    </div>
  )
}

export default LogoutButton

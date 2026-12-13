import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useLocation } from 'react-router'
import { paths } from '@/app/paths'
import { t, translateApiError } from '@/app/temporaryText'
import { login } from './authApi'
import FormField from './FormField'
import { mapServerErrors } from './serverErrors'
import { useAuth } from './useAuth'
import { validateLogin, type FieldCodes, type LoginValues } from './validation'

function LoginForm() {
  const [values, setValues] = useState<LoginValues>({ email: '', password: '' })
  const [errors, setErrors] = useState<FieldCodes<keyof LoginValues>>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const { setUser } = useAuth()
  // Set by the registration form after a successful sign-up.
  const locationState = useLocation().state as { registered?: boolean; expired?: boolean } | null
  const justRegistered = locationState?.registered === true
  // Set by RequireAuth when a 401 ended the session while the app was open.
  const sessionExpired = locationState?.expired === true
  const controllerRef = useRef<AbortController | null>(null)
  // A ref (not state) so two submits before the next render still send one request.
  const busyRef = useRef(false)

  // Cancel an in-flight login if the form unmounts.
  useEffect(() => () => controllerRef.current?.abort(), [])

  function handleChange(field: keyof LoginValues, value: string) {
    setValues((current) => ({ ...current, [field]: value }))
    // Clear a field's error as soon as the user edits it.
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busyRef.current) return // ignore double submits

    const found = validateLogin(values)
    setErrors(found)
    setFormError(null)
    if (Object.keys(found).length > 0) return

    const controller = new AbortController()
    controllerRef.current = controller
    busyRef.current = true
    setSubmitting(true)
    try {
      const user = await login(
        { email: values.email.trim(), password: values.password },
        controller.signal,
      )
      // Signing in flips the auth status; RedirectIfAuthenticated then sends the user onwards.
      setUser(user)
    } catch (error) {
      if (controller.signal.aborted) return
      const server = mapServerErrors<keyof LoginValues>(error, ['email', 'password'])
      setErrors(server.fields)
      setFormError(server.form)
      busyRef.current = false
      setSubmitting(false)
    }
  }

  return (
    <form noValidate onSubmit={handleSubmit} aria-busy={submitting} className="flex flex-col gap-4">
      {justRegistered && !formError && (
        <p
          role="status"
          className="rounded-md border border-green-700 bg-green-50 p-3 text-sm text-green-900"
        >
          {t('login.registered')}
        </p>
      )}
      {sessionExpired && !formError && (
        <p
          role="status"
          className="rounded-md border border-amber-700 bg-amber-50 p-3 text-sm text-amber-900"
        >
          {t('login.sessionExpired')}
        </p>
      )}
      {formError && (
        <p
          role="alert"
          className="rounded-md border border-red-600 bg-red-50 p-3 text-sm text-red-800"
        >
          {translateApiError(formError)}
        </p>
      )}
      <FormField
        id="login-email"
        name="email"
        type="email"
        autoComplete="email"
        label={t('login.email')}
        value={values.email}
        error={errors.email}
        onChange={(event) => handleChange('email', event.target.value)}
      />
      <FormField
        id="login-password"
        name="password"
        type="password"
        autoComplete="current-password"
        label={t('login.password')}
        value={values.password}
        error={errors.password}
        onChange={(event) => handleChange('password', event.target.value)}
      />
      <button
        type="submit"
        disabled={submitting}
        className="rounded-md bg-slate-900 px-4 py-2 text-white disabled:opacity-60 focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {submitting ? t('login.submitting') : t('login.submit')}
      </button>
      <p className="text-sm">
        {t('login.noAccount')}{' '}
        <Link to={paths.register} className="underline">
          {t('login.registerLink')}
        </Link>
      </p>
    </form>
  )
}

export default LoginForm

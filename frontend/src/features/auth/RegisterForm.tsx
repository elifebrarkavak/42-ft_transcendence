import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { paths } from '@/app/paths'
import { t, translateApiError } from '@/app/temporaryText'
import { register } from './authApi'
import FormField from './FormField'
import { mapServerErrors } from './serverErrors'
import { validateRegister, type FieldCodes, type RegisterValues } from './validation'

function RegisterForm() {
  const [values, setValues] = useState<RegisterValues>({ name: '', email: '', password: '' })
  const [errors, setErrors] = useState<FieldCodes<keyof RegisterValues>>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const navigate = useNavigate()
  const controllerRef = useRef<AbortController | null>(null)
  // A ref (not state) so two submits before the next render still send one request.
  const busyRef = useRef(false)

  // Cancel an in-flight request if the form unmounts.
  useEffect(() => () => controllerRef.current?.abort(), [])

  function handleChange(field: keyof RegisterValues, value: string) {
    setValues((current) => ({ ...current, [field]: value }))
    // Clear a field's error as soon as the user edits it.
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busyRef.current) return // ignore double submits

    const found = validateRegister(values)
    setErrors(found)
    setFormError(null)
    if (Object.keys(found).length > 0) return

    const controller = new AbortController()
    controllerRef.current = controller
    busyRef.current = true
    setSubmitting(true)
    try {
      await register(
        { name: values.name.trim(), email: values.email.trim(), password: values.password },
        controller.signal,
      )
      // The backend does not sign the new user in, so send them to the login page.
      // ASSUMPTION: this post-registration flow is not confirmed with the backend team yet.
      void navigate(paths.login, { state: { registered: true } })
    } catch (error) {
      if (controller.signal.aborted) return
      const server = mapServerErrors<keyof RegisterValues>(error, ['name', 'email', 'password'])
      setErrors(server.fields)
      setFormError(server.form)
      busyRef.current = false
      setSubmitting(false)
    }
  }

  return (
    <form noValidate onSubmit={handleSubmit} aria-busy={submitting} className="flex flex-col gap-4">
      {formError && (
        <p
          role="alert"
          className="rounded-md border border-red-600 bg-red-50 p-3 text-sm text-red-800"
        >
          {translateApiError(formError)}
        </p>
      )}
      <FormField
        id="register-name"
        name="name"
        type="text"
        autoComplete="name"
        label={t('register.name')}
        value={values.name}
        error={errors.name}
        onChange={(event) => handleChange('name', event.target.value)}
      />
      <FormField
        id="register-email"
        name="email"
        type="email"
        autoComplete="email"
        label={t('register.email')}
        value={values.email}
        error={errors.email}
        onChange={(event) => handleChange('email', event.target.value)}
      />
      <FormField
        id="register-password"
        name="password"
        type="password"
        autoComplete="new-password"
        label={t('register.password')}
        hint={t('register.passwordHint')}
        value={values.password}
        error={errors.password}
        onChange={(event) => handleChange('password', event.target.value)}
      />
      <button
        type="submit"
        disabled={submitting}
        className="rounded-md bg-slate-900 px-4 py-2 text-white disabled:opacity-60 focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {submitting ? t('register.submitting') : t('register.submit')}
      </button>
      <p className="text-sm">
        {t('register.haveAccount')}{' '}
        <Link to={paths.login} className="underline">
          {t('register.loginLink')}
        </Link>
      </p>
    </form>
  )
}

export default RegisterForm

import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { paths } from '@/app/paths'
import { t } from '@/app/temporaryText'
import FormField from './FormField'
import { validateLogin, type FieldCodes, type LoginValues } from './validation'

function LoginForm() {
  const [values, setValues] = useState<LoginValues>({ email: '', password: '' })
  const [errors, setErrors] = useState<FieldCodes<keyof LoginValues>>({})

  function handleChange(field: keyof LoginValues, value: string) {
    setValues((current) => ({ ...current, [field]: value }))
    // Clear a field's error as soon as the user edits it.
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const found = validateLogin(values)
    setErrors(found)
    if (Object.keys(found).length > 0) return
    // The API call is added in the next step.
  }

  return (
    <form noValidate onSubmit={handleSubmit} className="flex flex-col gap-4">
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
        className="rounded-md bg-slate-900 px-4 py-2 text-white focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {t('login.submit')}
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

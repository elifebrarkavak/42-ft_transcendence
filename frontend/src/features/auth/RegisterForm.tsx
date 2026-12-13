import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { paths } from '@/app/paths'
import { t } from '@/app/temporaryText'
import FormField from './FormField'

type RegisterValues = { name: string; email: string; password: string }

function RegisterForm() {
  const [values, setValues] = useState<RegisterValues>({ name: '', email: '', password: '' })

  function handleChange(field: keyof RegisterValues, value: string) {
    setValues((current) => ({ ...current, [field]: value }))
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    // Validation and the API call are added in the next steps.
  }

  return (
    <form noValidate onSubmit={handleSubmit} className="flex flex-col gap-4">
      <FormField
        id="register-name"
        name="name"
        type="text"
        autoComplete="name"
        label={t('register.name')}
        value={values.name}
        onChange={(event) => handleChange('name', event.target.value)}
      />
      <FormField
        id="register-email"
        name="email"
        type="email"
        autoComplete="email"
        label={t('register.email')}
        value={values.email}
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
        onChange={(event) => handleChange('password', event.target.value)}
      />
      <button
        type="submit"
        className="rounded-md bg-slate-900 px-4 py-2 text-white focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {t('register.submit')}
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

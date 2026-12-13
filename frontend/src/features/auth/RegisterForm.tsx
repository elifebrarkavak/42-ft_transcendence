import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { paths } from '@/app/paths'
import { t } from '@/app/temporaryText'
import FormField from './FormField'
import { validateRegister, type FieldCodes, type RegisterValues } from './validation'

function RegisterForm() {
  const [values, setValues] = useState<RegisterValues>({ name: '', email: '', password: '' })
  const [errors, setErrors] = useState<FieldCodes<keyof RegisterValues>>({})

  function handleChange(field: keyof RegisterValues, value: string) {
    setValues((current) => ({ ...current, [field]: value }))
    // Clear a field's error as soon as the user edits it.
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const found = validateRegister(values)
    setErrors(found)
    if (Object.keys(found).length > 0) return
    // The API call is added in the next step.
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

import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { paths } from '@/app/paths'
import { t } from '@/app/temporaryText'

// TEMPORARY inputs/button styling until C's Input and Button components exist.
const inputClass =
  'mt-1 block w-full rounded-md border border-slate-300 px-3 py-2 focus:outline-2 focus:outline-offset-1 focus:outline-slate-900'

function LoginForm() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    // Validation and the API call are added in the next steps.
  }

  return (
    <form noValidate onSubmit={handleSubmit} className="flex flex-col gap-4">
      <div>
        <label htmlFor="login-email">{t('login.email')}</label>
        <input
          id="login-email"
          name="email"
          type="email"
          autoComplete="email"
          value={email}
          onChange={(event) => setEmail(event.target.value)}
          className={inputClass}
        />
      </div>
      <div>
        <label htmlFor="login-password">{t('login.password')}</label>
        <input
          id="login-password"
          name="password"
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={(event) => setPassword(event.target.value)}
          className={inputClass}
        />
      </div>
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

import { t } from '@/app/temporaryText'
import LoginForm from '@/features/auth/LoginForm'

function LoginPage() {
  return (
    <main className="mx-auto w-full max-w-sm p-6">
      <h1 className="mb-6 text-2xl font-semibold">{t('login.title')}</h1>
      <LoginForm />
    </main>
  )
}

export default LoginPage

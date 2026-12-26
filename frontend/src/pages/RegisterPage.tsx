import { t } from '@/app/temporaryText'
import RegisterForm from '@/features/auth/RegisterForm'

function RegisterPage() {
  return (
    <main className="mx-auto w-full max-w-sm p-6">
      <h1 className="mb-6 text-2xl font-semibold">{t('register.title')}</h1>
      <RegisterForm />
    </main>
  )
}

export default RegisterPage

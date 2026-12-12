import { Link } from 'react-router'
import { paths } from '@/app/paths'
import { t } from '@/app/temporaryText'

function NotFoundPage() {
  return (
    <main className="mx-auto flex min-h-screen max-w-md flex-col items-center justify-center gap-4 p-6 text-center">
      <p className="text-5xl font-bold" aria-hidden="true">
        404
      </p>
      <h1 className="text-2xl font-semibold">{t('notFound.title')}</h1>
      <p>{t('notFound.description')}</p>
      <Link
        to={paths.home}
        className="rounded-md bg-slate-900 px-4 py-2 text-white focus:outline-2 focus:outline-offset-2 focus:outline-slate-900"
      >
        {t('notFound.backHome')}
      </Link>
    </main>
  )
}

export default NotFoundPage

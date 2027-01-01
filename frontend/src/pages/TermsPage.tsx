// Text only, in English until i18n lands.
const sections = [
  {
    title: 'The service',
    text: 'TeamFlow is a project and task management platform built as a 42 school project. It is provided as is, without any warranty or guarantee of availability.',
  },
  {
    title: 'Your account',
    text: 'Keep your password private. You are responsible for what is done with your account.',
  },
  {
    title: 'Acceptable use',
    text: 'Do not upload unlawful or offensive content, harass other users, or try to access data or accounts that are not yours.',
  },
  {
    title: 'Enforcement',
    text: 'Site administrators can manage or delete accounts that break these terms.',
  },
]

function TermsPage() {
  return (
    <main className="mx-auto flex max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-2xl font-semibold">Terms of Service</h1>
      {sections.map((section) => (
        <section key={section.title}>
          <h2 className="text-lg font-semibold">{section.title}</h2>
          <p className="text-base text-neutral-700">{section.text}</p>
        </section>
      ))}
    </main>
  )
}

export default TermsPage

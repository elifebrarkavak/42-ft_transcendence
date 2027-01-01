// Text only, in English until i18n lands.
const sections = [
  {
    title: 'What we store',
    text: 'Your name, email address, a hash of your password (never the password itself), your avatar if you upload one, your site role, and when your account was created and last seen.',
  },
  {
    title: 'What you create',
    text: 'Organizations, memberships and roles, friendships and tasks that you create or join.',
  },
  {
    title: 'Why we store it',
    text: 'To sign you in, to show you to your teammates and friends, and to run the project and task features.',
  },
  {
    title: 'Who can see it',
    text: 'Other users can see the parts of your profile the features need, such as your name, avatar and online status. Site administrators can manage user accounts.',
  },
  {
    title: 'Deleting your account',
    text: 'When an account is deleted, its memberships, friendships and avatar are removed. Organizations where you are the only member are deleted with it.',
  },
]

function PrivacyPage() {
  return (
    <main className="mx-auto flex max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-2xl font-semibold">Privacy Policy</h1>
      {sections.map((section) => (
        <section key={section.title}>
          <h2 className="text-lg font-semibold">{section.title}</h2>
          <p className="text-base text-neutral-700">{section.text}</p>
        </section>
      ))}
    </main>
  )
}

export default PrivacyPage

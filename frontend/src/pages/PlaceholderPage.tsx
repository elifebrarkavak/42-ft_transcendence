// TEMPORARY: minimal stand-in for pages that are built in later work packages.
type PlaceholderPageProps = {
  title: string
}

function PlaceholderPage({ title }: PlaceholderPageProps) {
  return (
    <main className="p-4">
      <h1 className="text-2xl font-semibold">{title}</h1>
    </main>
  )
}

export default PlaceholderPage

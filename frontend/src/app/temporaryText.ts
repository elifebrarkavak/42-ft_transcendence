// TEMPORARY: key-based text lookup shaped like react-i18next's t(key).
// Replace the import with C's i18n setup (useTranslation) when it lands; keys stay the same.
const en = {
  'notFound.title': 'Page not found',
  'notFound.description': 'The page you are looking for does not exist or has moved.',
  'notFound.backHome': 'Back to home',
} as const

export type TextKey = keyof typeof en

export function t(key: TextKey): string {
  return en[key]
}

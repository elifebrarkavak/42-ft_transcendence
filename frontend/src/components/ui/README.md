# UI components (design system)

## Rules

- One component per file, `PascalCase.tsx`, default export.
- Import with `@/components/ui/<Name>`.
- No hard-coded user-visible text: callers pass it in.
- Use the tokens from `src/index.css` (`primary`, `neutral`, `success`, `warning`, `danger`,
  `rounded-control`, `rounded-card`, `shadow-card`, `shadow-overlay`), not raw palette colors.
- Icons come from `lucide-react`. Decorative icons get `aria-hidden="true"`.
- Join class names with `cn()` from `./cn`.

## Components

| Component                    | Main props                                                                              |
| ---------------------------- | --------------------------------------------------------------------------------------- |
| `Button`                     | `variant`, `size`, `loading`, `icon`                                                    |
| `Input`                      | `label`, `error`, `hint`, native input props                                            |
| `Select`                     | `label`, `hideLabel`, `options`                                                         |
| `Card`                       | `title`, `actions`                                                                      |
| `Modal`                      | `open`, `title`, `onClose`, `closeLabel`, `footer` (focus trap, Escape)                 |
| `ToastProvider` / `useToast` | provider: `closeLabel`; `showToast(message, tone)`                                      |
| `Avatar`                     | `name`, `src` (null = default), `size`, `online`, `statusLabel`                         |
| `Badge`                      | `tone`                                                                                  |
| `Dropdown`                   | `trigger`, `label`, `items` (keyboard navigation)                                       |
| `Table`                      | `caption`, `columns`, `rows`, `rowKey`, `emptyText`                                     |
| `Pagination`                 | `page`, `pageSize`, `totalCount`, `onPageChange`, `label`, `previousLabel`, `nextLabel` |

## Typography

- Page title: `text-2xl font-semibold`.
- Section title: `text-lg font-semibold`.
- Body: `text-base`. Labels and helper text: `text-sm`.

`EmptyState` (`title`, `description`, `action`) is shown instead of an empty list.

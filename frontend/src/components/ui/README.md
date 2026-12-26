# UI components (design system)

## Rules

- One component per file, `PascalCase.tsx`, default export.
- Import with `@/components/ui/<Name>`.
- No hard-coded user-visible text: callers pass it in.
- Use the tokens from `src/index.css` (`primary`, `neutral`, `success`, `warning`, `danger`,
  `rounded-control`, `rounded-card`, `shadow-card`, `shadow-overlay`), not raw palette colors.
- Icons come from `lucide-react`. Decorative icons get `aria-hidden="true"`.
- Join class names with `cn()` from `./cn`.

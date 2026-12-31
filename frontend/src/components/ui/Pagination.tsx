import { ChevronLeft, ChevronRight } from 'lucide-react'
import Button from './Button'

export type PaginationProps = {
  page: number
  pageSize: number
  totalCount: number
  onPageChange: (page: number) => void
  /** Accessible name of the navigation. */
  label: string
  previousLabel: string
  nextLabel: string
}

function Pagination({
  page,
  pageSize,
  totalCount,
  onPageChange,
  label,
  previousLabel,
  nextLabel,
}: PaginationProps) {
  const pageCount = Math.max(1, Math.ceil(totalCount / pageSize))

  return (
    <nav aria-label={label} className="flex items-center justify-end gap-3">
      <Button
        variant="secondary"
        size="sm"
        disabled={page <= 1}
        onClick={() => onPageChange(page - 1)}
        icon={<ChevronLeft aria-hidden="true" className="size-4" />}
      >
        {previousLabel}
      </Button>
      <span className="text-sm text-neutral-700">
        {page} / {pageCount}
      </span>
      <Button
        variant="secondary"
        size="sm"
        disabled={page >= pageCount}
        onClick={() => onPageChange(page + 1)}
      >
        {nextLabel}
        <ChevronRight aria-hidden="true" className="size-4" />
      </Button>
    </nav>
  )
}

export default Pagination

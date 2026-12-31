import type { ReactNode } from 'react'

export type TableColumn<Row> = {
  id: string
  header: string
  render: (row: Row) => ReactNode
}

export type TableProps<Row> = {
  /** Describes the table to screen readers. */
  caption: string
  columns: TableColumn<Row>[]
  rows: Row[]
  rowKey: (row: Row) => string
  emptyText: string
}

function Table<Row>({ caption, columns, rows, rowKey, emptyText }: TableProps<Row>) {
  return (
    <div className="overflow-x-auto rounded-card border border-neutral-200 bg-white">
      <table className="w-full text-left text-sm">
        <caption className="sr-only">{caption}</caption>
        <thead className="border-b border-neutral-200 bg-neutral-50 text-neutral-700">
          <tr>
            {columns.map((column) => (
              <th key={column.id} scope="col" className="px-3 py-2 font-medium">
                {column.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-neutral-200">
          {rows.map((row) => (
            <tr key={rowKey(row)}>
              {columns.map((column) => (
                <td key={column.id} className="px-3 py-2">
                  {column.render(row)}
                </td>
              ))}
            </tr>
          ))}
          {rows.length === 0 && (
            <tr>
              <td colSpan={columns.length} className="px-3 py-6 text-center text-neutral-600">
                {emptyText}
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  )
}

export default Table

import React from 'react';

type Col<T> = {
  key: Extract<keyof T, string> | string;
  header: string;
  render?: (row: T) => React.ReactNode;
};

export function Table<T extends { id?: string | number }>({
  columns,
  data,
}: {
  columns: Col<T>[];
  data: T[];
}) {
  return (
    <div className="card">
      <table className="table">
        <thead>
          <tr>
            {columns.map((c) => (
              <th key={String(c.key)}>{c.header}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {data.map((row, i) => {
            const rowId = row.id ?? i;
            return (
              <tr key={rowId}>
                {columns.map((c) => {
                  const value = c.render
                    ? c.render(row)
                    : String(
                        (row as unknown as Record<string, unknown>)[
                          String(c.key)
                        ] ?? ''
                      );
                  return <td key={String(c.key)}>{value}</td>;
                })}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
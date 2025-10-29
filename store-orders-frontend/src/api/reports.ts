import api from './client';

type Filters = {
  startDate?: string;
  endDate?: string;
  status?: string;
};

export async function downloadSalesReport(
  formato: 'csv' | 'pdf',
  filters: Filters = {}
) {
  const params: Record<string, string> = { formato };

  if (filters.startDate) params.dataInicio = filters.startDate;
  if (filters.endDate) params.dataFim = filters.endDate;

  if (filters.status) {
    const mapStatus: Record<string, string> = {
      'Aberto': 'Open',
      'Fechado': 'Closed',
    };
    const mapped = mapStatus[filters.status];
    if (mapped) params.status = mapped;
  }

  const res = await api.get('/relatorios/vendas', { params, responseType: 'blob' });
  const blob = res.data as Blob;

  const cd = (res.headers?.['content-disposition'] ?? res.headers?.['Content-Disposition']) as string | undefined;
  let fileName = `relatorio_vendas_${new Date().toISOString().replace(/[:.]/g, '-')}.${formato}`;
  if (cd) {
    const match = cd.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/i);
    if (match && match[1]) fileName = match[1].replace(/['"]/g, '');
  }
  const url = window.URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = fileName;
  document.body.appendChild(a);
  a.click();
  a.remove();
  window.URL.revokeObjectURL(url);
}
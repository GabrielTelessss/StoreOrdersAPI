import api from './client';

export type Item = { id: string; sku: string; nome: string; descricao?: string; precoUnitario: number; ativo: boolean };

export async function listItems() {
  const res = await api.get<Item[]>('/itens');
  return res.data;
}

export async function createItem(payload: { sku: string; nome: string; descricao?: string; precoUnitario: number; ativo?: boolean }) {
  const res = await api.post<Item>('/itens', { ativo: true, ...payload });
  return res.data;
}

export async function getItem(id: string) {
  const res = await api.get<Item>(`/itens/${id}`);
  return res.data;
}

export async function updateItem(id: string, payload: { sku: string; nome: string; descricao?: string; precoUnitario: number; ativo: boolean }) {
  const res = await api.put<Item>(`/itens/${id}`, payload);
  return res.data;
}

export async function deleteItem(id: string) {
  await api.delete(`/itens/${id}`);
}
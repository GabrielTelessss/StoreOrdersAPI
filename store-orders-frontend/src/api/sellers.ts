import api from './client';

export type Seller = { id: string; nome: string; dataNascimento: string; cpf: string };

export async function listSellers() {
  const res = await api.get<Seller[]>('/vendedores');
  return res.data;
}

export async function createSeller(payload: { nome: string; dataNascimento: string; cpf: string }) {
  const res = await api.post<Seller>('/vendedores', payload);
  return res.data;
}

export async function getSeller(id: string) {
  const res = await api.get<Seller>(`/vendedores/${id}`);
  return res.data;
}

export async function updateSeller(id: string, payload: { name: string; birthDate: string; cpf: string }) {
  const res = await api.put<Seller>(`/vendedores/${id}`, payload);
  return res.data;
}

export async function deleteSeller(id: string) {
  await api.delete(`/vendedores/${id}`);
}
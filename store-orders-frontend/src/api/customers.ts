import api from './client';

export type Customer = { id: string; nome: string; numero?: string; cpf?: string; endereco?: string };

export async function listCustomers() {
  const res = await api.get<Customer[]>('/clientes');
  return res.data;
}

export async function createCustomer(payload: { nome: string; numero?: string; cpf?: string; endereco?: string }) {
  const res = await api.post<Customer>('/clientes', payload);
  return res.data;
}

export async function getCustomer(id: string) {
  const res = await api.get<Customer>(`/clientes/${id}`);
  return res.data;
}

export async function updateCustomer(id: string, payload: { name: string; number: string; cpf: string; address: string }) {
  const res = await api.put(`/clientes/${id}`, payload);
  return res.data as Customer;
}

export async function deleteCustomer(id: string) {
  await api.delete(`/clientes/${id}`);
}
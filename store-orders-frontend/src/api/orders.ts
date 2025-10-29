import api from './client';

export type PedidoItem = { id: string; nome: string; precoUnitario: number; quantidade: number };
export type Pedido = {
  id: string;
  criadoEm: string;
  status: string;
  itens: PedidoItem[];
  valorTotal: number;
  descricao?: string;
  clienteId?: string;
  clienteNome?: string;
  vendedorId?: string;
  vendedorNome?: string;
};

export type ListaPaginada<T> = { itens: T[]; total: number; pagina: number; tamanhoPagina: number };

export async function listOrders(params: { status?: string; page?: number; pageSize?: number } = {}) {
  const res = await api.get<ListaPaginada<Pedido>>('/pedidos', { params });
  return res.data;
}

export async function createOrder(payload?: { descricao: string; clienteId: string; vendedorId: string }) {
  const res = await api.post<Pedido>('/pedidos', payload ?? null);
  return res.data;
}

export async function getOrder(id: string) {
  const res = await api.get<Pedido>(`/pedidos/${id}`);
  return res.data;
}

export async function updateOrder(id: string, payload: { descricao?: string; clienteId?: string; vendedorId?: string }) {
  const res = await api.put<Pedido>(`/pedidos/${id}`, payload);
  return res.data;
}

export async function deleteOrder(id: string) {
  await api.delete(`/pedidos/${id}`);
}

export async function addCatalogItem(orderId: string, payload: { itemId: string; quantidade: number }) {
  const res = await api.post<Pedido>(`/pedidos/${orderId}/itens/catalogo`, payload);
  return res.data;
}

export async function updateOrderItem(orderId: string, itemId: string, payload: { nome: string; precoUnitario: number; quantidade: number }) {
  const res = await api.put<Pedido>(`/pedidos/${orderId}/itens/${itemId}`, payload);
  return res.data;
}

export async function removeOrderItem(orderId: string, itemId: string) {
  const res = await api.delete<Pedido>(`/pedidos/${orderId}/itens/${itemId}`);
  return res.data;
}

export async function closeOrder(id: string) {
  const res = await api.post<Pedido>(`/pedidos/${id}/fechar`);
  return res.data;
}
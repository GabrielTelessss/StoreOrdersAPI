import React, { useEffect, useMemo, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Layout } from '../components/layout/Layout';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import { extractErrors } from '../utils/error';
import type { Pedido } from '../api/orders';
import { getOrder, updateOrder, deleteOrder, addCatalogItem, removeOrderItem, closeOrder } from '../api/orders';
import type { Customer } from '../api/customers';
import { listCustomers } from '../api/customers';
import type { Seller } from '../api/sellers';
import { listSellers } from '../api/sellers';
import type { Item } from '../api/items';
import { listItems } from '../api/items';

const OrderDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [removing, setRemoving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [order, setOrder] = useState<Pedido | null>(null);
  const [clientes, setClientes] = useState<Customer[]>([]);
  const [vendedores, setVendedores] = useState<Seller[]>([]);
  const [catalogo, setCatalogo] = useState<Item[]>([]);

  const [formOrder, setFormOrder] = useState({ descricao: '', clienteId: '', vendedorId: '' });
  const [formItem, setFormItem] = useState({ itemId: '', quantidade: 1 });

  const canClose = useMemo(() => !!order && order.itens.length > 0 && order.status !== 'Fechado', [order]);

  useEffect(() => {
    (async () => {
      if (!id) return;
      setError(null);
      setLoading(true);
      try {
        const [o, cs, ss, its] = await Promise.all([
          getOrder(id),
          listCustomers(),
          listSellers(),
          listItems(),
        ]);
        setOrder(o);
        setClientes(cs);
        setVendedores(ss);
        setCatalogo(its);
        setFormOrder({
          descricao: o.descricao ?? '',
          clienteId: o.clienteId ?? '',
          vendedorId: o.vendedorId ?? '',
        });
      } catch (err: unknown) {
        setError(extractErrors(err).join('\n'));
      } finally {
        setLoading(false);
      }
    })();
  }, [id]);

  const onSave = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;
    setSaving(true);
    setError(null);
    try {
      const updated = await updateOrder(id, {
        descricao: formOrder.descricao || undefined,
        clienteId: formOrder.clienteId || undefined,
        vendedorId: formOrder.vendedorId || undefined,
      });
      setOrder(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setSaving(false);
    }
  };

  const onAddItem = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;
    setError(null);
    try {
      const updated = await addCatalogItem(id, { itemId: formItem.itemId, quantidade: formItem.quantidade });
      setOrder(updated);
      setFormItem({ itemId: '', quantidade: 1 });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  const onRemoveItem = async (itemId: string) => {
    if (!id) return;
    setError(null);
    try {
      const updated = await removeOrderItem(id, itemId);
      setOrder(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  const onCloseOrder = async () => {
    if (!id) return;
    setError(null);
    try {
      const updated = await closeOrder(id);
      setOrder(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  const onDelete = async () => {
    if (!id) return;
    if (!confirm('Tem certeza que deseja excluir este pedido?')) return;
    setRemoving(true);
    setError(null);
    try {
      await deleteOrder(id);
      navigate('/pedidos');
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setRemoving(false);
    }
  };

  return (
    <Layout>
      <div className="content">
        <h1>Detalhes do Pedido</h1>
        {loading ? (
          <div className="card">Carregando...</div>
        ) : !order ? (
          <div className="card">Pedido não encontrado.</div>
        ) : (
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 420px', gap: 20 }}>
            <div className="card" style={{ display: 'grid', gap: 10 }}>
              {error && (
                <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
                  {error}
                </div>
              )}
              <div><strong>ID:</strong> {order.id}</div>
              <div><strong>Status:</strong> {order.status}</div>
              <div><strong>Valor Total:</strong> R$ {order.valorTotal}</div>
              <div><strong>Itens:</strong></div>
              <ul style={{ marginTop: 0 }}>
                {order.itens.map((i) => (
                  <li key={i.id} style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                    <span>{i.nome} x{i.quantidade} — R$ {i.precoUnitario}</span>
                    <Button variant="outline" onClick={() => onRemoveItem(i.id)}>Remover</Button>
                  </li>
                ))}
              </ul>
              <div style={{ display: 'flex', gap: 10 }}>
                <Button onClick={onCloseOrder} disabled={!canClose}>Fechar Pedido</Button>
                <Button variant="blue" onClick={onDelete} disabled={removing}>{removing ? 'Excluindo...' : 'Excluir'}</Button>
                <Button variant="outline" onClick={() => navigate('/pedidos')}>Voltar</Button>
              </div>
            </div>

            <div style={{ display: 'grid', gap: 16 }}>
              <form className="card" onSubmit={onSave} style={{ display: 'grid', gap: 10 }}>
                <h3 style={{ margin: 0 }}>Editar Pedido</h3>
                <Input label="Descrição" value={formOrder.descricao} onChange={(e) => setFormOrder((f) => ({ ...f, descricao: e.target.value }))} />
                <div style={{ display: 'grid', gap: 8 }}>
                  <label>Cliente</label>
                  <select className="select" value={formOrder.clienteId} onChange={(e) => setFormOrder((f) => ({ ...f, clienteId: e.target.value }))}>
                    <option value="">Selecione...</option>
                    {clientes.map((c) => (
                      <option key={c.id} value={c.id}>{c.nome}</option>
                    ))}
                  </select>
                </div>
                <div style={{ display: 'grid', gap: 8 }}>
                  <label>Vendedor</label>
                  <select className="select" value={formOrder.vendedorId} onChange={(e) => setFormOrder((f) => ({ ...f, vendedorId: e.target.value }))}>
                    <option value="">Selecione...</option>
                    {vendedores.map((v) => (
                      <option key={v.id} value={v.id}>{v.nome}</option>
                    ))}
                  </select>
                </div>
                <Button type="submit" disabled={saving}>{saving ? 'Salvando...' : 'Salvar alterações'}</Button>
              </form>

              <form className="card" onSubmit={onAddItem} style={{ display: 'grid', gap: 10 }}>
                <h3 style={{ margin: 0 }}>Adicionar Item do Catálogo</h3>
                <div style={{ display: 'grid', gap: 8 }}>
                  <label>Item</label>
                  <select className="select" value={formItem.itemId} onChange={(e) => setFormItem((f) => ({ ...f, itemId: e.target.value }))}>
                    <option value="">Selecione...</option>
                    {catalogo.map((i) => (
                      <option key={i.id} value={i.id}>{i.nome}</option>
                    ))}
                  </select>
                </div>
                <Input label="Quantidade" type="number" min={1} value={formItem.quantidade} onChange={(e) => setFormItem((f) => ({ ...f, quantidade: Number(e.target.value) }))} />
                <Button type="submit" variant="blue">Adicionar</Button>
              </form>
            </div>
          </div>
        )}
      </div>
    </Layout>
  );
};

export default OrderDetails;
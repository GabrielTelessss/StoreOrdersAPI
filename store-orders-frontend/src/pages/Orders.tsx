import React, { useCallback, useEffect, useState } from 'react';
import { Layout } from '../components/layout/Layout';
import { Table } from '../components/ui/Table';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import { 
  listOrders, 
  createOrder, 
  addCatalogItem, 
  closeOrder
} from '../api/orders';
import type { Pedido } from '../api/orders';
import type { Item } from '../api/items';
import { listItems } from '../api/items';
import type { Customer } from '../api/customers';
import { listCustomers } from '../api/customers';
import type { Seller } from '../api/sellers';
import { listSellers } from '../api/sellers';
import { extractErrors } from '../utils/error';
import { Link } from 'react-router-dom';

export const Orders: React.FC = () => {
  const [orders, setOrders] = useState<Pedido[]>([]);
  const [page, setPage] = useState(1);
  const [total, setTotal] = useState(0);
  const [status, setStatus] = useState<string>('');
  const [selected, setSelected] = useState<Pedido | null>(null);

  const [clientes, setClientes] = useState<Customer[]>([]);
  const [vendedores, setVendedores] = useState<Seller[]>([]);
  const [itens, setItens] = useState<Item[]>([]);

  const [formOrder, setFormOrder] = useState({ descricao: '', clienteId: '', vendedorId: '' });
  const [formItem, setFormItem] = useState({ itemId: '', quantidade: 1 });
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    try {
      const res = await listOrders({ status, page, pageSize: 10 });
      setOrders(res.itens); setTotal(res.total);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  }, [status, page]);
  useEffect(() => { load(); }, [load]);
  useEffect(() => { (async ()=>{
    try {
      setClientes(await listCustomers());
      setVendedores(await listSellers());
      setItens(await listItems());
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  })(); }, []);

  const onCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      const created = await createOrder(formOrder.descricao? formOrder : undefined);
      setOrders(prev => [created, ...prev]);
      setSelected(created);
      setFormOrder({ descricao: '', clienteId: '', vendedorId: '' });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  const onAddItem = async (e: React.FormEvent) => {
    e.preventDefault(); if (!selected) return;
    setError(null);
    try {
      const updated = await addCatalogItem(selected.id, { itemId: formItem.itemId, quantidade: formItem.quantidade });
      setSelected(updated);
      setOrders(prev => prev.map(o => o.id === updated.id ? updated : o));
      setFormItem({ itemId: '', quantidade: 1 });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  const onCloseOrder = async () => {
    if (!selected) return;
    setError(null);
    try {
      const updated = await closeOrder(selected.id);
      setSelected(updated);
      setOrders(prev => prev.map(o => o.id === updated.id ? updated : o));
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  return (
    <Layout>
      <div className="container-fluid" style={{display:'grid', gridTemplateColumns:'1fr 420px', gap:20}}>
        <div>
          <div className="card" style={{marginBottom:16}}>
            <div style={{display:'flex', gap:10, alignItems:'center'}}>
              <label>Status:</label>
              <select className="select" value={status} onChange={e=>setStatus(e.target.value)} style={{maxWidth:200}}>
                <option value="">Todos</option>
                <option value="Aberto">Aberto</option>
                <option value="Fechado">Fechado</option>
              </select>
              <span style={{marginLeft:'auto'}}>Total: {total}</span>
            </div>
          </div>
          {error && (
            <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line" style={{marginBottom:10}}>
              {error}
            </div>
          )}
          <Table<Pedido>
            columns={[
              { key: 'id', header: 'ID' },
              { key: 'descricao', header: 'Descrição' },
              { key: 'status', header: 'Status' },
              { key: 'valorTotal', header: 'Valor Total' },
              { key: 'clienteNome', header: 'Cliente' },
              { key: 'acoes', header: 'Ações', render: (row) => (
                <Link to={`/pedidos/${row.id}`} className="text-blue-400 hover:text-blue-300">Editar</Link>
              )},
            ]}
            data={orders}
          />
          <div style={{display:'flex', gap:10, marginTop:10}}>
            <Button variant="outline" onClick={()=>setPage(p=>Math.max(1,p-1))}>Anterior</Button>
            <Button variant="outline" onClick={()=>setPage(p=>p+1)}>Próxima</Button>
          </div>
        </div>

        <div style={{display:'grid', gap:16}}>
          <form className="card" onSubmit={onCreateOrder} style={{display:'grid', gap:10}}>
            <h3 style={{margin:0}}>Novo Pedido</h3>
            <Input label="Descrição" value={formOrder.descricao} onChange={e=>setFormOrder(f=>({...f, descricao:e.target.value}))} />
            <div style={{display:'grid', gap:8}}>
              <label>Cliente</label>
              <select className="select" value={formOrder.clienteId} onChange={e=>setFormOrder(f=>({...f, clienteId:e.target.value}))}>
                <option value="">Selecione...</option>
                {clientes.map(c=> <option key={c.id} value={c.id}>{c.nome}</option>)}
              </select>
            </div>
            <div style={{display:'grid', gap:8}}>
              <label>Vendedor</label>
              <select className="select" value={formOrder.vendedorId} onChange={e=>setFormOrder(f=>({...f, vendedorId:e.target.value}))}>
                <option value="">Selecione...</option>
                {vendedores.map(v=> <option key={v.id} value={v.id}>{v.nome}</option>)}
              </select>
            </div>
            <Button type="submit">Criar Pedido</Button>
          </form>

          {selected && (
            <div className="card" style={{display:'grid', gap:10}}>
              <h3 style={{margin:0}}>Pedido Selecionado</h3>
              <div>ID: {selected.id}</div>
              <div>Status: {selected.status}</div>
              <div>Itens:</div>
              <ul>
                {selected.itens.map(i=> (
                  <li key={i.id}>{i.nome} x{i.quantidade} — R$ {i.precoUnitario}</li>
                ))}
              </ul>
              <form onSubmit={onAddItem} style={{display:'grid', gap:8}}>
                <div style={{display:'grid', gap:8}}>
                  <label>Item do Catálogo</label>
                  <select className="select" value={formItem.itemId} onChange={e=>setFormItem(f=>({...f, itemId:e.target.value}))}>
                    <option value="">Selecione...</option>
                    {itens.map(i=> <option key={i.id} value={i.id}>{i.nome}</option>)}
                  </select>
                </div>
                <Input label="Quantidade" type="number" min={1} value={formItem.quantidade} onChange={e=>setFormItem(f=>({...f, quantidade:Number(e.target.value)}))} />
                <Button type="submit" variant="blue">Adicionar Item</Button>
              </form>
              <Button onClick={onCloseOrder} disabled={selected.itens.length === 0}>Fechar Pedido</Button>
            </div>
          )}
        </div>
      </div>
    </Layout>
  );
};
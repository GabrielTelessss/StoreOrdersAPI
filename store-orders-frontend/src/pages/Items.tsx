import React, { useEffect, useState } from 'react';
import { Layout } from '../components/layout/Layout';
import { Table } from '../components/ui/Table';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Item } from '../api/items';
import { createItem, listItems } from '../api/items';
import { extractErrors } from '../utils/error';
import { Link } from 'react-router-dom';

export const Items: React.FC = () => {
  const [itens, setItens] = useState<Item[]>([]);
  const [form, setForm] = useState({ sku: '', nome: '', descricao: '', precoUnitario: 0 });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = async () => {
    try {
      const data = await listItems();
      setItens(data);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };
  useEffect(() => { load(); }, []);

  const onCreate = async (e: React.FormEvent) => {
    e.preventDefault(); setLoading(true);
    setError(null);
    try {
      const created = await createItem(form);
      setItens(prev => [...prev, created]);
      setForm({ sku: '', nome: '', descricao: '', precoUnitario: 0 });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally { setLoading(false); }
  };

  return (
    <Layout>
      <div style={{display:'grid', gridTemplateColumns:'1fr 380px', gap:20}}>
        <Table<Item>
          columns={[
            { key: 'sku', header: 'SKU' },
            { key: 'nome', header: 'Nome' },
            { key: 'descricao', header: 'Descrição' },
            { key: 'precoUnitario', header: 'Preço' },
            { key: 'ativo', header: 'Ativo' },
            { key: 'acoes', header: 'Ações', render: (row) => (
              <Link to={`/itens/${row.id}`} className="text-blue-400 hover:text-blue-300">Editar</Link>
            ) },
          ]}
          data={itens}
        />
        <form className="card" onSubmit={onCreate} style={{display:'grid', gap:10}}>
          <h3 style={{margin:0}}>Novo Item</h3>
          {error && (
            <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
              {error}
            </div>
          )}
          <Input label="SKU" value={form.sku} onChange={e=>setForm(f=>({...f, sku:e.target.value}))} required />
          <Input label="Nome" value={form.nome} onChange={e=>setForm(f=>({...f, nome:e.target.value}))} required />
          <Input label="Descrição" value={form.descricao} onChange={e=>setForm(f=>({...f, descricao:e.target.value}))} />
          <Input label="Preço" type="number" step="0.01" value={form.precoUnitario} onChange={e=>setForm(f=>({...f, precoUnitario:Number(e.target.value)}))} required />
          <Button type="submit" disabled={loading}>{loading? 'Salvando...' : 'Cadastrar'}</Button>
        </form>
      </div>
    </Layout>
  );
};
import React, { useEffect, useState } from 'react';
import { Layout } from '../components/layout/Layout';
import { Table } from '../components/ui/Table';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Seller } from '../api/sellers';
import { createSeller, listSellers } from '../api/sellers';
import { extractErrors } from '../utils/error';
import { Link } from 'react-router-dom';

export const Sellers: React.FC = () => {
  const [vendedores, setVendedores] = useState<Seller[]>([]);
  const [form, setForm] = useState({ nome: '', dataNascimento: '', cpf: '' });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = async () => {
    try {
      const data = await listSellers();
      setVendedores(data);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };
  useEffect(() => { load(); }, []);

  const onCreate = async (e: React.FormEvent) => {
    e.preventDefault(); setLoading(true);
    setError(null);
    try {
      const created = await createSeller(form);
      setVendedores(prev => [...prev, created]);
      setForm({ nome: '', dataNascimento: '', cpf: '' });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally { setLoading(false); }
  };

  return (
    <Layout>
      <div style={{display:'grid', gridTemplateColumns:'1fr 380px', gap:20}}>
        <Table<Seller>
          columns={[
            { key: 'nome', header: 'Nome' },
            { key: 'cpf', header: 'CPF' },
            { key: 'dataNascimento', header: 'Nascimento' },
            { key: 'acoes', header: 'Ações', render: (row) => (
              <Link to={`/vendedores/${row.id}`} className="text-blue-400 hover:text-blue-300">Editar</Link>
            ) },
          ]}
          data={vendedores}
        />
        <form className="card" onSubmit={onCreate} style={{display:'grid', gap:10}}>
          <h3 style={{margin:0}}>Novo Vendedor</h3>
          {error && (
            <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
              {error}
            </div>
          )}
          <Input label="Nome" value={form.nome} onChange={e=>setForm(f=>({...f, nome:e.target.value}))} required />
          <Input label="CPF" value={form.cpf} onChange={e=>setForm(f=>({...f, cpf:e.target.value}))} required />
          <Input label="Data de Nascimento" type="date" value={form.dataNascimento} onChange={e=>setForm(f=>({...f, dataNascimento:e.target.value}))} required />
          <Button type="submit" disabled={loading}>{loading? 'Salvando...' : 'Cadastrar'}</Button>
        </form>
      </div>
    </Layout>
  );
};
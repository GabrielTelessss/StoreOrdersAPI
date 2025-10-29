import React, { useEffect, useState } from 'react';
import { Layout } from '../components/layout/Layout';
import { Table } from '../components/ui/Table';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Customer } from '../api/customers';
import { createCustomer, listCustomers } from '../api/customers';
import { extractErrors } from '../utils/error';
import { Link } from 'react-router-dom';

export const Customers: React.FC = () => {
  const [clientes, setClientes] = useState<Customer[]>([]);
  const [form, setForm] = useState({ nome: '', numero: '', cpf: '', endereco: '' });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = async () => {
    try {
      const data = await listCustomers();
      setClientes(data);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    }
  };

  useEffect(() => { load(); }, []);

  const onCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const created = await createCustomer(form);
      setClientes(prev => [...prev, created]);
      setForm({ nome: '', numero: '', cpf: '', endereco: '' });
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally { setLoading(false); }
  };

  return (
    <Layout>
      <div style={{display:'grid', gridTemplateColumns:'1fr 380px', gap:20}}>
        <Table<Customer>
          columns={[
            { key: 'nome', header: 'Nome' },
            { key: 'cpf', header: 'CPF' },
            { key: 'numero', header: 'Telefone' },
            { key: 'endereco', header: 'Endereço' },
            { key: 'acoes', header: 'Ações', render: (row) => (
              <Link to={`/clientes/${row.id}`} className="text-blue-400 hover:text-blue-300">Editar</Link>
            ) }
          ]}
          data={clientes}
        />
        <form className="card" onSubmit={onCreate} style={{display:'grid', gap:10}}>
          <h3 style={{margin:0}}>Novo Cliente</h3>
          {error && (
            <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
              {error}
            </div>
          )}
          <Input label="Nome" value={form.nome} onChange={e=>setForm(f=>({...f, nome:e.target.value}))} required />
          <Input label="CPF" value={form.cpf} onChange={e=>setForm(f=>({...f, cpf:e.target.value}))} />
          <Input label="Telefone" value={form.numero} onChange={e=>setForm(f=>({...f, numero:e.target.value}))} />
          <Input label="Endereço" value={form.endereco} onChange={e=>setForm(f=>({...f, endereco:e.target.value}))} />
          <Button type="submit" disabled={loading}>{loading? 'Salvando...' : 'Cadastrar'}</Button>
        </form>
      </div>
    </Layout>
  );
};
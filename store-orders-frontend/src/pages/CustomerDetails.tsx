import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Layout } from '../components/layout/Layout';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Customer } from '../api/customers';
import { getCustomer, updateCustomer, deleteCustomer } from '../api/customers';
import { extractErrors } from '../utils/error';

export const CustomerDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [removing, setRemoving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [form, setForm] = useState({ nome: '', numero: '', cpf: '', endereco: '' });
  const [customer, setCustomer] = useState<Customer | null>(null);

  useEffect(() => {
    (async () => {
      if (!id) return;
      setError(null);
      setLoading(true);
      try {
        const c = await getCustomer(id);
        setCustomer(c);
        setForm({
          nome: c.nome ?? '',
          numero: c.numero ?? '',
          cpf: c.cpf ?? '',
          endereco: c.endereco ?? '',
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
      const updated = await updateCustomer(id, {
        name: form.nome,
        number: form.numero,
        cpf: form.cpf,
        address: form.endereco,
      });
      setCustomer(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setSaving(false);
    }
  };

  const onDelete = async () => {
    if (!id) return;
    if (!confirm('Tem certeza que deseja excluir este cliente?')) return;
    setRemoving(true);
    setError(null);
    try {
      await deleteCustomer(id);
      navigate('/clientes');
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setRemoving(false);
    }
  };

  return (
    <Layout>
      <div className="content">
        <h1>Detalhes do Cliente</h1>

        {loading ? (
          <div className="card">Carregando...</div>
        ) : !customer ? (
          <div className="card">Cliente não encontrado.</div>
        ) : (
          <form className="card" onSubmit={onSave} style={{ display: 'grid', gap: 12, maxWidth: 560 }}>
            {error && (
              <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
                {error}
              </div>
            )}
            <Input label="Nome" value={form.nome} onChange={(e) => setForm((f) => ({ ...f, nome: e.target.value }))} required />
            <Input label="CPF" value={form.cpf} onChange={(e) => setForm((f) => ({ ...f, cpf: e.target.value }))} />
            <Input label="Telefone" value={form.numero} onChange={(e) => setForm((f) => ({ ...f, numero: e.target.value }))} />
            <Input label="Endereço" value={form.endereco} onChange={(e) => setForm((f) => ({ ...f, endereco: e.target.value }))} />

            <div style={{ display: 'flex', gap: 10 }}>
              <Button type="submit" disabled={saving}>{saving ? 'Salvando...' : 'Salvar alterações'}</Button>
              <Button type="button" variant="outline" onClick={() => navigate('/clientes')}>Voltar</Button>
              <Button type="button" variant="blue" onClick={onDelete} disabled={removing}>
                {removing ? 'Excluindo...' : 'Excluir'}
              </Button>
            </div>
          </form>
        )}
      </div>
    </Layout>
  );
};

export default CustomerDetails;
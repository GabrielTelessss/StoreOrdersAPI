import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Layout } from '../components/layout/Layout';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Seller } from '../api/sellers';
import { getSeller, updateSeller, deleteSeller } from '../api/sellers';
import { extractErrors } from '../utils/error';

const SellerDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [removing, setRemoving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [seller, setSeller] = useState<Seller | null>(null);
  const [form, setForm] = useState({ nome: '', cpf: '', dataNascimento: '' });

  useEffect(() => {
    (async () => {
      if (!id) return;
      setError(null);
      setLoading(true);
      try {
        const s = await getSeller(id);
        setSeller(s);
        setForm({
          nome: s.nome,
          cpf: s.cpf,
          dataNascimento: s.dataNascimento?.substring(0, 10) ?? '',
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
      const updated = await updateSeller(id, {
        name: form.nome,
        birthDate: form.dataNascimento,
        cpf: form.cpf,
      });
      setSeller(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setSaving(false);
    }
  };

  const onDelete = async () => {
    if (!id) return;
    if (!confirm('Tem certeza que deseja excluir este vendedor?')) return;
    setRemoving(true);
    setError(null);
    try {
      await deleteSeller(id);
      navigate('/vendedores');
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setRemoving(false);
    }
  };

  return (
    <Layout>
      <div className="content">
        <h1>Detalhes do Vendedor</h1>
        {loading ? (
          <div className="card">Carregando...</div>
        ) : !seller ? (
          <div className="card">Vendedor não encontrado.</div>
        ) : (
          <form className="card" onSubmit={onSave} style={{ display: 'grid', gap: 12, maxWidth: 560 }}>
            {error && (
              <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
                {error}
              </div>
            )}
            <Input label="Nome" value={form.nome} onChange={(e) => setForm((f) => ({ ...f, nome: e.target.value }))} required />
            <Input label="CPF" value={form.cpf} onChange={(e) => setForm((f) => ({ ...f, cpf: e.target.value }))} required />
            <Input label="Data de Nascimento" type="date" value={form.dataNascimento} onChange={(e) => setForm((f) => ({ ...f, dataNascimento: e.target.value }))} required />

            <div style={{ display: 'flex', gap: 10 }}>
              <Button type="submit" disabled={saving}>{saving ? 'Salvando...' : 'Salvar alterações'}</Button>
              <Button type="button" variant="outline" onClick={() => navigate('/vendedores')}>Voltar</Button>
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

export default SellerDetails;
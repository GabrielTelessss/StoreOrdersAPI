import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Layout } from '../components/layout/Layout';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import type { Item } from '../api/items';
import { getItem, updateItem, deleteItem } from '../api/items';
import { extractErrors } from '../utils/error';

const ItemDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [removing, setRemoving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [item, setItem] = useState<Item | null>(null);
  const [form, setForm] = useState({ sku: '', nome: '', descricao: '', precoUnitario: 0, ativo: true });

  useEffect(() => {
    (async () => {
      if (!id) return;
      setError(null);
      setLoading(true);
      try {
        const it = await getItem(id);
        setItem(it);
        setForm({
          sku: it.sku,
          nome: it.nome,
          descricao: it.descricao ?? '',
          precoUnitario: it.precoUnitario,
          ativo: it.ativo,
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
      const updated = await updateItem(id, {
        sku: form.sku,
        nome: form.nome,
        descricao: form.descricao || undefined,
        precoUnitario: Number(form.precoUnitario),
        ativo: !!form.ativo,
      });
      setItem(updated);
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setSaving(false);
    }
  };

  const onDelete = async () => {
    if (!id) return;
    if (!confirm('Tem certeza que deseja excluir este item?')) return;
    setRemoving(true);
    setError(null);
    try {
      await deleteItem(id);
      navigate('/itens');
    } catch (err: unknown) {
      setError(extractErrors(err).join('\n'));
    } finally {
      setRemoving(false);
    }
  };

  return (
    <Layout>
      <div className="content">
        <h1>Detalhes do Item</h1>
        {loading ? (
          <div className="card">Carregando...</div>
        ) : !item ? (
          <div className="card">Item não encontrado.</div>
        ) : (
          <form className="card" onSubmit={onSave} style={{ display: 'grid', gap: 12, maxWidth: 560 }}>
            {error && (
              <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
                {error}
              </div>
            )}
            <Input label="SKU" value={form.sku} onChange={(e) => setForm((f) => ({ ...f, sku: e.target.value }))} required />
            <Input label="Nome" value={form.nome} onChange={(e) => setForm((f) => ({ ...f, nome: e.target.value }))} required />
            <Input label="Descrição" value={form.descricao} onChange={(e) => setForm((f) => ({ ...f, descricao: e.target.value }))} />
            <Input label="Preço Unitário" type="number" step="0.01" value={String(form.precoUnitario)} onChange={(e) => setForm((f) => ({ ...f, precoUnitario: Number(e.target.value) }))} required />
            <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
              <input id="ativo" type="checkbox" checked={form.ativo} onChange={(e) => setForm((f) => ({ ...f, ativo: e.target.checked }))} />
              <label htmlFor="ativo" style={{ fontSize: 13, color: 'var(--color-gray-200)' }}>Ativo</label>
            </div>

            <div style={{ display: 'flex', gap: 10 }}>
              <Button type="submit" disabled={saving}>{saving ? 'Salvando...' : 'Salvar alterações'}</Button>
              <Button type="button" variant="outline" onClick={() => navigate('/itens')}>Voltar</Button>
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

export default ItemDetails;
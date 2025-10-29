import React, { useState } from 'react';
import { Layout } from '../components/layout/Layout';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import { downloadSalesReport } from '../api/reports';

export const Reports: React.FC = () => {
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');
  const [status, setStatus] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleDownload = async (format: 'csv' | 'pdf') => {
    try {
      setLoading(true);
      setError('');
      
      const filters = {
        ...(startDate && { startDate }),
        ...(endDate && { endDate }),
        ...(status && { status })
      };

      await downloadSalesReport(format, filters);
    } catch (err) {
      setError('Erro ao gerar relatório. Tente novamente.');
      console.error('Error downloading report:', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Layout>
      <div className="content">
        <h1>Relatórios de Vendas</h1>
        
        <div className="card">
          <h2>Filtros</h2>
          
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '1rem', marginBottom: '1.5rem' }}>
            <Input
              label="Data Inicial"
              type="date"
              value={startDate}
              onChange={(e) => setStartDate(e.target.value)}
            />
            
            <Input
              label="Data Final"
              type="date"
              value={endDate}
              onChange={(e) => setEndDate(e.target.value)}
            />
            
            <div>
              <label htmlFor="status" className="input-label">Status</label>
              <select
                id="status"
                className="select"
                value={status}
                onChange={(e) => setStatus(e.target.value)}
              >
                <option value="">Todos os status</option>
                <option value="Aberto">Aberto</option>
                <option value="Fechado">Fechado</option>
              </select>
            </div>
          </div>

          {error && (
            <div style={{ color: 'var(--error-color)', marginBottom: '1rem', padding: '0.5rem', backgroundColor: 'var(--error-bg)', borderRadius: '4px' }}>
              {error}
            </div>
          )}

          <div style={{ display: 'flex', gap: '1rem', flexWrap: 'wrap' }}>
            <Button
              onClick={() => handleDownload('csv')}
              disabled={loading}
              variant="primary"
            >
              {loading ? 'Gerando...' : 'Baixar CSV'}
            </Button>
            
            <Button
              onClick={() => handleDownload('pdf')}
              disabled={loading}
              variant="blue"
            >
              {loading ? 'Gerando...' : 'Baixar PDF'}
            </Button>
          </div>
        </div>

        <div className="card">
          <h2>Informações</h2>
          <p>
            Use os filtros acima para gerar relatórios personalizados de vendas. 
            Você pode filtrar por período (data inicial e final) e por status dos pedidos.
          </p>
          <ul style={{ marginTop: '1rem', paddingLeft: '1.5rem' }}>
            <li><strong>CSV:</strong> Formato de planilha, ideal para análise de dados</li>
            <li><strong>PDF:</strong> Formato de documento, ideal para impressão e apresentação</li>
          </ul>
        </div>
      </div>
    </Layout>
  );
};
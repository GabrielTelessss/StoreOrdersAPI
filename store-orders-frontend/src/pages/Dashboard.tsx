import React from 'react';
import { Layout } from '../components/layout/Layout';

export const Dashboard: React.FC = () => {
  return (
    <Layout>
      <div className="card" style={{display:'grid', gap:8}}>
        <h2 style={{margin:0}}>Bem-vindo ao Store Orders</h2>
        <p>Use o menu lateral para gerenciar Clientes, Vendedores, Itens, Pedidos e Relatórios.</p>
      </div>
    </Layout>
  );
};
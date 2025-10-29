import React from 'react';
import { NavLink } from 'react-router-dom';

const Sidebar: React.FC = () => {
  return (
    <aside className="sidebar">
      <div className="brand">
        <span style={{width: 10, height: 10, borderRadius: 9999, background: 'white'}}></span>
        <span>Store Orders</span>
      </div>
      <nav className="nav">
        <NavLink to="/" end>Dashboard</NavLink>
        <NavLink to="/clientes">Clientes</NavLink>
        <NavLink to="/vendedores">Vendedores</NavLink>
        <NavLink to="/itens">Itens</NavLink>
        <NavLink to="/pedidos">Pedidos</NavLink>
        <NavLink to="/relatorios">Relatórios</NavLink>
      </nav>
    </aside>
  );
};

export default Sidebar;
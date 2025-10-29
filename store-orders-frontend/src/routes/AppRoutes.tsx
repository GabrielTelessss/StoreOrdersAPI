import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { Login } from '../pages/Login';
import { Register } from '../pages/Register';
import { Dashboard } from '../pages/Dashboard';
import { Customers } from '../pages/Customers';
import CustomerDetails from '../pages/CustomerDetails';
import ItemDetails from '../pages/ItemDetails';
import SellerDetails from '../pages/SellerDetails';
import OrderDetails from '../pages/OrderDetails';
import { Items } from '../pages/Items';
import { Sellers } from '../pages/Sellers';
import { Orders } from '../pages/Orders';
import { Reports } from '../pages/Reports';
import { useAuth } from '../context/useAuth';

const Protected: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { token } = useAuth();
  if (!token) return <Navigate to="/login" replace />;
  return <>{children}</>;
};

export default function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />
      <Route path="/" element={<Protected><Dashboard /></Protected>} />
      <Route path="/clientes" element={<Protected><Customers /></Protected>} />
      <Route path="/clientes/:id" element={<Protected><CustomerDetails /></Protected>} />
      <Route path="/itens/:id" element={<Protected><ItemDetails /></Protected>} />
      <Route path="/vendedores/:id" element={<Protected><SellerDetails /></Protected>} />
      <Route path="/pedidos/:id" element={<Protected><OrderDetails /></Protected>} />
      <Route path="/itens" element={<Protected><Items /></Protected>} />
      <Route path="/vendedores" element={<Protected><Sellers /></Protected>} />
      <Route path="/pedidos" element={<Protected><Orders /></Protected>} />
      <Route path="/relatorios" element={<Protected><Reports /></Protected>} />
      <Route path="*" element={<Navigate to="/" />} />
    </Routes>
  );
}
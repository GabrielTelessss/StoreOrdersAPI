import React from 'react';
import '../../styles/theme.css';
import Sidebar from './Sidebar';
import Header from './Header';

export const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  return (
    <div className="app-shell">
      <Sidebar />
      <Header />
      <main className="content">{children}</main>
    </div>
  );
};
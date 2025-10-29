import React from 'react';
import { useAuth } from '../../context/useAuth';

const Header: React.FC = () => {
  const { user, logout } = useAuth();
  return (
    <header className="header">
      <div className="container header-inner">
        <div/>
        <div style={{display:'flex', alignItems:'center', gap:12}}>
          {user && (
            <span style={{opacity:0.8}}>Olá, {user.nome}</span>
          )}
          <button className="btn outline" onClick={logout}>Sair</button>
        </div>
      </div>
    </header>
  );
};

export default Header;
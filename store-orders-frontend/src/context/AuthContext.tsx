import React, { useEffect, useState } from 'react';
import api from '../api/client';
import { AuthContext, type AuthUser } from './AuthContextBase';

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [token, setToken] = useState<string | null>(localStorage.getItem('token'));
  const [user, setUser] = useState<AuthUser | null>(null);

  useEffect(() => {
    if (token) {
      api.get('/auth/me').then(res => setUser(res.data)).catch(() => setUser(null));
    }
  }, [token]);

  const login = async (email: string, senha: string) => {
    const res = await api.post('/auth/login', { email, senha });
    const t = res.data?.token as string;
    if (t) {
      localStorage.setItem('token', t);
      setToken(t);
      const me = await api.get('/auth/me');
      setUser(me.data);
    }
  };

  const logout = () => {
    localStorage.removeItem('token');
    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{ token, user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
};
// Hook movido para arquivo separado (useAuth.ts) para atender a regra react-refresh

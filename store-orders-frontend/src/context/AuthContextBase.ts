import { createContext } from 'react';

export interface AuthUser { nome: string; email: string; role: string; }
export interface AuthContextType {
  token: string | null;
  user: AuthUser | null;
  login: (email: string, senha: string) => Promise<void>;
  logout: () => void;
}

export const AuthContext = createContext<AuthContextType | undefined>(undefined);
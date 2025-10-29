import React, { useState } from 'react';
import '../styles/theme.css';
import { useAuth } from '../context/useAuth';
import { Button } from '../components/ui/Button';
import { Input } from '../components/ui/Input';
import { useNavigate, Link } from 'react-router-dom';
import { extractErrors } from '../utils/error';

export const Login: React.FC = () => {
  const { login } = useAuth();
  const nav = useNavigate();
  const [email, setEmail] = useState('');
  const [senha, setSenha] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true); setError(null);
    try {
      await login(email, senha);
      nav('/');
    } catch (err: unknown) {
      const msgs = extractErrors(err);
      setError(msgs.join('\n'));
    } finally { setLoading(false); }
  };

  return (
    <div className="container-fluid min-h-screen bg-gradient-to-br from-gray-900 via-purple-900 to-blue-900 flex items-center justify-center p-4 w-screen">
      <div className="bg-gray-800 p-10 rounded-xl shadow-2xl p-4 max-w-3xl mx-auto" style={{borderTop: '4px solid var(--color-purple)', backdropFilter: 'blur(10px)', borderRadius: '20px'}}>
        <div className="text-center mb-8">
          <h1 className="text-3xl font-bold text-white mb-2">Entrar</h1>
          <p className="text-gray-300">Acesse sua conta para gerenciar pedidos</p>
        </div>
        
        <form onSubmit={onSubmit} className="space-y-6">
          <div>
            <label htmlFor="email" className="block text-sm font-medium text-gray-300 mb-2">
              Email
            </label>
            <Input
              id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="Digite seu email"
              required
            />
          </div>
          
          <div>
            <label htmlFor="senha" className="block text-sm font-medium text-gray-300 mb-2">
              Senha
            </label>
            <Input
              id="senha"
              type="password"
              value={senha}
              onChange={(e) => setSenha(e.target.value)}
              placeholder="Digite sua senha"
              required
            />
          </div>
          
          {error && (
            <div className="bg-red-500/10 border border-red-500 text-red-400 px-4 py-3 rounded whitespace-pre-line">
              {error}
            </div>
          )}
          
          <Button
            type="submit"
            disabled={loading}
            className="w-full"
          >
            {loading ? 'Entrando...' : 'Entrar'}
          </Button>
        </form>
        
        <div className="mt-6 text-center">
          <p className="text-gray-400">
            Não tem uma conta?{' '}
            <Link to="/register" className="text-blue-400 hover:text-blue-300 font-medium">
              Registrar-se
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
};
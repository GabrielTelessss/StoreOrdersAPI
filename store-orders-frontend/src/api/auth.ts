import api from './client';

export async function login(email: string, senha: string) {
  const res = await api.post('/auth/login', { email, senha });
  return res.data as { token: string; expiraEm: string };
}

export async function registerManager(nome: string, email: string, senha: string) {
  const res = await api.post('/auth/register-manager', { nome, email, senha });
  return res.data as { token: string; expiraEm: string };
}
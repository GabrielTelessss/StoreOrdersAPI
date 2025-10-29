import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, fireEvent } from '../../test/test-utils'
import Header from './Header'

let mockLogout: any
let mockUser: any
vi.mock('../../context/useAuth', () => ({
  useAuth: () => ({
    user: mockUser,
    logout: mockLogout,
  }),
}))

describe('Header Component', () => {
  beforeEach(() => {
    mockLogout = vi.fn()
    mockUser = { nome: 'Usuário Teste', email: 'test@example.com' }
  })

  it('exibe informações do usuário', () => {
    render(<Header />)
    expect(screen.getByText(/olá, usuário teste/i)).toBeInTheDocument()
  })

  it('exibe botão de sair e chama logout ao clicar', () => {
    render(<Header />)
    const btn = screen.getByRole('button', { name: /sair/i })
    expect(btn).toBeInTheDocument()
    fireEvent.click(btn)
    expect(mockLogout).toHaveBeenCalledTimes(1)
  })

  it('renderiza o header', () => {
    render(<Header />)
    expect(screen.getByRole('banner')).toBeInTheDocument()
  })
})
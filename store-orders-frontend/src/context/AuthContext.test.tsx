import { render, screen, fireEvent, waitFor } from '@testing-library/react'

vi.mock('../api/client', () => {
  return {
    __esModule: true,
    default: {
      post: vi.fn(),
      get: vi.fn(),
    },
  }
})

const { AuthProvider } = await import('./AuthContext')
const { useAuth } = await import('./useAuth')

const api = (await import('../api/client')).default as unknown as {
  post: ReturnType<typeof vi.fn>
  get: ReturnType<typeof vi.fn>
}

const TestComponent = () => {
  const { user, login, logout } = useAuth()
  return (
    <div>
      <div data-testid="user">{user ? user.nome : 'No User'}</div>
      <button onClick={() => login('test@example.com', 'password').catch(() => {})}>Login</button>
      <button onClick={logout}>Logout</button>
    </div>
  )
}

describe('AuthContext', () => {
  beforeEach(() => {
    ;(api.post as any).mockReset?.()
    ;(api.get as any).mockReset?.()
    localStorage.clear()
  })

  it('provides initial state', () => {
    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )
    expect(screen.getByTestId('user')).toHaveTextContent('No User')
  })

  it('handles successful login', async () => {
    const mockUser = { nome: 'Usuário Teste', email: 'test@example.com', role: 'manager' }
    const mockToken = 'mock-jwt-token'
    ;(api.post as any).mockResolvedValue({ data: { token: mockToken } })
    ;(api.get as any).mockResolvedValue({ data: mockUser })

    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )

    fireEvent.click(screen.getByText('Login'))

    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('Usuário Teste')
    })
    expect(api.post).toHaveBeenCalledWith('/auth/login', { email: 'test@example.com', senha: 'password' })
  })

  it('handles login failure', async () => {
    ;(api.post as any).mockRejectedValue(new Error('Invalid credentials'))

    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )

    fireEvent.click(screen.getByText('Login'))

    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('No User')
    })
    expect(localStorage.getItem('token')).toBeFalsy()
  })

  it('handles logout', async () => {
    const mockUser = { nome: 'Usuário Teste', email: 'test@example.com', role: 'manager' }
    const mockToken = 'mock-jwt-token'
    ;(api.post as any).mockResolvedValue({ data: { token: mockToken } })
    ;(api.get as any).mockResolvedValue({ data: mockUser })

    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )

    fireEvent.click(screen.getByText('Login'))

    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('Usuário Teste')
    })

    fireEvent.click(screen.getByText('Logout'))

    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('No User')
    })
    expect(localStorage.getItem('token')).toBeFalsy()
  })

  it.skip('loads user from token on initialization', async () => {
    const mockUser = { nome: 'Usuário Teste', email: 'test@example.com', role: 'manager' }
    const mockToken = 'existing-token'
    localStorage.setItem('token', mockToken)
    ;(api.get as any).mockResolvedValue({ data: mockUser })

    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )

    await waitFor(() => {
      expect(api.get).toHaveBeenCalledWith('/auth/me')
    })
    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('Usuário Teste')
    })
  })

  it('handles invalid token on initialization', async () => {
    const mockToken = 'invalid-token'
    localStorage.setItem('token', mockToken)
    ;(api.get as any).mockRejectedValue(new Error('Invalid token'))

    render(
      <AuthProvider>
        <TestComponent />
      </AuthProvider>
    )

    await waitFor(() => {
      expect(screen.getByTestId('user')).toHaveTextContent('No User')
    })
    expect(localStorage.getItem('token')).toBeFalsy()
  })
})
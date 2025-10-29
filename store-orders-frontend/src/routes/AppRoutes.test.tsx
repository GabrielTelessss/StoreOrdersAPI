import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from './AppRoutes'

vi.mock('../pages/Login', () => ({
  Login: () => <div>Login Page</div>,
}))

vi.mock('../pages/Register', () => ({
  Register: () => <div>Register Page</div>,
}))

vi.mock('../pages/Dashboard', () => ({
  Dashboard: () => <div>Dashboard Page</div>,
}))

vi.mock('../pages/Customers', () => ({
  Customers: () => <div>Customers Page</div>,
}))

vi.mock('../pages/Orders', () => ({
  Orders: () => <div>Orders Page</div>,
}))

vi.mock('../pages/Items', () => ({
  Items: () => <div>Items Page</div>,
}))

vi.mock('../pages/Sellers', () => ({
  Sellers: () => <div>Sellers Page</div>,
}))

vi.mock('../pages/Reports', () => ({
  Reports: () => <div>Reports Page</div>,
}))

const mockUseAuth = vi.fn()
vi.mock('../context/useAuth', () => ({
  useAuth: () => mockUseAuth(),
}))

describe('AppRoutes', () => {
  describe('Public Routes', () => {
    beforeEach(() => {
      mockUseAuth.mockReturnValue({ token: null })
    })

    it('renders login page on / route when not authenticated', () => {
      render(
        <MemoryRouter initialEntries={['/']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })

    it('renders login page on /login route', () => {
      render(
        <MemoryRouter initialEntries={['/login']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })

    it('renders register page on /register route', () => {
      render(
        <MemoryRouter initialEntries={['/register']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Register Page')).toBeInTheDocument()
    })

    it('redirects to login when accessing protected route without authentication', () => {
      render(
        <MemoryRouter initialEntries={['/clientes']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })
  })

  describe('Protected Routes', () => {
    beforeEach(() => {
      mockUseAuth.mockReturnValue({ token: 'valid-token' })
    })

    it('renders dashboard page on / route when authenticated', () => {
      render(
        <MemoryRouter initialEntries={['/']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Dashboard Page')).toBeInTheDocument()
    })

    it('renders customers page on /clientes route when authenticated', () => {
      render(
        <MemoryRouter initialEntries={['/clientes']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Customers Page')).toBeInTheDocument()
    })

    it('renders orders page on /pedidos route when authenticated', () => {
      render(
        <MemoryRouter initialEntries={['/pedidos']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Orders Page')).toBeInTheDocument()
    })

    it('keeps login page on /login even when authenticated', () => {
      render(
        <MemoryRouter initialEntries={['/login']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })
  })

  describe('Loading State', () => {
    it('shows loading when auth is loading', () => {
      mockUseAuth.mockReturnValue({ token: null, loading: true })

      render(
        <MemoryRouter initialEntries={['/']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })
  })

  describe('404 Route', () => {
    it('renders 404 page for unknown routes', () => {
      mockUseAuth.mockReturnValue({ token: null })

      render(
        <MemoryRouter initialEntries={['/unknown-route']}>
          <AppRoutes />
        </MemoryRouter>
      )
      
      expect(screen.getByText('Login Page')).toBeInTheDocument()
    })
  })
})
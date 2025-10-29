import { describe, it, expect } from 'vitest'
import { render, screen } from '../test/test-utils'
import { Dashboard } from './Dashboard'

describe('Dashboard Page', () => {
  it('exibe mensagem de boas-vindas', () => {
    render(<Dashboard />)
    expect(screen.getByText(/bem-vindo ao store orders/i)).toBeInTheDocument()
    expect(
      screen.getByText(/use o menu lateral para gerenciar/i)
    ).toBeInTheDocument()
  })
})
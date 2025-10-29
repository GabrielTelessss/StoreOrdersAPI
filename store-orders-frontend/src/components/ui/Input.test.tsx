import { describe, it, expect, vi } from 'vitest'
import { render, screen, fireEvent } from '../../test/test-utils'
import { Input } from './Input'

describe('Input Component', () => {
  it('renders input with label and input', () => {
    const { container } = render(<Input label="Email" />)
    expect(screen.getByText(/email/i)).toBeInTheDocument()
    expect(container.querySelector('input')).toBeInTheDocument()
  })

  it('renders input without label', () => {
    render(<Input placeholder="Enter text" />)
    expect(screen.getByPlaceholderText(/enter text/i)).toBeInTheDocument()
  })

  it('calls onChange handler when value changes', () => {
    const handleChange = vi.fn()
    const { container } = render(<Input onChange={handleChange} />)
    const input = container.querySelector('input') as HTMLInputElement
    fireEvent.change(input, { target: { value: 'test value' } })
    
    expect(handleChange).toHaveBeenCalledTimes(1)
  })

  it('applies correct input type', () => {
    const { container } = render(<Input type="password" />)
    const input = container.querySelector('input') as HTMLInputElement
    expect(input).toHaveAttribute('type', 'password')
  })

  it('is disabled when disabled prop is true', () => {
    const { container } = render(<Input disabled />)
    const input = container.querySelector('input') as HTMLInputElement
    expect(input).toBeDisabled()
  })

  it('applies custom className', () => {
    const { container } = render(<Input className="custom-input" />)
    const input = container.querySelector('input') as HTMLInputElement
    expect(input.className).toContain('custom-input')
  })
})
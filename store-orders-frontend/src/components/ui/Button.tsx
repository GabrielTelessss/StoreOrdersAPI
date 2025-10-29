import React from 'react';

type Props = React.ButtonHTMLAttributes<HTMLButtonElement> & { variant?: 'primary' | 'blue' | 'outline' };

export const Button: React.FC<Props> = ({ variant = 'primary', children, ...rest }) => (
  <button className={`btn ${variant}`} {...rest}>{children}</button>
);
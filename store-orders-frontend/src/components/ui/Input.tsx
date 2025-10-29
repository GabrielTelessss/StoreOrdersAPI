import React from 'react';

type Props = React.InputHTMLAttributes<HTMLInputElement> & { label?: string };

export const Input: React.FC<Props> = ({ label, ...rest }) => (
  <div style={{display:'grid', gap:6}}>
    {label && <label style={{fontSize:13, color:'var(--color-gray-200)'}}>{label}</label>}
    <input className="input" {...rest} />
  </div>
);
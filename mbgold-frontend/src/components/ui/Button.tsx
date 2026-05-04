import { ButtonHTMLAttributes } from 'react';
import { twMerge } from 'tailwind-merge';

type ButtonProps = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: 'primary' | 'secondary' | 'ghost';
};

export function Button({ className, variant = 'primary', ...props }: ButtonProps) {
  const base = 'inline-flex items-center justify-center rounded-full px-5 py-3 text-sm font-semibold transition focus:outline-none focus:ring-2 focus:ring-gold-400 focus:ring-offset-2 focus:ring-offset-transparent disabled:opacity-50';
  const variants = {
    primary: 'bg-ink-900 text-white shadow-luxe hover:-translate-y-0.5 hover:bg-ink-800',
    secondary: 'bg-white/80 text-ink-900 ring-1 ring-ink-200 hover:bg-white',
    ghost: 'bg-transparent text-ink-900 hover:bg-ink-100'
  };

  return <button className={twMerge(base, variants[variant], className)} {...props} />;
}

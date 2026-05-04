import { InputHTMLAttributes } from 'react';
import { twMerge } from 'tailwind-merge';

export function Input({ className, ...props }: InputHTMLAttributes<HTMLInputElement>) {
  return <input className={twMerge('w-full rounded-2xl border border-ink-200 bg-white/90 px-4 py-3 text-sm text-ink-900 placeholder:text-ink-400 shadow-sm outline-none transition focus:border-gold-400 focus:ring-2 focus:ring-gold-200', className)} {...props} />;
}

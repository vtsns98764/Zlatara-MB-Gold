import { HTMLAttributes } from 'react';
import { twMerge } from 'tailwind-merge';

export function Card({ className, ...props }: HTMLAttributes<HTMLDivElement>) {
  return <div className={twMerge('rounded-3xl border border-white/70 bg-white/85 p-6 shadow-luxe backdrop-blur', className)} {...props} />;
}

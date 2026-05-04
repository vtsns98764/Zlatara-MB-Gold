import type { Metadata } from 'next';
import type { ReactNode } from 'react';
import { Header } from '@/components/Header';
import './globals.css';

export const metadata: Metadata = {
  title: 'MB-Gold',
  description: 'Luksuzni katalog nakita sa AI try-on iskustvom.'
};

export default function RootLayout({ children }: Readonly<{ children: ReactNode }>) {
  return (
    <html lang="sr">
      <body>
        <Header />
        {children}
      </body>
    </html>
  );
}

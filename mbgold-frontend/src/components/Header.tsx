 'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useState } from 'react';
import { useCart } from '@/hooks/useCart';

const navItems = [
  { href: '/', label: 'Početna' },
  { href: '/catalog', label: 'Katalog' },
  { href: '/cart', label: 'Korpa' },
  { href: '/ai-try-on', label: 'AI Try-On' },
  { href: '/ai-history', label: 'Istorija' }
];

export function Header() {
  const pathname = usePathname();
  const { data } = useCart();
  const [mobileOpen, setMobileOpen] = useState(false);
  const cartCount = data?.items?.reduce((sum, item) => sum + item.quantity, 0) ?? 0;

  return (
    <header className="sticky top-0 z-20 border-b border-white/60 bg-fuchsia-50/85 backdrop-blur-xl">
      <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4 lg:px-10">
        <Link href="/" className="flex items-center gap-3">
          <span className="flex h-11 w-11 items-center justify-center rounded-2xl bg-ink-900 text-sm font-black text-gold-300 shadow-luxe">MB</span>
          <div>
            <div className="text-sm font-semibold uppercase tracking-[0.28em] text-ink-500">MB-Gold</div>
            <div className="text-base font-semibold text-ink-900">Zlatara studio</div>
          </div>
        </Link>

        <nav className="hidden items-center gap-6 md:flex">
          {navItems.map((item) => (
            <Link
              key={item.href}
              href={item.href}
              className={pathname === item.href ? 'text-sm font-semibold text-ink-900' : 'text-sm font-medium text-ink-700 transition hover:text-ink-900'}
            >
              {item.label}
              {item.href === '/cart' && cartCount > 0 ? <span className="ml-2 rounded-full bg-gold-400 px-2 py-0.5 text-xs font-bold text-ink-900">{cartCount}</span> : null}
            </Link>
          ))}
        </nav>

        <Link href="/catalog" className="hidden rounded-full bg-white/80 px-5 py-3 text-sm font-semibold text-ink-900 ring-1 ring-ink-200 transition hover:bg-white md:inline-flex">
          Započni kupovinu
        </Link>

        <button
          type="button"
          aria-label="Otvori meni"
          className="inline-flex h-11 w-11 items-center justify-center rounded-full border border-ink-200 bg-white/80 text-ink-900 md:hidden"
          onClick={() => setMobileOpen((value) => !value)}
        >
          <span className="text-xl leading-none">{mobileOpen ? '×' : '☰'}</span>
        </button>
      </div>

      {mobileOpen ? (
        <div className="border-t border-white/60 bg-white/90 px-6 py-4 backdrop-blur-xl md:hidden">
          <nav className="mx-auto flex max-w-7xl flex-col gap-3">
            {navItems.map((item) => (
              <Link key={item.href} href={item.href} className="rounded-2xl px-4 py-3 text-sm font-semibold text-ink-800 transition hover:bg-ink-100" onClick={() => setMobileOpen(false)}>
                {item.label}
                {item.href === '/cart' && cartCount > 0 ? <span className="ml-2 rounded-full bg-gold-400 px-2 py-0.5 text-xs font-bold text-ink-900">{cartCount}</span> : null}
              </Link>
            ))}
          </nav>
        </div>
      ) : null}
    </header>
  );
}

import Link from 'next/link';
import { Button } from '@/components/ui/Button';

const navItems = [
  { href: '/catalog', label: 'Katalog' },
  { href: '/cart', label: 'Korpa' },
  { href: '/ai-try-on', label: 'AI Try-On' },
  { href: '/ai-history', label: 'Istorija' }
];

export function Header() {
  return (
    <header className="sticky top-0 z-20 border-b border-white/60 bg-fuchsia-50/80 backdrop-blur-xl">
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
            <Link key={item.href} href={item.href} className="text-sm font-medium text-ink-700 transition hover:text-ink-900">
              {item.label}
            </Link>
          ))}
        </nav>

        <Button variant="secondary" className="hidden md:inline-flex">Započni kupovinu</Button>
      </div>
    </header>
  );
}

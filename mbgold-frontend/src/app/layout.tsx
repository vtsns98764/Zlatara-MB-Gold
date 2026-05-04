import type { Metadata } from 'next';
import type { ReactNode } from 'react';
import { Header } from '@/components/Header';
import './globals.css';
import Providers from '@/components/Providers';

export const metadata: Metadata = {
  title: 'MB-Gold',
  description: 'Luksuzni katalog nakita sa AI try-on iskustvom.'
};

export default function RootLayout({ children }: Readonly<{ children: ReactNode }>) {
  return (
    <html lang="sr">
      <body>
        <Providers>
          <Header />
          {children}
          <footer className="border-t border-white/70 bg-white/60">
            <div className="mx-auto max-w-7xl px-6 py-12 lg:px-10">
              <div className="grid gap-8 md:grid-cols-3">
                <div>
                  <div className="mb-3 text-sm font-semibold uppercase tracking-wide text-ink-800">MB-Gold</div>
                  <p className="text-sm text-ink-600">Luksuzni nakit, pažljivo izrađen. Kontaktirajte nas za posebne narudžbine.</p>
                </div>

                <div>
                  <div className="mb-3 text-sm font-semibold uppercase tracking-wide text-ink-800">Brzi linkovi</div>
                  <ul className="space-y-2 text-sm text-ink-600">
                    <li><a href="/catalog" className="hover:underline">Katalog</a></li>
                    <li><a href="/cart" className="hover:underline">Korpa</a></li>
                    <li><a href="/ai-try-on" className="hover:underline">AI Try-On</a></li>
                  </ul>
                </div>

                <div>
                  <div className="mb-3 text-sm font-semibold uppercase tracking-wide text-ink-800">Prijavite se</div>
                  <p className="text-sm text-ink-600">Primajte novosti i promotivne ponude.</p>
                  <div className="mt-3 flex gap-2">
                    <input aria-label="Email" placeholder="Vaš email" className="w-full rounded-2xl border border-ink-200 bg-white/90 px-4 py-2 text-sm text-ink-900" />
                    <button className="rounded-2xl bg-ink-900 px-4 py-2 text-sm font-semibold text-white">Prijavi</button>
                  </div>
                </div>
              </div>

              <div className="mt-8 border-t border-white/50 pt-6 text-sm text-ink-500 flex flex-col items-center justify-between gap-4 md:flex-row">
                <div>© {new Date().getFullYear()} MB-Gold. Sva prava zadržana.</div>
                <div className="flex items-center gap-4">
                  <a href="#" className="text-ink-600 hover:text-ink-900">Privacy</a>
                  <a href="#" className="text-ink-600 hover:text-ink-900">Terms</a>
                </div>
              </div>
            </div>
          </footer>
        </Providers>
      </body>
    </html>
  );
}

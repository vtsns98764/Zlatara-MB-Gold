'use client';

import CartItem from '@/components/CartItem';
import { useCart } from '@/hooks/useCart';
import Link from 'next/link';

export default function CartPage() {
  const { data, isLoading } = useCart();

  const items = data?.items ?? [];

  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-10 lg:py-16">
      <h1 className="text-5xl font-black tracking-tight text-ink-900 sm:text-6xl">Vaša Korpa</h1>

      <div className="mt-12 grid gap-12 lg:grid-cols-3">
        <div className="lg:col-span-2 space-y-4">
          {isLoading ? (
            <p>Učitavanje...</p>
          ) : items.length === 0 ? (
            <div className="rounded-2xl border border-ink-200 bg-white p-6 text-center">
              <p className="text-ink-600">Korpa je prazna</p>
              <div className="mt-6">
                <Link href="/catalog" className="inline-flex items-center justify-center rounded-full bg-ink-900 px-6 py-3 text-sm font-semibold text-white transition hover:bg-ink-800">Nastavite kupovinu</Link>
              </div>
            </div>
          ) : (
            <div className="rounded-2xl border border-ink-200 bg-white p-6 space-y-4">
              {items.map((it) => (
                <CartItem key={it.id} item={it} />
              ))}
            </div>
          )}
        </div>

        <div className="rounded-2xl border border-ink-200 bg-ink-50 p-6">
          <h2 className="text-lg font-semibold text-ink-900">Sažetak</h2>
          <div className="mt-6 space-y-4 border-t border-ink-200 pt-4">
            <div className="flex justify-between text-sm">
              <span className="text-ink-700">Ukupno:</span>
              <span className="font-semibold text-ink-900">{data?.totalAmount.amount?.toLocaleString() ?? 0} {data?.totalAmount.currency ?? 'RSD'}</span>
            </div>
            <p className="text-sm text-ink-600">PDV i troškovi isporuke obračunavaju se prilikom finalizacije narudžbine.</p>
            <button className="w-full rounded-lg bg-ink-900 py-3 font-semibold text-white transition hover:bg-ink-800">Idi na plaćanje</button>
          </div>
        </div>
      </div>
    </main>
  );
}

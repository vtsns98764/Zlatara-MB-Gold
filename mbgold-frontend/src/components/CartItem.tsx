'use client';

import { CartItem as CartItemType } from '@/types/cart';
import { useCart } from '@/hooks/useCart';

export default function CartItem({ item }: { item: CartItemType }) {
  const { updateCartItem, removeFromCart } = useCart();

  const inc = () => updateCartItem.mutate({ itemId: item.id, quantity: item.quantity + 1 });
  const dec = () => updateCartItem.mutate({ itemId: item.id, quantity: Math.max(1, item.quantity - 1) });
  const remove = () => removeFromCart.mutate(item.id);

  return (
    <div className="flex flex-col gap-4 rounded-3xl border border-ink-200 bg-white p-4 shadow-sm sm:flex-row sm:items-center">
      <div className="h-24 w-24 rounded-2xl bg-[radial-gradient(circle_at_top,rgba(217,155,4,0.25),transparent_40%),linear-gradient(135deg,#fff7e8,#f0e2c8)] sm:h-28 sm:w-28" />
      <div className="flex-1">
        <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
          <div>
            <h4 className="text-base font-semibold text-ink-900">{item.productName}</h4>
            <p className="text-sm text-ink-600">Stavka u korpi</p>
          </div>
          <div className="text-sm font-semibold text-ink-900">{item.unitPrice.amount.toLocaleString()} {item.unitPrice.currency}</div>
        </div>

        <div className="mt-2 text-sm text-ink-700">Ukupno: {item.totalPrice.amount.toLocaleString()} {item.totalPrice.currency}</div>

        <div className="mt-4 flex flex-wrap items-center gap-3">
          <button type="button" onClick={dec} className="inline-flex h-10 w-10 items-center justify-center rounded-full border border-ink-200 bg-white text-lg font-semibold text-ink-900 transition hover:bg-ink-50">−</button>
          <span className="min-w-10 rounded-full bg-ink-50 px-4 py-2 text-center text-sm font-semibold text-ink-900">{item.quantity}</span>
          <button type="button" onClick={inc} className="inline-flex h-10 w-10 items-center justify-center rounded-full border border-ink-200 bg-white text-lg font-semibold text-ink-900 transition hover:bg-ink-50">+</button>
          <button type="button" onClick={remove} className="ml-auto text-sm font-semibold text-red-600 transition hover:text-red-700">Ukloni</button>
        </div>
      </div>
    </div>
  );
}

'use client';

import Image from 'next/image';
import Link from 'next/link';
import { cartService } from '@/services/cartService';
import { Product } from '@/types/product';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';

export default function ProductCard({ product }: { product: Product }) {
  const handleAdd = async () => {
    try {
      await cartService.addToCart({ productId: product.id, quantity: 1 });
    } catch (error) {
      console.error('Add to cart failed', error);
    }
  };

  return (
    <Card className="flex h-full flex-col overflow-hidden p-0">
      <div className="relative aspect-[4/3] overflow-hidden bg-gradient-to-br from-gold-100 via-white to-ink-100">
        {product.images?.[0] ? (
          <Image src={product.images[0]} alt={product.name} fill className="object-cover" />
        ) : (
          <div className="h-full w-full bg-[radial-gradient(circle_at_top,rgba(217,155,4,0.25),transparent_40%),linear-gradient(135deg,#fff7e8,#f0e2c8)]" />
        )}
      </div>

      <div className="flex flex-1 flex-col gap-4 p-5">
        <div>
          <div className="text-xs font-semibold uppercase tracking-[0.22em] text-ink-500">{product.category}</div>
          <h3 className="mt-2 text-lg font-semibold text-ink-900">{product.name}</h3>
          <p className="mt-2 line-clamp-2 text-sm leading-6 text-ink-600">{product.description}</p>
        </div>

        <div className="flex items-center justify-between text-xs font-semibold uppercase tracking-[0.18em] text-ink-500">
          <span>{product.material}</span>
          <span className={product.status === 'Available' ? 'text-emerald-700' : 'text-rose-700'}>{product.status}</span>
        </div>

        <div className="mt-auto flex items-end justify-between gap-3">
          <div>
            <div className="text-base font-semibold text-ink-900">
              {product.price.amount.toLocaleString()} {product.price.currency}
            </div>
            <div className="text-xs uppercase tracking-[0.18em] text-ink-500">Na stanju: {product.stockQuantity}</div>
          </div>
          <Link href={`/catalog/${product.id}`} className="text-sm font-semibold text-gold-700 transition hover:text-gold-800">
            Detalji
          </Link>
        </div>

        <Button type="button" onClick={handleAdd} variant="primary" className="w-full rounded-2xl" disabled={product.status !== 'Available'}>
          {product.status === 'Available' ? 'Dodaj u korpu' : 'Nije dostupno'}
        </Button>
      </div>
    </Card>
  );
}

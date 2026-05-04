import Link from 'next/link';
import { Card } from '@/components/ui/Card';

export type ProductCardProps = {
  id: string;
  name: string;
  description: string;
  priceLabel: string;
  imageUrl?: string;
};

export function ProductCard({ id, name, description, priceLabel, imageUrl }: ProductCardProps) {
  return (
    <Card className="flex h-full flex-col overflow-hidden p-0">
      <div className="aspect-[4/3] bg-gradient-to-br from-gold-100 via-white to-ink-100">
        {imageUrl ? (
          <img src={imageUrl} alt={name} className="h-full w-full object-cover" />
        ) : null}
      </div>
      <div className="flex flex-1 flex-col gap-3 p-5">
        <div>
          <h3 className="text-lg font-semibold text-ink-900">{name}</h3>
          <p className="mt-2 text-sm leading-6 text-ink-600">{description}</p>
        </div>
        <div className="mt-auto flex items-center justify-between gap-3">
          <span className="text-base font-semibold text-ink-900">{priceLabel}</span>
          <Link href={`/catalog/${id}`} className="text-sm font-semibold text-gold-600 transition hover:text-gold-700">
            Detalji
          </Link>
        </div>
      </div>
    </Card>
  );
}

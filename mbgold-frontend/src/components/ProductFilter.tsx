'use client';

import { Input } from '@/components/ui/Input';
import { Material } from '@/types/product';

const materialLabels: Record<string, string> = {
  [Material.Gold]: 'Zlato',
  [Material.Silver]: 'Srebro',
  [Material.Platinum]: 'Platina'
};

export default function ProductFilter({
  search,
  category,
  categories,
  minPrice,
  maxPrice,
  material,
  onChange
}: {
  search: string;
  category: string;
  categories: { id: string; name: string }[];
  minPrice: string;
  maxPrice: string;
  material: string;
  onChange: (patch: Partial<{ search: string; category: string; minPrice: string; maxPrice: string; material: string }>) => void;
}) {
  return (
    <div className="mt-10 grid gap-4 rounded-3xl border border-white/70 bg-white/70 p-5 shadow-luxe backdrop-blur md:grid-cols-2 xl:grid-cols-5">
      <Input value={search} onChange={(event) => onChange({ search: event.target.value })} placeholder="Pretraga proizvoda..." />
      <select value={category} onChange={(event) => onChange({ category: event.target.value })} className="w-full rounded-2xl border border-ink-200 bg-white/90 px-4 py-3 text-sm text-ink-900 shadow-sm outline-none transition focus:border-gold-400 focus:ring-2 focus:ring-gold-200">
        <option value="">Sve kategorije</option>
        {categories.map((c) => (
          <option key={c.id} value={c.id}>{c.name}</option>
        ))}
      </select>
      <Input value={minPrice} onChange={(event) => onChange({ minPrice: event.target.value })} type="number" min="0" placeholder="Min cena" />
      <Input value={maxPrice} onChange={(event) => onChange({ maxPrice: event.target.value })} type="number" min="0" placeholder="Max cena" />
      <div className="flex gap-3">
        <select value={material} onChange={(event) => onChange({ material: event.target.value })} className="w-full rounded-2xl border border-ink-200 bg-white/90 px-4 py-3 text-sm text-ink-900 shadow-sm outline-none transition focus:border-gold-400 focus:ring-2 focus:ring-gold-200">
          <option value="">Svi materijali</option>
          {Object.values(Material).map((value) => (
            <option key={value} value={value}>{materialLabels[value] ?? value}</option>
          ))}
        </select>
        <button type="button" onClick={() => onChange({ search: '', category: '', minPrice: '', maxPrice: '', material: '' })} className="rounded-2xl bg-ink-900 px-4 py-3 text-sm font-semibold text-white transition hover:bg-ink-800">
          Reset
        </button>
      </div>
    </div>
  );
}

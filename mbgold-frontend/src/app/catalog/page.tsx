'use client';

import { useEffect, useMemo } from 'react';
import { usePathname, useRouter, useSearchParams } from 'next/navigation';
import { useProducts } from '@/hooks/useProducts';
import ProductFilter from '@/components/ProductFilter';
import ProductGrid from '@/components/ProductGrid';
import { Button } from '@/components/ui/Button';
import { Material } from '@/types/product';

function toNumber(value: string | null) {
  const parsed = value ? Number(value) : undefined;
  return parsed && Number.isFinite(parsed) ? parsed : undefined;
}

function toMaterial(value: string): Material | undefined {
  return Object.values(Material).includes(value as Material) ? (value as Material) : undefined;
}

export default function CatalogPage() {
  const router = useRouter();
  const pathname = usePathname();
  const searchParams = useSearchParams();

  const params = useMemo(() => ({
    search: searchParams.get('search') ?? '',
    category: searchParams.get('category') ?? '',
    minPrice: searchParams.get('minPrice') ?? '',
    maxPrice: searchParams.get('maxPrice') ?? '',
    material: searchParams.get('material') ?? '',
    page: Number(searchParams.get('page') ?? '1'),
    pageSize: Number(searchParams.get('pageSize') ?? '24')
  }), [searchParams]);

  const { data, isLoading } = useProducts({
    search: params.search || undefined,
    category: params.category || undefined,
    minPrice: toNumber(params.minPrice),
    maxPrice: toNumber(params.maxPrice),
    material: toMaterial(params.material),
    page: params.page,
    pageSize: params.pageSize
  });

  const totalCount = data?.totalCount ?? 0;
  const totalPages = Math.max(1, Math.ceil(totalCount / params.pageSize));

  const categories = useMemo(() => {
    const fallbackNames: Record<string, string> = {
      '11111111-1111-1111-1111-111111111111': 'Prstenje',
      '22222222-2222-2222-2222-222222222222': 'Ogrlice',
      '33333333-3333-3333-3333-333333333333': 'Narukvice'
    };

    const items = data?.items ?? [];
    const map = new Map<string, string>();
    items.forEach((p) => {
      const id = p.categoryId ?? '';
      const name = p.category ?? '';
      if (id) map.set(id, (name || fallbackNames[id]) ?? id);
      else if (name && !Array.from(map.values()).includes(name)) map.set(name, name);
    });
    return Array.from(map.entries()).map(([id, name]) => ({ id, name }));
  }, [data]);

  useEffect(() => {
    if (params.page > totalPages) {
      const nextParams = new URLSearchParams(searchParams.toString());
      nextParams.set('page', String(totalPages));
      router.replace(`${pathname}?${nextParams.toString()}`);
    }
  }, [params.page, pathname, router, searchParams, totalPages]);

  const updateParams = (patch: Partial<typeof params>) => {
    const nextParams = new URLSearchParams(searchParams.toString());

    Object.entries(patch).forEach(([key, value]) => {
      if (value === '' || value === undefined || value === null) {
        nextParams.delete(key);
        return;
      }

      nextParams.set(key, String(value));
    });

    nextParams.set('page', String(patch.page ?? params.page));
    nextParams.set('pageSize', String(patch.pageSize ?? params.pageSize));

    router.replace(`${pathname}?${nextParams.toString()}`);
  };

  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-10 lg:py-16">
      <div>
        <h1 className="text-5xl font-black tracking-tight text-ink-900 sm:text-6xl">Katalog Nakita</h1>
        <p className="mt-6 max-w-3xl text-lg leading-8 text-ink-700">Pregledajte našu kolekciju luksuznog nakita i suzite izbor pretragom, cenom, kategorijom i materijalom.</p>

        <ProductFilter
          search={params.search}
          category={params.category}
          categories={categories}
          minPrice={params.minPrice}
          maxPrice={params.maxPrice}
          material={params.material}
          onChange={(patch) => updateParams({ ...patch, page: 1 })}
        />

        <div className="mt-8 flex items-center justify-between gap-4 text-sm text-ink-600">
          <div>Prikazano {data?.items?.length ?? 0} od {totalCount} proizvoda</div>
          <div>Strana {params.page} od {totalPages}</div>
        </div>

        <div className="mt-8">
          <ProductGrid products={data?.items ?? []} isLoading={isLoading} />
        </div>

        <div className="mt-10 flex items-center justify-between gap-4">
          <Button variant="secondary" disabled={params.page <= 1 || isLoading} onClick={() => updateParams({ page: Math.max(1, params.page - 1) })}>
            Prethodna
          </Button>
          <Button variant="secondary" disabled={params.page >= totalPages || isLoading} onClick={() => updateParams({ page: Math.min(totalPages, params.page + 1) })}>
            Sledeća
          </Button>
        </div>
      </div>
    </main>
  );
}

import { ProductCard, type ProductCardProps } from '@/components/ProductCard';

type ProductGridProps = {
  products: ProductCardProps[];
};

export function ProductGrid({ products }: ProductGridProps) {
  return (
    <div className="grid gap-6 sm:grid-cols-2 xl:grid-cols-3">
      {products.map((product) => (
        <ProductCard key={product.id} {...product} />
      ))}
    </div>
  );
}

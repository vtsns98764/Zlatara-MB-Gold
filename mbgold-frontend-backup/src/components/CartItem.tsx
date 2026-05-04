export type CartItemProps = {
  name: string;
  quantity: number;
  priceLabel: string;
};

export function CartItem({ name, quantity, priceLabel }: CartItemProps) {
  return (
    <div className="flex items-center justify-between rounded-2xl border border-ink-200 bg-white/80 px-4 py-3">
      <div>
        <div className="font-semibold text-ink-900">{name}</div>
        <div className="text-sm text-ink-600">Količina: {quantity}</div>
      </div>
      <div className="font-semibold text-ink-900">{priceLabel}</div>
    </div>
  );
}

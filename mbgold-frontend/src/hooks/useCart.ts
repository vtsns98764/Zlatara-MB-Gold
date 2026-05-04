'use client';

import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { cartService } from '@/services/cartService';

export function useCart() {
  const qc = useQueryClient();

  const query = useQuery({
    queryKey: ['cart'],
    queryFn: () => cartService.getCart(),
    staleTime: 1000 * 60 * 2
  });

  const addMutation = useMutation({
    mutationFn: (vars: { productId: string; quantity: number }) => cartService.addToCart({ productId: vars.productId, quantity: vars.quantity }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['cart'] })
  });

  const updateMutation = useMutation({
    mutationFn: ({ itemId, quantity }: { itemId: string; quantity: number }) => cartService.updateCartItem(itemId, quantity),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['cart'] })
  });

  const removeMutation = useMutation({
    mutationFn: (itemId: string) => cartService.removeFromCart(itemId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['cart'] })
  });

  return {
    ...query,
    addToCart: addMutation,
    updateCartItem: updateMutation,
    removeFromCart: removeMutation
  };
}

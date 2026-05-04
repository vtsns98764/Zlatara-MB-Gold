import api from './api';
import { Cart, AddToCartRequest, UpdateCartItemRequest } from '@/types/cart';

const CART_STORAGE_KEY = 'mbgold-cart-id';

function getStoredCartId() {
  if (typeof window === 'undefined') {
    return undefined;
  }

  return window.localStorage.getItem(CART_STORAGE_KEY) ?? undefined;
}

function setStoredCartId(cartId: string) {
  if (typeof window === 'undefined') {
    return;
  }

  window.localStorage.setItem(CART_STORAGE_KEY, cartId);
}

function emptyCart(): Cart {
  return {
    id: getStoredCartId() ?? '',
    items: [],
    totalAmount: { amount: 0, currency: 'RSD' },
    createdAt: new Date().toISOString()
  };
}

export const cartService = {
  /**
   * Preuzmi korpu po ID-u
   */
  async getCart(cartId?: string): Promise<Cart> {
    try {
      const resolvedCartId = cartId ?? getStoredCartId();

      if (!resolvedCartId) {
        return emptyCart();
      }

      const url = `/cart/${resolvedCartId}`;
      const response = await api.get<Cart>(url);
      return response.data?.data ?? response.data;
    } catch (error) {
      console.error('Error fetching cart:', error);
      return emptyCart();
    }
  },

  /**
   * Dodaj proizvod u korpu
   */
  async addToCart(request: AddToCartRequest): Promise<void> {
    try {
      const cartId = request.cartId ?? getStoredCartId() ?? crypto.randomUUID();
      const response = await api.post('/cart/items', { ...request, cartId });
      setStoredCartId(cartId);

      const responseCartId = response.data?.data?.cartId ?? cartId;
      setStoredCartId(responseCartId);
    } catch (error) {
      console.error('Error adding to cart:', error);
      throw error;
    }
  },

  /**
   * Ažuriraj količinu stavke u korpi
   */
  async updateCartItem(itemId: string, quantity: number): Promise<void> {
    try {
      const request: UpdateCartItemRequest = { itemId, quantity };
      await api.put(`/cart/items/${itemId}`, request);
    } catch (error) {
      console.error(`Error updating cart item ${itemId}:`, error);
      throw error;
    }
  },

  /**
   * Ukloni stavku iz korpe
   */
  async removeFromCart(itemId: string): Promise<void> {
    try {
      await api.delete(`/cart/items/${itemId}`);
    } catch (error) {
      console.error(`Error removing from cart (${itemId}):`, error);
      throw error;
    }
  }
};

export default cartService;

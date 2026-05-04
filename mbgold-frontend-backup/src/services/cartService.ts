import api from './api';
import { Cart, AddToCartRequest, UpdateCartItemRequest } from '@/types/cart';

export const cartService = {
  /**
   * Preuzmi korpu po ID-u
   */
  async getCart(cartId?: string): Promise<Cart> {
    try {
      const url = cartId ? `/cart/${cartId}` : '/cart';
      const response = await api.get<Cart>(url);
      return response.data;
    } catch (error) {
      console.error('Error fetching cart:', error);
      throw error;
    }
  },

  /**
   * Dodaj proizvod u korpu
   */
  async addToCart(request: AddToCartRequest): Promise<void> {
    try {
      await api.post('/cart/items', request);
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

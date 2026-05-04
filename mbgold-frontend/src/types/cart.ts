import { Money } from './product';

// CartItem sa detalјима о производу
export interface CartItem {
  id: string;
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: Money;
  totalPrice: Money; // calculated: unitPrice.amount * quantity
}

// Korpa (Cart)
export interface Cart {
  id: string;
  items: CartItem[];
  totalAmount: Money;
  createdAt: string;
  updatedAt?: string;
}

// Request za dodavanje u korpu
export interface AddToCartRequest {
  cartId?: string;
  productId: string;
  quantity: number;
}

// Request za ažuriranje stavke u korpi
export interface UpdateCartItemRequest {
  itemId: string;
  quantity: number;
}

// Request za uklanjanje stavke iz korpe
export interface RemoveFromCartRequest {
  itemId: string;
}

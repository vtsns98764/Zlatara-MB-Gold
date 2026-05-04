// Enum za materijal
export enum Material {
  Gold = 'Gold',
  Silver = 'Silver',
  Platinum = 'Platinum'
}

// Enum za status proizvoda
export enum ProductStatus {
  Available = 'Available',
  OutOfStock = 'OutOfStock',
  Discontinued = 'Discontinued'
}

// Value Object za novac
export interface Money {
  amount: number;
  currency: string;
}

// Glavni Product interfejs
export interface Product {
  id: string;
  name: string;
  description: string;
  price: Money;
  material: Material;
  category: string;
  categoryId?: string;
  images: string[];
  status: ProductStatus;
  stockQuantity: number;
  createdAt: string;
  updatedAt?: string;
}

// Detaljniji Product za single view
export interface ProductDetail extends Product {}

// DTO za response sa listom proizvoda
export interface GetProductsResponse {
  items: Product[];
  totalCount: number;
  page: number;
  pageSize: number;
}

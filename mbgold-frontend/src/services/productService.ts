import api from './api';
import { Product, GetProductsResponse, Material } from '@/types/product';

export interface GetProductsParams {
  search?: string;
  category?: string;
  minPrice?: number;
  maxPrice?: number;
  material?: Material;
  page?: number;
  pageSize?: number;
}

export const productService = {
  /**
   * Preuzmi sve proizvode sa mogućnošću filtriranja i paginacije
   */
  async getProducts(params?: GetProductsParams): Promise<GetProductsResponse> {
    try {
      const response = await api.get<GetProductsResponse>('/products', { params });
      return response.data?.data ?? response.data;
    } catch (error) {
      console.error('Error fetching products:', error);
      throw error;
    }
  },

  /**
   * Preuzmi jedan proizvod po ID-u
   */
  async getProduct(id: string): Promise<Product> {
    try {
      const response = await api.get<Product>(`/products/${id}`);
      return response.data?.data ?? response.data;
    } catch (error) {
      console.error(`Error fetching product ${id}:`, error);
      throw error;
    }
  }
};

export default productService;

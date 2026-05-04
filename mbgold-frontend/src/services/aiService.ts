import api from './api';
import { AiGeneration, GenerateAiRequest, GenerateAiResponse } from '@/types/ai';

export const aiService = {
  /**
   * Generiši AI sliku sa kombinovanjem korisnikove slike i slike nakita
   */
  async generateAiImage(request: GenerateAiRequest): Promise<GenerateAiResponse> {
    try {
      const response = await api.post<GenerateAiResponse>('/ai/generate', request);
      return response.data?.data ?? response.data;
    } catch (error) {
      console.error('Error generating AI image:', error);
      throw error;
    }
  },

  /**
   * Preuzmi sve generirane AI slike
   */
  async getAiGenerations(): Promise<AiGeneration[]> {
    try {
      const response = await api.get<AiGeneration[]>('/ai/generations');
      return response.data?.data ?? response.data;
    } catch (error) {
      console.error('Error fetching AI generations:', error);
      throw error;
    }
  },

  /**
   * Obriši generisanu AI sliku po ID-u
   */
  async deleteAiGeneration(id: string): Promise<void> {
    try {
      await api.delete(`/ai/generations/${id}`);
    } catch (error) {
      console.error(`Error deleting AI generation ${id}:`, error);
      throw error;
    }
  }
};

export default aiService;

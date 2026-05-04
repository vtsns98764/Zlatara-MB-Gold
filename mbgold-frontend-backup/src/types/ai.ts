// AI Generation entitet
export interface AiGeneration {
  id: string;
  userImageUrl: string;
  jewelryImageUrl: string;
  generatedImageUrl: string;
  modelName: string;
  createdAt: string;
}

// Request za generisanje AI slike
export interface GenerateAiRequest {
  userImageUrl: string;
  jewelryImageUrl: string;
  jewelryModel: string;
}

// Response od AI generisanja
export interface GenerateAiResponse {
  generatedImageUrl: string;
  id: string;
}

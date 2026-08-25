export interface DocumentInfo {
  id: string;
  fileName: string;
  uploadedAt: string;
  chunkCount: number;
  canDownload: boolean;
}

export interface SourceDocument {
  id: string;
  fileName: string;
  canDownload: boolean;
}

export interface ChatResponse {
  answer: string;
  sources: SourceDocument[];
}

export interface ChatRequest {
  question: string;
  language: string;
}

export interface UploadResponse {
  document: DocumentInfo;
}

export interface HealthStatus {
  status: string;
  ollamaEndpoint: string;
  chatModel: string;
  embeddingModel: string;
}

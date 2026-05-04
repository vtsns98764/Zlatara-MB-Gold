import axios, { AxiosError, AxiosInstance } from 'axios';

const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5277/api';

const api: AxiosInstance = axios.create({
  baseURL: apiUrl,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Error interceptor
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    // Log error za debugging
    console.error('API Error:', {
      status: error.response?.status,
      data: error.response?.data,
      message: error.message
    });

    // Return error za handle u komponentama
    return Promise.reject(error);
  }
);

export default api;

import axios from 'axios';

const api = axios.create({
    baseURL: 'https://localhost:7293/api', // API Base URL + /api
    timeout: 10000, // 10 seconds timeout
    headers: {
        'Content-Type': 'application/json',
    },
});

export default api;

export const setupInterceptors = () => {

api.interceptors.request.use(
  (config) => {
    console.log(`[REQUEST] ${config.method.toUpperCase()} -> ${config.url}`);
    return config;
  },
  (error) => Promise.reject(error)
);

api.interceptors.response.use(
  (response) => {
    console.log(`[RESPONSE] ${response.config.url}:`, response.data);
    return response;
  },
  (error) => {
    // Якщо сервер повернув помилку (наприклад, 500 або 404)
    if (error.response) {
      console.error(`[API ERROR] Status: ${error.response.status}`);
      console.error(`Message:`, error.response.data);
    } else {
      console.error("[NETWORK ERROR] Server is not responding.");
    }
    return Promise.reject(error);
  }
);
};
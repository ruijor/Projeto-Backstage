import axios from 'axios';

const api = axios.create({
  baseURL: 'https://backstage.diogomarques.dev/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add a request interceptor to include the token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken'); // Retrieve the token
    if (token) {
      config.headers.Authorization = `Bearer ${token}`; // Add token to headers
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Handle unauthorized errors globally
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('authToken'); // Remove token on unauthorized error
      console.error('Unauthorized access. Token has been removed.');
    }
    return Promise.reject(error);
  }
);

export default api;
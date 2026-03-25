import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css'
import App from './App.jsx'
import { BrowserRouter } from 'react-router-dom';
import { setupInterceptors } from './utils/axiosConfig.js';

setupInterceptors(); // Initialize axios interceptors before the app starts

ReactDOM.createRoot(document.getElementById('root')).render(
  <React.StrictMode>
    <BrowserRouter> {/* ROUTER HANDLING */}
      <App />
    </BrowserRouter>
  </React.StrictMode>,
);

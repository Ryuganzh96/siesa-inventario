import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// El proxy envía /api al backend .NET para evitar problemas de CORS en desarrollo.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})

import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  // Environment variables provided by Aspire
  const apiTarget =
    env.VITE_API_BASE_URL_HTTPS ?? process.env.VITE_API_BASE_URL_HTTPS ??
    env.VITE_API_BASE_URL_HTTP ?? process.env.VITE_API_BASE_URL_HTTP;

  return {
    plugins: [react()],
    server: {
      // Route /api/* to the Api backend service
      proxy: {
        '/api': {
          target: apiTarget,
          changeOrigin: true,
          secure: false,
          rewrite: (path) => path.replace(/^\/api/, ''), // /api/circulation -> /circulation
        },
      },
    },
  };
})

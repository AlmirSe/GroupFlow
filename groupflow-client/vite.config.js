import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')

  return {
    plugins: [react()],
    server: {
      port: 5173,
      // in development, every request to /api is forwarded to the
      // ASP.NET API (Subapp 2). This avoids CORS problems while developing.
      proxy: {
        '/api': {
          target: env.VITE_API_PROXY_TARGET || 'http://localhost:5158',
          changeOrigin: true,
          secure: false,
        },
      },
    },
  }
})
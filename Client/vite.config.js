import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), ['VITE_', 'API_', 'HUB_', 'CENTER_'])

  // Fail the build instead of embedding a localhost fallback in a production bundle.
  if (mode === 'production') {
    if (!env.API_BASE_URL && !env.VITE_API_BASE_URL) {
      throw new Error('API_BASE_URL (or VITE_API_BASE_URL) is required for production builds.')
    }
    if (!env.HUB_API_URL && !env.VITE_HUB_URL && !env.VITE_HUB_API_URL) {
      throw new Error('HUB_API_URL (or VITE_HUB_URL / VITE_HUB_API_URL) is required for production builds.')
    }
  }

  return {
    plugins: [
      react(),
      tailwindcss(),
    ],
    envPrefix: ['VITE_', 'API_', 'HUB_', 'CENTER_'],
    cacheDir: process.env.VITE_CACHE_DIR || 'F:/TrackingSystem/Vitest/cache',
    test: {
      environment: 'jsdom',
      setupFiles: './vitest.setup.js',
      css: true,
      exclude: ['**/node_modules/**', '**/dist/**', '**/e2e/**', '**/playwright-report/**', '**/test-results/**'],
      coverage: {
        reportsDirectory: process.env.VITEST_COVERAGE_DIR || 'F:/TrackingSystem/Vitest/coverage',
      },
    },
  }
})
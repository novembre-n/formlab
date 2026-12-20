import { defineConfig } from 'vite'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [tailwindcss()],
  server: {
    proxy: {
      '/api': 'http://localhost:5110',
    },
  },
  build: {
    outDir: '../FormLab.Api/wwwroot',
    emptyOutDir: true,
  },
})

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

const backend = process.env.BACKEND_URL ?? "http://localhost:5080";

export default defineConfig({
  plugins: [react()],
  server: {
    watch: { usePolling: process.env.BACKEND_URL !== undefined },
    port: 5173,
    strictPort: true,
    proxy: {
      "/api": backend,
      "/swagger": backend,
    },
  },
});

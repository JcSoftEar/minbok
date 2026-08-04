import { defineConfig } from "vite";
import uni from "@dcloudio/vite-plugin-uni";

export default defineConfig({
  plugins: [uni()],
  server: {
    host: '0.0.0.0',
    port: 7400,
    proxy: {
      '/api': {
        target: 'http://192.168.31.203:7300',
        changeOrigin: true
      }
    }
  }
});

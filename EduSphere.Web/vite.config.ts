import { defineConfig } from 'vite';
const proxy = { '/api': { target: 'https://localhost:44380', changeOrigin: true, secure: false } };
export default defineConfig({server:{host:'localhost',port:5173,strictPort:true,proxy},preview:{host:'localhost',proxy}});

import { defineConfig } from 'vitest/config';

export default defineConfig({
  resolve: { tsconfigPaths: true },
  test: {
    globals: true,
    root: './',
    include: ['src/**/*.spec.ts'],
    coverage: {
      include: ['src/domain/**/*.ts'],
      exclude: ['**/*.spec.ts'],
      thresholds: { lines: 80, branches: 80 },
    },
  },
});

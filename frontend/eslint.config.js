// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/eslint.config
// 文件名称：eslint.config.js
// 创建时间：2026-05-23
// 创建人：Takt365(Cursor AI)
// 功能描述：ESLint 扁平配置（Vue 3 + TypeScript）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import js from '@eslint/js';
import pluginVue from 'eslint-plugin-vue';
import globals from 'globals';
import tseslint from 'typescript-eslint';
import vueParser from 'vue-eslint-parser';

/** unplugin-auto-import 生成的 eslintrc globals（值为 true） */
const autoImportGlobals = JSON.parse(
  readFileSync(join(dirname(fileURLToPath(import.meta.url)), '.eslintrc-auto-import.json'), 'utf8'),
).globals ?? {};

/**
 * 转成 ESLint 扁平配置的 globals
 * @returns {Record<string, 'writable'>} 可写全局名
 */
function writableAutoImportGlobals() {
  /** @type {Record<string, 'writable'>} */
  const result = {};
  for (const key of Object.keys(autoImportGlobals)) {
    result[key] = 'writable';
  }
  return result;
}

export default tseslint.config(
  {
    ignores: ['dist/**', 'node_modules/**', 'src/auto-imports.d.ts', 'src/components.d.ts'],
  },
  js.configs.recommended,
  ...tseslint.configs.recommended,
  ...pluginVue.configs['flat/essential'],
  {
    files: ['**/*.{js,mjs,cjs,ts,vue}'],
    languageOptions: {
      ecmaVersion: 'latest',
      sourceType: 'module',
      globals: {
        ...globals.browser,
        ...globals.node,
        ...writableAutoImportGlobals(),
      },
      parser: vueParser,
      parserOptions: {
        parser: tseslint.parser,
        extraFileExtensions: ['.vue'],
      },
    },
    rules: {
      'vue/multi-word-component-names': 'off',
      '@typescript-eslint/no-explicit-any': 'off',
      // 与 tsconfig noUnused* 一致：下划线前缀表示有意不读（省略解构、回调占位）
      '@typescript-eslint/no-unused-vars': ['error', {
        argsIgnorePattern: '^_',
        varsIgnorePattern: '^_',
        caughtErrorsIgnorePattern: '^_',
        destructuredArrayIgnorePattern: '^_',
      }],
    },
  }
);

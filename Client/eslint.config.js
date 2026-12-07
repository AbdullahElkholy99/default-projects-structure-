import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import { defineConfig, globalIgnores } from 'eslint/config'

/**
 * Core `no-unused-vars` does not treat JSX tag names as references, so every
 * component/icon imported only for JSX usage was reported as unused.
 * This inline rule reproduces the behaviour of eslint-plugin-react's
 * `jsx-uses-vars` (not installed) without adding a dependency.
 */
const jsxUsesVars = {
  create(context) {
    function markName(nameNode) {
      if (!nameNode) return
      if (nameNode.type === 'JSXIdentifier') {
        context.sourceCode.markVariableAsUsed(nameNode.name, nameNode)
      } else if (nameNode.type === 'JSXMemberExpression') {
        markName(nameNode.object)
      }
    }

    return {
      JSXOpeningElement(node) {
        markName(node.name)
      },
      JSXSelfClosingElement(node) {
        markName(node.name)
      },
    }
  },
}

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{js,jsx}'],
    extends: [
      js.configs.recommended,
      reactHooks.configs['recommended-latest'],
      reactRefresh.configs.vite,
    ],
    plugins: {
      'jsx-uses-vars': { rules: { 'jsx-uses-vars': jsxUsesVars } },
    },
    rules: {
      'jsx-uses-vars/jsx-uses-vars': 'error',
    },
    languageOptions: {
      globals: globals.browser,
      parserOptions: { ecmaFeatures: { jsx: true } },
    },
  },
])

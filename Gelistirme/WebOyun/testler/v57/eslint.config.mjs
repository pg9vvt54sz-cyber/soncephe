import g from 'globals';
export default [{ files: ['**/*.js', '**/*.mjs'], languageOptions: { ecmaVersion: 2024, sourceType: 'module', globals: { ...g.browser, ...g.worker, ...g.serviceworker } }, linterOptions: { reportUnusedDisableDirectives: 'off' }, rules: { 'no-undef': 'error', 'no-const-assign': 'error', 'no-dupe-keys': 'error', 'no-unreachable': 'error' } }];

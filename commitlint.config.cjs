module.exports = {
  extends: ['@commitlint/config-conventional'],
  rules: {
    'type-enum': [
      2,
      'always',
      [
        'feat',
        'fix',
        'docs',
        'style',
        'refactor',
        'perf',
        'test',
        'build',
        'ci',
        'chore',
        'revert'
      ]
    ],
    'scope-enum': [
      1,
      'always',
      [
        'api',
        'application',
        'domain',
        'infrastructure',
        'inventory',
        'products',
        'shopping',
        'catalogs'
      ]
    ]
  }
};
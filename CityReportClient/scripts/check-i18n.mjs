import { readFileSync, readdirSync, statSync } from 'node:fs';
import { join } from 'node:path';

const languages = ['en-US', 'pt-BR', 'es-ES'];

function flatten(object, prefix = '') {
  return Object.entries(object).flatMap(([key, value]) =>
    typeof value === 'object' && value !== null ? flatten(value, `${prefix}${key}.`) : [`${prefix}${key}`]
  );
}

function walk(directory) {
  return readdirSync(directory).flatMap((name) => {
    const path = join(directory, name);
    return statSync(path).isDirectory() ? walk(path) : [path];
  });
}

const keysByLanguage = Object.fromEntries(
  languages.map((language) => [language, new Set(flatten(JSON.parse(readFileSync(`public/i18n/${language}.json`, 'utf8'))))])
);

let failed = false;
const reference = keysByLanguage[languages[0]];

for (const language of languages.slice(1)) {
  for (const key of reference) {
    if (!keysByLanguage[language].has(key)) {
      console.error(`${language} is missing "${key}"`);
      failed = true;
    }
  }
  for (const key of keysByLanguage[language]) {
    if (!reference.has(key)) {
      console.error(`${language} has extra "${key}"`);
      failed = true;
    }
  }
}

const used = new Set();
for (const file of walk('src/app').filter((path) => path.endsWith('.ts') && !path.endsWith('.spec.ts'))) {
  const source = readFileSync(file, 'utf8');
  for (const match of source.matchAll(/'([a-z][A-Za-z]*(?:\.[A-Za-z]+)+)'\s*\|\s*translate/g)) {
    used.add(match[1]);
  }
  for (const match of source.matchAll(/instant\(\s*'([a-z][A-Za-z]*(?:\.[A-Za-z]+)+)'/g)) {
    used.add(match[1]);
  }
}

for (const key of used) {
  if (!reference.has(key)) {
    console.error(`used but not defined: "${key}"`);
    failed = true;
  }
}

if (failed) {
  process.exit(1);
}

console.log(`i18n OK: ${reference.size} keys in ${languages.length} languages, ${used.size} used keys verified`);

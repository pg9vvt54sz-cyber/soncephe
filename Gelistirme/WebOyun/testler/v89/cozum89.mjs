// node'da 'three' adını web/lib'e çevirir: node --import ./cozum89.mjs …
import { registerHooks } from 'node:module'; const L = new URL('../../../../web/lib/', import.meta.url).href;
globalThis.document ??= { createElement: () => ({ getContext: () => new Proxy({}, { get: () => () => ({ addColorStop() { }, data: [] }) }) }) };
registerHooks({ resolve(s, c, n) { if (s === 'three') return n(L + 'three.module.js', c); if (s.startsWith('three/addons/')) return n(L + 'x/' + s.slice(13), c); return n(s, c); } });

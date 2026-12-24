// ortak: canakkale verisini aç (kaynak dosyalarla)
import { readFileSync } from 'fs';
import { siperAc } from '../P/siper52.js';
const P = new URL('../P/veri/', import.meta.url).pathname;
export const J = JSON.parse(readFileSync(P + 'canakkale.json', 'utf8')), buf = readFileSync(P + 'canakkale.bin');
const { W, N } = J, Y = W / 2, B = W / (N - 1), H = new Int16Array(N * N), kis = (v, a, b) => v < a ? a : v > b ? b : v;
for (let j = 0, k = 0; j < N; j++) for (let i = 0, p = 0; i < N; i++, k++) { p = (p + (buf[k] | buf[N * N + k] << 8)) << 16 >> 16; H[k] = p; }
export const al = (x, z) => { const u = kis((x + Y) / B, 0, N - 1.001), v = kis((z + Y) / B, 0, N - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * N + i; return (a + b <= 1 ? H[k] + (H[k + 1] - H[k]) * a + (H[k + N] - H[k]) * b : H[k + N + 1] + (H[k + N] - H[k + N + 1]) * (1 - a) + (H[k + 1] - H[k + N + 1]) * (1 - b)) / 64; };
export const ac = () => siperAc(J, al);

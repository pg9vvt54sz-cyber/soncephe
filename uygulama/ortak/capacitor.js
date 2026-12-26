// SON CEPHE – Android ve iPhone kalıcı klasör bağdaştırıcısı. Dosyalar Capacitor Filesystem ile uygulamanın kendi klasörüne yazılır (tarayıcı önbelleği değildir, sistem silmez).
// İnen dosyayı sayfaya kabuk verir: Android KaynakYolu.java, iPhone KaynakYolu.swift; ikisi de soncephe/rota.json dosyasını okur.
import { Guncelleyici, tabanAl } from './guncelle.js';
const KOK = 'soncephe/', F = (m, o) => window.Capacitor.nativePromise('Filesystem', m, { directory: 'LIBRARY', ...o });
const b64 = u => { let s = ''; for (let i = 0; i < u.length; i += 32768) s += String.fromCharCode.apply(null, u.subarray(i, i + 32768)); return btoa(s); }, coz = t => { const s = atob(t.replace(/\s/g, '')), u = new Uint8Array(s.length); for (let i = 0; i < s.length; i++) u[i] = s.charCodeAt(i); return u; };
export async function ozetle(u8) { if (globalThis.crypto?.subtle) { const h = new Uint8Array(await crypto.subtle.digest('SHA-256', u8)); return Array.from(h, b => b.toString(16).padStart(2, '0')).join(''); } return sha256(u8); }
// Şifreleme arayüzü olmayan eski WebView'ler için
export function sha256(m) {
  const K = sha256.K ||= (() => { const k = [], h = []; let n = 2; const f = x => ((x - Math.floor(x)) * 4294967296) | 0; while (k.length < 64) { let a = true; for (let i = 2; i * i <= n; i++) if (n % i === 0) { a = false; break; } if (a) { if (h.length < 8) h.push(f(Math.sqrt(n))); k.push(f(Math.cbrt(n))); } n++; } return { k, h }; })();
  const H = K.h.slice(), n = m.length, t = ((n + 72) >> 6) << 6, son = new Uint8Array(t - (n & ~63)), tam = n & ~63; son.set(m.subarray(tam)); son[n - tam] = 128; const dv = new DataView(son.buffer); dv.setUint32(son.length - 8, Math.floor(n / 536870912)); dv.setUint32(son.length - 4, (n << 3) >>> 0); const w = new Int32Array(64);
  for (let o = 0; o < t; o += 64) { const v = o < tam ? m : son, q = o < tam ? o : o - tam; for (let i = 0; i < 16; i++) w[i] = v[q + i * 4] << 24 | v[q + i * 4 + 1] << 16 | v[q + i * 4 + 2] << 8 | v[q + i * 4 + 3];
    for (let i = 16; i < 64; i++) { const x = w[i - 15], y = w[i - 2]; w[i] = (w[i - 16] + ((x >>> 7 | x << 25) ^ (x >>> 18 | x << 14) ^ x >>> 3) + w[i - 7] + ((y >>> 17 | y << 15) ^ (y >>> 19 | y << 13) ^ y >>> 10)) | 0; }
    let [a, b, c, d, e, f, g, h] = H; for (let i = 0; i < 64; i++) { const x = (h + ((e >>> 6 | e << 26) ^ (e >>> 11 | e << 21) ^ (e >>> 25 | e << 7)) + (e & f ^ ~e & g) + K.k[i] + w[i]) | 0, y = (((a >>> 2 | a << 30) ^ (a >>> 13 | a << 19) ^ (a >>> 22 | a << 10)) + (a & b ^ a & c ^ b & c)) | 0; h = g; g = f; f = e; e = (d + x) | 0; d = c; c = b; b = a; a = (x + y) | 0; }
    [a, b, c, d, e, f, g, h].forEach((x, i) => { H[i] = (H[i] + x) | 0; }); }
  return H.map(x => (x >>> 0).toString(16).padStart(8, '0')).join(''); }
export const depo = {
  async oku(ad) { try { return (await F('readFile', { path: KOK + ad, encoding: 'utf8' })).data; } catch { return (await F('readFile', { path: KOK + ad + '.yeni', encoding: 'utf8' })).data; } }, // yer değiştirme yarıda kaldıysa yeni kopya tamdır
  async yaz(ad, metin) { const p = KOK + ad; await F('writeFile', { path: p + '.yeni', data: metin, encoding: 'utf8', recursive: true }); await F('rename', { from: p + '.yeni', to: p, toDirectory: 'LIBRARY' }); },
  async boy(ad) { try { return +(await F('stat', { path: KOK + ad })).size; } catch { return -1; } },
  async ozet(ad) { return ozetle(coz((await F('readFile', { path: KOK + ad })).data)); },
  ekle: (ad, u8, bastan) => F(bastan ? 'writeFile' : 'appendFile', { path: KOK + ad, data: b64(u8), recursive: true }),
  async tasi(a, b) { try { await F('mkdir', { path: KOK + b.replace(/\/[^/]*$/, ''), recursive: true }); } catch {} await F('rename', { from: KOK + a, to: KOK + b, toDirectory: 'LIBRARY' }); },
  async sil(ad) { try { await F('deleteFile', { path: KOK + ad }); } catch {} },
  async liste(k) { try { return (await F('readdir', { path: KOK + k })).files.map(f => f.name || f); } catch { return []; } },
  paketOku: async () => (await fetch('/oyun/paket.json')).json(), paketVar: async () => true }; // APK ve IPA içeriğini işletim sistemi imzayla korur
// ---- uygulamanın ayarı (acilis/ayar.json: hazirla.sh yazar) ve sunucu adresi
// Adres sırası: oyuncunun yazdığı → imzalı listeyle gelen (sunucu taşındıysa) → uygulamaya gömülü olan → yedekler. Birden çok adres varsa hepsine aynı anda sorulur, sıradaki ilk yanıt veren seçilir.
const sakla = { al: k => { try { return localStorage.getItem(k); } catch { return null; } }, koy: (k, v) => { try { localStorage.setItem(k, v); } catch {} } }, uygun = a => typeof a === 'string' && !!tabanAl(a);
export async function sunucuSec(L, { getir = (u, o) => fetch(u, o), sure = 4000, oncelik = 1500 } = {}) {
  L = [...new Set(L.filter(uygun))]; if (L.length < 2) return L[0] || ''; const ac = new AbortController(), S = L.map(() => 0), z = setTimeout(() => ac.abort(), sure);
  return new Promise(r => { let bekle = 0; const bak = son => { for (let i = 0; i < L.length; i++) { if (S[i] > 0) return bitir(L[i]); if (!S[i] && !son) break; } if (S.every(x => x < 0)) return bitir(L[0]); if (!bekle && S.some(x => x > 0)) bekle = setTimeout(() => bak(true), oncelik); }, bitir = a => { clearTimeout(z); clearTimeout(bekle); r(a); };
    L.forEach((a, i) => getir(tabanAl(a) + 'api/durum', { cache: 'no-store', credentials: 'omit', redirect: 'error', signal: ac.signal }).then(async q => { S[i] = q.ok && (await q.json()).ok === true ? 1 : -1; }).catch(() => { S[i] = -1; }).then(() => bak(false))); });
}
let ayarS = null;
export const ayarAl = () => ayarS ||= (async () => { let a = {}, L = []; try { a = await (await fetch('/acilis/ayar.json')).json(); } catch {} try { L = JSON.parse(sakla.al('sc_liste')) || []; } catch {}
  let secili = null; try { secili = sessionStorage.getItem('sc_secili'); } catch {} if (location.pathname.startsWith('/o/') && secili) a.sunucu = secili; /* oyun sayfası: açılışta seçilmiş adres */ else { a.sunucu = await sunucuSec([sakla.al('sc_sunucu'), ...(Array.isArray(L) ? L : []), a.sunucu, ...(a.yedek || [])]); try { sessionStorage.setItem('sc_secili', a.sunucu); } catch {} } return a; })();
export const listeSakla = L => { if (Array.isArray(L) && L.length && L.every(uygun)) sakla.koy('sc_liste', JSON.stringify(L)); };
export async function kur() { const { sunucu = '', anahtar = '' } = await ayarAl(); return new Guncelleyici({ D: depo, getir: (u, o) => fetch(u, o), sunucu, anahtar, ozetle, gunluk: m => console.log('[güncelleme]', m) }); }
// Kabuk /o/<sürüm>/ yolunu tanıyor mu (tanımıyorsa uygulamanın içindeki sürüm güncellemesiz açılır)
export async function yolVar() { if (!window.Capacitor?.nativePromise) return false; try { const r = await fetch('/o/0/config.js'); return r.ok && (await r.text()).includes('SC_CONFIG'); } catch { return false; } }

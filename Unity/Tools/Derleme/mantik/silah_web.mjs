// Web oyununun gerçek kodunu tarayıcıda çalıştırıp SilahTesti.cs'nin karşılaştıracağı değerleri yazar: kutu50 KUTU_HAR, motorses, desen kodu, durbun hat, arac/tank52 sallanma.
// Kullanım: node silah_web.mjs <çıktı.json>   (web 150.0-1; ortam değişkenleri Tools/Aktarim ile aynı)
import fs from 'node:fs';
import { oyunAc } from '../../Aktarim/tarayici.mjs';
import { KOK } from '../../Aktarim/kaynak.mjs';
let toh = 11; const rs = () => (toh = toh * 16807 % 2147483647) / 2147483647, oku = f => fs.readFileSync(KOK + '/' + f, 'utf8');
const parca = (f, re) => { const m = re.exec(oku(f)); if (!m) throw Error(f + ': ' + re); return m[1]; };
// gövde yaylanması: kaynak satır olduğu gibi çalıştırılır
const araba = parca('web/arac.js', /else \{ (const k = T\.tip === 'agir' \? \.006.*?e\.x \+= e\.vx \* dt;)/), tank = parca('web/tank52.js', /(const hx = clamp\(-\(v\.ivm.*?e\.x \+= e\.vx \* dt;)/);
const clamp = (v, a, b) => Math.max(a, Math.min(b, v)), SA = new Function('T', 'yan', 'v', 'e', 'dt', 'clamp', araba), ST = new Function('v', 'f', 'e', 'dt', 'clamp', tank), sal = [];
for (const tip of ['araba', 'agir', 'siper']) { const e = { x: 0, z: 0, vx: 0, vz: 0 }, ad = []; for (let i = 0; i < 40; i++) { const g = [.016 + rs() * .02, rs() * 26 - 4, rs() * 2 - 1, rs() * 16 - 8].map(x => +x.toFixed(4)), v = { ivm: g[3], yawV: g[2] };
  for (let k = 0; k < 6; k++) if (tip === 'siper') ST(v, g[1], e, g[0], clamp); else SA({ tip }, g[2] * g[1], v, e, g[0], clamp); ad.push([...g, e.x, e.z]); } sal.push({ tip, ad }); }
const { p, kapat } = await oyunAc({});
const r = await p.evaluate(async () => { const K = await import('/kutu50.js'), M = await import('/motorses.js'), DS = await import('/desen.js'), DB = await import('/durbun.js'), SL = await import('/silahlar.js'), EF = await import('/efekt50veri.js'); await __scL.loadSet(['Durbunler'], 'x', () => {}); if (!DB.hazir()) throw Error('Durbunler.glb açılmadı');
  let t = 5; const rs = () => (t = t * 16807 % 2147483647) / 2147483647, THREE = await import('/lib/three.module.js'), kutu = [], mots = [], kod = [], hat = [], perde = [];
  const L = o => [...o.position.toArray(), o.rotation.x, o.rotation.y, o.rotation.z, ...o.scale.toArray()];
  for (const ad of Object.keys(K.KUTU_HAR)) for (const ek of ['', 'x', 'z']) for (let i = 0; i < 24; i++) { const u = .3 + rs() * .4, mil = [rs() * .2 - .1, u, rs() * .4 - .2], z = i < 2 ? i * .01 : rs() * 90, [g, k, e, a] = [0, 1, 2, 3].map(() => new THREE.Object3D()); k.position.set(...mil); a.position.set(0, u + .36, 0); K.KUTU_HAR[ad](z, g, k, e, a, ek || undefined); kutu.push({ ad, ek, z, u, mil, v: [g, k, e, a].flatMap(L) }); }
  for (const [id, a] of Object.entries(M.AILE)) for (let i = 0; i <= 30; i++) { const k = [], h = [], pr = .92 + (i % 17) / 100, f = M.karisim(a, i / 30, pr, k, h); mots.push({ id, d: i / 30, pr, f: f ?? null, k, h }); }
  for (const g of ['Toros', 'HiperLav', 'SporAraba', 'MotoKros', 'TankCol', 'PembeCabrio', '']) perde.push([g, M.perde(g)]);
  const H = '-123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ', G = [...DS.SIRA.filter(x => !['KSR29', 'M60', 'VZ61'].includes(x)), 'Fuzeatar'], rk = () => Array.from({ length: 25 }, () => H[rs() * H.length | 0]).join('');
  for (let i = 0; i < 900; i++) { const a = rk(), b = rk(), g = G[i % G.length], h = G[i * 7 % G.length], tur = ['mermi', 'bicak', 'yumruk', 'bomba', 'arac'][i % 5], ar = Object.keys(EF.EFEKT).filter(x => /^a\.(?!UazKabak|UazUzay|Hiper|TankK|TaksiSpor)/.test(x))[i % 9].slice(2);
    kod.push({ a, b, g, h, tur, ar, v: [DS.silahDesen(a, g), DS.bicakDesen(a), DS.bicakTur(a[10]), DS.bombaDesen(a, false), DS.bombaDesen(a, true), DS.eldivenId(a), DS.oldurenDesen(b, h, tur, ar), DS.sandikHarf(a, g, b, h, tur, ar)] }); }
  for (const g of Object.keys(SL.GUNS)) for (const an of ['', 'kirmizi', 'x3', 'x4', 'x6', 'x8']) for (const y of [0, 1]) { const q = DB.hat(g, an, !!y); hat.push({ g, an, y, v: q && [...q.p, q.rx, q.rz, q.d] }); }
  return { kutu, mots, perde, kod, hat }; });
await kapat(); r.sal = sal;
fs.writeFileSync(process.argv[2], JSON.stringify(r)); console.log(Object.fromEntries(Object.entries(r).map(([k, v]) => [k, v?.length])));

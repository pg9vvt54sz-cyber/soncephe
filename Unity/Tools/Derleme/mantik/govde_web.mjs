// Gövde dikliğinin (158, aliAnim.js DIK) web tarafı: node govde_web.mjs çıktı.json. Ardından: mantik_calistir.py GovdeTesti.cs çıktı.json
// Oyunun kendi kodu aynı hareketi iki gövdede koşturur: biri DIK ile, biri DIK.pay = 0 ile. Aradaki dönüş her kemikte ölçülür. Silahlı eğim payları aliSilah.js'in satırından okunur. SC_WEB: web klasörü (158 ve sonrası).
import fs from 'node:fs'; import path from 'node:path'; const { oyunAc, WEB } = await import('../../Aktarim/tarayici.mjs');
const src = fs.readFileSync(path.join(WEB, 'aliSilah.js'), 'utf8'), m = src.match(/_e\.set\((pit \* \.82 .*?), ta \+ yaw0/); if (!m) throw Error('aliSilah.js değişmiş: göğüs eğimi');
const il = src.match(/const il = (wk .*?), sal = /); if (!il) throw Error('aliSilah.js değişmiş: il'); const f = new Function('pit', 'wk', 'wd', 'wn', 'wh2', 'sv', 'c', 'yon', 'sal', `const A = { yon }, il = ${il[1]}; return ${m[1]};`);
let t = 7; const R = () => { t = (t + 0x6D2B79F5) >>> 0; let x = Math.imul(t ^ t >>> 15, 1 | t); x = x + Math.imul(x ^ x >>> 7, 61 | x) ^ x; return ((x ^ x >>> 14) >>> 0) / 4294967296; };
const gogus = []; for (let i = 0; i < 2000; i++) { const g = [0, R(), R(), R(), 0, R(), R(), R() * 6.3 - 3.15, R() * 6.3]; gogus.push([...g, f(...g)]); }
const { p, kapat } = await oyunAc({}); await p.evaluate(() => __scL.loadSet(['Ali', 'Erkek', 'AnimEk', 'AnimTabanca'], 'x', () => {})); const kare = await p.evaluate(async () => {
  const K = await import('/__aktar/klip.js'), { DIK } = await import('/aliAnim.js'), T = __scL.THREE, yer = b => b.getWorldPosition(new T.Vector3()), q = b => b.getWorldQuaternion(new T.Quaternion()), ad = ['Spine', 'Chest', 'UpperChest', 'Neck', 'Head'], O = []; if (!DIK) throw Error('aliAnim.js: DIK yok');
  const { sadePoz } = await import('/aliSade.js'), BOS = () => ({ ads: false, pitch: 0, egil: 0 });
  for (const [adi, hiz, o] of [['bekle', 0, {}], ['yürü', 1.4, {}], ['yan', 2, { yan: 1 }], ['koş', 4, {}], ['geri', -2.4, {}], ['depar', 6, {}], ['çömel', 0, { comel: true }], ['çömel yürü', 1.6, { comel: true }]]) {
    const A = K.yeniRig(), B = K.yeniRig(), don = (r, pay, dt) => { DIK.pay = pay; const P = r.root.position; P[o.yan ? 'x' : 'z'] += hiz * dt; sadePoz(r, { dt, zemin: () => 0, g: BOS(), det: 2, hedef: hiz ? undefined : 0, comel: !!o.comel }); r.root.updateMatrixWorld(true); };
    for (let i = 0; i < 180; i++) { don(A, .58, 1 / 60); don(B, 0, 1 / 60); if (i < 30 || i % 3) continue; const a = A.bones, b = B.bones, s = yer(b.Spine), n = yer(b.Neck).sub(s);
      O.push([adi, n.x, n.y, n.z, B.anim.com, ...ad.flatMap(k => { const d = q(a[k]).multiply(q(b[k]).invert()); if (d.w < 0) d.set(-d.x, -d.y, -d.z, -d.w); return [2 * Math.atan2(d.x, d.w), 2 * Math.hypot(d.y, d.z)]; }), yer(a.Hips).distanceTo(yer(b.Hips)), yer(a.Left_Foot).distanceTo(yer(b.Left_Foot))]); } } return O; });
await kapat(); fs.writeFileSync(process.argv[2], JSON.stringify({ gogus, kare })); console.log(process.argv[2], gogus.length, kare.length);

// SON CEPHE – aktarım: bekleme alanı (giris.js kur). Sahne ve çarpışma kutuları web'in kendi kodundan dökülür; konumlar alanın ortasına (ALAN) göredir.
//  Ucus/Bekleme.glb: zemin, pist, çizgiler, duvarlar, hedefler, silah masaları · Veri/bekleme.json: süreler, kutular, masalardaki silahlar, araçların yeri
import fs from 'node:fs'; import path from 'node:path'; import { oyunAc, WEB } from './tarayici.mjs'; import { yaz, bagla, sayac } from './yaz.mjs';
// uçağın hızı haritaya göredir (haritalar.js ucak, sunucuda buyukharita.js hiz)
const HZ = {}; for (const m of fs.readFileSync(path.join(WEB, 'haritalar.js'), 'utf8').matchAll(/^  (\w+): \{(?:(?!^  \w+: \{)[\s\S])*?ucak: (\d+)/gm)) HZ[m[1]] = +m[2];
const { p, kapat } = await oyunAc({}); await bagla(p);
const R = await p.evaluate(async HZ => {
  const THREE = __scL.THREE, SM = await import('/__aktar/silah.js'), DM = await import('/__aktar/dok.js'), DK = new DM.Dokucu(), GM = await import('/giris.js'), D = await import('/doku.js'); await D.dokuYukle();
  await __scL.loadSet(['ZirhliArac', 'Helikopter', 'NakliyeUcagi'], '', () => {}); // çarpışma kutuları modellerden ölçülür; Kum_Torbasi_Siper_1 150.0-1'de hiçbir haritada yüklenmez, alanda görünmez
  const S = new THREE.Scene(), kutu = [], model = [], A = GM.ALAN, y3 = v => +v.toFixed(3), eksik = []; const G = new GM.Giris({ scene: S, pushBox: b => kutu.push([b.x0 - A.x, b.x1 - A.x, b.y0 || 0, b.h, b.z0 - A.z, b.z1 - A.z].map(y3).concat(b.mat)), ASSETS: new Proxy({}, { get: (o, k) => !/Kum_/.test(k) }), normalized: ad => { const m = new THREE.Group(); m.name = '@' + ad; model.push(m); const q = __scL.ASSETS[ad] ? __scL.normalized(ad) : null; if (q) m.add(q); else eksik.push(ad); return m; } });
  G.kur(); const g = G.g, K = new THREE.Group(), M4 = new THREE.Matrix4().makeTranslation(-A.x, 0, -A.z), ADL = ['Zemin', 'Pist', 'Cizgi', 'Duvar', 'Hedef', 'Masa']; let i = 0; g.updateMatrixWorld(true);
  for (const o of g.children.filter(o => o.isMesh)) { const t = o.material.map, r = t ? t.repeat.clone() : null; const m = SM.isle(o, M4.clone().multiply(o.matrixWorld), ADL[i++]); if (r && (r.x !== 1 || r.y !== 1)) { const u = m.geometry.attributes.uv; for (let k = 0; k < u.count; k++) u.setXY(k, u.getX(k) * r.x, u.getY(k) * r.y); } m.receiveShadow = o.receiveShadow; m.material = o.material; for (const k of ['map', 'normalMap']) if (o.material[k]) o.material[k].repeat.set(1, 1); o.material.name = 'Bekleme_' + m.name; K.add(m); }
  const yer = model.map(m => ({ ad: m.name.slice(1), x: y3(m.position.x - A.x), z: y3(m.position.z - A.z), yon: +m.rotation.y.toFixed(4) }));
  K.name = 'Bekleme'; const o = await SM.yolla('Ucus/Bekleme', K, DK, { ad: 'Bekleme' }); return { o, eksik, veri: { aciklama: 'Kaynak: giris.js kur. Kutular web ekseni [x0,x1,y0,ust,z0,z1,malzeme], alanın ortasına göre', bekleSn: GM.BEKLE, ucakHizi: HZ, alan: [A.x, A.z, A.r], kutular: kutu, masalar: G.masa.map(([s, x, z]) => [s, y3(x - A.x), y3(z - A.z)]), masaY: .82, modeller: yer } };
}, HZ);
yaz('Veri/bekleme.json', JSON.stringify(R.veri)); await kapat(); console.log(R.o, 'eksik:', R.eksik.join(), R.veri.kutular.length, 'kutu', JSON.stringify(R.veri.modeller), JSON.stringify(sayac));

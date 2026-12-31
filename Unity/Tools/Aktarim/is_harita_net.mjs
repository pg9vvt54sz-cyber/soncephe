// SON CEPHE – büyük haritaların keskin görüntüsü: Karayel ve Çanakkale oyunun kendi çizimiyle (buyuk.js haritaCiz) 4096 pikselde yeniden çizilir; evi olan haritada evlerin yerleri de yazılır (yakınlaşınca oyunda şekil olarak çizilir, bulanmaz).
// SC_WEB=… node is_harita_net.mjs [ada] [canakkale]   (is_ada.mjs mini / is_canakkale.mjs mini yeniden koşulursa bu da koşulur)
import { oyunAc } from './tarayici.mjs'; import { bagla, sayac } from './yaz.mjs'; import { ACIK } from './ic.mjs';
const IS = process.argv.slice(2).length ? process.argv.slice(2) : ['ada', 'canakkale'];
for (const ad of IS) {
  const { p, hata, kapat } = await oyunAc({ degistir: ACIK }); await bagla(p);
  await p.addScriptTag({ type: 'module', content: `import * as D from '/__aktar/dok.js'; import * as H from '/__aktar/harita.js'; window.__D = D; window.__H = H;` }); await p.waitForFunction(() => window.__H && window.__D);
  await p.evaluate(async ad => { (await import('/bellek.js')).Bellek.duzey = 0; await __H.ac(ad); }, ad);
  console.log(ad, await p.evaluate(async ad => {
    const B = Object.values(window.__BH || {}).find(b => b && b.M && b.A && b.M.haritaCiz), { M, A } = B, n = 4096, k = n / A.W, c = new OffscreenCanvas(n, n), g = c.getContext('2d'); M.haritaCiz(g, x => (x + A.Y) * k, k, n, z => (z + A.Y) * k);
    const u = new Uint8Array(await (await c.convertToBlob({ type: 'image/jpeg', quality: .93 })).arrayBuffer()); await window.__D.gonder(`Harita/mini_${ad}.jpg`, u);
    // aynı çizim bir metre = bir birim ölçeğinde kaydedilir: evlerin ve büyük yapıların kutuları (tür, x, z, en, boy)
    const EV = { '#d9694e': 0, '#aab2ba': 1, '#a8a08c': 1 }, kutu = [], r = v => Math.round(v * 10) / 10, kay = new Proxy({ canvas: { width: A.W, height: A.W } }, { get: (o, a) => a in o ? o[a] : a === 'fillRect' ? (x, z, w, h) => { const t = EV[o.fillStyle]; if (t !== undefined && w < 400) kutu.push(t, r(x - A.Y), r(z - A.Y), r(w), r(h)); } : a === 'createLinearGradient' ? () => ({ addColorStop() {} }) : () => {}, set: (o, a, v) => { o[a] = v; return true; } });
    M.haritaCiz(kay, x => x + A.Y, 1, A.W, z => z + A.Y); if (kutu.length) await window.__D.gonder(`Veri/harita_${ad}_ev.json`, new TextEncoder().encode(JSON.stringify({ kutu }))); return { W: A.W, jpg: u.length, kutu: kutu.length / 5 };
  }, ad)); if (hata.length) console.log(hata.slice(0, 3)); await kapat();
}
console.log(sayac.yeni, 'yeni', sayac.degisen, 'değişen', sayac.ayni, 'aynı');

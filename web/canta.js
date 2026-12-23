// Maç içi çanta: eşya tanımları, silah eklentileri, kapasite ve tam ekran çanta arayüzü.
import * as THREE from './lib/three.module.js';
import { EK } from './yatay.js';
import { durbunMu } from './durbun.js';

// ad, ağırlık (çanta puanı), kart görseli, açıklama
export const ESYA = {
  bandaj: ['Bandaj', 2, 'diger_Bandaj', '2,5 sn · +15 can'], med: ['İlk yardım çantası', 10, 'diger_Ilkyardim_Kutu', '4 sn · +60 can'], enerji: ['Enerji içeceği', 4, 'diger_Enerji_Icecegi', '3 sn · enerji barını doldurur: 100 sn boyunca can yavaşça dolar, hız artar'],
  nade: ['El bombası', 12, 'bomba_ElBombasi', 'Bomba butonuyla atılır'], sis: ['Sis bombası', 8, 'bomba_Sis', '7 sn görüşü kapatan sis perdesi'],
  susturucu: ['Susturucu', 8, 'ek_susturucu', 'Atış yeri haritada görünmez, ses kısılır'], telafi: ['Kompansatör', 8, 'ek_telafi', 'Geri tepme −%22'], alev: ['Alev gizleyen', 6, 'ek_alev', 'Namlu alevi küçülür, dağılma −%10'],
  dikey: ['Dikey kabza', 6, 'ek_dikey', 'Geri tepme −%15'], acili: ['Açılı kabza', 6, 'ek_acili', 'Dağılma −%12'],
  genis: ['Genişletilmiş şarjör', 8, 'ek_genis', 'Şarjör +%33 mermi'], hizli: ['Hızlı şarjör', 7, 'ek_hizli', 'Değiştirme süresi −%30'], dipcik: ['Taktik dipçik', 8, 'ek_dipcik', 'Geri tepme −%10, dağılma −%10'],
  x2: ['2x dürbün', 5, 'ek_x2', ''], x3: ['3x dürbün', 6, 'ek_x3', ''], x4: ['4x dürbün', 7, 'ek_x4', ''], x6: ['6x dürbün', 8, 'ek_x6', ''], x8: ['8x dürbün', 9, 'ek_x8', ''], kirmizi: ['Kırmızı nokta', 4, 'ek_kirmizi', ''], holo: ['Holografik nişangâh', 4, 'ek_holo', ''], yan: ['Yan nişangâh', 4, 'ek_yan', 'Ana dürbünle birlikte takılır'] };
export const EK_YUVA = { susturucu: 'namlu', telafi: 'namlu', alev: 'namlu', dikey: 'kabza', acili: 'kabza', genis: 'sarjor', hizli: 'sarjor', dipcik: 'dipcik' };
const YUVA_AD = { namlu: 'Namlu', kabza: 'Kabza', sarjor: 'Şarjör', dipcik: 'Dipçik' };
export const YUVALAR = { M416: ['namlu', 'kabza', 'sarjor', 'dipcik'], M16: ['namlu', 'kabza', 'sarjor', 'dipcik'], AKM: ['namlu', 'kabza', 'sarjor'], VZ61: ['namlu', 'sarjor'], KSR29: ['namlu', 'sarjor'], M1911: ['namlu', 'sarjor'], R870: [], M60: [] };
export const CAP = { M416: '5.56 mm', M16: '5.56 mm', AKM: '7.62 mm', M60: '7.62 mm', KSR29: '.300 Magnum', VZ61: '7.65 mm', R870: '12 kalibre', M1911: '.45 ACP' };
// Mermi renkleri: 5.56 yeşil, 7.62 kahverengi, keskin nişancı kırmızı, diğerleri sarı
const MRENK = { '5.56 mm': ['#4fc85e', 'yesil'], '7.62 mm': ['#a8683a', 'kahve'], '.300 Magnum': ['#e2402f', 'kirmizi'] }, MSARI = ['#f3c431', 'sari'];
export const mermiRenk = g => (MRENK[CAP[g]] || MSARI)[0], mermiImg = g => 'mermi_' + (MRENK[CAP[g]] || MSARI)[1];
// Aynı mermiyi kullanan silahlar yedeği paylaşır: ammo[silah] = [şarjördeki, ortak yedek]. JSON'a düz dizi olarak yazılır.
export function mermiEkle(A, g, sarjor, yedek) { const e = Object.keys(A).find(q => CAP[q] === CAP[g]), k = e ? A[e].kutu : { n: 0 }, d = [A[g] ? A[g][0] : sarjor]; k.n += yedek; Object.defineProperty(d, 1, { enumerable: true, get: () => k.n, set: v => { k.n = v; } }); Object.defineProperty(d, 'kutu', { value: k }); A[g] = d; return A; }
// kayıttan yükleme: ortak yedek her silahta aynı yazılıdır, bir kez alınır
export function mermiKur(v) { const A = {}, Y = {}; for (const g in v) if (CAP[g]) Y[CAP[g]] = Math.max(Y[CAP[g]] || 0, v[g][1] || 0); for (const g in v) if (CAP[g]) { mermiEkle(A, g, v[g][0] || 0, Y[CAP[g]]); Y[CAP[g]] = 0; } return A; }
// kalibre başına tek satır: [silah, yedek, bu mermiyi kullanan taşınan silahlar]
export const mermiler = p => { const L = {}; for (const g in p.ammo) { const e = L[CAP[g]] ||= [g, p.ammo[g][1], []]; if (p.slots.includes(g)) { if (!e[2].length) e[0] = g; e[2].push(g); } } return Object.values(L); };
const MERMI_AG = { R870: 0.5, KSR29: 0.5, M60: 0.3 };
export const KAPASITE = { '': 150, kucuk_col: 250, kucuk_siyah: 250, buyuk_col: 350, buyuk_siyah: 350 };

// silahın eklentilerle birlikte geçerli değerleri
export function silahDegeri(G, e = {}) { const v = { ...G }; let k = G.kick || 1, s = G.spread; v.namlu = e.namlu || '';
  if (e.namlu === 'telafi') k *= 0.78; if (e.namlu === 'susturucu') k *= 0.95; if (e.namlu === 'alev') s *= 0.9; if (e.kabza === 'dikey') k *= 0.85; if (e.kabza === 'acili') s *= 0.88; if (e.dipcik) { k *= 0.9; s *= 0.9; }
  if (e.sarjor === 'genis') v.mag = Math.round(G.mag * 4 / 3); if (e.sarjor === 'hizli') v.reload = (G.reload || 2.2) * 0.7; v.kick = k; v.spread = s; return v; }
export const yuk = p => { let t = 0; for (const [k, n] of Object.entries(p.esya)) t += n * (ESYA[k]?.[1] || 0); for (const [g, n] of mermiler(p)) t += n * (MERMI_AG[g] || 0.12); return Math.round(t); };
export const sigar = (p, k, n = 1) => yuk(p) + n * (ESYA[k]?.[1] ?? 0) <= p.kapasite;

// eklenti ve dürbün modelleri (oyunun kendi geometrisi)
const M = { koyu: new THREE.MeshStandardMaterial({ color: 0x4a4e54, metalness: 0.55, roughness: 0.46 }), mat: new THREE.MeshStandardMaterial({ color: 0x5b5f57, metalness: 0.1, roughness: 0.72 }), celik: new THREE.MeshStandardMaterial({ color: 0x8d9298, metalness: 0.8, roughness: 0.32 }), cam: new THREE.MeshStandardMaterial({ color: 0x4a2f6a, metalness: 0.9, roughness: 0.06, emissive: 0x160a26 }), kirmizi: new THREE.MeshStandardMaterial({ color: 0xb04a3a, metalness: 0.6, roughness: 0.08, transparent: true, opacity: 0.38, side: THREE.DoubleSide }) };
const torna = (pr, m, n = 28) => { const g = new THREE.LatheGeometry(pr.map(([x, y]) => new THREE.Vector2(Math.max(x, 1e-4), y)), n); g.rotateX(Math.PI / 2); return new THREE.Mesh(g, m); };
const kut = (w, h, d, x, y, z, m = M.koyu, rx = 0) => { const o = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), m); o.position.set(x, y, z); o.rotation.x = rx; return o; };
const sil = (r, h, x, y, z, m, ek = 'z') => { const o = new THREE.Mesh(new THREE.CylinderGeometry(r, r, h, 20), m); o.position.set(x, y, z); if (ek === 'z') o.rotation.x = Math.PI / 2; if (ek === 'x') o.rotation.z = Math.PI / 2; return o; };
const _c = {};
export function ekModel(id) { if (_c[id]) return _c[id].clone(); const g = new THREE.Group(), a = (...o) => g.add(...o);
  if (id === 'susturucu') { a(torna([[0, -.09], [.017, -.09], [.0195, -.086], [.0195, .082], [.0175, .09], [.0065, .09], [.0055, .07], [0, .07]], M.koyu)); for (let i = 0; i < 5; i++) a(torna([[.0195, -.07 + i * .012], [.0206, -.068 + i * .012], [.0206, -.063 + i * .012], [.0195, -.061 + i * .012]], M.celik)); }
  else if (id === 'telafi') { a(torna([[0, -.035], [.013, -.035], [.0145, -.03], [.0145, .03], [.013, .036], [.006, .036], [.005, .02], [0, .02]], M.celik)); for (let i = 0; i < 4; i++) a(kut(.031, .006, .006, 0, .004, -.012 + i * .012, M.mat)); a(kut(.012, .006, .05, 0, .0145, .002, M.koyu)); }
  else if (id === 'alev') { a(torna([[0, -.03], [.012, -.03], [.0125, -.008], [0, -.008]], M.koyu)); for (let i = 0; i < 4; i++) { const t = i * Math.PI / 2, o = kut(.0065, .0045, .05, Math.cos(t) * .0105, Math.sin(t) * .0105, .016, M.koyu); o.rotation.z = t + Math.PI / 2; a(o); } }
  else if (id === 'dikey') { a(kut(.026, .014, .07, 0, .052, 0), torna([[0, -.05], [.013, -.05], [.0165, -.046], [.0155, -.02], [.0165, .01], [.0145, .046], [0, .046]], M.mat).rotateX(-Math.PI / 2)); for (let i = 0; i < 6; i++) { const r = torna([[.0155, 0], [.0175, .002], [.0175, .004], [.0155, .006]], M.koyu); r.rotation.x = -Math.PI / 2; r.position.y = -.038 + i * .012; a(r); } }
  else if (id === 'acili') { const s = new THREE.Shape(); s.moveTo(-.055, .018); s.lineTo(.05, .018); s.lineTo(.05, .006); s.quadraticCurveTo(.02, -.006, .004, -.04); s.quadraticCurveTo(-.006, -.05, -.02, -.043); s.lineTo(-.055, .004); const e = new THREE.ExtrudeGeometry(s, { depth: .02, bevelSize: .003, bevelThickness: .003, bevelSegments: 2, curveSegments: 8 }); e.translate(0, 0, -.01).rotateY(-Math.PI / 2); a(new THREE.Mesh(e, M.mat), kut(.022, .008, .1, 0, .022, 0)); }
  else if (id === 'genis' || id === 'hizli') { const u = id === 'genis' ? 9 : 6; for (let i = 0; i < u; i++) { const t = i * .055, o = kut(.022, .024, .058 - .001 * i, 0, -.022 * i, .012 * i * t * 1.6, M.koyu, -t); a(o); } a(kut(.013, .008, .05, 0, .015, 0, M.celik)); const t = u * .055; a(kut(.027, .009, .064, 0, -.022 * u + .004, .012 * u * t * 1.55, id === 'hizli' ? M.celik : M.koyu, -t)); if (id === 'hizli') { const h = new THREE.Mesh(new THREE.TorusGeometry(.017, .0035, 10, 20, Math.PI), M.mat); h.rotation.set(Math.PI, Math.PI / 2, 0); h.position.set(0, -.022 * u, .012 * u * t * 1.5); a(h); } }
  else if (id === 'dipcik') { a(sil(.013, .12, 0, .02, .05, M.celik)); const s = new THREE.Shape(); s.moveTo(-.09, .036); s.lineTo(.06, .036); s.lineTo(.06, .004); s.lineTo(-.03, -.012); s.lineTo(-.072, -.07); s.lineTo(-.095, -.07); s.closePath(); const h = new THREE.Path(); h.moveTo(-.075, 0); h.lineTo(-.04, -.006); h.lineTo(-.075, -.045); h.closePath(); s.holes.push(h); const e = new THREE.ExtrudeGeometry(s, { depth: .026, bevelSize: .003, bevelThickness: .003, bevelSegments: 2 }); e.translate(0, 0, -.013).rotateY(-Math.PI / 2); a(new THREE.Mesh(e, M.mat), kut(.034, .112, .012, 0, -.017, -.1, M.koyu)); }
  else if (id === 'kirmizi') { a(kut(.03, .012, .06, 0, -.018, 0), kut(.034, .006, .04, 0, .026, .005), kut(.004, .04, .04, .016, .005, .005), kut(.004, .04, .04, -.016, .005, .005)); const c = kut(.028, .034, .002, 0, .006, .012, M.kirmizi); a(c, sil(.006, .008, .019, -.014, -.012, M.celik, 'x')); }
  else if (/^x\d/.test(id)) { const n = +id[1], u = .035 + n * .0125, on = .013 + n * .0018; a(torna([[0, -u], [.0165, -u], [.018, -u + .006], [.018, -u + .026], [.0125, -u + .034], [.0125, u - .045], [on, u - .03], [on, u - .003], [on - .0015, u], [on - .003, u - .004], [0, u - .006]], M.koyu)); const c1 = new THREE.Mesh(new THREE.CircleGeometry(on - .0028, 24), M.cam); c1.position.z = u - .0045; const c2 = new THREE.Mesh(new THREE.CircleGeometry(.0145, 24), M.cam); c2.position.z = -u - .0004; c2.rotation.y = Math.PI; a(c1, c2, sil(.008, .02, 0, .016, 0, M.celik, 'y'), sil(.008, .02, .016, 0, 0, M.celik, 'x'), kut(.026, .01, .022, 0, -.02, -.02, M.mat), kut(.026, .01, .022, 0, -.02, .012, M.mat), kut(.03, .006, .07, 0, -.026, -.004, M.koyu)); if (n > 4) for (let i = 0; i < 6; i++) a(torna([[.018, -u + .008 + i * .003], [.0188, -u + .009 + i * .003], [.018, -u + .0105 + i * .003]], M.mat)); }
  g.traverse(o => { if (o.isMesh) o.castShadow = true; }); _c[id] = g; return g.clone(); }

// ---- arayüz
export function cantaKur(C) { // C: oyuncu, GUNS, SILAH, turAd, SCOPES, msg, kullan, at, silahAt, silahSec, durbun (durbuncanta.js), kapandi
  const el = document.createElement('div'); el.id = 'canta'; document.body.append(el); let acik = false, sec = null, t = 0;
  const img = (n, c = '') => `<img class="${c}" src="img/esya/${n}.webp" alt="" draggable="false">`;
  const silahImg = g => C.kart(g);
  function satirlar(p) { const L = []; for (const [g, n, K] of mermiler(p)) if (n > 0) L.push({ id: 'm_' + g, ad: CAP[g] + ' mermi', n, im: mermiImg(g), rk: mermiRenk(g), alt: K.map(q => C.SILAH[q].ad).join(', ') || 'Üzerinde uyan silah yok' });
    for (const k of ['med', 'bandaj', 'enerji', 'nade', 'sis', ...Object.keys(EK_YUVA)]) if (p.esya[k] > 0) L.push({ id: k, ad: ESYA[k][0], n: p.esya[k], im: ESYA[k][2], alt: ESYA[k][3] });
    for (const k of p.scopes) if (ESYA[k]) L.push({ id: k, ad: ESYA[k][0], n: 1, im: ESYA[k][2], alt: ESYA[k][3] || 'Çantada' }); return L; }
  function islem(p, x) { const B = []; if (['med', 'bandaj', 'enerji'].includes(x.id)) B.push(`<button data-kul="${x.id}" ${C.kullanilir(x.id) ? '' : 'disabled'}>KULLAN</button>`);
    if (EK_YUVA[x.id]) { for (const g of p.slots) if (g && YUVALAR[g]?.includes(EK_YUVA[x.id])) B.push(`<button data-tak="${x.id}" data-g="${g}">${C.SILAH[g].ad}’${'e TAK'}</button>`); if (!B.length) B.push('<small>Üzerindeki silahlara takılmaz</small>'); }
    if (durbunMu(x.id)) { for (const g of p.slots) if (g && C.durbun.uyar(g, x.id)) B.push(`<button data-dur="${x.id}" data-g="${g}">${C.SILAH[g].ad}’${'e TAK'}</button>`); if (!B.length) B.push('<small>Üzerindeki silahlara takılmaz</small>'); }
    { if (x.n > 1) B.push(`<button data-at="${x.id}" data-n="${Math.ceil(x.n / 2)}">YARISINI AT</button>`); B.push(`<button data-at="${x.id}" data-n="${x.n}">${x.n > 1 ? 'TÜMÜNÜ AT' : 'AT'}</button>`); } return B.join(''); }
  function ciz() { const p = C.oyuncu(); if (!p || !p.alive) return kapat(); const L = satirlar(p); if (!L.some(x => x.id === sec)) sec = null; const kay = el.querySelector('.ckL')?.scrollTop || 0;
    const sil = p.slots.map((g, i) => { if (!g) return `<div class="ckS bosS"><b>${i + 1}</b><span>Boş silah yuvası</span></div>`; const e = p.ekler[g] || {}, v = C.deger(g), Y = YUVALAR[g] || [], tk = p.tk?.[g], du = tk?.a, ko = !du && C.GUNS[g].durbun;
      return `<div class="ckS ${p.gun === g ? 'sel' : ''} ${i === 2 ? 'kuc' : ''}" data-sil="${g}"><b>${i + 1}</b><div class="ckB"><span>${C.SILAH[g].ad}</span><i class="mrm" style="--mr:${mermiRenk(g)}">${CAP[g]}</i><i class="ckM">${p.ammo[g][0]}<small>/${p.ammo[g][1]}</small></i>${i < 3 ? `<button data-bir="${i}" aria-label="Silahı bırak">BIRAK</button>` : ''}</div>${silahImg(g)}
      <div class="ckE">${du ? `<button class="ckK drb dolu" data-dcik="a" data-g="${g}" title="Dürbünü çıkar">${img(ESYA[du][2])}<small>${C.SCOPES[du][2]}</small></button>` : `<div class="ckK drb${ko ? ' dolu' : ''}" title="Dürbün">${ko ? img(ESYA[ko][2]) : ''}<small>${ko ? 'Kendi' : 'Dürbün'}</small></div>`}${C.durbun.uyar(g, 'yan') ? tk?.y ? `<button class="ckK drb dolu" data-dcik="y" data-g="${g}" title="Yan nişangâhı çıkar">${img('ek_yan')}<small>Yan</small></button>` : '<div class="ckK drb"><small>Yan</small></div>' : ''}${Y.map(y => e[y] ? `<button class="ckK dolu" data-cik="${y}" data-g="${g}" title="Çıkar">${img(ESYA[e[y]][2])}<small>${YUVA_AD[y]}</small></button>` : `<div class="ckK"><small>${YUVA_AD[y]}</small></div>`).join('')}</div><div class="ckD">Hasar ${v.dmg}${v.sacma ? '×' + v.sacma : ''} · Şarjör ${v.mag} · Menzil ${v.range} m</div></div>`; }).join('');
    const y = yuk(p), dol = Math.min(100, y / p.kapasite * 100), zr = Math.round(p.armor * 2), kd = Math.round(p.helmet.dur);
    el.innerHTML = `<div class="ckU"><div class="ckP">${img(C.kask(), kd > 0 ? '' : 'sonuk')}<b>Kask Sv.${p.helmet.lvl}</b><i style="--d:${kd}%"></i><small>${kd}%</small></div><div class="ckP">${img('ek_yelek', zr ? '' : 'sonuk')}<b>${zr ? 'Zırh Sv.2' : 'Zırh yok'}</b><i style="--d:${zr}%"></i><small>${zr}%</small></div><div class="ckP">${C.canta() ? img('canta_' + C.canta()) : ''}<b>${/^buyuk/.test(C.canta()) ? 'Büyük çanta' : C.canta() ? 'Çanta' : 'Çanta yok'}</b><small>${p.kapasite}</small></div><div class="ckP">${img('bicak_Bicak')}<b>Bıçak</b></div></div>
    <div class="ckW">${sil}</div><div class="ckR"><div class="ckH"><b>Çanta</b><span>${y} / ${p.kapasite}</span><i style="--d:${dol}%" class="${dol > 90 ? 'az' : ''}"></i></div><div class="ckL kay">${L.map(x => `<div class="ckI ${sec === x.id ? 'sel' : ''}" data-i="${x.id}"${x.rk ? ` style="--mr:${x.rk}"` : ''}>${img(x.im)}<div><b>${x.ad}</b><small>${x.alt || ''}</small></div><em>${x.n}</em>${sec === x.id ? `<div class="ckX">${islem(p, x)}</div>` : ''}</div>`).join('') || '<p class="bos">Çanta boş</p>'}</div></div><button class="ckKap" aria-label="Çantayı kapat">✕</button>`;
    el.querySelector('.ckL').scrollTop = kay; }
  el.addEventListener('click', e => { const q = s => e.target.closest(s), p = C.oyuncu(); if (!p) return; let b;
    if (q('.ckKap')) return kapat();
    if ((b = q('[data-kul]'))) { C.kullan(b.dataset.kul); return kapat(); }
    if ((b = q('[data-tak]'))) { const k = b.dataset.tak, g = b.dataset.g, y = EK_YUVA[k], es = (p.ekler[g] ||= {})[y]; p.esya[k]--; if (es) p.esya[es] = (p.esya[es] || 0) + 1; p.ekler[g][y] = k; C.ekDegisti(g); C.msg(ESYA[k][0] + ' takıldı', 1.2); }
    else if ((b = q('[data-cik]'))) { const g = b.dataset.g, y = b.dataset.cik, k = p.ekler[g][y]; if (!sigar(p, k)) return C.msg('Çantada yer yok', 1.4); p.esya[k] = (p.esya[k] || 0) + 1; delete p.ekler[g][y]; C.ekDegisti(g); }
    else if ((b = q('[data-dur]'))) C.durbun.tak(b.dataset.g, b.dataset.dur);
    else if ((b = q('[data-dcik]'))) C.durbun.cikar(b.dataset.g, b.dataset.dcik === 'y');
    else if ((b = q('[data-at]'))) C.at(b.dataset.at, +b.dataset.n);
    else if ((b = q('[data-bir]'))) C.silahAt(+b.dataset.bir);
    else if ((b = q('[data-i]'))) sec = sec === b.dataset.i ? null : b.dataset.i;
    else if ((b = q('[data-sil]'))) C.silahSec(b.dataset.sil); else if (e.target === el) return kapat();
    ciz(); });
  function ac() { acik = true; el.classList.add('on'); document.exitPointerLock?.(); ciz(); } function kapat() { if (!acik) return; acik = false; el.classList.remove('on'); }
  return { ac, kapat, get acik() { return acik; }, ciz, el, guncelle(dt) { if (acik && (t -= dt) <= 0) { t = 0.5; ciz(); } } }; }

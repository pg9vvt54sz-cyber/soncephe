// SON CEPHE – ölüm sandığı: ölen kişinin eşyaları yeşil ışıklı sandıkta durur; yanına gidip açınca liste görünür, tek tek ya da topluca alınır.
import * as THREE from './lib/three.module.js';
import { mergeGeometries } from './lib/x/utils/BufferGeometryUtils.js';
import { EK_YUVA, CAP } from './canta.js';
import { kasaDesen, kasaUygula, renkler, KASA } from './desen.js';

const MERMI = { R870: [8, 22], KSR29: [10, 24], M60: [50, 110], M1911: [14, 35] };
// düşman sandığının içi: tohum aynıysa takımdaki herkeste aynı eşyalar çıkar
export function botIcerik(silah, R) { const ar = (a, b) => a + Math.floor(R() * (b - a + 1)), [a, b] = MERMI[silah] || [30, 90], L = [['w_' + silah, 1], ['m_' + silah, ar(a, b)], ['bandaj', ar(1, 5)]];
  if (R() < 0.55) L.push(['med', 1]); if (R() < 0.4) L.push(['enerji', ar(1, 2)]); if (R() < 0.35) L.push(['nade', 1]);
  if (R() < 0.4) { const k = Object.keys(EK_YUVA); L.push([k[Math.floor(R() * k.length)], 1]); } if (R() < 0.22) L.push([['x2', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]);
  if (R() < 0.3) L.push(['armor', 1]); if (R() < 0.25) L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); return L; }
// oyuncunun üzerindekiler
export function oyuncuIcerik(p) { const L = []; for (const g of p.slots) if (g) L.push(['w_' + g, 1]); { const T = {}; for (const g in p.ammo) { const e = T[CAP[g]] ||= [g, p.ammo[g][1]]; if (p.slots.includes(g)) e[0] = g; e[1] += p.ammo[g][0]; } for (const [g, n] of Object.values(T)) if (n > 0) L.push(['m_' + g, n]); }
  for (const k in p.esya) if (p.esya[k] > 0) L.push([k, p.esya[k]]); for (const g in p.ekler) for (const y in p.ekler[g]) L.push([p.ekler[g][y], 1]); for (const k of p.scopes) if (k[0] === 'x') L.push([k, 1]);
  if (p.armor > 5) L.push(['armor', 1]); if (p.helmet.lvl > 1 && p.helmet.dur > 0) L.push(['helmet' + p.helmet.lvl, 1]); return L; }
export const paketle = L => L.map(([k, n]) => k + ':' + n).join(';').slice(0, 230);
export const paketAc = (s, gecerli) => String(s).split(';').map(q => q.split(':')).filter(([k, n]) => gecerli(k) && +n > 0).slice(0, 24).map(([k, n]) => [k, Math.min(400, n | 0)]);

let _g = null;
function geo() { if (_g) return _g; const P = [], kut = (w, h, d, x, y, z, c) => { const g = new THREE.BoxGeometry(w, h, d); g.translate(x, y, z); const n = g.attributes.position.count, r = new Float32Array(n * 3), q = new THREE.Color(c); for (let i = 0; i < n; i++) r.set([q.r, q.g, q.b], i * 3); g.setAttribute('color', new THREE.BufferAttribute(r, 3)); P.push(g); };
  const Y = 0x59653c, K = 0x3a4228, M = 0x8b8f86, S = 0x24271f; kut(.96, .34, .54, 0, .2, 0, Y); kut(1, .1, .58, 0, .42, 0, K); for (const x of [-.36, .36]) { kut(.07, .37, .57, x, .2, 0, K); kut(.08, .03, .6, x, .475, 0, S); } // gövde, kapak, kuşaklar
  for (const x of [-.2, .2]) { kut(.07, .1, .03, x, .37, .285, M); } for (const x of [-.495, .495]) kut(.03, .035, .22, x, .27, 0, S); for (const x of [-.4, .4]) for (const z of [-.2, .2]) kut(.1, .04, .08, x, .02, z, S); kut(.3, .012, .16, 0, .474, 0, 0x9bd48a); // mandal, kulp, ayak, etiket
  return _g = mergeGeometries(P); }
const _i = {}; // ışık huzmesi: dikeyde sönen iki çapraz yüzey; rengi sandığın desenine uyar
const ISIK = { '': [40, 235, 60] }, isikRenk = id => ISIK[id] ||= (c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16)))(renkler(KASA[id].d)[0]);
function isik(id = '') { if (_i[id]) return _i[id]; const [R, G, B] = isikRenk(id), c = document.createElement('canvas'); c.width = 64; c.height = 256; const x = c.getContext('2d'), d = x.createImageData(64, 256); for (let j = 0; j < 256; j++) for (let i = 0; i < 64; i++) { const u = Math.abs(i - 31.5) / 32, v = 1 - j / 255, a = Math.pow(1 - u, 2.2) * Math.pow(1 - v, 1.3) * Math.min(1, v * 30), k = (j * 64 + i) * 4; const w = Math.pow(1 - u, 8); d.data[k] = R + (255 - R) * w * .56; d.data[k + 1] = G + (255 - G) * w * .56; d.data[k + 2] = B + (255 - B) * w * .46; d.data[k + 3] = 255 * a; } x.putImageData(d, 0, 0);
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; const a = new THREE.PlaneGeometry(.8, 9).translate(0, 4.9, 0), g = _i['']?.g || mergeGeometries([a, a.clone().rotateY(Math.PI / 2)]); return _i[id] = { g, m: new THREE.MeshBasicMaterial({ map: t, transparent: true, depthWrite: false, side: THREE.DoubleSide, fog: false, opacity: .9 }), h: _i['']?.h || new THREE.RingGeometry(.62, .74, 32).rotateX(-Math.PI / 2), hm: new THREE.MeshBasicMaterial({ color: id ? new THREE.Color(`rgb(${R},${G},${B})`) : 0x63ff6a, transparent: true, opacity: .7, depthWrite: false }) }; }

export class Sandiklar {
  // C: scene, el(id), oyuncu(), ad(kind), gorsel(kind), al(item) → alındı mı, msg
  constructor(C) { this.C = C; this.L = []; this.alinan = new Set(); this.acik = null; this.t = 0; this.mat = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: .72, metalness: .15 });
    const e = this.el = document.createElement('div'); e.id = 'sandik'; document.body.append(e);
    e.addEventListener('click', q => { const s = this.acik; if (!s) return; if (q.target.closest('.snK')) return this.kapat(); if (q.target.closest('.snH')) { for (const i of [...s.esya].sort((a, b) => (a.kind[0] === 'w') - (b.kind[0] === 'w'))) if (i.kind[0] !== 'w') this.al(i, true); return this.ciz(); } const b = q.target.closest('[data-i]'); if (b) { const i = s.esya.find(i => i.id === b.dataset.i); if (i) this.al(i); this.ciz(); } }); }
  ekle(id, x, y, z, ad, L, sk) { if (this.L.some(s => s.id === id)) return; const ds = kasaDesen(sk), g = new THREE.Group(), I = isik(ds), k = new THREE.Mesh(geo(), this.uzakMat(ds)); k.castShadow = k.receiveShadow = true; const h = new THREE.Mesh(I.g, I.m), r = new THREE.Mesh(I.h, I.hm); r.position.y = .05; h.renderOrder = 5; g.add(k, h, r); g.position.set(x, y, z); k.rotation.y = (x * 7.3 + z * 3.1) % 6.28; this.C.scene.add(g);
    const s = { id, ad, g, h, r, k, ds, yk: null, pos: g.position, esya: L.map(([kind, n], i) => ({ id: `${id}_${i}`, kind, n, sandik: true })).filter(i => !this.alinan.has(i.id)) }; this.L.push(s); if (!s.esya.length) this.bosalt(s); return s; }
  // yakında ayrıntılı sandık modeli (öldürenin deseniyle), uzakta aynı renkte sade kutu
  uzakMat(ds) { if (!ds) return this.mat; const M = this.uz ||= {}; if (M[ds]) return M[ds]; const c = renkler(KASA[ds].d); return M[ds] = new THREE.MeshStandardMaterial({ color: new THREE.Color(c[1]).lerp(new THREE.Color(c[0]), .45), roughness: .45, metalness: .4 }); }
  yakinModel(s) { const m = this.C.model?.(); if (!m) return; const kok = this.kok ||= this.C.model(); m.rotation.y = s.k.rotation.y; s.yk = m; kasaUygula(m, s.ds, kok); s.g.add(m); }
  al(i, toplu) { if (!this.C.al(i, toplu)) return; this.cikar(i.id); }
  cikar(id) { this.alinan.add(id); for (const s of this.L) { const n = s.esya.findIndex(i => i.id === id); if (n < 0) continue; s.esya.splice(n, 1); if (!s.esya.length) this.bosalt(s); if (this.acik === s) this.ciz(); return true; } return false; }
  bosalt(s) { s.bos = true; s.h.visible = s.r.visible = false; if (this.acik === s) this.kapat(); } // boş sandıkta ışık söner
  yakin(p, d = 2.3) { let b = null; for (const s of this.L) { if (s.bos || Math.abs(s.pos.y - p.y) > 2) continue; const q = Math.hypot(s.pos.x - p.x, s.pos.z - p.z); if (q < d) { d = q; b = s; } } return b; }
  ac(s) { this.acik = s; this.el.classList.add('on'); document.exitPointerLock?.(); this.ciz(); } kapat() { this.acik = null; this.el.classList.remove('on'); }
  ciz() { const s = this.acik; if (!s) return; const C = this.C, k = this.el.querySelector('.snL')?.scrollTop || 0; this.el.innerHTML = `<div class="snB"><b>${s.ad}</b><small>${s.esya.length} eşya</small><button class="snK" aria-label="Sandığı kapat">✕</button></div><div class="snL kay">${s.esya.map(i => `<button class="snI" data-i="${i.id}"><img src="${C.gorsel(i.kind)}" alt="" draggable="false"><span>${C.ad(i.kind)}</span><em>${i.n > 1 ? i.n : ''}</em></button>`).join('')}</div><button class="snH gold">MALZEMELERİ AL</button>`; this.el.querySelector('.snL').scrollTop = k; }
  guncelle(dt) { const p = this.C.oyuncu(); if (!this.L.length || !p) return; this.t += dt; const o = 0.75 + Math.sin(this.t * 3) * .2; for (const k in _i) { _i[k].hm.opacity = o * .8; _i[k].m.opacity = .7 + o * .25; } for (const s of this.L) { const d = Math.hypot(s.pos.x - p.pos.x, s.pos.z - p.pos.z); s.g.visible = d < (s.bos ? 60 : 260); if (d < 34 && !s.yk && !s.yd) { s.yd = 1; this.yakinModel(s); } if (s.yk) { s.yk.visible = d < 38; s.k.visible = !s.yk.visible; } if (d > 60 && !s.bos) { const e = Math.min(2.6, d / 60); s.h.scale.set(e, 1 + (e - 1) * .5, e); } else s.h.scale.setScalar(1); }
    if (this.acik && (!p.alive || p.downed || p.vehicle || Math.hypot(this.acik.pos.x - p.pos.x, this.acik.pos.z - p.pos.z) > 3.4)) this.kapat(); }
  temizle() { for (const s of this.L) this.C.scene.remove(s.g); this.L.length = 0; this.alinan.clear(); this.kapat(); }
}

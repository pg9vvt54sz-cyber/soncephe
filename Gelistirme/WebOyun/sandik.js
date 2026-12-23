// SON CEPHE – ölüm sandığı: ölen kişinin eşyaları yeşil ışıklı sandıkta durur; yanına gidip açınca liste görünür, tek tek ya da topluca alınır.
import * as THREE from 'three';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { EK_YUVA, CAP } from './canta.js';
import { kasaDesen, kasaUygula, heykelMal, renkler, KASA, efTur } from './desen.js';
import { heykelPisir, kaide, BOY } from './heykel.js';

const MERMI = { R870: [8, 22], KSR29: [10, 24], M60: [50, 110], M1911: [14, 35] };
// düşman sandığının içi: tohum aynıysa takımdaki herkeste aynı eşyalar çıkar
export function botIcerik(silah, R) { const ar = (a, b) => a + Math.floor(R() * (b - a + 1)), [a, b] = MERMI[silah] || [30, 90], L = [['w_' + silah, 1], ['m_' + silah, ar(a, b)], ['bandaj', ar(1, 3)]];
  if (R() < 0.55) L.push(['med', 1]); if (R() < 0.4) L.push(['enerji', ar(1, 2)]); if (R() < 0.35) L.push(['nade', 1]);
  if (R() < 0.4) { const k = Object.keys(EK_YUVA); L.push([k[Math.floor(R() * k.length)], 1]); } if (R() < 0.22) L.push([['x2', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]);
  if (R() < 0.3) L.push(['armor', 1]); if (R() < 0.25) L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); return L; }
// oyuncunun üzerindekiler
export function oyuncuIcerik(p) { const L = []; for (const g of p.slots) if (g) L.push(['w_' + g, 1]); { const T = {}; for (const g in p.ammo) { const e = T[CAP[g]] ||= [g, p.ammo[g][1]]; if (p.slots.includes(g)) e[0] = g; e[1] += p.ammo[g][0]; } for (const [g, n] of Object.values(T)) if (n > 0) L.push(['m_' + g, n]); }
  for (const k in p.esya) if (p.esya[k] > 0) L.push([k, p.esya[k]]); for (const g in p.ekler) for (const y in p.ekler[g]) L.push([p.ekler[g][y], 1]); for (const k of p.scopes) L.push([k, 1]); for (const g in p.tk || {}) { const t = p.tk[g]; if (t.a) L.push([t.a, 1]); if (t.y) L.push(['yan', 1]); }
  if (p.armor > 5) L.push(['armor', 1]); if (p.helmet.lvl > 1 && p.helmet.dur > 0) L.push(['helmet' + p.helmet.lvl, 1]); return L; }
export const paketle = L => L.map(([k, n]) => k + ':' + n).join(';').slice(0, 230);
export const paketAc = (s, gecerli) => String(s).split(';').map(q => q.split(':')).filter(([k, n]) => gecerli(k) && +n > 0).slice(0, 24).map(([k, n]) => [k, Math.min(400, n | 0)]);

let _g = null;
function geo() { if (_g) return _g; const P = [], kut = (w, h, d, x, y, z, c) => { const g = new THREE.BoxGeometry(w, h, d); g.translate(x, y, z); const n = g.attributes.position.count, r = new Float32Array(n * 3), q = new THREE.Color(c); for (let i = 0; i < n; i++) r.set([q.r, q.g, q.b], i * 3); g.setAttribute('color', new THREE.BufferAttribute(r, 3)); P.push(g); };
  const Y = 0x59653c, K = 0x3a4228, M = 0x8b8f86, S = 0x24271f; kut(.96, .34, .54, 0, .2, 0, Y); kut(1, .1, .58, 0, .42, 0, K); for (const x of [-.36, .36]) { kut(.07, .37, .57, x, .2, 0, K); kut(.08, .03, .6, x, .475, 0, S); } // gövde, kapak, kuşaklar
  for (const x of [-.2, .2]) { kut(.07, .1, .03, x, .37, .285, M); } for (const x of [-.495, .495]) kut(.03, .035, .22, x, .27, 0, S); for (const x of [-.4, .4]) for (const z of [-.2, .2]) kut(.1, .04, .08, x, .02, z, S); kut(.3, .012, .16, 0, .474, 0, 0x9bd48a); // mandal, kulp, ayak, etiket
  return _g = mergeGeometries(P); }
// ışık: huzme + yer halkası + uçuşan parıltılar tek geometri, tek çizim çağrısı. Hepsi ortak ZS zamanıyla gölgelendiricide canlanır; 45 metreden uzakta parıltılar ve akış kapanır.
const _i = {}, ZS = { value: 0 }, renkli = id => id ? renkler(KASA[id].d).slice(0, 2).map(c => new THREE.Color(c)) : [new THREE.Color(0x28eb3c), new THREE.Color(0x63ff6a)];
function isikGeo() { const P = [], ekle = (g, tur, a, b, c) => { const n = g.attributes.position.count, t = new Float32Array(n * 4); for (let i = 0; i < n; i++) t.set([tur, a || 0, b || 0, c || 0], i * 4); g.setAttribute('aT', new THREE.BufferAttribute(t, 4)); g.deleteAttribute('normal'); P.push(g); }; const h = new THREE.PlaneGeometry(.8, 9).translate(0, 4.9, 0); ekle(h, 0); ekle(h.clone().rotateY(Math.PI / 2), 0); ekle(new THREE.PlaneGeometry(2.3, 2.3).rotateX(-Math.PI / 2).translate(0, .05, 0), 1); let k = 7; const R = () => (k = k * 16807 % 2147483647) / 2147483647; for (let i = 0; i < 22; i++) ekle(new THREE.PlaneGeometry(1, 1), 2, R(), R(), R()); return mergeGeometries(P); }
const IVS = `attribute vec4 aT; uniform float uZ; varying vec2 vU; varying vec4 vT; varying float vY; void main(){ vU = uv; vT = aT; vec3 p = position; float d = distance(cameraPosition, modelMatrix[3].xyz); vY = 1. - smoothstep(30., 45., d);
  if (aT.x > 1.5) { if (vY <= 0.) { gl_Position = vec4(2., 2., 2., 1.); return; } float a = aT.y * 6.2832 + uZ * (.5 + aT.z), y = fract(aT.w + uZ * (.22 + aT.y * .16)), r = .62 + .22 * sin(uZ * .9 + aT.z * 9.); vT.w = y; vec4 m = modelViewMatrix * vec4(cos(a) * r, .1 + y * 1.5, sin(a) * r, 1.); m.xy += position.xy * (.08 + .08 * aT.z) * (1. - y * .6); gl_Position = projectionMatrix * m; return; }
  gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.); }`;
const IFS = `precision highp float; uniform float uZ; uniform vec3 uA; uniform vec3 uB; uniform float uE; varying vec2 vU; varying vec4 vT; varying float vY; float gur(vec2 p){ return fract(sin(dot(floor(p), vec2(12.99, 78.23))) * 43758.5); } float yum(vec2 p){ vec2 f = fract(p); f = f * f * (3. - 2. * f); return mix(mix(gur(p), gur(p + vec2(1., 0.)), f.x), mix(gur(p + vec2(0., 1.)), gur(p + 1.), f.x), f.y); }
void main(){ vec3 c = uA; float a; if (vT.x < .5) { float u = abs(vU.x * 2. - 1.), v = vU.y; a = pow(1. - u, 2.2) * pow(1. - v, 1.3) * min(1., v * 30.) * (.82 + .14 * sin(uZ * 3.)); c = mix(uA, vec3(1.), pow(1. - u, 8.) * .5); a *= mix(1., smoothstep(.07, .24, v), .9 * vY); /* yakında huzme heykelin üstünden başlar */
    if (vY > 0. && uE > -.5) { float f = uE > .5 && uE < 1.5 ? yum(vec2(vU.x * 5., v * 14. - uZ * 2.6)) : uE > 2.5 && uE < 3.5 ? smoothstep(.45, .75, yum(vec2(vU.x * 4. + floor(uZ * 9.) * .37, v * 26. - uZ * 6.))) : .5 + .5 * sin(v * 46. - uZ * 4. + vU.x * 3.); a *= 1. + vY * (f - .4) * .9; c = mix(c, uB, vY * .25 * f); } }
  else if (vT.x < 1.5) { vec2 q = vU * 2. - 1.; float r = length(q), k = atan(q.y, q.x); float h = smoothstep(.05, .0, abs(r - .60)); if (uE < -.5) { a = h * .75; } else { float d = smoothstep(.30, .55, abs(fract(k * .9549 + uZ * .22) - .5) + .12), e = smoothstep(.028, .0, abs(r - .74)) * smoothstep(.35, .5, abs(fract(k * .4775 - uZ * .15) - .5)), n = smoothstep(.035, 0., abs(r - fract(uZ * .45) * .95)) * (1. - fract(uZ * .45)); a = h * (.35 + .65 * d) + e * .9 + n * .5 + smoothstep(1., 0., r) * .16; c = mix(uA, vec3(1.), h * d * .35); } a *= .8 + .2 * sin(uZ * 3.); }
  else { vec2 q = vU * 2. - 1.; float r = length(q), y = vT.w; if (uE > 1.5 && uE < 2.5 || uE > 3.5 && uE < 4.5) a = smoothstep(1., .2, abs(q.x) * 1.5 + abs(q.y)); else if (uE > 5.5 && uE < 6.5) a = smoothstep(1., .9, r) * smoothstep(.5, .95, r); else if (uE > 6.5) a = max(0., 1. - abs(q.x) * abs(q.y) * 22. - r) * 1.6; else a = pow(max(0., 1. - r), 1.6) * 1.4; a *= smoothstep(0., .12, y) * (1. - y) * vY; if (uE < -.5) a *= .5; c = mix(uA, vec3(1.), .35 + .3 * sin(uZ * 9. + vT.y * 40.)); }
  if (a < .004) discard; gl_FragColor = vec4(c, a);
#include <colorspace_fragment>
}`;
function isik(id = '') { if (_i[id]) return _i[id]; const [a, b] = renkli(id); return _i[id] = { g: _i['']?.g || isikGeo(), m: new THREE.ShaderMaterial({ uniforms: { uZ: ZS, uA: { value: a }, uB: { value: b }, uE: { value: id ? efTur(KASA[id].d) : -1 } }, vertexShader: IVS, fragmentShader: IFS, transparent: true, depthWrite: false, side: THREE.DoubleSide }) }; }

export class Sandiklar {
  // C: scene, el(id), oyuncu(), ad(kind), gorsel(kind), al(item) → alındı mı, msg
  constructor(C) { this.C = C; this.L = []; this.alinan = new Set(); this.acik = null; this.t = 0; this.mat = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: .72, metalness: .15 });
    const e = this.el = document.createElement('div'); e.id = 'sandik'; document.body.append(e);
    e.addEventListener('click', q => { const s = this.acik; if (!s) return; if (q.target.closest('.snK')) return this.kapat(); if (q.target.closest('.snH')) { for (const i of [...s.esya].sort((a, b) => (a.kind[0] === 'w') - (b.kind[0] === 'w'))) if (i.kind[0] !== 'w') this.al(i, true); return this.ciz(); } const b = q.target.closest('[data-i]'); if (b) { const i = s.esya.find(i => i.id === b.dataset.i); if (i) this.al(i); this.ciz(); } }); }
  ekle(id, x, y, z, ad, L, sk) { if (this.L.some(s => s.id === id)) return; const ds = kasaDesen(sk), g = new THREE.Group(), I = isik(ds), k = new THREE.Mesh(geo(), this.uzakMat(ds)); k.castShadow = k.receiveShadow = true; const h = new THREE.Mesh(I.g, I.m); h.renderOrder = 5; h.frustumCulled = false; g.add(k, h); g.position.set(x, y, z); k.rotation.y = (x * 7.3 + z * 3.1) % 6.28; this.C.scene.add(g);
    const s = { id, ad, g, h, k, ds, fz: (x * 3.7 + z * 1.9) % 6.28, yk: null, pos: g.position, esya: L.map(([kind, n], i) => ({ id: `${id}_${i}`, kind, n, sandik: true })).filter(i => !this.alinan.has(i.id)) }; this.L.push(s); if (!s.esya.length) this.bosalt(s); return s; }
  // yakında ayrıntılı sandık modeli (öldürenin deseniyle), uzakta aynı renkte sade kutu
  uzakMat(ds) { if (!ds) return this.mat; const M = this.uz ||= {}; if (M[ds]) return M[ds]; const c = renkler(KASA[ds].d); return M[ds] = new THREE.MeshStandardMaterial({ color: new THREE.Color(c[1]).lerp(new THREE.Color(c[0]), .45), roughness: .45, metalness: .4 }); }
  yakinModel(s) { const m = this.C.model?.(); if (!m) return; const kok = this.kok ||= this.C.model(); m.rotation.y = s.k.rotation.y; s.yk = m; kasaUygula(m, s.ds, kok); s.g.add(m); this.heykelKoy(s, m); }
  // karakterli sandık: kapağın üstünde aynı desende, elinde tüfekle duran asker heykeli
  heykelHazir() { if (this.hey === undefined) { let r = null; try { r = this.C.asker?.(); this.hey = r ? heykelPisir(r) : null; } catch (e) { console.warn('heykel', e.message); this.hey = null; } if (this.hey) this.kad = kaide(); } if (this.hey && this.kapak === undefined) { const k = this.kok ||= this.C.model(); if (k) this.kapak = new THREE.Box3().setFromObject(k).max.y; } return this.hey && this.kapak !== undefined ? this.hey : null; }
  heykelKoy(s, m) { if (!this.heykelHazir()) return; const M = heykelMal(s.ds, BOY), h = s.hy = new THREE.Group(); for (const [g, y] of [[this.kad, .02], [this.hey, .07]]) { const o = new THREE.Mesh(g, M); o.position.y = y; o.castShadow = true; h.add(o); } h.position.y = this.kapak; m.add(h); }
  al(i, toplu) { if (!this.C.al(i, toplu)) return; this.cikar(i.id); }
  cikar(id) { this.alinan.add(id); for (const s of this.L) { const n = s.esya.findIndex(i => i.id === id); if (n < 0) continue; s.esya.splice(n, 1); if (!s.esya.length) this.bosalt(s); if (this.acik === s) this.ciz(); return true; } return false; }
  bosalt(s) { s.bos = true; s.h.visible = false; if (s.yk) s.yk.position.y = 0; if (this.acik === s) this.kapat(); } // boş sandıkta ışık söner
  yakin(p, d = 2.3) { let b = null; for (const s of this.L) { if (s.bos || Math.abs(s.pos.y - p.y) > 2) continue; const q = Math.hypot(s.pos.x - p.x, s.pos.z - p.z); if (q < d) { d = q; b = s; } } return b; }
  ac(s) { this.acik = s; this.el.classList.add('on'); document.exitPointerLock?.(); this.ciz(); } kapat() { this.acik = null; this.el.classList.remove('on'); }
  ciz() { const s = this.acik; if (!s) return; const C = this.C, k = this.el.querySelector('.snL')?.scrollTop || 0; this.el.innerHTML = `<div class="snB"><b>${s.ad}</b><small>${s.esya.length} eşya</small><button class="snK" aria-label="Sandığı kapat">✕</button></div><div class="snL kay">${s.esya.map(i => `<button class="snI" data-i="${i.id}"><img src="${C.gorsel(i.kind)}" alt="" draggable="false"><span>${C.ad(i.kind)}</span><em>${i.n > 1 ? i.n : ''}</em></button>`).join('')}</div><button class="snH gold">MALZEMELERİ AL</button>`; this.el.querySelector('.snL').scrollTop = k; }
  guncelle(dt) { const p = this.C.oyuncu(); if (!this.L.length || !p) return; this.t += dt; ZS.value = this.t % 3600; for (const s of this.L) { const d = Math.hypot(s.pos.x - p.pos.x, s.pos.z - p.pos.z); s.g.visible = d < (s.bos ? 60 : 260); if (d < 34 && !s.yk && !s.yd) { s.yd = 1; this.yakinModel(s); } if (s.yk) { s.yk.visible = d < 38; s.k.visible = !s.yk.visible; if (s.ds && !s.bos && d < 24) { s.yk.position.y = .15 + Math.sin(this.t * 1.7 + s.fz) * .055; s.yk.rotation.y += dt * .55; } } if (d > 60 && !s.bos) { const e = Math.min(2.6, d / 60); s.h.scale.set(e, 1 + (e - 1) * .5, e); } else s.h.scale.setScalar(1); }
    if (this.acik && (!p.alive || p.downed || p.vehicle || Math.hypot(this.acik.pos.x - p.pos.x, this.acik.pos.z - p.pos.z) > 3.4)) this.kapat(); }
  temizle() { for (const s of this.L) this.C.scene.remove(s.g); this.L.length = 0; this.alinan.clear(); this.kapat(); }
}

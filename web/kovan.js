// SON CEPHE – boş kovan: her atışta silahın sağındaki atma boşluğundan pirinç kovan fırlar, döner, yere düşüp seker ve birkaç saniye kalır.
// Çap başına tek çizim çağrısı (örneklenmiş ağ); hiç kovan yokken hiçbir şey çizilmez, atışta yeni nesne oluşmaz. Birinci şahısta kovan silahla aynı sahnede uçar.
import * as THREE from './lib/three.module.js';
import { kovanGeo, fisekMat } from './esya3d.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, _m = new THREE.Matrix4(), _s = new V3(), _r = new V3(), _u = new V3(), _p = new V3(), _d = new Q4(), UST = new V3(0, 1, 0), rnd = (a, b) => a + Math.random() * (b - a);
let kovM = null; // kovanların kendi malzemesi: yerdeki fişeklerle ortak olunca her karede iki kez gölgelendirici seçiliyordu
export function kovanKur(sahne, vmSahne, C) { // C: silah(ad) → SILAH kaydı, cap(ad), zemin(x, z, y), kurma(ad) → sürgü elle çekilen silahta gecikme (sn)
  const havuz = (sah, N, olcek, omur) => { const T = {}, B = [], tur = cap => T[cap] ||= (() => { const g = kovanGeo(cap), m = new THREE.InstancedMesh(g, kovM ||= fisekMat().clone(), N); m.instanceMatrix.setUsage(THREE.DynamicDrawUsage); m.frustumCulled = false; m.count = 0; m.castShadow = false; sah.add(m); return { m, L: [] }; })(); return { tur,
    ekle(cap, p, v, bek) { const h = tur(cap), k = h.L.length >= N ? h.L.shift() : { p: new V3(), v: new V3(), q: new Q4(), w: new V3() }; k.p.copy(p); k.v.copy(v); k.q.setFromUnitVectors(UST, _r.set(rnd(-.3, .3), rnd(-.2, .2), -1).normalize()); k.w.set(rnd(-9, 9), rnd(-16, 16), rnd(12, 26)); k.t = -(bek || 0); k.yer = null; k.dur = false; h.L.push(k); },
    adim(dt, yer) { for (const c in T) { const h = T[c], L = h.L; while (L.length && L[0].t > omur) B.push(L.shift()); B.length = 0; let n = 0; for (const k of L) { k.t += dt; if (k.t < 0) continue; if (!k.dur) { k.v.y -= 9.8 * dt; k.p.addScaledVector(k.v, dt); const w = k.w.length(); if (w > .01) k.q.premultiply(_d.setFromAxisAngle(_u.copy(k.w).divideScalar(w), w * dt));
          if (yer) { if (k.yer === null) k.yer = yer(k.p.x, k.p.z, k.p.y); if (k.p.y < k.yer + .008) { k.p.y = k.yer + .008; if (k.v.y < -.9) { k.v.y *= -.34; k.v.x *= .55; k.v.z *= .55; k.w.multiplyScalar(.5); k.yer = yer(k.p.x, k.p.z, k.p.y + .3); } else { k.dur = true; k.q.setFromUnitVectors(UST, _r.set(k.w.x || 1, 0, k.w.y || .3).normalize()); } } } }
        const s = olcek * Math.min(1, (omur - k.t) / .25); _m.compose(k.p, k.q, _s.setScalar(Math.max(.001, s))); h.m.setMatrixAt(n++, _m); } h.m.count = n; h.m.visible = n > 0; if (n) h.m.instanceMatrix.needsUpdate = true; } },
    sil() { for (const c in T) { T[c].L.length = 0; T[c].m.count = 0; T[c].m.visible = false; } }, get say() { let n = 0; for (const c in T) n += T[c].L.length; return n; } }; };
  const dunya = havuz(sahne, 18, 1.35, 3.2), goz = havuz(vmSahne, 8, 1, 1.1), geri = ad => { const s = C.silah(ad); return s ? Math.max(.1, s.muz[2] - s.kabza[2] - .13) : .4; };
  return { dunya, goz,
    // (151) yükleme ekranı: çap başına ağlar iki sahnede de önceden kurulur; ilk atışta geometri ve gölgelendirici işi kalmaz
    isindir(L) { for (const cap of new Set(L.filter(Boolean))) for (const h of [dunya.tur(cap), goz.tur(cap)]) { h.m.count = 0; h.m.visible = true; } },
    // mz: namlu ucu, d: atış yönü (dünya)
    at(mz, d, ad) { const cap = C.cap(ad); if (!cap || mz.distanceToSquared(C.goz()) > 1600) return; _r.crossVectors(d, UST).normalize(); _u.crossVectors(_r, d).normalize(); _p.copy(mz).addScaledVector(d, -geri(ad)).addScaledVector(_r, .035).addScaledVector(_u, .02); dunya.ekle(cap, _p, _s.set(0, 0, 0).addScaledVector(_r, rnd(1.5, 2.3)).addScaledVector(_u, rnd(1.3, 2)).addScaledVector(d, rnd(-.5, .1)), C.kurma(ad)); },
    // birinci şahıs: n = namlunun silah sahnesindeki yeri (−Z ileri)
    gozde(n, ad) { const cap = C.cap(ad); if (!cap) return; goz.ekle(cap, _p.set(n.x + .03, n.y + .012, Math.min(n.z + geri(ad), -.2)), _s.set(rnd(.75, 1.1), rnd(1.15, 1.5), rnd(-.25, .05)), C.kurma(ad)); },
    guncelle(dt) { dunya.adim(dt, C.zemin); goz.adim(dt, null); }, sil() { dunya.sil(); goz.sil(); } };
}

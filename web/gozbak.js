// SON CEPHE – göz butonu (serbest bakış): basılı tutup sürükleyince yalnız kamera döner; karakterin yönü, yürüyüşü ve atış yönü değişmez.
// Bırakınca kamera kısa yoldan yumuşakça öne döner. 1. ve 3. şahıs, araç, serbest düşüş ve paraşüt. Dürbün açıkken çalışmaz.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, UST = new V3(0, 1, 0), SAG = new V3(1, 0, 0), sar = a => Math.atan2(Math.sin(a), Math.cos(a)), clamp = (x, a, b) => x < a ? a : x > b ? b : x;
export function gozBakKur(C) { // C: { camera, vmCam, rayBoxes, groundAt, uygun() }
  const p0 = new V3(), q0 = new Q4(), R = new Q4(), R2 = new Q4(), D = new V3(), P = new V3(), M0 = new THREE.Matrix4(), BIR = new V3(1, 1, 1); let bas = null, bq = null;
  const G = { uygun: C.uygun, tut: false, y: 0, p: 0, acik: false, uz: 0, p0, q0, // p0/q0: kameranın göz butonu olmasaydı durduğu yer (nişan ve mermi hep buradan)
    bas() { if (!C.uygun()) return false; G.y = sar(G.y); return G.tut = true; }, birak() { G.tut = false; G.y = sar(G.y); }, sifirla() { G.tut = G.acik = false; G.y = G.p = 0; C.vmCam.quaternion.identity(); },
    // sınır: 3. şahısta tam tur; 1. şahısta omuz üstünden arkaya kadar
    cevir(dx, dy, egim, sinir) { G.y -= dx; if (sinir) G.y = clamp(G.y, -sinir, sinir); G.p = clamp(egim + G.p - dy, -1.2, 1.0) - egim; },
    yon: () => D.set(0, 0, -1).applyQuaternion(G.acik ? q0 : C.camera.quaternion).clone(), yer: () => G.acik ? p0 : C.camera.position,
    namlu: v => G.acik ? v.applyMatrix4(M0) : C.camera.localToWorld(v),
    // kamera yerleştikten sonra, çizimden önce. mer: çevresinde dönülen nokta (3. şahıs) ya da null (1. şahıs: olduğu yerde döner)
    kare(dt, mer) { const k = C.camera; if (G.tut && !C.uygun()) G.birak(); if (!G.tut && (G.y || G.p)) { const e = Math.exp(-dt * 13); G.y = Math.abs(G.y) < .004 ? 0 : G.y * e; G.p = Math.abs(G.p) < .004 ? 0 : G.p * e; }
      G.acik = G.y !== 0 || G.p !== 0; if (!G.acik) { C.vmCam.quaternion.identity(); return; }
      p0.copy(k.position); q0.copy(k.quaternion); M0.compose(p0, q0, BIR); k.quaternion.premultiply(R.setFromAxisAngle(UST, G.y)).multiply(R2.setFromAxisAngle(SAG, G.p)); C.vmCam.quaternion.copy(q0).invert().multiply(k.quaternion); // eldeki silah gövdenin baktığı yerde kalır
      if (!mer) return; P.copy(p0).sub(mer); const uz = Math.max(G.uz, P.length()); if (uz < .05) return; P.applyQuaternion(R.copy(k.quaternion).multiply(R2.copy(q0).invert())).normalize(); const d = Math.max(.4, Math.min(uz, C.rayBoxes(mer, P, uz + .3).t - .25)); k.position.copy(mer).addScaledVector(P, d);
      const g = C.groundAt(k.position.x, k.position.z, k.position.y) + .28; if (k.position.y < g) k.position.y = g; },
    // (105) Ali'nin kamerası kendi serbest bakışını hesaplar; nişanın geldiği yer (p0, q0) buradan okunmayı sürdürür
    disari(acik, y, p, asil, q) { G.tut = false; G.acik = acik; G.y = acik ? y : 0; G.p = acik ? p : 0; C.vmCam.quaternion.identity(); if (acik) { p0.copy(asil); q0.copy(q); M0.compose(p0, q0, BIR); } },
    // kendi karakterin başı baktığın yana döner (yalnız çizim için; sonra geri alınır)
    kafa(rig) { bas = null; if (!G.acik || !rig?.root.visible || rig.sade) return; const h = rig.bones.Head; if (!h?.parent) return; bas = h; bq = (bq || new Q4()).copy(h.quaternion); h.parent.getWorldQuaternion(R).invert(); D.copy(UST).applyQuaternion(R); h.quaternion.premultiply(R2.setFromAxisAngle(D, clamp(sar(G.y), -1.15, 1.15))); }, geri() { if (bas) { bas.quaternion.copy(bq); bas = null; } } };
  return G; }

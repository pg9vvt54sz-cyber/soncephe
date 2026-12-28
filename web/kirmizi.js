// SON CEPHE – kırmızı bölge: yaklaşık 7 dakikada bir haritanın rastgele bir yerine havadan bomba yağar.
// Yer, saat ve bombaların düştüğü noktalar sunucudan gelir (mac.js 'kb' / 'kbb'); sunucusuz tek başına oyunda aynı işi buradaki sayaç yapar.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, ARA = 420, UYARI = 12, SURE = 48, DUS = 1.6, YUK = 170;
let _g = null; // havan mermisi: tek geometri, burnu aşağıda
function mermiGeo() { if (_g) return _g; const n = [[0, -.72], [.09, -.6], [.16, -.36], [.17, .05], [.12, .4], [.07, .52], [.16, .56], [.16, .78], [.05, .78]].map(([x, y]) => new THREE.Vector2(x, y)); return _g = new THREE.LatheGeometry(n, 10).scale(1.5, 1.5, 1.5); }
export function kirmiziKur(C) { // C: scene, camera, play, msg, explosion(v, r, hasar), player(), T(), zemin(x,z,y), cevrimici(), acik() alanlı harita mı, sinir(), hedef() sıradaki daire, saha(), $
  const L = [], K = { z: null, L }, bos = [], m = new THREE.MeshStandardMaterial({ color: 0x2f342c, roughness: .55, metalness: .5 }), el = C.$('kirmiziU'); let no = 0, sonra = 0, yaz = '', yT = 0;
  const saatler = () => K.z ? C.T() - K.z.t0 : -1;
  // z: [kaçıncı, x, z, yarıçap, uyarı sn, süre sn], yas: açılalı geçen saniye
  K.ac = (z, yas = 0) => { K.z = { n: z[0], x: z[1], z: z[2], r: z[3], uy: z[4], sn: z[5], t0: C.T() - yas }; const p = C.player(); if (yas > z[4] || !p) return; const ic = Math.hypot(p.pos.x - z[1], p.pos.z - z[2]) < z[3]; C.msg(ic ? 'KIRMIZI BÖLGEDESİN · Buradan uzaklaş ya da bir eve gir' : 'Kırmızı bölge açıldı · haritada kırmızı yere bomba yağacak', 3.6); if (ic) C.play('uyari', p.pos, .9); };
  // düşen tek bomba; hasar yalnız sunucusuz oyunda burada verilir
  K.bomba = (x, y, z, s = DUS, hasar = 0) => { const d = Math.hypot(x - C.camera.position.x, z - C.camera.position.z), b = { x, y, z, t: s, s, d, hasar, o: null }; if (d < 420) { b.o = bos.pop() || new THREE.Mesh(mermiGeo(), m); b.o.position.set(x, y + YUK, z); b.o.rotation.set(0, x, 0); C.scene.add(b.o); if (d < 130) C.play('fuze_islik', new V3(x, y + 12, z), .9, 1.15, 170, { ref: 10 }); } L.push(b); };
  const patla = b => { const v = new V3(b.x, b.y + .15, b.z); if (b.d < 520 || b.hasar) C.explosion(v, 9.5, b.hasar, null, b.d > 90 ? 4 : 8); else C.play('patlama', v, 1, .8, 900, { ref: 40 }); };
  K.guncelle = dt => { for (let i = L.length - 1; i >= 0; i--) { const b = L[i]; b.t -= dt; if (b.o) b.o.position.y = b.y + YUK * Math.max(0, b.t) / b.s; if (b.t > 0) continue; if (b.o) { C.scene.remove(b.o); bos.push(b.o); } L.splice(i, 1); patla(b); }
    const y = saatler(); if (K.z && y > K.z.uy + K.z.sn + 2) K.z = null; if (!C.cevrimici() && C.acik()) yerel(y);
    if ((yT -= dt) > 0) return; yT = .25; const p = C.player(), ic = K.z && p?.alive && C.saha() && Math.hypot(p.pos.x - K.z.x, p.pos.z - K.z.z) < K.z.r, w = ic ? (y < K.z.uy ? `KIRMIZI BÖLGE · ${Math.ceil(K.z.uy - y)} sn sonra bomba yağacak` : 'KIRMIZI BÖLGE · Bomba yağıyor') : ''; if (w !== yaz) { yaz = w; if (el) { el.textContent = w; el.style.display = w ? 'block' : 'none'; } } };
  // sunucusuz oyun
  function yerel(y) { const t = C.T(); if (K.z) { if (y < K.z.uy || y > K.z.uy + K.z.sn || t < sonra) return; sonra = t + .42 + Math.random() * .38; const a = Math.random() * 6.283, k = Math.sqrt(Math.random()) * K.z.r, x = K.z.x + Math.cos(a) * k, z = K.z.z + Math.sin(a) * k; K.bomba(x, C.zemin(x, z, 60), z, DUS, 125); return; }
    if (t < (no + 1) * ARA) return; no++; const h = C.hedef(), [X, Z] = C.sinir(), p = C.player(); if (h && h.r < 60) return; const R = Math.min(X > 2000 ? 220 : 150, (h?.r || 1e4) * .5), a = Math.random() * 6.283, k = Math.random() < .5 ? R : Math.min(X, Z) * .6, s = v => Math.max(60 - X, Math.min(X - 60, v)); K.ac([no, s(p.pos.x + Math.cos(a) * k), s(p.pos.z + Math.sin(a) * k), Math.round(R), UYARI, SURE]); sonra = 0; }
  // iki haritada: yanıp sönen kırmızı alan
  K.harita = (g, tx, tz, b, mm) => { if (!K.z) return; const z = K.z, rx = Math.max(3, Math.abs(tx(z.r) - tx(0))), rz = Math.max(3, Math.abs(tz(z.r) - tz(0))), n = .5 + .5 * Math.sin(C.T() * 5), k = mm ? 1 : Math.max(.8, b * .7); g.save(); g.beginPath(); g.ellipse(tx(z.x), tz(z.z), rx, rz, 0, 0, 6.2832); g.fillStyle = `rgba(255,24,16,${(.34 + .16 * n).toFixed(2)})`; g.fill(); g.lineWidth = 4 * k; g.strokeStyle = '#ff2416'; g.stroke(); g.lineWidth = 1.4 * k; g.strokeStyle = 'rgba(255,225,215,.9)'; g.stroke(); g.restore(); };
  K.isindir = derle => { const g = new THREE.Group(); g.add(new THREE.Mesh(mermiGeo(), m)); derle(g); }; // ilk bomba oyunu takmasın
  K.temizle = () => { K.z = null; no = sonra = 0; for (const b of L) if (b.o) { C.scene.remove(b.o); bos.push(b.o); } L.length = 0; yaz = ''; if (el) el.style.display = 'none'; };
  return K; }

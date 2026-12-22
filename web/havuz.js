// SON CEPHE – nesne havuzu: mermi izi, namlu alevi, duman, kan ve patlama sprite'ları. Nesneler silinmez, geri konup yeniden kullanılır:
// her atışta yeni geometri/malzeme oluşmaz, çöp toplama takılması olmaz ve son sprite silinince gölgelendiricinin silinip sonraki atışta yeniden derlenmesi önlenir.
import * as THREE from './lib/three.module.js';
export function havuzKur(scene) {
  const bosS = [], bosI = [], tum = []; const say = { uretilen: 0, yeniden: 0 };
  const al = (L, yap) => { const o = L.pop(); if (o) { say.yeniden++; return o; } say.uretilen++; const y = yap(); tum.push(y); return y; };
  return { say, get bosta() { return bosS.length + bosI.length; }, get toplam() { return tum.length; },
    sprite(tex, op) { const s = al(bosS, () => { const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: tex, transparent: true, depthWrite: false })); s.userData.h = bosS; return s; }), m = s.material; m.map = tex; m.blending = op.add ? THREE.AdditiveBlending : THREE.NormalBlending; m.color.set(op.color || 0xffffff); m.opacity = op.op ?? 1; m.rotation = 0; s.visible = true; scene.add(s); return s; },
    iz(a, b, m0) { const l = al(bosI, () => { const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.BufferAttribute(new Float32Array(6), 3).setUsage(THREE.DynamicDrawUsage)); const l = new THREE.Line(g, m0.clone()); l.frustumCulled = false; l.userData.h = bosI; return l; }), P = l.geometry.attributes.position; P.setXYZ(0, a.x, a.y, a.z); P.setXYZ(1, b.x, b.y, b.z); P.needsUpdate = true; l.material.color.copy(m0.color); l.material.opacity = m0.opacity; scene.add(l); return l; },
    birak(o) { scene.remove(o); const h = o.userData.h; if (h) { if (h.length < 96 && !h.includes(o)) h.push(o); } else { o.material?.dispose(); o.geometry?.dispose?.(); } },
    bosalt() { for (const h of [bosS, bosI]) while (h.length > 4) { const o = h.pop(); tum.splice(tum.indexOf(o), 1); o.material.dispose(); if (o.isLine) o.geometry.dispose(); } } }; // düşük bellek uyarısı: birkaçı kalır (gölgelendirici silinmesin)
}

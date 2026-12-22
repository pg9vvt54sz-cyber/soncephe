// SON CEPHE – daralan bölgenin görünümü: haritalarda daireler, sahada yarı saydam duvar, süre yazısı ve dışarıda kalana uyarı.
import * as THREE from './lib/three.module.js';
import { bolgeKur } from './bolge.js';
export function bolgeCizKur(C) { // C: $, scene, camera, TOUCH, player(), T() maç saniyesi, hasar(n) (yalnız çevrimdışı), saha() oyunda mı
  const { $, scene, camera } = C, el = $('bolgeT'), uy = $('bolgeU'), D = {}; let top = {}, B = null, yT = 0, son = '', hT = 0, sonU = '';
  const mat = new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, fog: false, uniforms: { t: { value: 0 }, uz: { value: 300 } },
    vertexShader: 'varying vec3 w; varying float y; void main(){ y = uv.y; vec4 p = modelMatrix * vec4(position, 1.0); w = p.xyz; gl_Position = projectionMatrix * viewMatrix * p; }',
    fragmentShader: 'uniform float t, uz; varying vec3 w; varying float y; void main(){ float d = distance(w, cameraPosition), s = 0.5 + 0.5 * sin(w.y * 0.9 - t * 1.6), a = (0.34 - 0.22 * y) * (0.75 + 0.25 * s) * (1.0 - smoothstep(uz * 0.45, uz * 0.95, d)) * (1.0 - smoothstep(0.72, 1.0, y)); a += 0.35 * exp(-w.y * 1.4) * (1.0 - smoothstep(uz * 0.4, uz * 0.9, d)); gl_FragColor = vec4(0.24, 0.62, 1.0, a); }' });
  const duvar = new THREE.Mesh(new THREE.CylinderGeometry(1, 1, 60, C.TOUCH ? 72 : 120, 1, true).translate(0, 30, 0), mat); duvar.frustumCulled = false; duvar.renderOrder = 5; duvar.visible = false; scene.add(duvar);
  const dk = s => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`;
  const A = { get acik() { return !!B; }, D, basla(tohum, X, Z, ac) { B = ac ? bolgeKur(tohum, X, Z) : null; yT = hT = 0; top = {}; son = sonU = ''; el.textContent = uy.textContent = ''; el.style.display = B ? '' : 'none'; uy.style.display = duvar.visible = false; if (!B) return; B.an(0, D); },
    // sayaç her zaman mini haritanın hemen altında durur (mini harita taşınınca onunla gider; altta yer yoksa üstüne geçer)
    yer() { const m = C.kutu($('mm')), h = C.kutu($('hud')); if (!m.width || !el.offsetParent) return; const a = m.top - h.top + m.height, y = a + 20 > h.height ? m.top - h.top - 19 : a; Object.assign(el.style, { left: m.left - h.left + 'px', right: 'auto', top: y + 'px', width: m.width + 'px' }); },
    bitir() { B = null; el.style.display = uy.style.display = 'none'; duvar.visible = false; },
    guncelle(dt) { if (!B) return; const saha = C.saha(), t = C.T(); B.an(t, D); const p = C.player(); duvar.visible = saha && D.var_ && D.r > 0.5; if (duvar.visible) { duvar.position.set(D.x, -1, D.z); duvar.scale.set(D.r, 1, D.r); mat.uniforms.t.value = t % 1000; mat.uniforms.uz.value = camera.far; }
      if ((yT -= dt) > 0) return; yT = 0.25; const u = p && p.alive && saha ? Math.hypot(p.pos.x - D.x, p.pos.z - D.z) - D.r : -1, y = !saha ? '' : D.i > 6 ? 'BÖLGE KAPANDI' : `${D.dar ? 'DARALIYOR' : 'ALAN'}<b>${dk(D.kalan)}</b><i style="width:${Math.round(100 * Math.min(1, D.kalan / (top[D.i + (D.dar ? 9 : 0)] ||= Math.max(1, D.kalan))))}%"></i>`; if (y !== son) { const ilk = !son; son = y; el.innerHTML = y; el.className = D.dar ? 'darl' : ''; if (ilk && y) A.yer(); } // 'dar' adı dar ekran stiliyle çakışır
      const w = u > 0 ? `GÜVENLİ BÖLGEYE GİR · ${Math.ceil(u)} m` : ''; if (w !== sonU) { sonU = w; uy.textContent = w; uy.style.display = w ? 'block' : 'none'; }
      if (u > 0 && D.hasar && p.state === 'ground') C.hasar(D.hasar * 0.25); },
    // iki haritada: dışarısı mavi gölgeli, sıradaki daire beyaz, bölgeye giden kısa yol kesik çizgi
    harita(g, tx, tz, b, mm) { if (!B || !D.var_) return; const o = Math.abs(tx(1) - tx(0)), k = mm ? 1 : b * 0.7, cx = tx(D.x), cz = tz(D.z), r = D.r * o; g.save(); g.beginPath(); g.rect(-9e3, -9e3, 18e3, 18e3); g.arc(cx, cz, r, 0, 6.2832, true); g.fillStyle = 'rgba(30,96,220,.26)'; g.fill('evenodd'); g.lineWidth = 2.2 * k; g.strokeStyle = '#3f9bff'; g.beginPath(); g.arc(cx, cz, r, 0, 6.2832); g.stroke();
      if (D.i < 7) { const hx = tx(D.hx), hz = tz(D.hz), hr = Math.max(1.5, D.hr * o); g.strokeStyle = '#fff'; g.beginPath(); g.arc(hx, hz, hr, 0, 6.2832); g.stroke(); const p = C.player(), px = tx(p.pos.x), pz = tz(p.pos.z), L = Math.hypot(hx - px, hz - pz); if (L > hr && Math.abs(p.pos.z) < 1000) { g.setLineDash([5 * k, 4 * k]); g.lineWidth = 1.6 * k; g.beginPath(); g.moveTo(px, pz); g.lineTo(px + (hx - px) * (1 - hr / L), pz + (hz - pz) * (1 - hr / L)); g.stroke(); } } g.restore(); } };
  el.style.display = uy.style.display = 'none'; return A;
}

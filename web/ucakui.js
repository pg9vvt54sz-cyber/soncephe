// SON CEPHE – uçak ve atlayış ekranı: soldaki "Uçaktaki Oyuncu" sayacı ve ATLA butonu, uçağın 5 boyası, uçağı izleyen rütbe kartı,
// takım numaraları, serbest düşüşte irtifa/hız çubukları ve yuvarlak "Aç" (paraşüt) butonu. Uçuşun kendisi giris.js'te, sayılar sunucudadır (mac.js › go.ds, go.uk, 'ucs').
import * as THREE from './lib/three.module.js';
import { bayrak } from './bayrak.js';
import { rozet, kademeAd, sezonNo, grupNo, FATIH } from './kademe.js';
export const UCAK_DESEN = [['alev', 'Alev Kanat'], ['okyanus', 'Okyanus'], ['kartal', 'Altın Kartal'], ['neon', 'Neon Fırtına'], ['bozkurt', 'Bozkurt']];
export const desenNo = (go, r = Math.random) => Number.isInteger(go?.ds) && UCAK_DESEN[go.ds] ? go.ds : Number.isInteger(go?.s) ? Math.abs(go.s) % UCAK_DESEN.length : r() * UCAK_DESEN.length | 0;
const ATLAYAN = '<svg viewBox="0 0 48 48" aria-hidden="true" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round"><circle cx="36.500" cy="17.500" r="4" fill="currentColor" stroke="none"/><path d="M31.500 21.500 20 25.500" stroke-width="7"/><path d="M30.500 20 23.500 12.500 16 11M31 24.500 35 32.500 42 35" stroke-width="3.600"/><path d="M20 24 11 21 4.500 24.500M20.500 27.500 13 32 7.500 38.500" stroke-width="4.200"/></svg>';
export const PARASUT = '<svg viewBox="0 0 48 48" aria-hidden="true" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round"><path d="M5 22C5 11.500 13.500 5 24 5s19 6.500 19 17c-3-2.800-6.600-2.800-9.500 0-2.800-2.800-6.700-2.800-9.500 0-2.800-2.800-6.700-2.800-9.500 0C11.600 19.200 8 19.200 5 22Z" fill="currentColor" stroke-width="1.600"/><path d="M5.500 23.500 22 38M42.500 23.500 26 38M15 24l7.500 13M33 24l-7.500 13" stroke-width="1.800"/><path d="M21 37h6v6h-6z" fill="currentColor" stroke-width="1.600"/></svg><b>Aç</b>';
// ---- boya: yalnız o maçın deseni yüklenir; gelene kadar (ya da dosya yoksa) uçağın kendi dokusu görünür
let D = { no: -1, t: null, s: null };
export function desenYukle(no) { if (D.no === no && D.s) return D.s; D.t?.dispose(); const d = D = { no, t: null, s: null }; return d.s = new THREE.TextureLoader().loadAsync('img/ucak/' + UCAK_DESEN[no][0] + '.webp').then(t => { t.flipY = false; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; if (D !== d) { t.dispose(); return null; } return d.t = t; }).catch(() => { d.no = -1; return null; }); }
export function desenBirak() { D.t?.dispose(); D = { no: -1, t: null, s: null }; }
export function desenUygula(uc, no) { return desenYukle(no).then(t => { if (!t || !uc) return false; uc.traverse(o => { if (!o.isMesh) return; const m = o.material.clone(); m.map = t; m.roughness = .5; m.needsUpdate = true; o.material = m; }); uc.userData.desen = no; return true; }); }

export function ucakUiKur(C) { // C: $, camera, player(), GIRIS(), MC(), TAK(), NET, units, esc, RENK, takip()
  const $ = C.$, hud = $('hud'), yap = (id, h, k = hud) => { const e = document.createElement('div'); e.id = id; e.innerHTML = h; k.append(e); return e; };
  const at = yap('ucAt', `<small id="ucSay"></small><button id="ucAtla" class="tc" aria-label="Uçaktan atla">${ATLAYAN}<i id="ucGs"></i></button><span id="ucYz">Atla</span>`), kat = yap('ucKat', '', $('etiketler')), kart = document.createElement('div'), nol = document.createElement('div'); kart.id = 'ucKart'; nol.id = 'ucNo'; kat.append(nol, kart);
  const tk = document.createElement('button'); tk.id = 'ucTk'; tk.innerHTML = `${PARASUT.replace(/<b>.*/, '')}<b>Takip Et</b>`; $('teamBox').append(tk);
  const irt = $('irt'); if (irt) irt.innerHTML = `<div class="ug ugA"><i></i><u></u><b id="irtM"></b><em>İrtifa</em></div><div class="ug ugH"><i></i><b id="irtK"></b><em>Hız</em></div>`;
  const v = new THREE.Vector3(), yaz = (e, k, val, f) => { if (e['_' + k] !== val) { e['_' + k] = val; f(val); } };
  const atlaBas = e => { e.preventDefault(); e.stopPropagation(); if (document.body.classList.contains('editing')) return; const g = C.GIRIS(); if (g.faz !== 'ucak') return; g.iste = true; g.atla(); };
  $('ucAtla').addEventListener('pointerdown', atlaBas);
  // "Takip Et": tek arkadaş varsa doğrudan onu takip eder; birden çoksa satırların yanındaki TAKİP seçimlerini açar
  tk.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); const T = C.takip(), M = C.MC(); if (T.i >= 0) { T.birak(); return; } const L = M.uyeler.filter(o => !o.t || (o.t[2] && o.t[8])); if (L.length === 1) M.m({ k: 'tkp', i: L[0].i }); else document.body.classList.toggle('tkAc'); });
  // dünyadaki nokta → ekran (arkadaysa null)
  const ekran = p => { v.copy(p).applyMatrix4(C.camera.matrixWorldInverse); if (v.z > -1) return null; v.applyMatrix4(C.camera.projectionMatrix); return [(v.x * .5 + .5) * innerWidth, (.5 - v.y * .5) * innerHeight]; };
  // uçakta kalan kişi: sunucu bildirir; sunucusuz oyunda botların atlama noktası uçuş çizgisinden bulunur (sunucudaki hesapla aynı)
  function say(g) { const M = C.MC(); if (M.acik) return M.ucs ?? null; const [x, z, a] = g.r, yol = (g.sure - 6) * g.hiz; let n = C.player().state === 'ucak' ? 1 : 0; for (const b of C.units.bots) if (b.alive && (b.pos.x - x) * Math.sin(a) + (b.pos.z - z) * Math.cos(a) > yol) n++; return n; }
  function kartYaz(g) { const k = g.uk; if (!k || !Number.isInteger(k.kd) || grupNo(k.kd) < 4) { kart.innerHTML = ''; return; }
    kart.innerHTML = `<span class="ukS${k.kd >= FATIH ? ' f' : ''}"><i>SNCH ${sezonNo() ? 'S' + sezonNo() + ' ' : ''}${C.esc(k.kd >= FATIH ? 'Fatih' : kademeAd(k.kd))}</i></span><div class="ukB"><p>${bayrak(k.ul)}<b>${C.esc(k.n)}</b>${rozet(k.kd, 22)}<em><svg viewBox="0 0 20 20" aria-hidden="true"><circle cx="10" cy="10" r="8.500" fill="#f5b52a" stroke="#8a5a0a" stroke-width="1.400"/><path d="M10 4.800l1.600 3.300 3.600.5-2.600 2.500.6 3.600L10 13l-3.200 1.700.6-3.600-2.600-2.500 3.600-.5z" fill="#fff3c4"/></svg>${(k.kp | 0).toLocaleString('tr-TR')}</em></p><small>${UCAK_DESEN[g.ds][1]} Uçak Kaplaması</small></div>`; }
  const U = { kart, desen: UCAK_DESEN,
    // her kare: sınıflar, sayaç, kart ve numaraların yeri
    guncelle() { const g = C.GIRIS(), p = C.player(), uc = !!p && p.alive !== false && p.state === 'ucak' && g.faz === 'ucak' && !!g.uc, hv = !!p && p.state === 'air', B = document.body.classList; yaz(U, 'uc', uc, x => { B.toggle('ucakta', x); if (!x) B.remove('tkAc'); if (!x) kat.style.display = 'none'; }); yaz(U, 'hv', hv, x => B.toggle('dusus', x)); if (!uc) return;
      const n = say(g), k = Math.ceil(6 - g.sure), son = Math.ceil(g.oto - g.sure), M = C.MC(), T = C.takip(); yaz(U, 'n', n, x => { $('ucSay').textContent = x == null ? '' : 'Uçaktaki Oyuncu: ' + x; }); yaz(U, 'k', k > 0 ? k : 0, x => { $('ucAtla').classList.toggle('bek', x > 0); $('ucGs').textContent = x || ''; }); yaz(U, 's', son <= 10 ? son : 0, x => { $('ucYz').textContent = x > 0 ? 'Atla · ' + x : 'Atla'; });
      yaz(U, 't', M.acik && M.uyeler.length ? T.i >= 0 ? 2 : 1 : 0, x => { tk.style.display = x ? '' : 'none'; tk.querySelector('b').textContent = x === 2 ? 'Takibi Bırak' : 'Takip Et'; tk.classList.toggle('ac', x === 2); if (x === 2) B.remove('tkAc'); });
      yaz(U, 'kr', g.uk ? g.uk.n + g.uk.kd + g.uk.kp + g.ds : '-', () => kartYaz(g));
      // kuyruk noktası: kart kuyruğun üst yanında, numaralar kuyruk ucunun altında
      const L = g.uc.userData.size.z, P = g.uc.position, q = p3.copy(P).addScaledVector(g.yon, -L * .44); q.y += L * .22; const e = g.kamHazir ? ekran(q) : null, no = []; if (M.acik) { for (const o of M.uyeler) if (!o.t || (o.t[2] && M.U.get(o.i)?.durum !== 2 && M.U.get(o.i)?.durum !== 3)) no.push(o.no); if (no.length) no.push(C.TAK().no(C.NET.gid) || 1); no.sort(); }
      kat.style.display = e ? '' : 'none'; if (!e) return; const kw = kart.innerHTML ? kart.offsetWidth : 0, kx = Math.max(230, Math.min(innerWidth - 14 - kw, e[0] + 12)), ky = Math.max(kx + kw > innerWidth - 160 ? 146 : 64, Math.min(innerHeight - 110, e[1] - 8)); /* sağ üstte mini harita var */ kart.style.transform = `translate(${kx.toFixed(1)}px,${ky.toFixed(1)}px)`;
      yaz(U, 'no', no.join(), () => { nol.innerHTML = no.map(x => `<i style="--r:${C.RENK[x] || '#fff'}">${x}</i>`).join(''); }); if (no.length) { q.copy(P).addScaledVector(g.yon, -L * .40); q.y += L * .06; const f = ekran(q); if (f) nol.style.transform = `translate(${f[0].toFixed(1)}px,${f[1].toFixed(1)}px) translate(-50%,0)`; } },
    kapat() { document.body.classList.remove('ucakta', 'dusus', 'tkAc'); U._uc = U._hv = undefined; kat.style.display = 'none'; } };
  const p3 = new THREE.Vector3(); return U; }

// SON CEPHE – maçta dürbün taşıma: her silahın kendi dürbünü ve yan nişangâhı, çantadaki boştaki dürbünler, takma/çıkarma/geçiş, uzaktaki oyuncunun dürbünü.
// p.scopes: çantada boşta duranlar · p.tk: { silah: { a: ana dürbün, y: 1 yan nişangâh } } · p.yanA: şu an yan nişangâhtan bakılıyor
import { yeniKayit } from './silahlar.js';
import * as DR from './durbun.js';
import { ANA, RAY, durbunMu } from './durbun.js';
export { durbunMu };
import { ikizMi, ile } from './ikiz.js';
const ikzBos = (p, k) => ikizMi(p) && p.ikz && uyar(p.slots[0], k) && (k === 'yan' ? !p.ikz.tk?.y : !p.ikz.tk?.a); // aynı silahtan ikincisinde yer var mı
// Refleks nişangâh ('kirmizi') her silahta takılıdır. 3x/4x/6x taarruz tüfekleri, UMP, M249 ve keskin nişancılara, 8x yalnız keskin nişancıya; Uzi, pompalı ve tabancaya yalnız lazer nişangâh (refleks) takılır. 2x ve holografik kalktı, ağdaki yerleri durur.
const NISANCI = ['Kar98', 'M24', 'AWM'], TAARRUZ = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'UMP', ...NISANCI], KISIT = { x2: [], holo: [], x3: TAARRUZ, x4: TAARRUZ, x6: TAARRUZ, x8: NISANCI, yan: TAARRUZ }, yeniD = k => k === 'x2' ? 'x3' : k === 'holo' ? 'kirmizi' : k; // eski kayıttaki 2x 3x olur, holografik refleks nişangâha döner
export const uyar = (g, k) => !!RAY[g] && durbunMu(k) && (!KISIT[k] || KISIT[k].includes(g));
const kod = t => t ? (ANA.indexOf(t.a) + 1) | (t.y ? 8 : 0) : 0; // ağda 4 bit: 0-7 ana dürbün, 8 yan nişangâh
export const kodu = p => kod(p?.tk?.[p.gun]);
export function durbunCantaKur(C) { // C: $, GUNS, SCOPES, SILAH, msg, oyuncu(), play, degisti()
  const ad = k => C.SCOPES[k][0], T = (p, g) => (p.tk ||= {})[g] ||= {}, bosta = (p, k) => p.scopes.includes(k);
  const etkin = p => { const t = p.tk?.[p.gun]; return p.gun === 'YOK' ? 'demir' : p.yanA && t?.y ? 'yan' : t?.a || 'kirmizi'; };
  function yenile() { const p = C.oyuncu(); if (!p) return; p.scope = etkin(p); const t = p.tk?.[p.gun]; { const y = C.SCOPES[p.scope === 'yan' ? t?.a || 'kirmizi' : p.scope][2]; for (const e of document.querySelectorAll('#s1 .drb,#s2 .drb,#bDur b')) e.textContent = y; } }
  const A = { DR, uyar, etkin, yenile, kodu: () => kodu(C.oyuncu()),
    // g silahına tak: eskisi çantaya döner
    tak(g, k, ses = true) { const p = C.oyuncu(); if (!uyar(g, k)) { C.msg(k === 'x8' ? '8x yalnız keskin nişancı tüfeğine takılır' : KISIT[k] === TAARRUZ ? `${C.SILAH[g]?.ad || g} silahına yalnız lazer nişangâh takılır` : 'Bu silaha takılmaz', 1.6); return false; } const i = p.scopes.indexOf(k); if (i < 0) return false; p.scopes.splice(i, 1); const t = T(p, g); if (k === 'yan') t.y = 1; else { if (t.a) p.scopes.push(t.a); t.a = k; } if (p.gun === g) p.yanA = false; yenile(); if (ses) { C.play('silah_cek', null, .4, 1.3); C.msg(`${ad(k)} · ${C.SILAH[g].ad} silahına takıldı`, 1.4); } return true; },
    cikar(g, y) { const p = C.oyuncu(), t = p.tk?.[g]; if (!t) return; if (y) { if (!t.y) return; delete t.y; p.scopes.push('yan'); if (p.gun === g) p.yanA = false; } else { if (!t.a) return; p.scopes.push(t.a); t.a = null; } yenile(); C.play('silah_cek', null, .35, 1.15); },
    // silahtan silaha: dürbün tek harekette öbür silaha geçer; orada takılı olan bu silaha uyuyorsa yer değiştirir, uymuyorsa çantaya iner
    tasi(g1, g2, y) { const p = C.oyuncu(), t1 = p.tk?.[g1], k = y ? (t1?.y ? 'yan' : null) : t1?.a; if (!k || g1 === g2 || !uyar(g2, k)) { if (k && g1 !== g2) { p.scopes.push(k); A.tak(g2, k); p.scopes.splice(p.scopes.lastIndexOf(k), 1); } return false; } const t2 = T(p, g2); if (y) { if (t2.y) return false; delete t1.y; t2.y = 1; } else { const e = t2.a || null; t2.a = k; t1.a = null; if (e) { if (uyar(g1, e)) t1.a = e; else p.scopes.push(e); } }
      p.yanA = false; yenile(); C.play('silah_cek', null, .4, 1.3); C.msg(`${ad(k)} · ${C.SILAH[g2].ad} silahına geçti`, 1.4); return true; },
    // (129) öbür yuvadaki silahta takılı mı; aktar: oradan eldekine geçer (eldeki dürbün öbürüne uyuyorsa yer değiştirir, uymuyorsa çantaya iner)
    oburde(k) { const p = C.oyuncu(); if (!p || k === 'kirmizi') return null; if (ikizMi(p) && p.gun === p.slots[0]) { if (p.ikz?.tk?.a === k) return p.gun + '~'; } return p.slots.find(g => g && g !== p.gun && p.tk?.[g]?.a === k) || null; },
    aktar(k) { const p = C.oyuncu(), g = p.gun, o = A.oburde(k); if (!o || !uyar(g, k)) return false; if (!o.endsWith('~')) return A.tasi(o, g, false); const t = T(p, g), z = p.ikz.tk; z.a = t.a || null; t.a = k; p.yanA = false; yenile(); return true; },
    // boştaki dürbünü önce eldeki, sonra diğer silaha; yer yoksa çantaya
    bosSilah(p, k) { return [p.gun, ...p.slots].find(g => g && g !== 'YOK' && uyar(g, k) && (k === 'yan' ? !p.tk?.[g]?.y : !p.tk?.[g]?.a)); },
    alinir(p, k) { return !bosta(p, k) || !!A.bosSilah(p, k) || ikzBos(p, k); },
    al(k) { const p = C.oyuncu(), g = A.bosSilah(p, k); if (k === 'kirmizi') return; const z = !g && ikzBos(p, k); p.scopes.push(k); if (g) A.tak(g, k, false); else if (z) { ile(p, q => A.tak(q, k, false)); yenile(); } C.msg(ad(k) + (g || z ? ` · ${C.SILAH[g || p.slots[0]].ad} silahına takıldı` : ' çantaya kondu'), 1.8); },
    // silah bırakılınca dürbünü çantada kalır
    sok(g) { const p = C.oyuncu(), t = p.tk?.[g]; if (!t) return; if (t.a) p.scopes.push(t.a); if (t.y) p.scopes.push('yan'); delete p.tk[g]; },
    // DÜRBÜN düğmesi: dürbünsüz → çantadakiler sırayla
    cevir() { const p = C.oyuncu(), g = p?.gun; if (!p) return; if (g === 'YOK') return C.msg('Önce bir silah bul', 1.2); if (p.scope === 'yan') return A.yan(); const t = T(p, g), L = [null, ...ANA.filter(k => t.a === k || (bosta(p, k) && uyar(g, k)))]; if (L.length < 2) return C.msg('Çantada takılacak dürbün yok', 1.2);
      const k = L[(L.indexOf(t.a || null) + 1) % L.length]; if (k) A.tak(g, k, false); else A.cikar(g); C.play('silah_cek', null, .4, 1.3); C.msg(ad(k || 'kirmizi'), 1); },
    yan() { const p = C.oyuncu(), g = p?.gun; if (!p || g === 'YOK') return; const t = p.tk?.[g]; if (!t?.y) { if (bosta(p, 'yan') && uyar(g, 'yan')) { A.tak(g, 'yan', false); } else return C.msg('Bu silahta yan nişangâh yok', 1.2); } p.yanA = !p.yanA; yenile(); C.play('ui_tik', null, .5); C.msg(ad(p.scope), 1); },
    // arena ve bekleme alanı: dürbünü olmayan uzun silahlara hazır dürbün
    hazir(p, L, k) { if (k !== 'kirmizi') for (const g of L) if (g && !p.tk?.[g] && uyar(g, k)) T(p, g).a = k; if (p === C.oyuncu()) yenile(); },
    sifirla(p) { p.scopes = []; p.tk = {}; p.yanA = false; p.scope = 'kirmizi'; },
    // çevrim içi maça geri dönüş: sunucudaki çanta kaydından
    yukle(p, d, t, c) { t = yeniKayit(t); c = yeniD(c); p.scopes = (Array.isArray(d) ? d : []).map(yeniD).filter(k => durbunMu(k) && k !== 'kirmizi'); p.tk = {}; p.yanA = false; if (t && typeof t === 'object') { for (const g in t) if (RAY[g]) { const a = yeniD(t[g]?.a); if (a && a !== 'kirmizi') { if (uyar(g, a)) T(p, g).a = a; else if (durbunMu(a)) p.scopes.push(a); } if (t[g]?.y) { if (uyar(g, 'yan')) T(p, g).y = 1; else p.scopes.push('yan'); } } } else if (durbunMu(c)) { p.scopes = p.scopes.filter(k => k !== c); A.hazir(p, [p.slots[0]], c); } yenile(); },
    // görünen her kişi için her çizimde çağrılır: bir şey değişmediyse yalnız iki karşılaştırma
    rig(u, ben) { const r = u.rig, S = r?.T?.sil; if (!S) return; const n = DR.surumNo(); for (const x in S) { if (!ben && x !== r.T.ad) continue; const o = S[x], g = o.ad, c = ben ? kod(x === g ? u.tk?.[g] : u.ikz?.tk) : r.du | 0; if (o.duC === c && o.duS === n) continue; o.duC = c; o.duS = n; const a = ANA[(c & 7) - 1]; DR.tak(o.w, g, a && uyar(g, a) ? a : 'kirmizi', !!(c & 8), true); } },
    birak() { DR.birak(); } };
  return A; }

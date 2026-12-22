// SON CEPHE – maçta dürbün taşıma: her silahın kendi dürbünü ve yan nişangâhı, çantadaki boştaki dürbünler, takma/çıkarma/geçiş, uzaktaki oyuncunun dürbünü.
// p.scopes: çantada boşta duranlar · p.tk: { silah: { a: ana dürbün, y: 1 yan nişangâh } } · p.yanA: şu an yan nişangâhtan bakılıyor
import * as DR from './durbun.js';
import { ANA, RAY, durbunMu } from './durbun.js';
export { durbunMu };
const TABANCA = ['kirmizi', 'holo'];
export const uyar = (g, k) => !!RAY[g] && durbunMu(k) && (g !== 'M1911' || TABANCA.includes(k)); // tabancaya yalnız küçük nişangâh takılır
const kod = t => t ? (ANA.indexOf(t.a) + 1) | (t.y ? 8 : 0) : 0; // ağda 4 bit: 0-7 ana dürbün, 8 yan nişangâh
export const kodu = p => kod(p?.tk?.[p.gun]);
export function durbunCantaKur(C) { // C: $, GUNS, SCOPES, SILAH, msg, oyuncu(), play, degisti()
  const ad = k => C.SCOPES[k][0], T = (p, g) => (p.tk ||= {})[g] ||= {}, bosta = (p, k) => p.scopes.includes(k), kendi = g => C.GUNS[g]?.durbun;
  const etkin = p => { const t = p.tk?.[p.gun]; return p.gun === 'YOK' ? 'demir' : p.yanA && t?.y ? 'yan' : t?.a || kendi(p.gun) || 'demir'; };
  function yenile() { const p = C.oyuncu(); if (!p) return; p.scope = etkin(p); const t = p.tk?.[p.gun], b = C.$('bYan'); C.$('bScopeT').textContent = C.SCOPES[p.scope === 'yan' ? t?.a || kendi(p.gun) || 'demir' : p.scope][2]; if (b) { b.classList.toggle('yok', !t?.y); b.classList.toggle('on', p.scope === 'yan'); } }
  const A = { DR, uyar, etkin, yenile, kodu: () => kodu(C.oyuncu()),
    // g silahına tak: eskisi çantaya döner
    tak(g, k, ses = true) { const p = C.oyuncu(); if (!uyar(g, k)) { C.msg('Bu silaha takılmaz', 1.2); return false; } const i = p.scopes.indexOf(k); if (i < 0) return false; p.scopes.splice(i, 1); const t = T(p, g); if (k === 'yan') t.y = 1; else { if (t.a) p.scopes.push(t.a); t.a = k; } if (p.gun === g) p.yanA = false; yenile(); if (ses) { C.play('silah_cek', null, .4, 1.3); C.msg(`${ad(k)} · ${C.SILAH[g].ad} silahına takıldı`, 1.4); } return true; },
    cikar(g, y) { const p = C.oyuncu(), t = p.tk?.[g]; if (!t) return; if (y) { if (!t.y) return; delete t.y; p.scopes.push('yan'); if (p.gun === g) p.yanA = false; } else { if (!t.a) return; p.scopes.push(t.a); t.a = null; } yenile(); C.play('silah_cek', null, .35, 1.15); },
    // boştaki dürbünü önce eldeki, sonra diğer silaha; yer yoksa çantaya
    bosSilah(p, k) { return [p.gun, ...p.slots].find(g => g && g !== 'YOK' && uyar(g, k) && (k === 'yan' ? !p.tk?.[g]?.y : !p.tk?.[g]?.a && (!kendi(g) || k === 'x8'))); },
    alinir(p, k) { return !bosta(p, k) || !!A.bosSilah(p, k); },
    al(k) { const p = C.oyuncu(), g = A.bosSilah(p, k); p.scopes.push(k); if (g) A.tak(g, k, false); C.msg(ad(k) + (g ? ` · ${C.SILAH[g].ad} silahına takıldı` : ' çantaya kondu'), 1.8); },
    // silah bırakılınca dürbünü çantada kalır
    sok(g) { const p = C.oyuncu(), t = p.tk?.[g]; if (!t) return; if (t.a) p.scopes.push(t.a); if (t.y) p.scopes.push('yan'); delete p.tk[g]; },
    // DÜRBÜN düğmesi: dürbünsüz → çantadakiler sırayla
    cevir() { const p = C.oyuncu(), g = p?.gun; if (!p) return; if (g === 'YOK') return C.msg('Önce bir silah bul', 1.2); if (p.scope === 'yan') return A.yan(); const t = T(p, g), L = [null, ...ANA.filter(k => t.a === k || (bosta(p, k) && uyar(g, k)))]; if (L.length < 2) return C.msg(kendi(g) ? 'Bu silahın kendi 6x dürbünü var' : 'Çantada takılacak dürbün yok', 1.2);
      const k = L[(L.indexOf(t.a || null) + 1) % L.length]; if (k) A.tak(g, k, false); else A.cikar(g); C.play('silah_cek', null, .4, 1.3); C.msg(k ? ad(k) : kendi(g) ? 'Silahın kendi dürbünü' : C.SCOPES.demir[0], 1); },
    yan() { const p = C.oyuncu(), g = p?.gun; if (!p || g === 'YOK') return; const t = p.tk?.[g]; if (!t?.y) { if (bosta(p, 'yan') && uyar(g, 'yan')) { A.tak(g, 'yan', false); } else return C.msg('Bu silahta yan nişangâh yok', 1.2); } p.yanA = !p.yanA; yenile(); C.play('ui_tik', null, .5); C.msg(ad(p.scope), 1); },
    // arena ve bekleme alanı: dürbünü olmayan uzun silahlara hazır dürbün
    hazir(p, L, k) { for (const g of L) if (g && !p.tk?.[g] && uyar(g, k) && !kendi(g) && !C.GUNS[g].semi) T(p, g).a = k; if (p === C.oyuncu()) yenile(); },
    sifirla(p) { p.scopes = []; p.tk = {}; p.yanA = false; p.scope = 'demir'; },
    // çevrim içi maça geri dönüş: sunucudaki çanta kaydından
    yukle(p, d, t, c) { p.scopes = (Array.isArray(d) ? d : []).filter(durbunMu); p.tk = {}; p.yanA = false; if (t && typeof t === 'object') { for (const g in t) if (RAY[g]) { const a = t[g]?.a; if (a && uyar(g, a)) T(p, g).a = a; if (t[g]?.y) T(p, g).y = 1; } } else if (durbunMu(c)) { p.scopes = p.scopes.filter(k => k !== c); A.hazir(p, [p.slots[0]], c); } yenile(); },
    // görünen her kişi için her çizimde çağrılır: bir şey değişmediyse yalnız iki karşılaştırma
    rig(u, ben) { const r = u.rig, S = r?.T?.sil; if (!S) return; const n = DR.surumNo(); for (const g in S) { if (!ben && g !== r.T.ad) continue; const o = S[g], c = ben ? kod(u.tk?.[g]) : r.du | 0; if (o.duC === c && o.duS === n) continue; o.duC = c; o.duS = n; DR.tak(o.w, g, ANA[(c & 7) - 1] || null, !!(c & 8), true); } },
    birak() { DR.birak(); } };
  return A; }

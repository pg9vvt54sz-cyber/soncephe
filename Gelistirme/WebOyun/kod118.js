// SON CEPHE – (118) paylaşım kodu: buton düzeni (SCB1.…) ve hassasiyet (SCH1.…). Kod ayarın kendisini taşır: sunucu gerekmez, süresi dolmaz.
// Kod başkasından gelir: okunan her değer sınırlanır, tanınmayan buton atlanır, bozuk ya da eksik kod hiç uygulanmaz.
const kis = (v, a, b) => v < a ? a : v > b ? b : v;
// sıra değişmez, yeni buton yalnız sona eklenir (eski kodlar bozulmasın)
const ID = ['joy', 'bFire', 'bFire2', 'bAim', 'bYan', 'bDur', 'zmK', 'bReload', 'bJump', 'bCrouch', 'bProne', 'bLeanL', 'bLeanR', 'bKnife', 'bKos', 'bJest', 'bUse', 'bCam', 'bGoz', 'bOmuz', 'bElD', 'bBag', 'bSpk', 'bMic', 'sMed', 'sNade', 's1', 's2', 's3', 'yazB', 'mm', 'pauseBtn', 'bBil', 'aGor', 'pick', 'bAct', 'bChute', 'compass'];
const SX = ['tpp', 'fpp', 'tppOmuz', 'fppOmuz', 'demir', 'kirmizi', 'yan', 'x2', 'x3', 'x4', 'x6', 'x8'], GX = ['tpp', 'fpp', 'demir', 'kirmizi', 'yan', 'x2', 'x3', 'x4', 'x6', 'x8'], KEN = ['b', 's', 'o'];
const ozet = B => { let h = 2166136261; for (const b of B) h = Math.imul(h ^ b, 16777619); h ^= h >>> 15; return [h & 255, h >>> 8 & 255]; };
const yaz = (on, B) => on + btoa(String.fromCharCode(...B, ...ozet(B))).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
function oku(on, kod) { const m = String(kod || '').replace(/\s+/g, ''), i = m.toUpperCase().indexOf(on); if (i < 0) return null; const g = m.slice(i + on.length).match(/^[A-Za-z0-9_-]*/)[0]; if (g.length < 3 || g.length > 900) return null; let B; try { B = [...atob(g.replace(/-/g, '+').replace(/_/g, '/'))].map(c => c.charCodeAt(0)); } catch { return null; } const o = B.splice(-2), d = ozet(B); return o[0] === d[0] && o[1] === d[1] ? B : null; }
const iki = v => [v & 255, v >>> 8 & 255];

export const butonKodu = L => { const B = []; for (const id in L || {}) { const n = ID.indexOf(id), c = L[id]; if (n < 0) continue; const k = q => iki(Math.max(0, KEN.indexOf(q[0])) << 14 | kis(Math.round(q[1] * 2), -8191, 8191) + 8191); B.push(n | (c.g ? 128 : 0), ...k(c.x), ...k(c.y), kis(Math.round(c.s * 100), 50, 200), kis(Math.round(c.a * 100), 15, 100)); } return yaz('SCB1.', B); };
// kal: gizlenemeyen butonlar
export function butonOku(kod, kal) { const B = oku('SCB1.', kod); if (!B || B.length % 7) return null; const L = {}; for (let i = 0; i < B.length; i += 7) { const id = ID[B[i] & 127], k = j => { const v = B[i + j] | B[i + j + 1] << 8; return [KEN[v >> 14] || 'o', ((v & 16383) - 8191) / 2]; }; if (id) L[id] = { x: k(1), y: k(3), s: kis(B[i + 5] / 100, .5, 2), a: kis(B[i + 6] / 100, .15, 1), ...(B[i] & 128 && !kal.has(id) ? { g: 1 } : {}) }; } return L; }

export const hassasKodu = s => { const B = [(s.invert ? 4 : 0) | (s.gyroInvX ? 8 : 0) | (s.gyroInvY ? 16 : 0), kis(Math.round((+s.vertMul || 1) * 100), 50, 150)]; for (const k of SX) for (const v of [].concat(s.sx[k])) B.push(...iki(kis(Math.round(v), 1, 300))); for (const k of GX) B.push(...iki(kis(Math.round(s.gx[k]), 1, 400))); return yaz('SCH1.', B); };
export function hassasOku(kod) { const B = oku('SCH1.', kod); if (!B || B.length !== 2 + (4 + 16) * 2 + GX.length * 2) return null; let i = 2; const al = m => { const v = B[i] | B[i + 1] << 8; i += 2; return kis(v, 1, m); }, sx = {}, gx = {}; for (const k of SX) sx[k] = SX.indexOf(k) < 4 ? al(300) : [al(300), al(300)]; for (const k of GX) gx[k] = al(400);
  return { sx, gx, vertMul: kis(B[1] / 100, .5, 1.5), invert: !!(B[0] & 4), gyroInvX: !!(B[0] & 8), gyroInvY: !!(B[0] & 16) }; }

export const kodKutu = () => `<div class="shead">KOD İLE PAYLAŞ</div><p class="mut">Kodda bütün hassasiyet ve jiroskop ayarların var. Arkadaşın yapıştırınca aynısını kullanır.</p>
  <div class="row"><button class="gold" data-kodv style="flex:1">KODUMU KOPYALA</button></div><div class="srch"><input data-kodi placeholder="Kodu buraya yapıştır" aria-label="Paylaşım kodu" maxlength="1200" autocomplete="off" autocapitalize="off" autocorrect="off" spellcheck="false"><button data-kody>KODU YÜKLE</button></div>`;
// D: { oku() → kod, yukle(kod), kopyala(kod, ileti), toast }. Buton kodu düzenleme panelindedir (game.js edKop, edKodT)
export function kodBagla(b, D) { const k = b.querySelector('[data-kodv]'); if (!k) return; k.onclick = () => D.kopyala(D.oku(), 'Kod kopyalandı'); b.querySelector('[data-kody]').onclick = () => { const v = b.querySelector('[data-kodi]').value.trim(); if (!v) return D.toast('Önce kodu yapıştır'); D.yukle(v); }; }

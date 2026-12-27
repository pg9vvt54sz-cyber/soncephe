// SON CEPHE – (110) karakter, mekanik ve animasyon ayarlarının kalıcı kaydı. Dosya: veri/mekanik.json (oyuncu verisiyle aynı klasör: güncelleme bu klasöre dokunmaz).
// Yetki: hesap kimliği hem yetki.json'daki yönetici listesinde hem de Ali karakterinin sahibi (karakter-sahipleri.json) olmalıdır. HER istekte denetlenir; kullanıcı adına bakılmaz.
// Kayıtlar tam değerlerle saklanır: yeni sürümde fabrika değeri değişse bile onaylanmış ayar değişmez. Tanınmayan değer silinmez ('eski' alanında durur).
'use strict';
const fs = require('fs'), path = require('path');
const ADT = /[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069\ufeff]/g, EN_GECMIS = 60, EN_PROFIL = 24, EN_YEDEK = 40;
const ad_ = (v, n) => [...String(v ?? '').replace(ADT, ' ').replace(/\s+/g, ' ').trim()].slice(0, n).join('');
const bosD = () => ({ bicim: 1, yayin: { rev: 0, t: 0, v: 1, d: {} }, taslak: null, profil: {}, gecmis: [] });
class Mekanik {
  // C: H (hesaplar), SOS, ozelKar(gid), acik (gid → bağlantı), send, gunluk
  constructor(veri, C) { this.C = C; this.f = path.join(veri, 'mekanik.json'); this.yd = path.join(veri, 'mekanik-yedek'); this.D = bosD(); this.mt = -1; this.S = null; this.hazir = import('./sema110.mjs').then(m => { this.S = m; this.oku(); this.duyur(); }).catch(e => { console.error('mekanik ayar şeması yüklenemedi, fabrika değerleri geçerli:', e.message); });
    this.bk = setInterval(() => this.bak(), 3000); this.bk.unref?.(); } // canlı devirde öteki süreç yazdıysa burada da yenilenir
  yetki(gid) { return !!gid && this.C.SOS.yonetici(gid) && this.C.ozelKar(gid) === 'Ali'; }
  coz(b) { const o = JSON.parse(b); if (!o || typeof o !== 'object' || !o.yayin || typeof o.yayin !== 'object') throw Error('biçim'); const D = { ...bosD(), ...o }; D.profil = o.profil && typeof o.profil === 'object' ? o.profil : {}; D.gecmis = Array.isArray(o.gecmis) ? o.gecmis : [];
    const t = k => { if (!k || typeof k !== 'object') return k; const r = this.S.tasi({ ...(k.eski || {}), ...(k.d || {}) }, k.v || 1); const y = { ...k, v: this.S.SURUM, d: r.d }; if (Object.keys(r.eski).length) y.eski = r.eski; else delete y.eski; return y; };
    D.yayin = t(D.yayin); D.taslak = D.taslak ? t(D.taslak) : null; for (const a of Object.keys(D.profil)) D.profil[a] = t(D.profil[a]); D.gecmis = D.gecmis.map(t); return D; }
  oku() { let st = null; try { st = fs.statSync(this.f); } catch { this.mt = 0; return; } this.mt = st.mtimeMs; let hata = null; for (const f of [this.f, this.f + '.once', ...this.yedekler().map(y => path.join(this.yd, y))]) { try { this.D = this.coz(fs.readFileSync(f, 'utf8')); if (hata) { this.C.gunluk?.(`MEKANİK kayıt bozuktu, yedekten açıldı: ${path.basename(f)}`); try { fs.copyFileSync(this.f, this.f + '.bozuk-' + Date.now()); fs.unlinkSync(this.f); /* bozuk dosya sağlam önceki kopyanın üstüne yazılmasın */ } catch { /* yok */ } this.yaz(); } return; } catch (e) { hata = e; } }
    this.C.gunluk?.('MEKANİK kayıt okunamadı, fabrika değerleri geçerli. Dosya silinmedi: ' + hata.message); try { fs.copyFileSync(this.f, this.f + '.bozuk-' + Date.now()); } catch { /* yok */ } }
  bak() { if (!this.S) return; let m = 0; try { m = fs.statSync(this.f).mtimeMs; } catch { return; } if (m === this.mt) return; const r = this.D.yayin.rev; this.oku(); if (this.D.yayin.rev !== r) this.duyur(); }
  yaz() { const g = this.f + '.tmp', b = JSON.stringify(this.D), h = fs.openSync(g, 'w', 0o600); try { fs.writeFileSync(h, b); fs.fsyncSync(h); } finally { fs.closeSync(h); } try { if (fs.existsSync(this.f)) { fs.copyFileSync(this.f, this.f + '.once'); fs.chmodSync(this.f + '.once', 0o600); } } catch { /* önceki kopya zorunlu değil */ } fs.renameSync(g, this.f); this.mt = fs.statSync(this.f).mtimeMs; }
  yedekler() { try { return fs.readdirSync(this.yd).filter(a => /^mekanik-[\w-]+\.json$/.test(a)).sort().reverse(); } catch { return []; } }
  yedekle() { if (!this.D.yayin.rev) return; fs.mkdirSync(this.yd, { recursive: true, mode: 0o700 }); fs.writeFileSync(path.join(this.yd, `mekanik-${new Date().toISOString().replace(/[:.]/g, '-')}-r${this.D.yayin.rev}.json`), JSON.stringify(this.D), { mode: 0o600 }); for (const a of this.yedekler().slice(EN_YEDEK)) fs.unlinkSync(path.join(this.yd, a)); }
  // girişte ve yayından sonra herkese giden onaylı kurallar
  yayin() { if (!this.S) return undefined; const y = this.D.yayin; return { rev: y.rev, v: this.S?.SURUM || 1, d: y.d }; }
  duyur() { if (!this.S) return; const o = { t: 'mek', ...this.yayin() }; for (const c of this.C.acik.values()) if (c?.gid) this.C.send(c, o); }
  tam(d) { const r = this.S.tasi(d); return { ...this.S.FABRIKA, ...r.d }; }
  ozet() { const D = this.D; return { yayin: D.yayin, taslak: D.taslak, profil: Object.entries(D.profil).map(([ad, p]) => ({ ad, t: p.t })).sort((a, b) => b.t - a.t), gecmis: D.gecmis.map(g => ({ rev: g.rev, t: g.t, ad: this.C.H.gid.get(g.kim)?.ad || '', not: g.not || '', n: g.n || 0 })), yedek: this.yedekler(), v: this.S.SURUM }; }
  yayinla(gid, d, not) { const D = this.D, once = { ...this.S.FABRIKA, ...D.yayin.d }, y = this.tam(d), n = Object.keys(y).filter(k => y[k] !== once[k]).length, t = Date.now(), eski = structuredClone(D); this.yedekle();
    try { D.yayin = { rev: D.yayin.rev + 1, t, kim: gid, not, n, v: this.S.SURUM, d: y, ...(D.yayin.eski ? { eski: D.yayin.eski } : {}) }; D.gecmis.unshift(structuredClone(D.yayin)); D.gecmis.length = Math.min(D.gecmis.length, EN_GECMIS); D.taslak = { t, v: this.S.SURUM, d: { ...y } }; this.yaz(); } catch (e) { this.D = eski; throw e; }
    this.C.gunluk?.(`MEKANİK yayın r${D.yayin.rev} · ${n} değişiklik · ${gid}${not ? ' · ' + not : ''}`); this.duyur(); return n; }
  mesaj(c, m, ack) { const { H } = this.C, hata = (k, t) => ack(false, k, t), D = this.D; if (!this.yetki(c.gid)) return hata('yetki', 'Bu panel yalnız yetkili geliştirici hesabında açılır'); if (!this.S) return hata('hazir', 'Ayar sistemi hazır değil');
    if (H.dolu('mek' + c.gid, 120, 60000)) return hata('hiz', 'Çok hızlı, biraz bekle'); H.art('mek' + c.gid, 60000); this.bak(); const obj = d => d && typeof d === 'object' && !Array.isArray(d) && Object.keys(d).length <= 600;
    try { switch (m.is) {
      case 'bak': return ack(true, null, null, this.ozet());
      case 'taslak': if (!obj(m.d)) return hata('veri', 'Ayarlar okunamadı'); this.D.taslak = { t: Date.now(), v: this.S.SURUM, d: this.tam(m.d) }; this.yaz(); return ack(true, null, null, this.ozet());
      case 'yayinla': { if (!obj(m.d)) return hata('veri', 'Ayarlar okunamadı'); if (m.rev !== this.D.yayin.rev) return hata('eski', 'Ayarlar bu arada başka yerden yayınlandı. Paneli yenile, sonra yeniden dene'); const n = this.yayinla(c.gid, m.d, ad_(m.not, 80)); return ack(true, null, null, { ...this.ozet(), degisen: n }); }
      case 'geri': { const g = this.D.gecmis.find(g => g.rev === m.rev); if (!g) return hata('yok', 'Bu kayıt geçmişte yok'); const n = this.yayinla(c.gid, g.d, `r${g.rev} kaydına dönüldü`); return ack(true, null, null, { ...this.ozet(), degisen: n }); }
      case 'gecmis': { const g = this.D.gecmis.find(g => g.rev === m.rev); return g ? ack(true, null, null, { d: g.d }) : hata('yok', 'Bu kayıt geçmişte yok'); }
      case 'yedek': { const a = this.yedekler().find(a => a === m.ad); if (!a) return hata('yok', 'Bu yedek yok'); return ack(true, null, null, { d: this.coz(fs.readFileSync(path.join(this.yd, a), 'utf8')).yayin.d }); }
      case 'profil': { const a = ad_(m.ad, 24); if (!a || a === '__proto__') return hata('ad', 'Profile bir ad yaz'); if (!obj(m.d)) return hata('veri', 'Ayarlar okunamadı'); if (!Object.hasOwn(D.profil, a) && Object.keys(D.profil).length >= EN_PROFIL) return hata('dolu', `En çok ${EN_PROFIL} profil saklanır`); D.profil[a] = { t: Date.now(), v: this.S.SURUM, d: this.tam(m.d) }; this.yaz(); return ack(true, null, null, this.ozet()); }
      case 'profilal': return Object.hasOwn(D.profil, String(m.ad)) ? ack(true, null, null, { d: D.profil[m.ad].d }) : hata('yok', 'Profil bulunamadı');
      case 'profilsil': if (!Object.hasOwn(D.profil, String(m.ad))) return hata('yok', 'Profil bulunamadı'); delete D.profil[m.ad]; this.yaz(); return ack(true, null, null, this.ozet());
    } } catch (e) { console.error('mekanik ayarı yazılamadı', e.message); return hata('yazma', 'Kaydedilemedi, önceki ayarlar duruyor'); } return hata('is', 'Bilinmeyen istek'); }
}
module.exports = { Mekanik };

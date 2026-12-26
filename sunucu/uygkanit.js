// SON CEPHE – uygulama oturumu denetimi. User-Agent'a hiç bakılmaz.
//  1. Kaynak (Origin): tarayıcı bunu kendisi yazar, sayfa değiştiremez. Uygulama dışındaki her sayfa buradan anlaşılır.
//  2. Cihaz anahtarı: uygulama ilk açılışta telefonun güvenli donanımında (Android Keystore / iPhone Keychain) dışarı çıkarılamayan bir anahtar üretir; giriş ve oturum yenilemede sunucunun
//     tek kullanımlık sorusunu imzalar. Oturum bu anahtara bağlanır: başka cihaza kopyalanan oturum açılmaz.
//  3. Android donanım belgesi: anahtarın belgesi Google köküne kadar doğrulanır; içinde uygulamanın paket adı ve imzası yazar. Oynanmış ya da taklit APK bizim imzamızı taşıyamaz (seviye 2).
// SINIR: iPhone'da aynı kanıt (App Attest) ücretli Apple geliştirici hesabı ister; o gelene kadar iPhone oturumu 1. ve 2. maddeyle denetlenir (seviye 1).
// Durum: <web>/indir/tarayici-kapali dosyası varsa oyun yalnız Android ve iPhone uygulamasında açılır (mobil.sh yazar). Dosya yoksa tarayıcı da açıktır, kanıtlar yalnız kaydedilir.
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const PAKET = 'com.soncephe.oyun', OMUR = 120000, SPKI = Buffer.from('3059301306072a8648ce3d020106082a8648ce3d030107034200', 'hex'), ISLER = new Set(['kayit', 'giris', 'yenile', 'gecis', 'kurtar']);
// Google donanım belgesi kökleri (android.googleapis.com/attestation/root, 26.12.2026): açık anahtarların SHA-256 özeti
const KOKLER = new Set(['feb2ea7551ee316ed4bb443c8293b884dbfdea40b603ee3e4f4a897e4580fbae', '3ee44512a1af2beb39c889490c60ea3f82e43f5d5a5532f5ab9419f676cd07ec', '448683040b314116a2de8d318812da1d14ee2102a661859d8a8750ab1e4234c1']);
const sha = b => crypto.createHash('sha256').update(b).digest('hex'), coz = (t, en) => { if (typeof t !== 'string' || t.length > en || !/^[A-Za-z0-9+/_-]+=*$/.test(t)) throw new Error('biçim'); return Buffer.from(t, 'base64'); };

// ---- küçük DER okuyucu: { t: sınıf ve tür, no: etiket numarası, v: içerik }
function der(b, i = 0) { const bas = i; let no = b[i++] & 31; if (no === 31) { no = 0; let x; do { x = b[i++]; no = no * 128 + (x & 127); } while (x & 128); } let n = b[i++]; if (n & 128) { let k = n & 127; if (!k || k > 4) throw new Error('der'); n = 0; while (k--) n = n * 256 + b[i++]; } if (!(i + n <= b.length)) throw new Error('der'); return { t: b[bas] & 0xe0, no, v: b.subarray(i, i + n), ham: b.subarray(bas, i + n), son: i + n }; }
function cocuk(v) { const r = []; for (let i = 0; i < v.length;) { const d = der(v, i); r.push(d); i = d.son; } return r; }
const tam = d => d.v.length < 7 ? d.v.reduce((a, x) => a * 256 + x, 0) : NaN, OID = Buffer.from('2b06010401d679020111', 'hex'); // 1.3.6.1.4.1.11129.2.1.17
function belgeOku(ham) { // sertifikadaki KeyDescription
  const tbs = cocuk(cocuk(der(ham).v)[0].v), ek = tbs.find(d => d.t === 0xa0 && d.no === 3); if (!ek) return null; const E = cocuk(der(ek.v).v).map(d => cocuk(d.v)).filter(d => d[0].v.equals(OID)); if (E.length !== 1) return null;
  const K = cocuk(der(E[0].at(-1).v).v), al = (L, no) => { const d = cocuk(L.v).find(d => d.t === 0xa0 && d.no === no); return d ? der(d.v) : null; }, id = al(K[6], 709), kok = al(K[7], 704), kn = al(K[7], 702); let ad = [], im = [];
  if (id) { const [P, I] = cocuk(der(id.v).v); ad = cocuk(P.v).map(p => cocuk(p.v)[0].v.toString()); im = cocuk(I.v).map(x => x.v.toString('hex')); }
  return { duzey: tam(K[1]), soru: K[4].v.toString(), ad, imza: im, uretim: kn ? tam(kn) : -1, onyuk: kok ? tam(cocuk(kok.v)[2]) : -1, kilitli: kok ? cocuk(kok.v)[1].v[0] !== 0 : false };
}

class Kanit {
  // sec.kokler / sec.duzey: yalnız denemede (sahte belge kökü, öykünücünün yazılım anahtarı)
  constructor({ gizli, web, imzalar = [], sec = {} }) { Object.assign(this, { gizli: crypto.createHmac('sha256', gizli).update('uygkanit').digest(), web, ek: imzalar, sec, son: new Map(), t: 0 }); this.kapaliDosya = path.join(web, 'indir', 'tarayici-kapali'); this.durum = { kapali: false, imza: new Set() }; }
  // dosyalar 3 saniyede bir bakılır: açıp kapatmak için oyunu yeniden başlatmak gerekmez
  bak() { const n = Date.now(); if (n - this.t < 3000) return this.durum; this.t = n; const kapali = fs.existsSync(this.kapaliDosya), imza = new Set(this.ek); try { const o = JSON.parse(fs.readFileSync(path.join(this.web, 'indir', 'surum.json'), 'utf8')); if (/^[0-9a-f]{64}$/.test(o.imza)) imza.add(o.imza); } catch {} try { for (const x of JSON.parse(fs.readFileSync(path.join(this.web, 'indir', 'imza-ek.json'), 'utf8'))) if (/^[0-9a-f]{64}$/.test(x)) imza.add(x); } catch {} /* imza-ek: Google Play'in kendi imzası (mobil.sh imza-ekle) */ return this.durum = { kapali, imza }; }
  get kapali() { return this.bak().kapali; }
  muhur(s) { return crypto.createHmac('sha256', this.gizli).update(s).digest('base64url').slice(0, 27); }
  soru() { const s = Date.now().toString(36) + '.' + crypto.randomBytes(12).toString('base64url'); return s + '.' + this.muhur(s); }
  soruBizim(q) { if (typeof q !== 'string' || q.length > 90) return 0; const i = q.lastIndexOf('.'), s = q.slice(0, i), a = Buffer.from(q.slice(i + 1)), b = Buffer.from(this.muhur(s)); return i > 0 && a.length === b.length && crypto.timingSafeEqual(a, b) ? parseInt(s, 36) || 1 : 0; }
  // Dönüş: null (kanıt yok) · { hata } · { ck: cihaz anahtarının özeti, dn: 1 anahtar / 2 donanım belgesi doğrulandı }
  denetle(is, kn) {
    if (!kn || typeof kn !== 'object' || !ISLER.has(is)) return null;
    try {
      const n = Date.now(), t = this.soruBizim(kn.n); if (!t || n - t > OMUR || t > n + 5000) return { hata: 'soru' }; if (this.son.has(kn.n)) return { hata: 'tekrar' };
      let k = coz(kn.k, 400); if (k.length === 65 && k[0] === 4) k = Buffer.concat([SPKI, k]); const A = crypto.createPublicKey({ key: k, format: 'der', type: 'spki' }); if (A.asymmetricKeyType !== 'ec' || A.asymmetricKeyDetails.namedCurve !== 'prime256v1') return { hata: 'anahtar' };
      if (!crypto.verify('sha256', Buffer.from(`sc1|${is}|${kn.n}`), A, coz(kn.i, 200))) return { hata: 'imza' };
      this.son.set(kn.n, t); if (this.son.size > 5000) for (const [q, v] of this.son) if (n - v > OMUR) this.son.delete(q);
      const spki = A.export({ type: 'spki', format: 'der' }); let dn = 1, neden = ''; if (Array.isArray(kn.z) && kn.z.length) try { neden = this.belge(kn.z, spki); if (!neden) dn = 2; } catch (e) { neden = 'okunamadı: ' + e.message; }
      return { ck: sha(spki).slice(0, 32), dn, neden };
    } catch (e) { return { hata: 'bozuk' }; }
  }
  // Android donanım belgesi: boş dönerse geçerli
  belge(z, spki) {
    if (z.length < 2 || z.length > 8) return 'zincir'; const H = z.map(x => coz(x, 6000)), C = H.map(h => new crypto.X509Certificate(h)); if (!C[0].publicKey.export({ type: 'spki', format: 'der' }).equals(spki)) return 'başka anahtar';
    for (let i = 0; i < C.length; i++) { const u = C[Math.min(i + 1, C.length - 1)]; if (!C[i].verify(u.publicKey) || (i + 1 < C.length && !C[i].checkIssued(u))) return 'zincir imzası'; } // geçerlilik tarihi aranmaz: Google eski telefonların belgelerini yenilemez
    if (!(this.sec.kokler || KOKLER).has(sha(C.at(-1).publicKey.export({ type: 'spki', format: 'der' })))) return 'kök'; for (let i = 1; i < H.length; i++) if (belgeOku(H[i])) return 'uzatılmış zincir'; // belge eki yalnız uçta olabilir: telefonda üretilen anahtarla yeni belge yazılamasın
    const b = belgeOku(H[0]); if (!b) return 'belge yok'; if (!(b.duzey >= (this.sec.duzey ?? 1))) return 'yazılım anahtarı'; if (!this.soruBizim(b.soru)) return 'soru'; if (this.sec.duzey !== 0) { if (b.uretim !== 0) return 'anahtar dışarıdan'; if (b.onyuk !== 0 || !b.kilitli) return 'kilidi açık telefon'; }
    if (b.ad.length !== 1 || b.ad[0] !== PAKET) return 'paket'; const I = this.bak().imza; if (!I.size) return 'uygulama imzası sunucuda tanımlı değil'; return b.imza.length && b.imza.every(x => I.has(x)) ? '' : 'uygulama imzası'; }
}
module.exports = { Kanit, belgeOku };

// SON CEPHE – yerel kaynak ve parçalı güncelleme çekirdeği (Windows, Android, iPhone aynı kodu kullanır).
// Platforma ait hiçbir şey bilmez: dosya işlemleri D bağdaştırıcısından, ağ getir()'den gelir. Bu yüzden Node'da denenebilir (../deneme).
//
// Kalıcı klasörün düzeni:
//   durum.json          hangi sürüm etkin, önceki hangisi, yeni sürüm deneniyor mu
//   surum/<kimlik>.json inmiş sürümün dosya listesi
//   depo/<sha256>       inmiş ve özeti doğrulanmış dosyalar (adı içeriğinin özetidir: yol kaçışı olamaz, aynı dosya iki kez durmaz)
//   inen/<sha256>       yarım kalan indirmeler
// Uygulamanın içindeki dosyalar kopyalanmaz: yalnız paketten farklı olan dosyalar depo/ içindedir.
//
// İsteğe bağlı paketler (haritalar, araçlar, karakterler, desenler): listede "istege": { paket: [yollar] } olarak yazar. Uygulamanın içine konmayanlar
// uygulamanın kendi listesinde "dis" altındadır. Oyuncu bunları lobiden indirir (paketIndir); inen paketin adı durum.json "pk" içinde durur ve güncellemelerde o da yenilenir.
// İnmemiş paket açılışı ve güncellemeyi hiç engellemez.
import { imzaDogru, imzaYazisi } from './imza.js';
export const KABUK = 1; // uygulama kabuğunun sürümü; sunucudaki paket.json "kabuk" bundan büyükse yeni uygulama kurulmalıdır
export const KABUGUN = new Set(['config.js', 'sw.js', 'paket.json']); // güncellemeyle asla değişmeyenler (sunucu adresi uygulamaya gömülüdür)
const YOL = /^[A-Za-z0-9_][A-Za-z0-9_.-]*(\/[A-Za-z0-9_][A-Za-z0-9_.-]*)*$/, UZANTI = /\.(js|mjs|json|html|css|png|jpe?g|webp|svg|ico|mp3|ogg|opus|m4a|wav|woff2?|wasm|ktx2|glb|bin|md|txt)$/i;
const SHA = /^[0-9a-f]{64}$/, KIM = /^[0-9a-f]{16}$/, EN_DOSYA = 64 * 1048576, EN_TOPLAM = 1024 * 1048576, EN_SAYI = 6000, EN_LISTE = 4 * 1048576;
const ISTEGE = /^(mj|img)\/.+\.(glb|webp|jpe?g|png|ktx2|bin)$/i, PKAD = /^[a-z]{2,20}$/; // kod, sayfa ve ses dosyaları hiçbir zaman isteğe bağlı olamaz
const bekle = ms => new Promise(r => setTimeout(r, ms));
export class GuncelleHatasi extends Error { constructor(tur, m) { super(m); this.tur = tur; } } // tur: ag | dosya | disk | liste

// Oyuncunun gördüğü sürüm yazısı: "31.0-1" → "31.0", "31.0-2" → "31.0.2". Tanınmayan ad (tarih vb.) olduğu gibi kalır.
export const surumYaz = ad => { const m = /^(\d+(?:\.\d+)*)(?:-(\d+))?$/.exec(String(ad || '').trim()); return m ? m[1] + (+m[2] > 1 ? '.' + m[2] : '') : String(ad || '').slice(0, 24); };
export const yolUygun = y => typeof y === 'string' && y.length < 200 && YOL.test(y) && UZANTI.test(y);
// Sunucu adresi (wss://alan.adi/ws) → dosya adresi. Yalnız HTTPS; şifresiz bağlantıya yalnız aynı bilgisayardaki deneme sunucusunda izin verilir.
export function tabanAl(sunucu) { let u; try { u = new URL(String(sunucu || '').replace(/^ws/i, 'http')); } catch { return ''; } const yerel = /^(localhost|127\.0\.0\.1)$/.test(u.hostname); if (u.username || u.password || !(u.protocol === 'https:' || (u.protocol === 'http:' && yerel))) return ''; return u.origin + u.pathname.replace(/\/ws\/?$|\/$/, '') + '/'; }

export class Guncelleyici {
  // D: { oku(ad), yaz(ad, metin) tek adımda, boy(ad) yoksa -1, ozet(ad) sha256, ekle(ad, u8, bastan), tasi(a, b), sil(ad), liste(klasor), paketOku(), paketVar(yol, boy) }
  constructor({ D, getir, sunucu = '', anahtar = '', ozetle, gunluk = () => {}, sure = 6000, takilma = 20000, ara = 500 }) { /* anahtar: listeyi imzalayanın açık anahtarı (uygulamaya gömülü). Varsa imzasız ya da yanlış imzalı liste hiç kullanılmaz */ Object.assign(this, { D, getir, taban: tabanAl(sunucu), anahtar, ozetle, gunluk, sure, takilma, ara }); this.S = null; this.P = null; this.rota = {}; this.etkin = null; }

  async kimlik(d) { return (await this.ozetle(new TextEncoder().encode(Object.keys(d).sort().map(k => `${k} ${d[k][0]} ${d[k][1]}\n`).join('')))).slice(0, 16); }
  // Listenin kendisi de denetlenir: beklenmeyen ad, boyut ya da eksik satır varsa liste hiç kullanılmaz.
  async dogrula(o) {
    const h = m => { throw new GuncelleHatasi('liste', 'Kaynak listesi geçersiz: ' + m); };
    if (!o || typeof o !== 'object' || o.bicim !== 1 || !KIM.test(o.surum || '') || !Number.isInteger(o.kabuk) || !o.dosyalar || typeof o.dosyalar !== 'object') h('biçim');
    const K = Object.keys(o.dosyalar); if (!K.length || K.length > EN_SAYI) h('dosya sayısı'); let t = 0; const kucuk = new Set();
    for (const k of K) { const v = o.dosyalar[k]; if (!yolUygun(k) || KABUGUN.has(k) || kucuk.has(k.toLowerCase())) h('dosya adı ' + String(k).slice(0, 80)); kucuk.add(k.toLowerCase()); if (!Array.isArray(v) || !Number.isInteger(v[0]) || v[0] < 0 || v[0] > EN_DOSYA || !SHA.test(v[1] || '')) h('dosya bilgisi ' + k); t += v[0]; }
    if (t > EN_TOPLAM) h('toplam boyut'); if (!o.dosyalar['index.html']) h('index.html yok'); if (await this.kimlik(o.dosyalar) !== o.surum) h('kimlik tutmuyor'); return o;
  }
  async imzaBak(o) {
    if (!this.anahtar) { delete o.sunucular; return o; } if (typeof o.imza !== 'string' || !imzaDogru(this.anahtar, await this.ozetle(new TextEncoder().encode(imzaYazisi(o))), o.imza)) throw new GuncelleHatasi('liste', 'Güncelleme listesinin imzası geçersiz');
    o.sunucular = (Array.isArray(o.sunucular) ? o.sunucular : []).filter(a => typeof a === 'string' && /^wss:/.test(a) && tabanAl(a)).slice(0, 4); return o;
  }
  async durumOku() { let s = null; try { s = JSON.parse(await this.D.oku('durum.json')); } catch {} const k = v => v === null || KIM.test(v || ''); return s && k(s.etkin) && k(s.onceki) && Array.isArray(s.kotu) && Array.isArray(s.onar) ? s : { paket: null, etkin: null, onceki: null, deneme: null, kotu: [], onar: [], tam: 0 }; }
  durumYaz() { return this.D.yaz('durum.json', JSON.stringify(this.S)); }
  async surumOku(id) { if (!id) return this.P; try { const o = await this.dogrula(JSON.parse(await this.D.oku(`surum/${id}.json`))); return o.surum === id ? o : null; } catch { return null; } }
  // --- isteğe bağlı paketler
  disAl() { return this._dis ||= new Set((Array.isArray(this.P?.dis) ? this.P.dis : []).filter(y => this.P.dosyalar[y] && ISTEGE.test(y))); }
  istegeAl(m) { const r = {}; if (m?.istege && typeof m.istege === 'object') for (const p of Object.keys(m.istege)) if (PKAD.test(p) && Array.isArray(m.istege[p])) r[p] = m.istege[p].filter(y => typeof y === 'string' && Object.hasOwn(m.dosyalar, y) && ISTEGE.test(y)); return r; }
  pkAl() { return Array.isArray(this.S.pk) ? this.S.pk.filter(p => PKAD.test(p)) : []; }
  // Oyuncunun indirmediği paketlerin dosyaları. Paketleri içinde gelen uygulamada (dis yok) boştur.
  gecilen(m) { const dis = this.disAl(), r = new Set(); if (!dis.size) return r; const I = this.istegeAl(m), pk = this.pkAl(); for (const p in I) for (const y of I[p]) if (dis.has(y) || !this.P.dosyalar[y]) r.add(y); for (const p of pk) for (const y of I[p] || []) r.delete(y); return r; }
  async hazirla() { this.P ||= await this.dogrula(await this.D.paketOku()); this.S ||= await this.durumOku(); return await this.surumOku(this.S.etkin) || this.P; }
  // { tam: uygulama bütün dosyalarla geldi, eksik: telefonda olmayan isteğe bağlı dosyalar, pk: inmiş paketler }
  async paketDurum() {
    const M = await this.hazirla(), dis = this.disAl(), I = this.istegeAl(M), E = []; if (!dis.size) return { tam: true, eksik: [], pk: Object.keys(I) };
    const Y = [...new Set(Object.values(I).flat())].filter(y => dis.has(y) || this.P.dosyalar[y]?.[1] !== M.dosyalar[y][1]);
    await Promise.all(Y.map(async y => { if (await this.D.boy('depo/' + M.dosyalar[y][1]) !== M.dosyalar[y][0]) E.push(y); })); return { tam: false, eksik: E, pk: this.pkAl() };
  }
  // Bir paketi telefona indirir. Etkin sürümün dosyaları iner; rota.json bu dosyaları zaten gösterdiği için oyun yeniden açılmadan kullanılır.
  async paketIndir(ad, ilerle, dur) {
    const M = await this.hazirla(), L = this.istegeAl(M)[ad]; if (!L) throw new GuncelleHatasi('liste', 'Paket bulunamadı: ' + ad); if (!this.taban) throw new GuncelleHatasi('ag', 'Sunucu adresi yok');
    const { eksik } = await this.paketDurum(), V = new Set(eksik), E = new Map(); for (const y of L) if (V.has(y)) { const [boy, sha] = M.dosyalar[y]; E.set(sha, { y, boy, sha }); }
    if (E.size) await this.indir([...E.values()], ilerle, dur); if (!this.pkAl().includes(ad)) { this.S.pk = [...this.pkAl(), ad]; await this.durumYaz(); } this.gunluk(`paket ${ad}: ${E.size} dosya indi`); return E.size;
  }

  // Bu sürümde paketten değil depo/ klasöründen okunacak dosyalar: yol → özet (onar: uygulamanın içindeki kopyası bozulmuş dosyalar)
  rotaYap(m) { const r = {}, dis = this.disAl(); for (const [y, [, sha]] of Object.entries(m.dosyalar)) if (dis.has(y) || this.P.dosyalar[y]?.[1] !== sha || this.S.onar.includes(y)) r[y] = sha; return r; }
  // Eksik ya da bozuk dosyalar. tam: her inmiş dosyanın SHA-256 özeti yeniden hesaplanır; değilse varlık ve boyuta bakılır.
  async eksikler(m, tam) {
    const L = new Map(), S = this.S, dis = this.disAl(), gec = this.gecilen(m);
    for (const [y, [boy, sha]] of Object.entries(m.dosyalar)) {
      if (gec.has(y)) continue;
      if (!dis.has(y) && this.P.dosyalar[y]?.[1] === sha && !S.onar.includes(y)) { if (await this.D.paketVar(y, boy, tam ? sha : null)) continue; this.gunluk('uygulamadaki dosya bozuk: ' + y); S.onar.push(y); }
      if (L.has(sha)) continue; const b = await this.D.boy('depo/' + sha); if (b === boy && (!tam || await this.D.ozet('depo/' + sha) === sha)) continue;
      if (b >= 0) { this.gunluk('bozuk dosya: ' + y); await this.D.sil('depo/' + sha); } L.set(sha, { y, boy, sha }); }
    return [...L.values()];
  }

  async listeAl() {
    if (!this.taban) return null; const ac = new AbortController(), z = setTimeout(() => ac.abort(), this.sure);
    try { const r = await this.getir(this.taban + 'paket.json', { signal: ac.signal, cache: 'no-store', redirect: 'error', credentials: 'omit' }); if (r.status === 404) return null; if (!r.ok) throw new Error('durum ' + r.status); const t = await r.text(); if (t.length > EN_LISTE) throw new Error('liste çok büyük'); return await this.imzaBak(await this.dogrula(JSON.parse(t))); }
    finally { clearTimeout(z); }
  }

  // Tek dosya: yarım kalan yerden sürer (HTTP Range), bitince özeti doğrulanır, ancak ondan sonra depo/ klasörüne geçer.
  async dosyaIndir({ y, boy, sha }, ilerle = () => {}, dur) {
    const g = 'inen/' + sha; let bozuk = 0, hata = null, n = await this.D.boy(g); if (n > boy) { await this.D.sil(g); n = -1; } ilerle(Math.max(0, n), true); // önceki açılışta inmiş kısım: hıza sayılmaz
    for (let d = 0; d < 5;) {
      if (dur?.aborted) throw new GuncelleHatasi('ag', 'Durduruldu'); const bas = Math.max(0, n);
      if (n < boy) try { n = await this.parca(y, sha, boy, g, bas, ilerle, dur); }
        catch (e) { if (e.tur === 'disk' || e.tur === 'dosya') throw e; hata = e; const yeni = await this.D.boy(g); if (yeni > bas) d = 0; else d++; n = yeni; if (d < 5) await bekle(this.ara * 2 ** d); continue; }
      if (n === boy && await this.D.ozet(g) === sha) { await this.D.tasi(g, 'depo/' + sha); return; }
      await this.D.sil(g); ilerle(-Math.max(0, n)); n = -1; d++; this.gunluk('özet tutmadı, baştan iniyor: ' + y); if (++bozuk > 1) throw new GuncelleHatasi('dosya', 'Dosya sunucudakiyle aynı değil: ' + y);
    }
    throw hata?.tur ? hata : new GuncelleHatasi('ag', 'İndirme kesildi: ' + y);
  }
  async parca(y, sha, boy, g, bas, ilerle, dur) {
    const ac = new AbortController(); let z; const kur = () => { clearTimeout(z); z = setTimeout(() => ac.abort(), this.takilma); }, kes = () => ac.abort(); dur?.addEventListener('abort', kes); kur();
    try {
      const r = await this.getir(this.taban + y + '?h=' + sha.slice(0, 16), { signal: ac.signal, cache: 'no-store', redirect: 'error', credentials: 'omit', headers: bas ? { Range: `bytes=${bas}-`, 'Accept-Encoding': 'identity' } : {} });
      if (r.status === 416) { await this.D.sil(g); ilerle(-bas); throw new Error('aralık geçersiz'); }
      if (r.status >= 400 && r.status < 500 && r.status !== 408 && r.status !== 429) throw new GuncelleHatasi('dosya', `Dosya sunucuda yok (${r.status}): ${y}`);
      if (!r.ok) throw new Error('durum ' + r.status);
      let bastan = r.status !== 206, n = bastan ? 0 : bas; if (bastan && bas) ilerle(-bas); if (!bastan) { const c = r.headers.get('content-range'); if (c && !c.startsWith(`bytes ${bas}-`)) throw new Error('yanlış aralık'); }
      let T = [], tn = 0; const bosalt = async () => { if (!tn && !bastan) return; const b = new Uint8Array(tn); let o = 0; for (const p of T) { b.set(p, o); o += p.length; } T = []; tn = 0; try { await this.D.ekle(g, b, bastan); } catch (e) { throw new GuncelleHatasi('disk', 'Dosya yazılamadı. Depolama alanını denetle. ' + (e?.message || '')); } bastan = false; n += b.length; ilerle(b.length); };
      const rd = r.body?.getReader?.(); if (!rd) { T = [new Uint8Array(await r.arrayBuffer())]; tn = T[0].length; if (n + tn > boy) throw new GuncelleHatasi('dosya', 'Dosya beklenenden büyük: ' + y); await bosalt(); return n; }
      try { for (;;) { const q = await rd.read(); if (q.done) break; kur(); if (n + tn + q.value.length > boy) { ac.abort(); await this.D.sil(g); throw new GuncelleHatasi('dosya', 'Dosya beklenenden büyük: ' + y); } T.push(q.value); tn += q.value.length; if (tn >= 524288) await bosalt(); } }
      catch (e) { if (!e.tur) await bosalt(); throw e; } // inen kısım saklanır, sonraki deneme oradan sürer
      await bosalt(); return n;
    } finally { clearTimeout(z); dur?.removeEventListener('abort', kes); }
  }
  async indir(L, ilerle, dur) {
    const toplam = L.reduce((a, e) => a + e.boy, 0); let inen = 0, ag = 0, i = 0, hata = null, bit = 0; const ac = new AbortController(), dk = () => ac.abort(); dur?.addEventListener('abort', dk);
    const isci = async () => { while (i < L.length && !hata) { const e = L[i++]; try { await this.dosyaIndir(e, (b, eski) => { inen += b; if (b > 0 && !eski) ag += b; ilerle?.({ asama: 'indir', inen: Math.max(0, inen), ag, toplam, dosya: bit, dosyalar: L.length }); }, ac.signal); bit++; } catch (x) { hata ||= x; ac.abort(); } } };
    await Promise.all([isci(), isci(), isci(), isci()]); dur?.removeEventListener('abort', dk); if (hata) throw hata; return toplam;
  }

  // onay({ yeni, eski, boy, dosya }): indirme başlamadan sorulur, false dönerse bu açılışta indirilmez. atla: yarım kalan maça dönülüyor, sunucuya sürüm hiç sorulmaz.
  // Açılışta bir kez çağrılır (maçta asla). Sonuç: { id, ad, sunucu (sunucudaki sürümün kimliği), durum, inen, kabuk, hata }. durum: guncel | yeni | onarildi | cevrimdisi | kaldi | ertelendi
  async ac({ ilerle, dur, onay, atla = false, tam = false } = {}) {
    this.P = await this.dogrula(await this.D.paketOku()); this._dis = null; const S = this.S = await this.durumOku(); let geri = false, degisti = false, inen = 0, hata = null, durum = 'guncel';
    if (S.paket !== this.P.surum) { Object.assign(S, { paket: this.P.surum, etkin: null, onceki: null, deneme: null, kotu: [], onar: [] }); degisti = true; await this.durumYaz(); } // uygulamanın kendisi yenilendi: içindeki sürüm esas alınır
    if (S.deneme >= 2) { await this.geriAl(); geri = true; tam = true; } // yeni sürüm iki kez açıldı ama "hazır" demedi
    let M = await this.surumOku(S.etkin); if (!M) { this.gunluk('etkin sürümün listesi okunamadı'); S.etkin = S.onceki = S.deneme = null; M = this.P; }
    if (!tam && S.etkin && Date.now() - (S.tam || 0) > 6048e5) tam = true; // inmiş dosyaların özeti haftada bir baştan denetlenir
    let eksik = await this.eksikler(M, tam); if (tam) S.tam = Date.now();
    let L = null; if (!atla || eksik.length) try { L = await this.listeAl(); if (!L) durum = 'cevrimdisi'; } catch (e) { durum = 'cevrimdisi'; this.gunluk('liste alınamadı: ' + e.message); if (e.tur === 'liste') hata = e; }
    const kabuk = !!L && L.kabuk > KABUK; let H = M;
    if (L && !atla && !kabuk && L.surum !== M.surum && !S.kotu.includes(L.surum)) {
      const E = await this.eksikler(L, false), K = new Set(Object.values(L.dosyalar).map(v => v[1])); for (const f of await this.D.liste('inen')) if (!K.has(f)) await this.D.sil('inen/' + f); // artık gerekmeyen yarımlar
      const boy = E.reduce((a, e) => a + e.boy, 0), yarim = E.length && onay ? (await Promise.all(E.map(e => this.D.boy('inen/' + e.sha)))).reduce((a, b, i) => a + Math.min(E[i].boy, Math.max(0, b)), 0) : 0;
      if (E.length && onay && !await onay({ yeni: L.ad || '', eski: M.ad || '', boy, kalan: boy - yarim, dosya: E.length })) durum = 'ertelendi'; else
      try { inen = E.length ? await this.indir(E, ilerle, dur) : 0; if (E.length) ilerle?.({ asama: 'kur', inen: boy, toplam: boy }); await this.D.yaz(`surum/${L.surum}.json`, JSON.stringify(L)); const e2 = await this.eksikler(L, false); if (e2.length) throw new GuncelleHatasi('dosya', 'Dosyalar tamamlanamadı');
        Object.assign(S, { onceki: S.etkin, etkin: L.surum === this.P.surum ? null : L.surum, deneme: 0, tam: Date.now() }); H = L; durum = 'yeni'; eksik = []; this.gunluk(`sürüm ${L.surum}: ${E.length} dosya, ${inen} bayt indi`); }
      catch (e) { hata = e; durum = 'kaldi'; this.gunluk('güncelleme kaldı: ' + e.message); eksik = await this.eksikler(M, false); }
    }
    if (H === M && eksik.length) { // etkin sürümde bozuk dosya var: aynı sürüm sunucudaysa yalnız onlar yeniden iner
      try { if (!this.taban || !L) throw new GuncelleHatasi('ag', 'Bozuk dosyaları onarmak için internet gerekiyor'); const s = L.dosyalar; if (eksik.some(e => s[e.y]?.[1] !== e.sha)) throw new GuncelleHatasi('dosya', 'Bozuk dosyanın bu sürümü sunucuda yok'); inen = await this.indir(eksik, ilerle, dur); durum = 'onarildi'; }
      catch (e) { const I = this.istegeAl(M), O = new Set(Object.values(I).flat());
        if (eksik.every(x => O.has(x.y))) { const E = new Set(eksik.map(x => x.sha)); S.pk = this.pkAl().filter(p => !(I[p] || []).some(y => E.has(M.dosyalar[y][1]))); this.gunluk('eksik paket: ' + eksik.length + ' dosya'); } // yalnız isteğe bağlı paket eksik: oyun açılır, paket lobide yeniden indirilir
        else { hata = e; let bulundu = false; for (const id of new Set([S.onceki, null])) { const m = await this.surumOku(id); if (m && m !== M && !(await this.eksikler(m, false)).length) { S.etkin = id; S.onceki = null; S.deneme = null; H = m; bulundu = true; durum = 'kaldi'; break; } } if (!bulundu) throw e; } } }
    if (S.deneme !== null) S.deneme++; await this.durumYaz(); this.etkin = H; this.rota = this.rotaYap(H);
    await this.D.yaz('rota.json', JSON.stringify({ surum: H.surum, dosyalar: this.rota })); // Android ve iPhone kabuğu dosyayı buradan bulur
    if ((degisti || geri) && S.deneme === null && durum !== 'kaldi' && durum !== 'ertelendi') await this.temizle();
    return { id: H.surum, ad: H.ad || '', sunucu: L?.surum || null, durum, inen, geri, kabuk, sunucular: L?.sunucular || [], hata: hata ? { tur: hata.tur || 'ag', msj: hata.message } : null };
  }
  async geriAl() { const S = this.S ||= await this.durumOku(); if (!S.etkin && S.deneme === null) return false; const kotu = S.etkin || this.P?.surum; this.gunluk(`sürüm ${kotu} açılamadı, öncekine dönülüyor`); if (kotu && !S.kotu.includes(kotu)) S.kotu = [...S.kotu, kotu].slice(-8); S.etkin = S.onceki; S.onceki = null; S.deneme = null; await this.durumYaz(); return true; }
  // Oyunun bildirdikleri: 'canli' giriş ekranı açıldı · 'aciliyor' lobi yükleniyor · 'hazir' lobi açıldı · 'bozuk' oyun dosyaları açılamadı. Dönüş true: önceki sürüme dönüldü, yeniden açılmalı
  async bildir(ne) {
    const S = this.S ||= await this.durumOku(); if (S.deneme === null || S.deneme === undefined) return false;
    if (ne === 'canli') S.deneme = 0; else if (ne === 'aciliyor') S.deneme = Math.max(1, S.deneme); else if (ne === 'bozuk') return this.geriAl(); else if (ne === 'hazir') { S.deneme = null; S.onceki = null; await this.durumYaz(); await this.temizle(); return false; } else return false;
    await this.durumYaz(); return false;
  }
  // Etkin (ve varsa geri dönülecek önceki) sürümde kullanılmayan her şey silinir.
  async temizle() {
    this.P ||= await this.dogrula(await this.D.paketOku()); const S = this.S, tut = new Set(), id = new Set([S.etkin, S.onceki].filter(Boolean)); let n = 0;
    for (const i of [S.etkin, S.onceki]) { const m = await this.surumOku(i); if (m) for (const s of Object.values(m === this.etkin ? this.rota : this.rotaYap(m))) tut.add(s); }
    for (const f of await this.D.liste('depo')) if (!tut.has(f)) { await this.D.sil('depo/' + f); n++; } for (const f of await this.D.liste('surum')) if (!id.has(f.replace(/\.json$/, ''))) await this.D.sil('surum/' + f);
    for (const f of await this.D.liste('inen')) await this.D.sil('inen/' + f); if (n) this.gunluk(`${n} eski dosya silindi`); return n;
  }
}

// SON CEPHE – Royale Pass (RP) sezon tablosu. RP'nin bütün sayıları, ödülleri ve görevleri YALNIZ bu dosyadadır; değiştirmek için burası düzenlenir.
// Telefon bu tabloyu RP sayfası açılınca sunucudan alır (rp.js › ozet), kendi kopyası yoktur. Yeni sezon: SEZONLAR'a 2, 3… numarasıyla yeni kayıt eklenir.
'use strict';

// ---------------------------------------------------------------- ödüller
// Ödül: { k: [envanter anahtarları], t: tür, ad, n: nadirlik (1 Sıradan … 5 Kraliçe), ana: 1 → sezonun ana kozmetiği }
// Anahtarlar kademe.js'teki hesap hakkı (prof.hk) biçimindedir: d. silah deseni, k. sandık, b. bıçak, e. eldiven, y.<kat>. giysi, a. araç, o. eşyaya özel desen, j. hareket,
// v. avatar, c. çerçeve, g. profil arka planı, u. ünvan, m. emoji
const RENK = { bayrak: 'Bayrak', col: 'Çöl', gece: 'Gece', neon: 'Neon', yildirim: 'Yıldırım', buz: 'Buz', alev: 'Alev', ejder: 'Ejder', safak: 'Şafak', kaplan: 'Kaplan', gumus: 'Gümüş', zumrut: 'Zümrüt', okyanus: 'Okyanus', zehir: 'Zehir', cini: 'Çini', kiraz: 'Kiraz Çiçeği', yakut: 'Yakut', kuzey: 'Kuzey Işıkları', mermer: 'Mermer', galaksi: 'Galaksi', lav: 'Lav', anka: 'Anka', altin: 'Altın' };
const d = r => ({ k: ['d.' + r], t: 'desen', ad: RENK[r] + ' Silah Deseni' }), k = r => ({ k: ['k.' + r], t: 'sandik', ad: RENK[r] + ' Sandık Deseni' }), e = r => ({ k: ['e.' + r], t: 'eldiven', ad: RENK[r] + ' Eldiven' });
const y = (id, ad, t = 'giysi') => ({ k: ['y.' + id], t, ad }), o = (key, t, ad) => ({ k: [key], t, ad });
const av = (id, ad) => o('v.' + id, 'avatar', ad + ' Avatarı'), bg = (id, ad) => o('g.' + id, 'arka', ad + ' Profil Arka Planı'), un = (id, ad) => o('u.' + id, 'unvan', `"${ad}" Ünvanı`), em = (id, ad) => o('m.' + id, 'emoji', ad + ' Emojisi'), ce = (id, ad) => o('c.' + id, 'cerceve', ad + ' Çerçevesi');

// Ana ödüllerin seviyeleri sabittir (kullanıcının belirlediği yerler): 10, 20, 30, 40, 50, 60, 75, 90, 100
const ANA1 = {
  10: { k: ['y.tac.kelebek'], t: 'tac', ad: 'Kristal Kelebek Tacı', n: 4 }, 20: { k: ['y.sac.kelebek'], t: 'sac', ad: 'Kelebek Prenses Saçı', n: 4 },
  30: { k: ['y.parasut.kelebek'], t: 'parasut', ad: 'Pembe Kelebek Paraşütü', n: 4 }, 40: { k: ['y.canta.ayi1', 'y.canta.ayi2', 'y.canta.ayi3'], t: 'canta', ad: 'Pembe Kraliçe Oyuncak Ayı Çantası', n: 4 },
  50: { k: ['o.M416.6'], t: 'silah', ad: 'M416 - Kelebek Kraliçesi', n: 5 }, 60: { k: ['j.Dans_Kelebek'], t: 'dans', ad: 'Kelebek Dansı', n: 4 },
  75: { k: ['a.PembeCabrio'], t: 'arac', ad: 'Pembe Kraliçe Cabrio', n: 5 }, 90: { k: ['y.kanat.melek'], t: 'kanat', ad: 'Pembe Melek Kanatları', n: 5 },
  100: { k: ['y.kostum.kralice'], t: 'kiyafet', ad: 'Pembe Kraliçe Kadın Kıyafeti', n: 5 } };
// Premium satırın ana ödül dışındaki 91 yeri, seviye sırasıyla
const PREMIUM1 = [
  /* 1-9   */ av('kelebek', 'Kristal Kelebek'), d('kiraz'), em('kalp', 'Kalp'), k('safak'), e('bayrak'), y('parasut.kum', 'Kum Rengi Paraşüt', 'parasut'), bg('gul', 'Gül Kristali'), d('safak'), k('kiraz'),
  /* 11-19 */ em('kelebek', 'Kelebek'), y('kask.gece', 'Gece Kaskı'), d('col'), av('tac', 'Rose Gold Taç'), k('col'), un('kristal', 'Kristal Kalp'), e('safak'), y('maske.gaz', 'Gaz Maskesi'), d('bayrak'),
  /* 21-29 */ em('tac', 'Taç'), k('kaplan'), y('set.sehir', 'Şehir Kamuflajı Takımı'), av('ayi', 'Pembe Ayı'), d('gumus'), b('avci', 'Avcı Bıçağı'), k('gumus'), bg('inci', 'İnci Beyazı'), e('kaplan'),
  /* 31-39 */ d('kaplan'), em('opucuk', 'Öpücük'), k('okyanus'), y('canta.kucuk_siyah', 'Küçük Siyah Çanta', 'canta'), ce('kelebek', 'Kristal Kelebek'), d('zumrut'), k('zumrut'), av('kanat', 'Melek Kanadı'), e('cini'),
  /* 41-49 */ d('zehir'), y('set.gece', 'Gece Takımı'), k('zehir'), em('gulen', 'Gülen Yüz'), d('cini'), y('gozluk.altin', 'Altın Gözlük'), un('kelebek', 'Kelebek Avcısı'), k('cini'), e('gece'),
  /* 51-59 */ d('gece'), bg('lavanta', 'Lavanta Gecesi'), k('yakut'), b('kelebek', 'Kelebek Bıçak'), y('parasut.lacivert', 'Lacivert Paraşüt', 'parasut'), d('yakut'), em('yildiz', 'Yıldız'), av('gul', 'Kristal Gül'), e('neon'),
  /* 61-74 */ k('neon'), d('neon'), y('set.kar', 'Kar Kamuflajı Takımı'), em('zafer', 'Zafer'), k('mermer'), d('mermer'), bg('saray', 'Kristal Saray'), e('yakut'), k('yildirim'), d('yildirim'), av('kalkan', 'Kristal Kalkan'), y('parasut.turuncu', 'Turuncu Paraşüt', 'parasut'), k('kuzey'), un('muhafiz', 'Kraliçenin Muhafızı'),
  /* 76-89 */ d('kuzey'), e('kuzey'), o('a.Hatchback', 'arac', 'Hatchback Araç Görünümü'), k('altin'), y('set.bordo', 'Bordo Takım'), d('buz'), b('pala', 'Pala'), k('buz'), e('buz'), em('ates', 'Pembe Ateş'), d('alev'), k('alev'), ce('ractac', 'Rose Gold Taç'), d('galaksi'),
  /* 91-99 */ k('galaksi'), d('lav'), e('ejder'), k('lav'), d('ejder'), o('a.SporAraba', 'arac', 'Spor Araba Görünümü'), av('kralice', 'Pembe Kraliçe'), bg('kralice', 'Pembe Kraliçe'), un('kralice', 'Pembe Kraliçe')];
function b(id, ad) { return { k: ['b.' + id], t: 'bicak', ad }; }
// Ücretsiz satır: seviye → ödül
const UCRETSIZ1 = { 1: av('tomurcuk', 'Pembe Tomurcuk'), 5: em('selam', 'Selam'), 10: k('bayrak'), 15: y('aksesuar.mermi', 'Mermilik'), 20: bg('tomurcuk', 'Pembe Tomurcuk'), 25: y('canta.buyuk_col', 'Büyük Çöl Çantası', 'canta'), 30: em('tesekkur', 'Teşekkür'), 35: k('gece'), 40: y('kask.kar', 'Kar Kaskı'), 45: av('inci', 'İnci'), 50: d('okyanus'),
  55: em('uzgun', 'Üzgün'), 60: e('okyanus'), 65: y('canta.buyuk_siyah', 'Büyük Siyah Çanta', 'canta'), 70: un('sezon1', 'Sezon 1 Savaşçısı'), 75: y('parasut.bayrak', 'Bayrak Paraşütü', 'parasut'), 80: y('set.deniz', 'Deniz Takımı'), 85: em('kupa', 'Kupa'), 90: ce('sezon1', 'Sezon 1'), 95: k('anka'), 100: d('anka') };
const NAD = { d: { col: 1, bayrak: 1, safak: 1, kaplan: 1, neon: 3, yildirim: 3, yakut: 3, kuzey: 3, mermer: 3, buz: 4, alev: 4, ejder: 4, galaksi: 4, lav: 4, anka: 4 } }, nadir = x => { if (x.n) return x.n; const [h, r] = x.k[0].split('.'); return h === 'd' || h === 'k' || h === 'e' ? NAD.d[r] || 2 : h === 'a' ? 4 : h === 'c' || h === 'u' || x.k[0].startsWith('y.set.') ? 3 : h === 'g' || h === 'b' ? 2 : 1; };
function odulKur(ana, prem, ucr, en) { const P = Array(en + 1).fill(null), U = Array(en + 1).fill(null); let i = 0; for (let s = 1; s <= en; s++) { const x = ana[s] ? { ...ana[s], ana: 1 } : prem[i++]; if (!x) throw new Error('RP ' + s + '. seviyenin premium ödülü yok'); P[s] = { ...x, n: nadir(x) }; if (ucr[s]) U[s] = { ...ucr[s], n: nadir(ucr[s]) }; } if (i !== prem.length) throw new Error(`RP premium listesi ${i} olmalı, ${prem.length} var`); return { P, U }; }

// ---------------------------------------------------------------- görevler
// Görev: [olay, hedef, ad, açıklama]. Olaylar maç sunucusunun saydığı gerçek değerlerdir (rpolc.js ve rp.js › mac):
// giris, gunGiris, mac, takimMac, ilk10, ilk5, galibiyet, rakip, kafa, s:<silah>, hasar, kaldir, sure (sn), yaya, kos, arac (m), esya, silah, saglik, inis, bolge, gunluk, haftalik
const m = (n, h = '') => `${n} maç tamamla`, SL = { M416: 'M416', AKM: 'AKM', M16: 'M16', Groza: 'Groza', AUG: 'AUG', UMP: 'UMP', Kar98: 'Kar98', M24: 'M24', M249: 'M249', Uzi: 'Uzi' };
const G = { giris: () => ['giris', 1, 'Oyuna giriş yap', 'Bugün oyuna gir.'], mac: n => ['mac', n, m(n), 'Herhangi bir haritada maçı bitir (özel oda sayılmaz).'], takim: n => ['takimMac', n, `${n} takım maçı tamamla`, 'İkili, 4’lü, Kum Kale ya da Ambar maçını bitir.'],
  ilk10: n => ['ilk10', n, n > 1 ? `${n} maçta ilk 10’a gir` : 'İlk 10’a gir', 'Çanakkale ya da Karayel’de maçı ilk 10 takım içinde bitir.'], ilk5: n => ['ilk5', n, n > 1 ? `${n} maçta ilk 5’e gir` : 'İlk 5’e gir', 'Çanakkale ya da Karayel’de maçı ilk 5 takım içinde bitir.'], kazan: n => ['galibiyet', n, n > 1 ? `${n} maç kazan` : 'Bir maç kazan', 'Takımınla birinci ol.'],
  rakip: n => ['rakip', n, `${n} rakip etkisiz hale getir`, 'Herhangi bir silahla.'], kafa: n => ['kafa', n, `${n} kafa vuruşu`, 'Rakipleri kafadan vurarak etkisiz hale getir.'], sl: (s, n) => ['s:' + s, n, `${SL[s]} ile ${n} rakip`, `${SL[s]} silahıyla rakipleri etkisiz hale getir.`], hasar: n => ['hasar', n, `${n} hasar ver`, 'Rakiplere toplam hasar.'],
  kaldir: n => ['kaldir', n, n > 1 ? `${n} takım arkadaşını kaldır` : 'Takım arkadaşını kaldır', 'Bayılan takım arkadaşının yanına gidip kaldır.'], sure: dk => ['sure', dk * 60, `${dk} dakika hayatta kal`, 'Maçlardaki toplam hayatta kalma süren.'], yaya: n => ['yaya', n, `${n} metre yol kat et`, 'Yürüyerek ya da koşarak.'], kos: n => ['kos', n, n >= 1000 && n % 1000 === 0 ? `${n / 1000} kilometre koş` : `${n} metre koş`, 'Koşarak gittiğin yol sayılır.'],
  arac: n => ['arac', n, n >= 10000 ? `${n / 1000} kilometre araç kullan` : `${n} metre araçla git`, 'Sürücü ya da yolcu olarak kara aracıyla git.'], esya: n => ['esya', n, `${n} eşya topla`, 'Yerden ya da sandıktan eşya al.'], silah: n => ['silah', n, `${n} silah topla`, 'Yerden ya da sandıktan silah al.'], saglik: n => ['saglik', n, `${n} sağlık malzemesi kullan`, 'Sargı, ilk yardım ya da enerji içeceği.'],
  inis: n => ['inis', n, n > 1 ? `${n} kez paraşütle in` : 'Paraşütle iniş yap', 'Karayel haritasında uçaktan atla ve paraşütle yere in.'], bolge: n => ['bolge', n, `${n} farklı bölgeyi ziyaret et`, 'Çanakkale ya da Karayel haritasındaki adı yazan bölgelere gir.'], gunGiris: n => ['gunGiris', n, `${n} farklı günde giriş yap`, 'Sezon boyunca oyuna girdiğin günler.'], gunluk: n => ['gunluk', n, `${n} günlük görev tamamla`, 'Sezon boyunca tamamladığın günlük görevler.'], haftalik: n => ['haftalik', n, `${n} haftalık görev tamamla`, 'Sezon boyunca tamamladığın haftalık görevler.'] };
// Günlük: her günün 5 görevi bu 5 kümeden birer tane; puan kümeye bağlıdır, toplam her gün 150. Küme uzunlukları aralarında asal seçildi: aynı beşli sezonda yinelenmez.
const GUNLUK = [
  { rp: 20, L: [G.giris(), G.saglik(2), G.silah(3), G.esya(10), G.giris(), G.saglik(3), G.silah(5)] },
  { rp: 30, L: [G.mac(2), G.takim(2), G.mac(3), G.ilk10(1), G.takim(1), G.ilk10(2), G.kaldir(1), G.hasar(400)] },
  { rp: 30, L: [G.rakip(3), G.sl('M416', 2), G.kafa(1), G.rakip(4), G.sl('AKM', 2), G.hasar(600), G.sl('M16', 2), G.rakip(5), G.kafa(2), G.sl('Kar98', 1), G.sl('Groza', 2)] },
  { rp: 20, L: [G.yaya(1000), G.arac(500), G.kos(800), G.bolge(2), G.yaya(1500), G.inis(1), G.arac(800), G.kos(1200), G.bolge(1)] },
  { rp: 50, L: [G.sure(10), G.sure(12), G.ilk5(1), G.sure(15), G.rakip(6), G.sure(8), G.hasar(1000), G.mac(4), G.sure(14), G.esya(25)] }];
// Haftalık: 4 hafta × 10 görev, her hafta 1.250 RP. Görev sonundaki sayı RP puanıdır.
const HP = [150, 150, 150, 100, 100, 150, 100, 100, 150, 100], hf = L => L.map((x, i) => [...x, HP[i]]);
const HAFTALIK = [
  hf([G.rakip(20), G.sl('M416', 10), G.ilk10(5), G.arac(3000), G.kaldir(3), G.mac(10), G.kafa(5), G.esya(20), G.sure(60), G.bolge(3)]),
  hf([G.rakip(25), G.sl('AKM', 10), G.takim(8), G.kos(5000), G.saglik(8), G.ilk5(3), G.kafa(6), G.silah(15), G.hasar(4000), G.bolge(4)]),
  hf([G.hasar(5000), G.sl('Groza', 8), G.mac(12), G.arac(5000), G.kaldir(4), G.ilk10(6), G.sl('Kar98', 4), G.esya(40), G.sure(75), G.inis(3)]),
  hf([G.rakip(30), G.sl('M16', 10), G.kazan(1), G.yaya(8000), G.saglik(10), G.ilk5(4), G.kafa(8), G.sl('M24', 4), G.sure(90), G.silah(20)])];
// Sezon: 20 görev × 150 RP
const SEZON = [G.rakip(100), G.mac(50), G.ilk10(10), G.ilk5(5), G.arac(20000), G.esya(500), G.sure(300), G.kaldir(20), G.kafa(25), G.sl('M416', 40), G.saglik(30), G.gunGiris(10), G.gunluk(50), G.haftalik(15), G.takim(15), G.kos(10000), G.inis(20), G.silah(50), G.kazan(3), G.gunGiris(20)].map(x => [...x, 150]);

const SEZONLAR = { 1: { no: 1, ad: 'PEMBE KRALİÇE', set: 'PEMBE KRALİÇE SETİ', gun: 30, fiyat: 660, enSv: 100, svRp: 100, tema: 'pembe', odul: odulKur(ANA1, PREMIUM1, UCRETSIZ1, 100), gunluk: GUNLUK, haftalik: HAFTALIK, haftaGun: [1, 8, 15, 22], sezon: SEZON } };

// ---- açılışta denetim: tablo elle bozulursa sunucu yanlış puanla çalışmaz
for (const S of Object.values(SEZONLAR)) { const top = L => L.reduce((t, x) => t + x[4], 0); if (S.gunluk.reduce((t, k) => t + k.rp, 0) !== 150 || S.gunluk.length !== 5) throw new Error('RP günlük görev toplamı 150 olmalı'); if (new Set(S.gunluk.flatMap(k => k.L.map(x => x[0] + x[1]))).size < 40) throw new Error('RP günlük görev havuzu en az 40 olmalı'); if (S.haftalik.length !== 4 || S.haftalik.some(h => h.length !== 10 || top(h) !== 1250)) throw new Error('RP haftalık görev tablosu hatalı'); if (S.sezon.length !== 20 || top(S.sezon) !== 3000) throw new Error('RP sezon görev tablosu hatalı');
  const g = new Set(); for (const x of [...S.odul.P, ...S.odul.U]) if (x) for (const a of x.k) { if (g.has(a)) throw new Error('RP ödülü iki kez yazılmış: ' + a); g.add(a); } }
module.exports = { SEZONLAR };

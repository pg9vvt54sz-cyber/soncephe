// SON CEPHE – Royale Pass (RP) sezon tablosu. RP'nin bütün sayıları, ödülleri ve görevleri YALNIZ bu dosyadadır; değiştirmek için burası düzenlenir.
// Telefon bu tabloyu RP sayfası açılınca sunucudan alır (rp.js › ozet), kendi kopyası yoktur. Yeni sezon: SEZONLAR'a 2, 3… numarasıyla yeni kayıt eklenir.
'use strict';

// ---------------------------------------------------------------- ödüller
// Ödül: { k: [envanter anahtarları], t: tür, ad, n: nadirlik (1 Sıradan … 5 Kraliçe), ana: 1 → sezonun ana kozmetiği }
// Anahtarlar kademe.js'teki hesap hakkı (prof.hk) biçimindedir: y.<kat>. giysi, a. araç, o. eşyaya özel desen, j. hareket, v. avatar, c. çerçeve, g. profil arka planı, u. ünvan, m. emoji.
// uc: n olan ödül envantere değil bakiyeye gider (rp.js › verOdul); 'uc.n' yalnız ekrandaki resmin anahtarıdır. Kullanıcının isteği: sıradan silah, sandık, araba ve kıyafet görünümleri yerine UC
const o = (key, t, ad) => ({ k: [key], t, ad }), UC = 'uc', uc = n => ({ k: ['uc.' + n], t: 'uc', uc: n, ad: n + ' UC', n: n >= 25 ? 3 : n >= 10 ? 2 : 1 });
// UC ödülleri: tabloda UC yazan her yer 5 UC'dir, aşağıdaki premium seviyeler daha büyüktür. Ücretsiz ve premium satırın toplamı UC_TOPLAM olmak zorundadır (tutmazsa sunucu açılmaz):
// RP'yi bitiren oyuncu gelecek sezon için 600 UC biriktirmiş olur (kullanıcının isteği)
const UC_TOPLAM = 600, UC_BUYUK = { 9: 10, 15: 25, 19: 10, 25: 25, 29: 10, 33: 10, 36: 25, 39: 10, 45: 10, 48: 25, 53: 5, 56: 25, 59: 5, 62: 10, 68: 25, 73: 10, 78: 10, 80: 25, 84: 10, 87: 10, 92: 10, 95: 25 };
const av = (id, ad) => o('v.' + id, 'avatar', ad + ' Avatarı'), bg = (id, ad) => o('g.' + id, 'arka', ad + ' Profil Arka Planı'), un = (id, ad) => o('u.' + id, 'unvan', `"${ad}" Ünvanı`), em = (id, ad) => o('m.' + id, 'emoji', ad + ' Emojisi'), ce = (id, ad) => o('c.' + id, 'cerceve', ad + ' Çerçevesi');

// Premium satırın ana ödülleri (kullanıcının belirlediği yerler): 10, 30, 40, 50, 60, 75, 90, 100. 20. seviyenin ana ödülü Buz Perisi kullanıcının isteğiyle ücretsiz satırdadır (UCRETSIZ1)
const ANA1 = {
  10: { k: ['y.tac.kelebek'], t: 'tac', ad: 'Kristal Kelebek Tacı', n: 4 },
  30: { k: ['y.parasut.kelebek'], t: 'parasut', ad: 'Pembe Kelebek Paraşütü', n: 4 }, 40: { k: ['y.canta.ayi1', 'y.canta.ayi2', 'y.canta.ayi3'], t: 'canta', ad: 'Pembe Kraliçe Oyuncak Ayı Çantası', n: 4 },
  50: { k: ['o.M416.6'], t: 'silah', ad: 'M416 - Kelebek Kraliçesi', n: 5 }, 60: { k: ['j.Dans_Kelebek'], t: 'dans', ad: 'Kelebek Dansı', n: 4 },
  75: { k: ['a.PembeCabrio'], t: 'arac', ad: 'Pembe Kraliçe Cabrio', n: 5 }, 90: { k: ['y.kanat.melek'], t: 'kanat', ad: 'Pembe Melek Kanatları', n: 5 },
  100: { k: ['y.kostum.kralice'], t: 'kiyafet', ad: 'Pembe Kraliçe Kadın Kıyafeti', n: 5 } };
// Premium satırın ana ödül dışındaki 92 yeri, seviye sırasıyla
// (139, 146) kullanıcının isteğiyle: sade AKM görünümü (22) ve pembe takım (82) ücretsiz satırda, pembe kız eldiveni (43) premium satırda; Buz Perisi kıyafeti (20) ücretsiz satırın ana ödülü. Seviyeler telefondaki desen50.js › RP, desen.js › ELDIVEN.kiz ve kiyafet.js › RENK.pembe ile aynıdır
const AKM1 = { k: ['o.AKM.6'], t: 'desen', ad: 'AKM - Gül Kurusu', n: 2 }, ELD1 = { k: ['e.kiz'], t: 'eldiven', ad: 'Pembe Kız Eldiveni', n: 3 }, TKM1 = { k: ['y.set.pembe'], t: 'giysi', ad: 'Pembe Takım', n: 3 }, BUZ1 = { k: ['y.kostum.buzperisi'], t: 'kiyafet', ad: 'Buz Perisi Kıyafeti', n: 5, ana: 1 };
const PREMIUM1 = [
  /* 1-9   */ av('kelebek', 'Kristal Kelebek'), UC, em('kalp', 'Kalp'), UC, UC, UC, bg('gul', 'Gül Kristali'), UC, UC,
  /* 11-19 */ em('kelebek', 'Kelebek'), UC, UC, av('tac', 'Rose Gold Taç'), UC, un('kristal', 'Kristal Kalp'), UC, UC, UC,
  /* 20    */ bg('tomurcuk', 'Pembe Tomurcuk'),
  /* 21-29 */ em('tac', 'Taç'), UC, UC, av('ayi', 'Pembe Ayı'), UC, UC, UC, bg('inci', 'İnci Beyazı'), UC,
  /* 31-39 */ UC, em('opucuk', 'Öpücük'), UC, UC, ce('kelebek', 'Kristal Kelebek'), UC, UC, av('kanat', 'Melek Kanadı'), UC,
  /* 41-49 */ UC, UC, ELD1, em('gulen', 'Gülen Yüz'), UC, UC, un('kelebek', 'Kelebek Avcısı'), UC, UC,
  /* 51-59 */ UC, bg('lavanta', 'Lavanta Gecesi'), UC, UC, UC, UC, em('yildiz', 'Yıldız'), av('gul', 'Kristal Gül'), UC,
  /* 61-74 */ UC, UC, UC, em('zafer', 'Zafer'), UC, UC, bg('saray', 'Kristal Saray'), UC, UC, UC, av('kalkan', 'Kristal Kalkan'), UC, UC, un('muhafiz', 'Kraliçenin Muhafızı'),
  /* 76-89 */ UC, UC, UC, UC, UC, UC, UC, UC, UC, em('ates', 'Pembe Ateş'), UC, UC, ce('ractac', 'Rose Gold Taç'), UC,
  /* 91-99 */ UC, UC, UC, UC, UC, UC, av('kralice', 'Pembe Kraliçe'), bg('kralice', 'Pembe Kraliçe'), un('kralice', 'Pembe Kraliçe')];
// Ücretsiz satır: seviye → ödül
const UCRETSIZ1 = { 1: av('tomurcuk', 'Pembe Tomurcuk'), 5: em('selam', 'Selam'), 10: UC, 15: UC, 20: BUZ1, 22: AKM1, 25: UC, 30: em('tesekkur', 'Teşekkür'), 35: UC, 40: UC, 45: av('inci', 'İnci'), 50: UC,
  55: em('uzgun', 'Üzgün'), 60: UC, 65: UC, 70: un('sezon1', 'Sezon 1 Savaşçısı'), 75: UC, 80: UC, 82: TKM1, 85: em('kupa', 'Kupa'), 90: ce('sezon1', 'Sezon 1'), 95: UC, 100: UC };
const nadir = x => x.n || ({ c: 3, u: 3, g: 2 }[x.k[0].split('.')[0]] || 1);
function odulKur(ana, prem, ucr, en) { const P = Array(en + 1).fill(null), U = Array(en + 1).fill(null); let i = 0; for (let s = 1; s <= en; s++) { const x = ana[s] ? { ...ana[s], ana: 1 } : prem[i++] === UC ? uc(UC_BUYUK[s] || 5) : prem[i - 1]; if (!x) throw new Error('RP ' + s + '. seviyenin premium ödülü yok'); P[s] = { ...x, n: nadir(x) }; const y = ucr[s] === UC ? uc(5) : ucr[s]; if (y) U[s] = { ...y, n: nadir(y) }; } if (i !== prem.length) throw new Error(`RP premium listesi ${i} olmalı, ${prem.length} var`); const t = [...P, ...U].reduce((a, x) => a + (x?.uc || 0), 0); if (t !== UC_TOPLAM) throw new Error(`RP UC ödülleri toplamı ${UC_TOPLAM} olmalı, ${t}`); return { P, U }; }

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

const SEZONLAR = { 1: { no: 1, ad: 'PEMBE KRALİÇE', set: 'PEMBE KRALİÇE SETİ', gun: 30, fiyat: 660, enSv: 100, svRp: 100, svUc: 50, tema: 'pembe', odul: odulKur(ANA1, PREMIUM1, UCRETSIZ1, 100), gunluk: GUNLUK, haftalik: HAFTALIK, haftaGun: [1, 8, 15, 22], sezon: SEZON } };

// svUc: UC ile alınan bir seviyenin fiyatı. Kullanıcının kararı (29.12.2026): seviye başına 50 UC, hafta beklenmeden 100'e kadar.

// ---- açılışta denetim: tablo elle bozulursa sunucu yanlış puanla çalışmaz
for (const S of Object.values(SEZONLAR)) { const top = L => L.reduce((t, x) => t + x[4], 0); if (S.gunluk.reduce((t, k) => t + k.rp, 0) !== 150 || S.gunluk.length !== 5) throw new Error('RP günlük görev toplamı 150 olmalı'); if (new Set(S.gunluk.flatMap(k => k.L.map(x => x[0] + x[1]))).size < 40) throw new Error('RP günlük görev havuzu en az 40 olmalı'); if (S.haftalik.length !== 4 || S.haftalik.some(h => h.length !== 10 || top(h) !== 1250)) throw new Error('RP haftalık görev tablosu hatalı'); if (S.sezon.length !== 20 || top(S.sezon) !== 3000) throw new Error('RP sezon görev tablosu hatalı');
  const g = new Set(); for (const x of [...S.odul.P, ...S.odul.U]) if (x && !x.uc) for (const a of x.k) { if (g.has(a)) throw new Error('RP ödülü iki kez yazılmış: ' + a); g.add(a); } }
for (const S of Object.values(SEZONLAR)) if (!Number.isInteger(S.svUc) || S.svUc * S.enSv <= [...S.odul.P, ...S.odul.U].reduce((t, o) => t + (o?.uc || 0), 0)) throw new Error('RP seviye fiyatı geçersiz: seviye almak UC kazandırmamalı');
module.exports = { SEZONLAR };

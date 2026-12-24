// SON CEPHE – kaynak paketlerinin tanımı: hangi dosya hangi pakette. Başka modüle bağlı değildir; derleme betiği de (paketler.json) buradan okur.
export const model = k => k.startsWith('mj/') ? k.slice(3).replace(/\.\w+$/, '') : '';
// Yeşil Vadi'de bulunmayan, yalnız Yıkık Şehir'de kullanılan modeller
export const SEHIR_OZEL = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kit_Yikinti'];
const ARAC = ['ZirhliArac', 'Toros', 'Motosiklet', 'SporAraba', 'Hatchback', 'HiperAraba', 'UstuAcikBuz', 'UstuAcikGun', 'TaksiKlasik', 'TaksiSpor', 'TaksiLuks', 'MotoSpor', 'MotoKafe', 'MotoKros', 'TankCol', 'TankKutup', 'TankKizil', 'NakliyeUcagi', 'Helikopter', 'KucukUcak', 'Traktor'], KAR = ['Mert', 'Elif', 'Kopek'];
const COGRAFYA = n => /^(Kit_|Uzak$|Kum_Torbasi)/.test(n), YALNIZ = n => SEHIR_OZEL.includes(n), ortakHar = k => k.startsWith('img/d/') || k.startsWith('harita/d/') || COGRAFYA(model(k)) && !YALNIZ(model(k));
// paket: [ad, açıklama, dosya bu pakette mi, küçük resim]
export const PAKET = {
  canakkale: ['Çanakkale', 'Harita', k => ortakHar(k) || ['SiperKit', 'TankEnkaz', 'KayaKit', 'Cadir55', 'SiperTanki', 'SavasJeti', 'Fuzeatar', 'Elif', 'Mert'].includes(model(k)) || k.startsWith('img/kostum/asker55') && !k.endsWith('_Can.bin') || k.startsWith('img/zemin/z52_') || k.startsWith('harita/canakkale.') || k.startsWith('harita/cnk/'), 'img/harita_canakkale.jpg'],
  sehir: ['Yıkık Şehir', 'Harita', k => ortakHar(k) || k.startsWith('harita/sehir.') || !!model(k) && YALNIZ(model(k)), 'img/harita.jpg'],
  vadi: ['Yeşil Vadi', 'Harita', k => ortakHar(k) || k.startsWith('harita/vadi.'), 'img/harita_vadi.jpg'],
  arena: ['Kum Kale 8v8', 'Harita', k => k.startsWith('img/ar/'), 'img/harita_arena.jpg'],
  desen: ['Desenler', 'Silah, bıçak, eldiven ve ölüm sandığı desenleri', k => k.startsWith('img/desen/') && !k.endsWith('/t_serit.webp'), 'img/desen/t_serit.webp'],
  arac: ['Araçlar', 'Arabalar, motosikletler, zırhlı, tanklar, uçaklar', k => k.startsWith('img/kokpit/') || model(k).startsWith('Boya_') || ARAC.includes(model(k)), 'img/pk_arac.jpg'],
  karakter: ['Karakterler', 'Mert, Elif ve köpek', k => KAR.includes(model(k)), 'img/pk_karakter.jpg'],
  temel: ['Temel oyun', 'Asker, düşman, silahlar, dürbünler, sesler', null, 'img/ikon192.png'] };
export const PK = Object.keys(PAKET), BASKA = PK.filter(p => PAKET[p][2]);
export const paketleri = k => { const L = BASKA.filter(p => PAKET[p][2](k)); return L.length ? L : ['temel']; };
// uygulamanın (APK / IPA) içine konmayan, oyuncunun lobiden telefonuna indirdiği dosyalar: { paket: [yollar] }
export const istegeBagli = yollar => Object.fromEntries(BASKA.map(p => [p, yollar.filter(k => /^(mj|img|harita)\//.test(k) && PAKET[p][2](k)).sort()]));

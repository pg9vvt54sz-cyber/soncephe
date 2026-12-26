// SON CEPHE – kaynak paketlerinin tanımı: hangi dosya hangi pakette. Başka modüle bağlı değildir; derleme betiği de (paketler.json) buradan okur.
export const model = k => k.startsWith('mj/') ? k.slice(3).replace(/\.\w+$/, '') : '';
// yalnız Yıkık Şehir'in kullandığı modeller. Harita sürüm 55'te kalktı: bunlar ve harita verisi uygulamaya konmaz (kalkti); asılları kaynak klasöründe durur
export const SEHIR_OZEL = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kum_Torbasi_Siper_1', 'Traktor', 'Uzak', 'Kit_Yikinti', 'Kit_Agac', 'Kit_Askeri', 'Kit_Bitki', 'Kit_Esya', 'Kit_Mobilya', 'Kit_Sokak'];
// Karayel Adası'nın (sürüm 89) yeniden kullandığı eski şehir modelleri
export const ADA_MODEL = ['Ucak_Enkaz_1', 'Su_Kulesi_1', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Tank_Enkaz_1', 'Traktor', 'Kit_Askeri', 'Kit_Sokak', 'Kit_Esya'];
const ARAC = ['Uaz', 'UazKabak', 'UazUzay', 'ZirhliArac', 'Toros', 'Motosiklet', 'SporAraba', 'Hatchback', 'HiperAraba', 'UstuAcikBuz', 'UstuAcikGun', 'TaksiKlasik', 'TaksiSpor', 'TaksiLuks', 'MotoSpor', 'MotoKafe', 'MotoKros', 'TankCol', 'TankKutup', 'TankKizil', 'NakliyeUcagi', 'Helikopter', 'KucukUcak'], KAR = ['Ali', 'Askim', 'Ahu', 'Aysun', 'Kumru', 'Elif', 'Kopek'];
const COGRAFYA = n => /^(Kit_|Uzak$|Kum_Torbasi)/.test(n), ortakHar = k => k.startsWith('img/d/') || k.startsWith('harita/d/') || COGRAFYA(model(k)) && !kalkti(k) && !ADA_MODEL.includes(model(k));
// yalnız kalkan iki haritanın (Yıkık Şehir, Yeşil Vadi) istediği dokular ve resimler
const ESKI_DOKU = /^(harita\/d\/(asfalt_n|cati_n|cati2_[dn]|cim_n|gok2|kaya_n|kuru_[dn]|orman_n|siva_kirli_[dn]|siva_yikik_[dn]|tahta_n|toprak_n|tugla_n)\.jpg|img\/(lobi_arka|harita)\.jpg)$/;
export const kalkti = k => /^(harita\/(sehir|vadi)\.|img\/harita_vadi)/.test(k) || ESKI_DOKU.test(k) || SEHIR_OZEL.includes(model(k)) && !ADA_MODEL.includes(model(k)) || model(k) === 'KucukUcak';
// paket: [ad, açıklama, dosya bu pakette mi, küçük resim]
export const PAKET = {
  canakkale: ['Çanakkale', 'Harita', k => ortakHar(k) || ['SiperKit', 'TankEnkaz', 'KayaKit', 'Cadir55', 'SiperTanki', 'SavasJeti', 'AskeriKamyon', 'ZirhliPaletli', 'Fuzeatar', 'Elif'].includes(model(k)) || /^img\/kostum\/asker5[69]/.test(k) || k.startsWith('img/zemin/z52_') || k.startsWith('harita/canakkale.') || k.startsWith('harita/cnk/'), 'img/harita_canakkale.jpg'],
  ada: ['Karayel Adası', 'Harita', k => ortakHar(k) || ADA_MODEL.includes(model(k)) || k.startsWith('harita/ada'), 'img/harita_ada.jpg'],
  arena: ['Kum Kale 8v8', 'Harita', k => k.startsWith('img/ar/'), 'img/harita_arena.jpg'],
  desen: ['Desenler', 'Silah, bıçak, eldiven ve ölüm sandığı desenleri', k => k.startsWith('img/desen/') && !k.endsWith('/t_serit.webp'), 'img/desen/t_serit.webp'],
  arac: ['Araçlar', 'Arabalar, motosikletler, zırhlı, tanklar, uçaklar', k => k.startsWith('img/kokpit/') || model(k).startsWith('Boya_') || ARAC.includes(model(k)), 'img/pk_arac.jpg'],
  karakter: ['Karakterler', 'Kobra, Ali, Esma, Ahu, Aysun, Kumru ve köpek', k => KAR.includes(model(k)), 'img/pk_karakter.jpg'],
  temel: ['Temel oyun', 'Asker, silahlar, dürbünler, sesler', null, 'img/ikon192.png'] };
export const PK = Object.keys(PAKET), BASKA = PK.filter(p => PAKET[p][2]);
export const paketleri = k => { const L = BASKA.filter(p => PAKET[p][2](k)); return L.length ? L : ['temel']; };
// uygulamanın (APK / IPA) içine konmayan, oyuncunun lobiden telefonuna indirdiği dosyalar: { paket: [yollar] }
export const istegeBagli = yollar => Object.fromEntries(BASKA.map(p => [p, yollar.filter(k => /^(mj|img|harita)\//.test(k) && PAKET[p][2](k)).sort()]));

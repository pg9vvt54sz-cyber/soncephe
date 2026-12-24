// SON CEPHE – dürbün bağlantı tablosu. Ölçüler silah uzayında, metre: +Z namlu, +Y yukarı, +X taşıyanın solu (yüzey ölçümü: v29/arac_durbun/profil.mjs).
// y: ray üstü · z0,z1: rayın boyu · yb: ray parçasının gömüldüğü alt sınır · zc: dürbünün oturduğu orta nokta
// goz: [gez y, gez z, arpacık y, arpacık z, gözden geze uzaklık] = dürbünsüz nişan hattı
// sil: modele gömülü dürbünün yan görünüşteki çokgeni ([z, y]); model dosyası değişmez, üçgenler yüklenirken ayrılır, yeri rayla kapanır
// gb: rayın altındaki dolgunun yarı eni · yanR: kendi dürbünü takılıyken yan nişangâhın kısa rayı
// kat: dürbün takılınca katlanan kendi nişangâhı · kapak: katlanmış hâli [z0, z1, y0, y1, yarı en] · oz: silahın kendi dürbünü (ayrı parça)
export const RAY = {
  // sürüm 50 modelleri: köken kutunun ortası (ölçüm: v51/t/ray_olc.py). mray: ray modelin kendi parçasıdır, ayrıca ray çizilmez
  M416: { y: .1024, z0: -.092, z1: .204, yb: .095, zc: .032, sabit: 1, mray: 1, goz: [.1270, -.118, .1270, .245, .20], kat: [[[-.152, .1062], [-.084, .1062], [-.084, .15], [-.152, .15]], [[.196, .1062], [.28, .1062], [.28, .15], [.196, .15]]], kapak: [[-.146, -.092, .1010, .1090, .0095], [.204, .262, .1010, .1090, .0095]] },
  M16: { y: .1345, z0: -.192, z1: -.074, yb: .124, zc: -.130, gb: .0096, goz: [.1385, -.205, .1300, .300, .22] }, // taşıma kolunun üstüne ray ayağı
  AKM: { y: .1228, z0: -.180, z1: .012, yb: .115, zc: -.082, sabit: 1, mray: 1, goz: [.1290, .035, .1265, .400, .27] },
  M249: { y: .0896, z0: -.165, z1: .046, yb: .080, zc: -.066, sabit: 1, mray: 1, goz: [.0975, -.200, .1100, .380, .20], kat: [[[.047, .1000], [.092, .1000], [.120, .0780], [.215, .0780], [.215, .16], [.047, .16]]], kapak: [[.075, .185, .0700, .0815, .0100]] }, // dürbün takılınca taşıma kolu yatar
  Uzi: { y: .1129, z0: -.096, z1: .086, yb: .105, zc: -.012, sabit: 1, mray: 1, goz: [.1180, -.125, .1180, .100, .26] },
  UMP: { y: .1317, z0: -.028, z1: .128, yb: .122, zc: .052, sabit: 1, mray: 1, goz: [.1400, -.055, .1420, .285, .24] },
  Kar98: { y: .0827, z0: -.026, z1: .156, yb: .075, zc: .046, sabit: 1, mray: 1, goz: [.0915, -.010, .0905, .530, .30] },
  M24: { y: .0905, z0: -.168, z1: .046, yb: .068, zc: -.062, gb: .0074, goz: [.0850, -.040, .0835, .505, .30] }, // modelde ray yok: gövdeye oturan tek parça dürbün ayağı
  R870: { y: .1055, z0: -.188, z1: -.052, yb: .092, zc: -.120, goz: [.1035, -.05, .0985, .557, .27] },
  M1911: { y: .1680, z0: -.052, z1: .074, yb: .156, zc: .012, goz: [.1672, -.065, .1662, .106, .30] },
  AUG: { y: .1141, z0: .014, z1: .196, yb: .105, zc: .086, sabit: 1, mray: 1, goz: [.1370, -.025, .1370, .220, .22], kat: [[[-.060, .1168], [.012, .1168], [.012, .155], [-.060, .155]], [[.192, .1168], [.252, .1168], [.252, .155], [.192, .155]]], kapak: [[-.054, -.006, .1120, .1195, .0090], [.198, .243, .1120, .1195, .0090]] },
  Groza: { y: .1784, z0: .068, z1: .182, yb: .168, zc: .106, sabit: 1, mray: 1, goz: [.1830, -.015, .1830, .190, .22] },
  AWM: { y: .1078, z0: -.285, z1: -.045, yb: .095, zc: -.165, sabit: 1, goz: [.1280, -.260, .1260, -.050, .12] } };
// Dürbünler: h = optik eksenin raydan yüksekliği, a/b = arka göz ve ön mercek düzlemi (z), r = arka göz yarıçapı, cam = oyunda çizilen cam [z, r] ya da holo penceresi [z, y0, y1, yarı en, eğim]
// yz: yan nişangâhın bu dürbünle birlikte oturduğu yer (dürbüne göre z). d = nişandayken gözden arka göze uzaklık
export const DURBUN = {
  kirmizi: { h: .0382, a: .0328, b: .0409, r: .0125, d: .158, yz: -.058 }, holo: { h: .0465, a: -.022, b: .022, r: .0150, d: .125, yz: -.046 },
  x2: { h: .0280, a: -.0562, b: .0562, r: .0142, d: .055, yz: .052 }, x3: { h: .0295, a: -.0684, b: .0684, r: .0140, d: .055, yz: .055 }, x4: { h: .0300, a: -.0816, b: .0801, r: .0160, d: .06, yz: .046 },
  x6: { h: .0340, a: -.1119, b: .1129, r: .0215, d: .07, yz: .060 }, x8: { h: .0410, a: -.135, b: .135, r: .0245, d: .08, yz: .040 }, yan: { h: .066, a: -.0230, b: .0230, r: .0118, d: .085, egik: Math.PI / 4 } };

// SON CEPHE – dürbün bağlantı tablosu. Ölçüler silah uzayında, metre: +Z namlu, +Y yukarı, +X taşıyanın solu (yüzey ölçümü: v29/arac_durbun/profil.mjs).
// y: ray üstü · z0,z1: rayın boyu · yb: ray parçasının gömüldüğü alt sınır · zc: dürbünün oturduğu orta nokta
// goz: [gez y, gez z, arpacık y, arpacık z, gözden geze uzaklık] = dürbünsüz nişan hattı
// sil: modele gömülü dürbünün yan görünüşteki çokgeni ([z, y]); model dosyası değişmez, üçgenler yüklenirken ayrılır, yeri rayla kapanır
// gb: rayın altındaki dolgunun yarı eni · yanR: kendi dürbünü takılıyken yan nişangâhın kısa rayı
// kat: dürbün takılınca katlanan kendi nişangâhı · kapak: katlanmış hâli [z0, z1, y0, y1, yarı en] · oz: silahın kendi dürbünü (ayrı parça)
export const RAY = {
  M416: { y: .2890, z0: -.066, z1: .108, yb: .262, zc: .046, gb: .0150, sabit: 1, goz: [.3275, -.105, .3240, .285, .20], sil: [[-.037, .2875], [.09, .2875], [.09, .37], [-.037, .37]], kat: [[[-.119, .3005], [-.068, .3005], [-.068, .36], [-.119, .36]], [[.262, .2915], [.31, .2915], [.31, .34], [.262, .34]]], kapak: [[-.117, -.072, .2960, .3035, .0095], [.265, .306, .2860, .2945, .0095]] },
  M16: { y: .1290, z0: -.158, z1: .062, yb: .112, zc: -.045, gb: .0140, sabit: 1, goz: [.1395, .092, .1372, .471, .30], sil: [[-.156, .1285], [.0585, .1285], [.0585, .22], [-.156, .22]] },
  AKM: { y: .2445, z0: -.166, z1: .010, yb: .221, zc: -.078, goz: [.2530, .025, .2512, .395, .27] },
  KSR29: { y: .0915, z0: -.136, z1: .048, yb: .068, zc: -.042, oz: /_2$/, ozH: .139, ozZ: -.325, goz: [.139, -.325, .139, .04, .07], yanR: { y: .0850, z0: .052, z1: .098, yb: .068, zc: .075 } },
  R870: { y: .1055, z0: -.188, z1: -.052, yb: .092, zc: -.120, goz: [.1035, -.05, .0985, .557, .27] },
  M60: { y: .3235, z0: -.235, z1: -.098, yb: .309, zc: -.166, goz: [.3350, -.069, .3325, .460, .24], kat: [[[-.086, .3112], [-.052, .3112], [-.052, .37], [-.086, .37]]], kapak: [[-.084, -.056, .3085, .3135, .008]] },
  M1911: { y: .1680, z0: -.052, z1: .074, yb: .156, zc: .012, goz: [.1672, -.065, .1662, .106, .30] },
  VZ61: { y: .0945, z0: -.078, z1: .048, yb: .078, zc: -.015, goz: [.0932, -.092, .0905, .068, .26] },
  // yardım sandığından çıkanlar: rayları modelin kendisinde (sabit), ayrıca ray parçası çizilmez
  AUG: { y: .1082, z0: -.121, z1: .125, yb: .095, zc: .002, sabit: 1, goz: [.1280, -.110, .1260, .110, .22] },
  Groza: { y: .1422, z0: -.100, z1: .112, yb: .130, zc: .008, sabit: 1, goz: [.1620, -.090, .1600, .100, .22] },
  AWM: { y: .1078, z0: -.285, z1: -.045, yb: .095, zc: -.165, sabit: 1, goz: [.1280, -.260, .1260, -.050, .12] } };
// Dürbünler: h = optik eksenin raydan yüksekliği, a/b = arka göz ve ön mercek düzlemi (z), r = arka göz yarıçapı, cam = oyunda çizilen cam [z, r] ya da holo penceresi [z, y0, y1, yarı en, eğim]
// yz: yan nişangâhın bu dürbünle birlikte oturduğu yer (dürbüne göre z). d = nişandayken gözden arka göze uzaklık
export const DURBUN = {
  kirmizi: { h: .0382, a: .0328, b: .0409, r: .0125, d: .158, yz: -.058 }, holo: { h: .0465, a: -.022, b: .022, r: .0150, d: .125, yz: -.046 },
  x2: { h: .0280, a: -.0562, b: .0562, r: .0142, d: .055, yz: .052 }, x3: { h: .0295, a: -.0684, b: .0684, r: .0140, d: .055, yz: .055 }, x4: { h: .0300, a: -.0816, b: .0801, r: .0160, d: .06, yz: .046 },
  x6: { h: .0340, a: -.1119, b: .1129, r: .0215, d: .07, yz: .060 }, x8: { h: .0410, a: -.135, b: .135, r: .0245, d: .08, yz: .040 }, yan: { h: .066, a: -.0230, b: .0230, r: .0118, d: .085, egik: Math.PI / 4 } };

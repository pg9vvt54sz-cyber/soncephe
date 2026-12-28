// SON CEPHE – silah listesi ve değerleri (sürüm 50). Hasar, atış hızı ve menzil sunucudaki mac.js SIL ile aynıdır (v51/t/deger.mjs karşılaştırır).
// dmg: gövde hasarı ((129) yaklaşık 0,6 katına indi: zırhsız rakip gövdeden 4-5 mermi; keskin nişancılar aynı) · bot: çevrimdışı botun oyuncuya vuruşunda eski değer · rate: iki atış arası sn · mag: şarjör · yed: ilk yedek · spread: saçılma · kick: geri tepme · reload: dolum sn · range: menzil m
// semi: yarı otomatik tabanca · tek: her dokunuşta bir atış (sürgülü ya da pompalı) · sacma: parça sayısı · snd/cesit: atış sesi ve kaç çeşidi var · uzak: uzaktan duyulan ses
export const GUNS = {
  // 5.56: az geri tepme
  M416: { dmg: 24, bot: 40, rate: 0.15, mag: 30, yed: 130, spread: .012, kick: 1, snd: 'ates_m416', ozSes: 1, cesit: 3, uzak: 'uzak_m416', range: 330, reload: 2.3 },
  M16: { dmg: 26, bot: 43, rate: 0.16, mag: 30, yed: 130, spread: .011, kick: 1.05, snd: 'ates_m16', ozSes: 1, cesit: 3, uzak: 'uzak_m416', range: 370, reload: 2.3 },
  AUG: { dmg: 25, bot: 42, rate: 0.148, mag: 30, yed: 130, spread: .0095, kick: .92, snd: 'ates_aug', ozSes: 1, cesit: 3, uzak: 'uzak_m416', range: 340, reload: 2.4 },
  M249: { dmg: 24, bot: 41, rate: 0.132, mag: 100, yed: 130, spread: .021, kick: 1.12, snd: 'ates_m249', ozSes: 1, cesit: 3, uzak: 'uzak_m416', range: 350, reload: 5.2 }, // seri tarar, 100'lük kutu; dolumu en uzun silah
  // 7.62: sert vurur, çok teper
  AKM: { dmg: 28, bot: 47, rate: 0.175, mag: 30, yed: 130, spread: .018, kick: 1.35, snd: 'ates_akm', ozSes: 1, cesit: 3, uzak: 'uzak_akm', range: 300, reload: 2.4 },
  Groza: { dmg: 27, bot: 45, rate: 0.14, mag: 30, yed: 130, spread: .015, kick: 1.2, snd: 'ates_groza', ozSes: 1, cesit: 3, uzak: 'uzak_akm', range: 280, reload: 2.5 },
  // sürgülü keskin nişancı: her yerden iki mermi (isabet.js); tek atan yalnız AWM
  Kar98: { dmg: 84, rate: 1.25, mag: 5, yed: 40, spread: .0046, kick: 3.5, snd: 'ates_kar98', ozSes: 1, cesit: 2, uzak: 'uzak_akm', range: 420, reload: 3.4, tek: true },
  M24: { dmg: 92, rate: 1.05, mag: 5, yed: 40, spread: .0040, kick: 3.3, snd: 'ates_m24', ozSes: 1, cesit: 2, uzak: 'uzak_akm', range: 460, reload: 3.0, tek: true },
  AWM: { dmg: 125, rate: 1.4, mag: 5, yed: 20, spread: .0035, kick: 3.9, snd: 'ates_awm', ozSes: 1, cesit: 2, range: 550, reload: 3.4, tek: true }, // tek mermi; yalnız yardım sandığından
  // hafif makineli
  Uzi: { dmg: 15, bot: 25, rate: 0.105, mag: 25, yed: 130, spread: .023, kick: .7, snd: 'ates_uzi', ozSes: 1, cesit: 3, range: 110, reload: 1.7 }, // yakında en hızlısı
  UMP: { dmg: 22, bot: 36, rate: 0.16, mag: 30, yed: 130, spread: .0135, kick: .8, snd: 'ates_ump', ozSes: 1, cesit: 3, range: 180, reload: 2.1 }, // yavaş ama tok
  R870: { dmg: 11, bot: 17, rate: 0.95, mag: 5, yed: 25, spread: .055, kick: 3.6, snd: 'ates_pompali', cesit: 2, range: 55, reload: 3.4, tek: true, sacma: 8 },
  M1911: { dmg: 15, bot: 22, rate: .2, mag: 7, yed: 35, spread: .02, kick: 1.7, snd: 'ates_tabanca', cesit: 3, range: 90, reload: 1.8, semi: true },
  // omuzdan güdümlü füze: yalnız Çanakkale yardım sandığında; atışı ve hasarı fuzeatar52.js yürütür (sunucuda da)
  Fuzeatar: { dmg: 130, rate: .6, mag: 1, yed: 0, spread: .001, kick: 2, snd: 'fuze_atis', cesit: 1, range: 400, reload: 3.5, tek: true, fuze: 1 } };
// ağda silah numarası: sıra değişmez, yenisi sona eklenir. KSR29, M60 ve VZ61 oyundan kalktı, numaraları yer tutar
export const GUN_ID = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24', 'Fuzeatar'];
export const UZUN = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24', 'AWM', 'R870'];
// eski kayıt çevrimi: kalkan silahı seçmiş ya da taşıyan oyuncu karşılığını alır (sunucuda server.js ESKI ile aynı)
export const ESKI = { KSR29: 'M24', M60: 'M249', VZ61: 'Uzi' }, yeniAd = g => ESKI[g] || g;
export const yeniKayit = o => { const S = {}; for (const g in o || {}) if (!ESKI[g]) S[g] = o[g]; for (const g in o || {}) if (ESKI[g]) S[ESKI[g]] ??= o[g]; return S; }; // { silah: değer }: yenisi varsa o kalır
export const ALEV_BOY = { R870: 1.5, Kar98: 1.42, M24: 1.45, AWM: 1.6, M249: 1.2, AKM: 1.12, Groza: 1.1, M1911: .72, Uzi: .78, UMP: .85 }; // namlu alevi
export const KURMA_SN = { R870: .3, Kar98: .5, M24: .45, AWM: .5 }; // atıştan sonra sürgü / pompa çekilene dek (kovan o an çıkar)
export const SARJOR = { M1911: 'tabanca', Uzi: 'tabanca', Kar98: 'keskin', M24: 'keskin', AWM: 'keskin', R870: 'pompali', M249: 'makineli' }; // dolum sesi; ötekiler tüfek
export const KESKIN = ['Kar98', 'M24']; // her zaman iki mermi

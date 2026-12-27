// SON CEPHE – (110) karakter, mekanik ve animasyon ayarlarının ortak tanımı. Tarayıcı ve sunucu AYNI dosyayı okur (sunucu/sema110.mjs bunun kopyasıdır; testler eşitliği denetler).
// Yeni ayar eklemek: AYAR'a satır ekle. Ad değiştirmek: SURUM'u artır, TASI'ya { surum, ad: [eski, yeni] } yaz. Kayıtlı değer hiçbir zaman silinmez.
// Satır: anahtar: [bölüm, ad, en az, en çok, adım, fabrika değeri, birim, açıklama]. Aç/kapa: en çok = 'ac'. Seçim: en çok = [[değer, ad]…].
export const SURUM = 1;
export const TASI = [];
export const BOLUM = [['hareket', 'Hareket'], ['zipla', 'Zıplama ve tırmanma'], ['anim', 'Animasyon seçimi'], ['gecis', 'Geçişler'], ['govde', 'Gövde ve kollar'], ['silah', 'Silah tutuşu'], ['kamera', 'Kamera'], ['kontrol', 'Joystick ve hassasiyet'], ['hiz', 'Animasyon hızları']];
const E = 'eski', Y = 'yeni', Q = 'q', AD = { eski: 'Önceki kayıt (yedek)', yeni: 'Yeni kayıt', q: 'Quaternius' }, sec = (...a) => a.map(k => [k, AD[k]]);
export const AYAR = {
  // ---- hareket (herkes için oyun kuralı)
  yuru: ['hareket', 'Yürüme hızı', 1, 2.6, .05, 1.7, 'm/sn'],
  kosuS: ['hareket', 'Koşma hızı, silah elde', 3, 6.5, .05, 4.94, 'm/sn'],
  kosuB: ['hareket', 'Koşma hızı, silahsız', 3, 7, .05, 5.74, 'm/sn'],
  kosuA: ['hareket', 'Ateş ederken en yüksek hız', 1.5, 6, .05, 4.16, 'm/sn'],
  kosuN: ['hareket', 'Nişan alırken en yüksek hız', 1, 4, .05, 2.2, 'm/sn'],
  deparS: ['hareket', 'Hızlı depar, silah elde', 14, 29, .5, 22, 'km/sa'],
  deparB: ['hareket', 'Hızlı depar, silahsız', 14, 29, .5, 23, 'km/sa'],
  yIleri: ['hareket', 'İleri hız çarpanı', .4, 1.1, .01, 1, '×'],
  yGeri: ['hareket', 'Geri hız çarpanı', .4, 1.1, .01, 1, '×'],
  ySol: ['hareket', 'Sola hız çarpanı', .4, 1.1, .01, 1, '×'],
  ySag: ['hareket', 'Sağa hız çarpanı', .4, 1.1, .01, 1, '×'],
  yCapIleri: ['hareket', 'İleri çapraz hız çarpanı', .4, 1.1, .01, 1, '×'],
  yCapGeri: ['hareket', 'Geri çapraz hız çarpanı', .4, 1.1, .01, 1, '×'],
  comelHiz: ['hareket', 'Eğilerek gidiş hızı', .3, 1.1, .01, 1, '×', 'Ayakta koşma hızına göre'],
  comelN: ['hareket', 'Eğilip nişan alırken en yüksek hız', 1, 4, .05, 2.4, 'm/sn'],
  surun: ['hareket', 'Normal sürünme hızı', .4, 2, .05, 1, 'm/sn'],
  surunK: ['hareket', 'Hızlı sürünme çarpanı', 1, 2.5, .05, 1.6, '×', 'Yatarken KOŞ açıkken'],
  hizlan: ['hareket', 'Hızlanma', 3, 40, .5, 18, '', 'Büyük değer: istenen hıza daha çabuk çıkar'],
  dur: ['hareket', 'Yavaşlama', 3, 40, .5, 14, '', 'Büyük değer: daha çabuk durur'],
  don: ['hareket', 'Yöne dönüş yumuşaklığı', 6, 60, 1, 28, '', 'Büyük değer: yeni yöne daha çabuk döner'],
  enDon: ['hareket', 'En yüksek yön dönüşü', 6, 60, 1, 34, 'rad/sn'],
  govDon: ['hareket', 'Gövdenin gidilen yöne dönüşü', 4, 30, .5, 16, '', 'Karakterin dönüş hızı'],
  // ---- zıplama, iniş, tırmanma
  ziplaY: ['zipla', 'Zıplama yüksekliği', .4, 1.6, .01, .9657, 'm'],
  yercek: ['zipla', 'Yer çekimi', 9, 22, .1, 14, 'm/sn²'],
  inisK: ['zipla', 'Koşarken inişte kalan hız', .4, 1, .01, .82, '×'],
  tirMes: ['zipla', 'Engel algılama mesafesi', .4, 1.4, .01, .72, 'm', 'Dururken. Koşarken hıza göre uzar'],
  tirPay: ['zipla', 'Hıza göre algılama payı', 0, .2, .005, .11, 'm'],
  tirAz: ['zipla', 'En alçak engel', .35, .9, .01, .5, 'm'],
  tirCok: ['zipla', 'En yüksek engel', 1.2, 2.6, .05, 2.3, 'm'],
  tirHiz: ['zipla', 'Tırmanma ve atlama hızı', .6, 1.6, .01, 1, '×'],
  // ---- hangi kayıt oynasın
  sYuruS: ['anim', 'Yürüme, silahlı', 0, sec(E, Y, Q), 0, E], sYuruB: ['anim', 'Yürüme, silahsız', 0, sec(E, Q), 0, E],
  sKosS: ['anim', 'Koşma, silahlı', 0, sec(E, Y, Q), 0, E], sKosB: ['anim', 'Koşma, silahsız', 0, sec(E, Q), 0, E],
  sDeparS: ['anim', 'Depar, silahlı', 0, sec(E, Q), 0, E], sDeparB: ['anim', 'Depar, silahsız', 0, sec(E, Q), 0, E],
  sComelS: ['anim', 'Eğilerek gidiş, silahlı', 0, sec(E, Y), 0, Y], sComelB: ['anim', 'Eğilerek gidiş, silahsız', 0, sec(E, Y), 0, Y],
  sZiplaS: ['anim', 'Zıplama ve iniş, silahlı', 0, sec(E, Y), 0, Y], sZiplaB: ['anim', 'Zıplama ve iniş, silahsız', 0, sec(E, Y), 0, E],
  // ---- geçiş süreleri
  gYuru: ['gecis', 'Durma, yürüme ve koşma arası', .04, .6, .01, .18, 'sn'],
  gYon: ['gecis', 'Yön değiştirme', .04, .6, .01, .26, 'sn'],
  gComel: ['gecis', 'Ayakta ve eğilme arası', .06, .8, .01, .26, 'sn'],
  gYat: ['gecis', 'Yatma ve kalkma', .1, 1, .01, .42, 'sn'],
  gZipla: ['gecis', 'Zıplamaya giriş', .02, .4, .01, .07, 'sn'],
  gInis: ['gecis', 'İnişe giriş', .02, .4, .01, .06, 'sn'],
  // ---- gövde
  ustSabit: ['govde', 'Üst gövde sabitliği, silahlı', 0, 1, .01, 1, '', '1: silahlı giderken gövde hiç sallanmaz. 0: kayıttaki gibi'],
  altSabit: ['govde', 'Kalça sabitliği', 0, 1, .01, 1, '', '1: kalça inip kalkmaz. 0: kayıttaki gibi'],
  sallan: ['govde', 'Omuz ve gövde sallanması', 0, 2, .01, 1, '×'],
  yanEn: ['govde', 'En çok yana yatma', 0, .3, .005, .05, 'rad'],
  egDur: ['govde', 'Öne eğim, dururken silahlı', -.1, .6, .01, .19, 'rad'],
  egYuru: ['govde', 'Öne eğim, yürürken silahlı', -.1, .6, .01, .22, 'rad'],
  egKos: ['govde', 'Öne eğim, koşarken silahlı', -.1, .8, .01, .29, 'rad'],
  egBos: ['govde', 'Öne eğim, silahsız koşarken', -.1, .8, .01, .24, 'rad'],
  egComel: ['govde', 'Öne eğim, eğilirken', .2, .9, .01, .6, 'rad'],
  yanAci: ['govde', 'Yan giderken gövde dönüşü', 0, 1.2, .01, .16, 'rad'],
  depAci: ['govde', 'Deparda gövde dönüşü', 0, 1.4, .01, .8, 'rad'],
  yatAci: ['govde', 'Sürünürken gövde dönüşü', 0, 1.4, .01, 1.05, 'rad'],
  belX: ['govde', 'Bel öne/arkaya', -25, 25, .5, 0, '°'], belY: ['govde', 'Bel sağa/sola dönüş', -25, 25, .5, 0, '°'],
  gogX: ['govde', 'Göğüs öne/arkaya', -25, 25, .5, 0, '°'], gogY: ['govde', 'Göğüs sağa/sola dönüş', -25, 25, .5, 0, '°'],
  basX: ['govde', 'Baş yukarı/aşağı', -30, 30, .5, 0, '°'], basY: ['govde', 'Baş sağa/sola', -30, 30, .5, 0, '°'],
  omuzZ: ['govde', 'Omuz yüksekliği', -15, 15, .5, 0, '°'],
  kolZ: ['govde', 'Kol açıklığı, silahsız', -30, 30, .5, 0, '°'], kolX: ['govde', 'Kol öne/arkaya, silahsız', -30, 30, .5, 0, '°'],
  dirX: ['govde', 'Dirsek bükümü, silahsız', -30, 30, .5, 0, '°'], elY: ['govde', 'El dönüşü, silahsız', -40, 40, .5, 0, '°'],
  ayakKil: ['govde', 'Ayak kilidi (ayak IK)', 0, 'ac', 0, 1, '', 'Basan ayak yerde kaymaz'],
  ayakYer: ['govde', 'Basamağa ve yokuşa basma (ayak IK)', 0, 'ac', 0, 1],
  // ---- silah
  siX: ['silah', 'Taşırken sağa/sola', -12, 12, .1, 0, 'cm', 'Eller silahı izler'], siY: ['silah', 'Taşırken yukarı/aşağı', -12, 12, .1, 0, 'cm'], siZ: ['silah', 'Taşırken ileri/geri', -12, 12, .1, 0, 'cm', 'Az oynar: geride gövde, ileride sol kolun boyu sınırlar'],
  siA: ['silah', 'Taşırken namlu yukarı/aşağı', -30, 30, .5, 0, '°'], siB: ['silah', 'Taşırken namlu sağa/sola', -30, 30, .5, 0, '°'], siC: ['silah', 'Taşırken yana yatıklık', -30, 30, .5, 0, '°'],
  niX: ['silah', 'Nişanda sağa/sola', -6, 6, .1, 0, 'cm'], niY: ['silah', 'Nişanda yukarı/aşağı', -6, 6, .1, 0, 'cm'], niZ: ['silah', 'Nişanda ileri/geri', -6, 6, .1, 0, 'cm', 'Az oynar: geride gövde, ileride sol kolun boyu sınırlar'], niC: ['silah', 'Nişanda yana yatıklık', -20, 20, .5, 0, '°'],
  nisGir: ['silah', 'Nişana kalkma hızı', 4, 40, .5, 14, ''], nisCik: ['silah', 'Nişandan inme hızı', 3, 40, .5, 9, ''],
  silSn: ['silah', 'Silah değiştirme animasyonu', .12, .7, .01, .28, 'sn', 'Eski silah sırta gider, yenisi aynı sürede gelir'],
  sarK: ['silah', 'Şarjör animasyonunun hızı', 1, 1.6, .01, 1, '×', 'Yalnız görüntü. Dolum süresi silahın kendi kuralıdır'],
  // ---- kamera
  kaUz: ['kamera', 'Kamera uzaklığı', 1.6, 4.5, .05, 2.6, 'm'], kaYuk: ['kamera', 'Kamera yüksekliği', -.2, .9, .01, .25, 'm'], kaOmuz: ['kamera', 'Omuz mesafesi', 0, 1.1, .01, .53, 'm'],
  kaFov: ['kamera', 'Görüş açısı', 70, 95, 1, 80, '°'], kaFovH: ['kamera', 'Dürbün ve görüş açısı geçiş hızı', 4, 30, .5, 14, ''], kaGoz: ['kamera', 'Duruş değişince kamera hızı', 3, 25, .5, 9, ''],
  kaSars: ['kamera', 'Koşarken kamera sallanması', 0, 2, .05, 1, '×'],
  // ---- kontrol
  joyOlu: ['kontrol', 'Joystick ölü bölgesi', .04, .3, .01, .08, ''], joyYuru: ['kontrol', 'Koşmanın başladığı itiş', .2, .7, .01, .45, ''], joyKos: ['kontrol', 'Tam koşunun başladığı itiş', .35, 1, .01, .62, ''],
  joyDuy: ['kontrol', 'Joystick hassasiyeti', .5, 2, .05, 1, '×', 'Büyük değer: az itişte daha çok hız'],
  baDuy: ['kontrol', 'Kamera dönüş hassasiyeti', .4, 2, .05, 1, '×'], niDuy: ['kontrol', 'Nişan hassasiyeti', .4, 2, .05, 1, '×'],
  baYum: ['kontrol', 'Bakış yumuşatma', 8, 90, 1, 28, '', 'Büyük değer: parmağı daha çabuk izler'], baYumN: ['kontrol', 'Nişanda bakış yumuşatma', 15, 120, 1, 60, ''],
};
// Ali'nin oynattığı bütün kayıtlar: [ad, görünen ad]. Her birinin hızı ayrı ayarlanır (anahtar: 'h.' + ad)
const YN = { F: 'ileri', FL: 'ileri sol', L: 'sola', BL: 'geri sol', B: 'geri', BR: 'geri sağ', R: 'sağa', FR: 'ileri sağ' }, S8 = Object.keys(YN), S5 = ['F', 'FL', 'L', 'R', 'FR'];
const yon = (a, b, s, ek = '') => s.map(y => [`Ali_${a}_${y}${ek}`, `${b} ${YN[y]}${ek === '2' ? ' (yeni)' : ek === '3' ? ' (Quaternius)' : ek === '4' ? ' (yeni, silahsız)' : ''}`]);
export const KLIPLER = [['Ali_Bekle', 'Durma, silahsız'], ['Ali_SBekle', 'Durma, silahlı'], ['Ali_Crouch_Idle', 'Eğilip durma, silahsız'], ['Ali_Crouch_IdleS', 'Eğilip durma, silahlı'], ['Ali_Prone_Idle', 'Yatma'], ['Ali_Prone_Crawl_F', 'Sürünme'],
  ...yon('Yuru', 'Yürüme', S8), ...yon('Kos', 'Koşma', S8), ...yon('Depar', 'Depar', S5), ...yon('Crouch_Walk', 'Eğilerek', S8),
  ...yon('Yuru', 'Yürüme', S8, '2'), ...yon('Kos', 'Koşma', S8, '2'), ...yon('Crouch_Walk', 'Eğilerek', S8, '2'), ...yon('Crouch_Walk', 'Eğilerek', S8, '4'),
  ...yon('Yuru', 'Yürüme', S5, '3'), ...yon('Kos', 'Koşma', S5, '3'), ...yon('Depar', 'Depar', S5, '3'),
  ['Ali_Zipla', 'Zıplama'], ['Ali_Inis', 'İniş'], ['Ali_KosZipla', 'Koşarken zıplama'], ['Ali_KosInis', 'Koşarken iniş'], ['Ali_Zipla2', 'Zıplama (yeni)'], ['Ali_Inis2', 'İniş (yeni)'], ['Ali_KosZipla2', 'Koşarken zıplama (yeni)'], ['Ali_KosInis2', 'Koşarken iniş (yeni)'],
  ['Ali_Dus', 'Düşme'], ['Ali_Yuvarlan', 'Yuvarlanma'], ['Ali_Atla', 'Engelden atlama'], ['Ali_Cik', 'Üstüne çıkma'], ['Ali_Tirman', 'Duvara tırmanma']];
for (const [k, ad] of KLIPLER) AYAR['h.' + k] = ['hiz', ad, .4, 2, .01, 1, '×'];
export const FABRIKA = Object.freeze(Object.fromEntries(Object.entries(AYAR).map(([k, a]) => [k, a[5]])));
// tek değer: geçerliyse düzeltilmiş hali, değilse undefined
export function gecer(k, v) { const a = Object.hasOwn(AYAR, k) ? AYAR[k] : null; if (!a) return undefined; if (Array.isArray(a[3])) return a[3].some(x => x[0] === v) ? v : undefined; if (a[3] === 'ac') return v === 1 || v === true ? 1 : v === 0 || v === false ? 0 : undefined; return typeof v === 'number' && Number.isFinite(v) ? Math.round(Math.min(a[3], Math.max(a[2], v)) * 1e4) / 1e4 : undefined; }
// Kayıt → { d: bugünkü anahtarlar, eski: bu sürümün tanımadığı ya da okuyamadığı değerler (silinmez, saklanır) }
export function tasi(ham, surum = SURUM) { const o = { ...(ham && typeof ham === 'object' && !Array.isArray(ham) ? ham : {}) }, d = {}, eski = {}; for (const t of TASI) if (surum < t.surum && Object.hasOwn(o, t.ad[0])) { if (!Object.hasOwn(o, t.ad[1])) o[t.ad[1]] = t.cevir ? t.cevir(o[t.ad[0]]) : o[t.ad[0]]; delete o[t.ad[0]]; } for (const k of Object.keys(o)) { const v = gecer(k, o[k]); if (v === undefined) eski[k] = o[k]; else d[k] = v; } if (d.joyKos !== undefined && d.joyYuru !== undefined && d.joyKos < d.joyYuru + .05) d.joyKos = Math.min(1, Math.round((d.joyYuru + .05) * 1e4) / 1e4); return { d, eski }; }

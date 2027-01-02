// SON CEPHE – tarayıcı sürümü (three.js). Unity projesindeki modeller, animasyonlar ve seslerle.
import { rpModelKur } from './rpmodel.js'; import { rpAracYukle } from './rparac.js'; import { rpTemizle, ayiMi } from './rpesya.js';
import { oluKemik } from './kemik.js';
import { bayrak, ulDuz } from './bayrak.js';
import * as THREE from './lib/three.module.js';
import { aracKur, ARACLAR } from './arac.js';
import { GLTFLoader } from './lib/x/loaders/GLTFLoader.js';
import * as SkeletonUtils from './lib/x/utils/SkeletonUtils.js';
import { RoomEnvironment } from './lib/x/environments/RoomEnvironment.js';
import { mergeGeometries } from './lib/x/utils/BufferGeometryUtils.js';
import { haritaKur } from './harita.js';
import { KARLAR, benimKar, karTemiz, sivilMi, kendiMi, inceMi, fotoTemiz } from './karakterler.js';
import { macGanimet, botDurbun, CNK_SILAH } from './ganimet.js'; import * as DR from './durbun.js'; import { otoAlinir, mermiKirp, mermiDolu, elleDolu, otoYuk, TAVAN, donat, secmeKur } from './otoal.js'; import { dusmanKur } from './dusman.js'; import { durbunCantaKur, durbunMu } from './durbuncanta.js'; import { optikKur, DEGISKEN } from './optik.js';
import { buildHouse, makeMaterials, temizMalzeme } from './evler.js';
import * as KV from './kavrama.js';
import * as KD from './kademe.js';
import * as DS from './desen.js';
import * as BV from './bicakvur.js';
import * as YM from './yumruk.js'; import * as BMB from './bombaat.js';
import { kaydirilan } from './kaydir.js';
import { efekt50Kur } from './efekt50.js'; import { kutuYap } from './kutu50.js'; import { bicakModel } from './bicak.js'; import { ARAC_YUK } from './arac.js';
import { eldivenGiy } from './eldiven.js';
import { seritKur } from './serit.js'; import { kelebekKur } from './kelebek.js'; import { emojiKur } from './rpsus.js';
import { bolgeCizKur } from './bolgeciz.js';
import { pusulaKur } from './pusula.js';
import { tuslarKur } from './tuslar.js';
import { elDurbunKur } from './eldurbun.js';
import { depoKur } from './depo.js';
import { pencereKur } from './pencere.js';
import { surumKur } from './surum.js';
import { BOYUT, DIGER } from './boyut.js';
import { egitimKur } from './egitimui.js';
import { SEHIR, HARITALAR, haritaAc, haritaTemiz, haritaSecili, haritaBilgi, modelBirak } from './haritalar.js';
import { InisOlcum, Isi, Kalite, Tempo, lobiHizi, mesafeOrani, oranSiniri } from './kalite.js'; import { olcumKur } from './olcum.js'; import { onHazir98 } from './akici98.js'; import { AL as AL129 } from './aliEk.js'; import { BOY98, al98, dusKare98, dusOnce98, yerVar98 } from './eksik98.js';
import { savasFps, DUZEY, OTO, ULTRA, FPS, eskiDuzey, yakinFps, duzeyTemiz, cihazDuzey, cihazBilgi, enYuksekFps, duzeySinir, KareSinir, HzOlcer } from './duzey.js';
import { KITLER } from './kitveri.js';
import { dokuYukle, dokuBirak, IMG as DOKU_IMG } from './doku.js'; import { kapiKur } from './kapi50.js'; import { camKur } from './cam89.js'; import { CEK } from './kapicek50.js'; import { evTarif } from './arazi.js';
import { EK, ekranOlc, nok, kutu } from './yatay.js'; import { yerKur } from './yer60.js'; import { kenarKur } from './kenar.js';
import { yerdeKur } from './yerde.js';
import { Jiroskop } from './jiroskop.js';
import { GUNS, GUN_ID, UZUN, ALEV_BOY, KURMA_SN, SARJOR, yeniAd } from './silahlar.js'; import { uzuvKur } from './uzuv.js'; import { govdeIsin, keskinHasar, yaraliHasar, yavaslat } from './isabet.js';
import { tepmeKur, itme } from './tepme56.js';
import { sirtCantasi, fisekYigini, sargiBezi } from './esya3d.js';
import { IYI, TASI, ESYA, EK_YUVA, YUVALAR, CAP, KAPASITE, silahDegeri, yuk, sigar, ekModel, cantaKur, mermiEkle, mermiKur, mermiRenk, mermiImg, zirhYuzde } from './canta.js';
import { Sandiklar, botIcerik, oyuncuIcerik, paketle, paketAc } from './sandik.js'; import { can55Kur } from './can55.js'; import { kale56Kur, KL56 } from './kale56ui.js'; /* karargâh */ import { uni55, uniKur, uniYukle, uniBasla, uniBitir, uniBot, uniDus, kask55, uniDurum, heykelHazirla, heykelGiy, uniYenile } from './uniforma55.js'; import { zaferKur } from './zafer55.js'; import { sonucKur } from './sonuc57.js';
import { ISK, golgeKur } from './golge.js'; import { nesneLod, golgeGeo } from './hafif50.js'; import { kopekLod } from './kopek51.js';
import { dokunKur } from './dokunma.js'; import { surukle } from './surukle.js'; import { gozBakKur } from './gozbak.js'; import { enerjiKur, enAdim, enHiz } from './enerji.js'; import { tirmanKur } from './tirman.js'; import { pencereKlip } from './tirmanklip.js'; import { yereYat, yatBirak, yatar100 } from './yatis100.js'; // bayılan ve yatan kişi zemine uyar
import { ayPano, genelHtml, genelBagla, ustSekme, bellekHtml, sesHtml, sesBagla } from './genel118.js'; // (118) Genel ayar sayfası
import { butonKodu, butonOku, hassasKodu, hassasOku, kodBagla, kodKutu } from './kod118.js'; // (118) paylaşım kodları
import { joystikMotoru } from './joystik100.js'; // 8 yönlü joystik motoru
import { klip51Kur, AG51, ESKI51, TEK51, HIZ51, ol, hitYon, pozGecis, pozGeri, pozUygula, suOtur, suAra, cesetKur, fppIncele } from './anim51.js'; // yeni hareketler: ölüm yönleri, dalış, kenara tutunma, kask, silah inceleme
import { a62Kur, sec62 } from './anim62.js'; import { inceEgri } from './aliIncele.js'; import { sadeKur, sadePoz, sadeSilah } from './aliSade.js'; import { vurul } from './aliUst.js'; import { yerdelik } from './aliYat.js'; import { ali103Kur } from './ali103.js'; import { tirPlan, tirAn } from './aliTir.js'; import { cubuk104Kur } from './cubuk104.js'; import { kamera105 } from './kamera105.js';
import { yuzKur, yuzUzak, yuzBitti } from './aliYuz.js'; import { havaSur } from './havaSur.js'; import { hareketKur, EVRE, ivmeEgim, havaDurum, havaUzak, havaPoz, havaBitti, ruzgarKur, deparKam } from './hareket.js';
import { sivilVar, EQ0, KATALOG, giydir, kemikSakla, kodla, coz } from './kiyafet.js';
import { sivilKur, sivilDurum } from './sivil61.js';
import { kostumKur, kostumGiy, kostumMu, kostumTemizle, kostumKare } from './kostum50.js';
import { fcantaKur, fcantaMi, fcantaTemizle } from './firavuncanta.js';
import { Parasut } from './parasut.js';
import { sisKur, sisModel, SIS, bulut as sisBulut } from './sis.js';
import { dropKur } from './drop.js';
import { kirmiziKur } from './kirmizi.js'; import { hucumKur } from './hucum52.js'; import { havanKur } from './havan56.js'; import { obusKur } from './obus56.js'; import { gemiKur, gemiIsin, gemiIt, GEMIB } from './gemi1915.js'; import { roketKur } from './roket1915.js'; /* 1915: savaş gemileri, tünel ağzı roketatarları */ import { fuzeKur, agAd, yerelAd } from './fuzeatar52.js'; import { kamoGiy, kamoModel, kamoNo } from './kamo52.js';
import { aracSecKur } from './aracsec.js'; import { yonetimKur } from './yonetim.js'; import { bildirKur } from './bildir.js'; import { sansKur } from './sans.js'; import { ucKur } from './uc.js'; import { rpKur } from './rpui.js'; import { etkKur } from './etkinlik.js';
import { oyunYazKur } from './oyunyaz.js';
import { takipKur } from './takip.js';
import { dansOlay, DANS_AD } from './aliDans.js'; import { merdiven56Kur } from './merdiven56.js'; import { merdiven95Kur } from './merdiven95.js'; import { dalisKur } from './dalis97.js'; /* suya dalma */ /* duvar merdivenleri */ /* merdivende düşmeme */ import { savas55Kur, SV, MERDIVEN, merdivenHiz } from './savas55.js'; /* Çanakkale'de asker gibi hareket */ import { sosyalKur } from './sosyal.js'; import { sosyalKur as klipEk } from './sosyalklip.js'; import { jestKur, selamKlip, icecek, firavunKlip } from './jest.js'; import { zeminKur } from './salin.js'; import { fatihGirKur } from './fatihgir.js';
import { lobiAdKur, takimMik, otoHtml } from './lobiad.js'; import { lobi152Kur, olcu } from './lobi152.js';
import { macKur } from './mac.js';
import { arenaKur } from './arenaui.js'; import { kitVer } from './malzeme52.js'; import { ateskesKur } from './ates145.js'; import { odaKur } from './odaui.js';
import { seslerKur, sesDosya, paketBirak } from './sesler.js'; import { telsizKur } from './telsiz56.js'; import { haykirKur } from './haykir126.js'; import { siperBombaKur } from './siperbomba126.js';
import { sohbetKur } from './sohbet.js';
import { Takim, evTemiz } from './takim.js';
import { Giris, BEKLE, rota, karaRota } from './giris.js'; import { ucakUiKur, PARASUT } from './ucakui.js';
import { rotaKur } from './rota.js'; import { haritaSayfasi } from './haritasayfa.js';
import { iyiSecKur, bombaSecKur } from './iyisec.js';
import { bulanikKur } from './bulanik133.js';
import { Bellek, bellekKur, sirada, oneAl, glbAc, modelHafiflet, kirp, Bekci } from './bellek.js';
import { izinIste, izinAcik } from './izin.js';
import { golgeTuru } from './isik.js'; import { TON, kaskAyir, gozlukGuncelle, pozlama, stilAyar, stilBagla, STIL_NO, macSaat } from './gece.js';
import { modelIndir, toplam, inen } from './yukle.js';
import { modelAc, modelYol } from './ikili.js';
import { dokuKur } from './dokual56.js';
import { havuzKur } from './havuz.js'; import { atesKur } from './ates.js'; import { kovanKur } from './kovan.js'; import * as IKZ from './ikiz.js';
import { DokuAkis } from './akis.js';
import { Ara } from './ara.js';
import { incelt, KAFA } from './ince.js';
import { GOZ, boyOnce, boySon, boyu } from './boy59.js'; import { govde1Kur } from './govde1.js'; // (132) birinci şahısta karakterin kendi gövdesi
import { gorunmezAl, gorunmezVer, lodYukle, lodSec, kemikKur, kareBasi, pikselBoy, boyMesafe, lodBoy, ekranda, animAra, lodDurum, RIMZ, durbunNet } from './karlod.js';
import { gostergeKur } from './gosterge.js';
import { sayfalarKur } from './sayfalar.js';
import { salonKur } from './profilsalon.js';
import { rutbeKur } from './rutbe.js'; import { ajansKur, klanDuz } from './ajans.js';
const SILAH = KV.SILAH;

const $ = id => document.getElementById(id);
// kontrol şekli: ayardan seçilebilir; otomatikte ince imleçli (fareli) bilgisayar dokunmatik ekranlı olsa da klavye-fare sayılır
const TOUCH = (() => { let k = ''; try { k = JSON.parse(localStorage.getItem('sc_ayarlar') || '{}').kontrolT; } catch {} if (location.search.includes('telefon') || k === 'dokun') return true; if (k === 'kf' || location.search.includes('bilgisayar')) return false; return matchMedia('(pointer:coarse)').matches || ('ontouchstart' in window && !matchMedia('(pointer:fine)').matches); })();
if (TOUCH) document.body.classList.add('touch');
const TEST = location.hash.startsWith('#test'), GIRIS_VAR = location.hash !== '#test', SILAHLI = TEST && (!GIRIS_VAR || location.search.includes('silahli')); // '#test': yalnız otomatik testler (girişi atlar)
const tohumla = t => { let a = t >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let q = Math.imul(a ^ a >>> 15, 1 | a); q = q + Math.imul(q ^ q >>> 7, 61 | q) ^ q; return ((q ^ q >>> 14) >>> 0) / 4294967296; }; };
const rand = (a, b) => a + Math.random() * (b - a);
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const V3 = THREE.Vector3;

// ------------------------------------------------------------------ profil (cihazda saklanır)
const store = {
  get(k, d) { try { const v = localStorage.getItem('sc_' + k); return v ? JSON.parse(v) : d; } catch { return d; } },
  set(k, v) { try { localStorage.setItem('sc_' + k, JSON.stringify(v)); } catch {} }
};
const BEKCI = new Bekci(store);
const prof = Object.assign({ name: 'AG SOBHET', id: String(100000000 + Math.floor(Math.random() * 899999999)), level: 1, xp: 0, char: 'Can', weapon: 'M416',
  matches: 0, kills: 0, wins: 0, dmg: 0, best: 0, time: 0, history: [], qday: '', quests: {} }, store.get('profil', {}));
if (prof.name === 'Asker' && !prof.adT) prof.name = 'AG SOBHET';
function profDuzelt() { prof.char = benimKar(prof.char); if (prof.foto) prof.foto = fotoTemiz(prof.foto); prof.kp = Math.max(0, +prof.kp || 0); prof.kpEn = Math.max(prof.kp, +prof.kpEn || 0); if (!prof.sd || typeof prof.sd !== 'object') prof.sd = {}; prof.eq = { ...EQ0, ...(prof.eq || {}) }; if (!Number.isFinite(prof.deaths)) prof.deaths = Math.max(0, prof.matches - prof.wins); prof.weapon = yeniAd(prof.weapon); prof.weapon2 = yeniAd(prof.weapon2); /* kalkan silahı seçmiş oyuncu karşılığını alır */ if (!UZUN.includes(prof.weapon)) prof.weapon = 'M416'; if (!UZUN.includes(prof.weapon2) || prof.weapon2 === prof.weapon) prof.weapon2 = prof.weapon === 'AKM' ? 'M416' : 'AKM'; }
profDuzelt();
// hassasiyet yüzdeleri (tasarımdaki varsayılanlar): [dürbün modu, ateş]
const SENS_DEF = { tpp: 120, fpp: 90, tppOmuz: 120, fppOmuz: 91, demir: [70, 70], kirmizi: [70, 70], yan: [75, 75], x2: [65, 65], x3: [70, 70], x4: [72, 72], x6: [75, 75], x8: [75, 75] };
const GYRO_DEF = { tpp: 120, fpp: 120, demir: 100, kirmizi: 100, yan: 105, x2: 90, x3: 80, x4: 70, x6: 60, x8: 50 };
const SCOPES = { demir: ['Demir nişangâh', 1.2, 'DN'], kirmizi: ['Refleks nişangâh', 1.35, '1x'], yan: ['Yan nişangâh', 1.25, 'YN'], x3: ['3x dürbün', 3, '3x'], x4: ['4x dürbün', 4, '4x'], x6: ['6x dürbün', 6, '6x'], x8: ['8x dürbün', 8, '8x'], fuze: ['Füzeatar dürbünü', 3, '3x'] };
const STIL = { klasik: ['Klasik', 'none'], renkli: ['Renkli', 'saturate(1.35) contrast(1.05)'], gercekci: ['Gerçekçi', 'saturate(.88) contrast(1.12) brightness(.97)'], yumusak: ['Yumuşak', 'contrast(.9) brightness(1.06) saturate(.92)'], sinematik: ['Sinematik', 'contrast(1.15) saturate(.8) sepia(.18) brightness(.95)'] };
const GFX_DEF = { gfxS: OTO, gfxL: OTO, fpsS: 60, fpsL: 60, fpsSO: !TOUCH, fpsLO: !TOUCH, /* (142) telefonda kendiliğinden 60: 90 ve 120 kare telefonu iki kat çalıştırıp ısıtıyordu, isteyen Ayarlar'dan seçer */ fpsElle: false, /* OTO: oyuncu düzey seçmedi, telefona uygun düzey kullanılır; fps?O: ekranın en yüksek hızı */ stil: 'renkli', bright: 1.15, fovT: 80, fovF: 90, viewDist: 1.25, shadows: true, aa: true };
const _st = store.get('ayarlar', {});
const settings = Object.assign({ sesDuzey: 1, mikDuzey: 1, adimVol: 0.9, aracVol: 0.9, muzikVol: 0.5, uiVol: 0.7, hopKapali: false, kanal: 'takim', sesMod: 'surekli', mod: 'manga', doldur: true, vertMul: 1, invert: false, gyroMode: 'kapali', gyroInvX: false, gyroInvY: false, gtab: 'savas', ...GFX_DEF,
  hideHelmet: false, aimAssist: true, autoPick: true, autoHelmet: true, vibrate: true, tirman: true, otoKapi: true, gozB: true, omuzB: false, omuz: 'sag', tppUz: 1, aimMode: 'dokun', leanAds: true, duvarE: true, kurAtes: 'dokun', pomAtes: 'dokun', dikiz: true, egMod: '', egKam: true, nisKam: true, kosHas: 45, bellek: false, joyTur: 'serbest', joyOlu: .12, startCam: 'tpp', fp: 0, rotMap: false, kontrolT: 'oto', fareHiz: 1, fareHam: false, tusGoster: true, pcButon: false, tus: {},
  zoomS: { x6: 6, x8: 8 }, btnScale: 1, btnAlpha: 0.85, joySize: 1, vol: 0.8, sfxVol: 1, ambVol: 0.8, efVol: 1, aVol: true, aEf: true, aUi: true, aMz: true, aKs: true, aSilah: true, aArac: true, aAdim: true, aCevre: true, sesKal: 'yuksek', hudP: null }, _st); settings.muted = false; settings.sesDuzey = Math.min(1, settings.sesDuzey ?? 1); // hoparlör artık yalnız oyuncu seslerini kapatır
const fpsGec = e => { for (const [k, o] of [['fpsS', 'fpsSO'], ['fpsL', 'fpsLO']]) { if (!TOUCH) settings[o] = true; else if (!(e.gv === 47 && e[o] === false)) { settings[o] = false; settings[k] = 60; } } }; // (142) elle seçilmiş hız korunur, kendiliğinden en yükseğe alınmış olan 60'a iner
const gvGec = (v, gv) => { v = gv >= 35 ? duzeyTemiz(v) : gv === 28 ? eskiDuzey(v) : OTO; return !(gv >= 36) && TOUCH && v >= 4 ? OTO : v; }; // v36: telefonda HDR ve Ultra HD seçili kalmışsa bir kez uygun düzeye döner (kasma); isteyen yeniden seçer
if (_st.gv !== 48) { for (const k of ['gfxS', 'gfxL']) settings[k] = gvGec(_st[k], _st.gv); if (!(_st.gv >= 35 || _st.gv === 28)) settings.bellek = false; if (_st.gfxS === 0) settings.shadows = false; /* eski Ultra Akıcı gölgesizdi */ fpsGec(_st); settings.gv = 48; } // v48: telefonda bir kez 60'a alınır (ısınma); bilgisayarda ekranın en yükseği
for (const k of ['gfxS', 'gfxL']) settings[k] = duzeyTemiz(settings[k]); for (const k of ['fpsS', 'fpsL']) settings[k] = yakinFps(settings[k]);
settings.sx = Object.assign(JSON.parse(JSON.stringify(SENS_DEF)), _st.sx || {});
settings.gx = Object.assign({}, GYRO_DEF, _st.gx || {});
for (const k of ['sens', 'aimSens', 'fireSens', 'scope2', 'scope4', 'gyroSens', 'gyroAimSens', 'quality', 'autoGfx', 'fps', 'gpref', 'fpsMode']) delete settings[k];
if ((settings.v || 0) < 11) { settings.v = 11; settings.startCam = 'fpp'; }
if (settings.v < 19) { settings.v = 19; Object.assign(settings, GFX_DEF); settings.hudP = null; settings.hudEski = settings.hud?.L?.[settings.hud.cur] || null; delete settings.hud; } // v19: tek HUD düzeni, grafik ayarları geri geldi
if (settings.v < 21) { settings.v = 21; if (settings.hudP) settings.hudYedek = settings.hudP; settings.hudP = null; } // v21: yeni arayüz yerleşimi; eski düzen yedekte
if (!settings.rotMap158) { settings.rotMap158 = 1; settings.rotMap = false; } // (158) mini haritada kuzey hep yukarıda, ok senin baktığın yöne döner; dönen harita Ayarlar'dan yine açılır
delete settings.diff;
const stilGec = (k, g) => !STIL[k] || !g && k === 'klasik' ? 'renkli' : k; settings.stil = stilGec(_st.stil, _st.stilG); settings.stilG = 58; // eski varsayılan Klasik'ti, 56 ve 57 herkese Renkli gösterdi: elle seçilmedikçe görüntü Renkli kalır
// (99) çubuklu grafik ve kontrol ayarları kaldırıldı: herkeste aynı, en iyi değer. Eski kayıt, hesap eşlemesi ya da sıfırlama bunları değiştiremez
const PARLAK = 1.15, parlakTemiz = v => clamp(Number.isFinite(+v) && +v > 0 ? +v : PARLAK, PARLAK * .6, PARLAK * 1.8); settings.bright = parlakTemiz(settings.bright); // (159) Ayarlar › Grafikler › Parlaklık: 1,15 oyunun kendi görünümü, ekranda %100 yazar
for (const [k, v] of Object.entries({ viewDist: 1.25, fovT: 80, fovF: 90, btnScale: 1, btnAlpha: .9, joySize: 1, joyOlu: .08, kosHas: 45, /* (118) ayarlardan kalktı, hep böyle: */ shadows: true, aa: true, omuzB: false, ...(TOUCH ? { omuz: 'sag' } : {}) /* omuz düğmesi kalktı: telefonda kamera sağ omuzda */, invert: false, gyroInvX: false, gyroInvY: false })) Object.defineProperty(settings, k, { get: () => v, set() { }, enumerable: true });
var editing = false, lobby = null;
const egModGec = () => { if (!['dokun', 'tut', 'karma'].includes(settings.egMod)) settings.egMod = settings.leanAds === false ? 'dokun' : 'tut'; }; egModGec(); // (118) eğilme biçimi ayrı ayar oldu: eski seçim korunur
let gfxCtx = 'lobi'; // grafik ayarı bağlamı: 'lobi' | 'savas'
let psT = null;
const saveProf = () => { prof.sv = Date.now(); store.set('profil', prof); if (window.SC_ACCT && window.SC_NET) { clearTimeout(psT); psT = setTimeout(() => window.SC_NET.psave(hesapVeri()).catch(() => {}), 1500); } }, saveSet = () => { settings.ts = Date.now(); store.set('ayarlar', settings); if (window.SC_ACCT) saveProf(); else ayarBulut(); };
// kullanıcının bütün ayarları (hassasiyet, jiroskop, grafik, buton düzeni, ses) ve arkadaş listesi hesapla birlikte sunucuda durur
function hesapVeri() { const { bellek, gtab, ...s } = settings; return JSON.parse(JSON.stringify({ ...prof, ay: { t: settings.ts || 0, s, f: typeof FR === 'undefined' ? null : FR } })); }
const AYAR_V = JSON.parse(JSON.stringify(settings));
function ayarAl(ay) { if (!ay || typeof ay !== 'object' || !ay.s || typeof ay.s !== 'object' || !((+ay.t || 0) > (settings.ts || 0))) return false; let s = ay.s; const m = (a, b) => { for (const k in a) if (Array.isArray(a[k]) ? Array.isArray(b?.[k]) && b[k].length === a[k].length && b[k].every(Number.isFinite) : Number.isFinite(b?.[k])) a[k] = b[k]; };
  if (s.fpsElle == null && s.fpsS != null) settings.fpsElle = true;
  for (const k in AYAR_V) { if (['sx', 'gx', 'hudP', 'hudYedek', 'hudSon', 'hudOnc', 'hudSf', 'hasYedek', 'bellek', 'v', 'gv', 'ts', 'kontrolT'].includes(k)) continue; if (typeof s[k] === typeof AYAR_V[k] && (typeof s[k] !== 'number' || Number.isFinite(s[k]))) settings[k] = ['gfxS', 'gfxL'].includes(k) ? gvGec(s[k], s.gv) : ['fpsS', 'fpsL'].includes(k) ? yakinFps(s[k]) : s[k]; } if (!(s.gv >= 48)) fpsGec(s); m(settings.sx, s.sx); m(settings.gx, s.gx);
  settings.stil = stilGec(s.stil ?? settings.stil, s.stilG); settings.stilG = 58; settings.bright = parlakTemiz(settings.bright); if (s.hudYedek && typeof s.hudYedek === 'object') settings.hudYedek = s.hudYedek; if (!(s.v >= 21)) { if (s.hudP) settings.hudYedek = s.hudP; s = { ...s, hudP: null }; }
  const duz = L => { if (!L || typeof L !== 'object') return null; const o = {}; for (const id of ED_IDS) { const c = L[id], y = q => Array.isArray(q) && ['b', 's', 'o'].includes(q[0]) && Number.isFinite(q[1]); if (c && y(c.x) && y(c.y)) o[id] = { x: c.x.slice(0, 2), y: c.y.slice(0, 2), s: clamp(+c.s || 1, 0.5, 2), a: clamp(+c.a || 1, 0.15, 1), ...(c.g ? { g: 1 } : {}) }; } return Object.keys(o).length ? o : null; };
  if (s.hudP === null || typeof s.hudP === 'object') settings.hudP = duz(s.hudP); for (const k of ['hudSon', 'hudOnc']) { const L = duz(s[k]); if (L) settings[k] = L; } settings.hudSf = s.hudSf === true; if (typeof s.hasYedek === 'string' && s.hasYedek.length < 1000) settings.hasYedek = s.hasYedek; hudKurtar();
  if (s.egMod === undefined) settings.egMod = ''; egModGec(); settings.ts = +ay.t; store.set('ayarlar', settings); if (ay.f && typeof ay.f === 'object' && typeof FR !== 'undefined' && !Object.keys(FR.list).length) { for (const y of ['list', 'out', 'red', 'sil']) for (const g in ay.f[y] || {}) if (GID_RE.test(g)) FR[y][g] = { n: cleanName(ay.f[y][g]?.n) }; saveFr(); }
  try { applySettings(); applyHud(settings.hudP); } catch {} return true; }
let abT = null; // Claude içindeki oyunda ayarlar oyuncunun kendi bulut kaydına yazılır
function ayarBulut() { if (window.SC_VPS || typeof NET === 'undefined' || !NET.db || !NET.dbOk || NET.st !== 'bagli') return; clearTimeout(abT); abT = setTimeout(() => { NET.lastDb = ''; pubNow(); }, 1500); }
// sunucudaki hesap profili daha yeniyse onu kullan (uygulama silinip yeniden kurulduğunda ilerleme geri gelir)
// ad en son hangi cihazda değiştirildiyse o geçerlidir (adT). Kayıt: cihaz + sunucudaki kendi kaydın / hesabın
function adAl(n, t) { if (!Number.isFinite(t) || t <= (prof.adT || 0) || typeof n !== 'string') return false; prof.name = cleanName(n); prof.adT = t; store.set('profil', prof); try { refreshProfile(); } catch {} return true; }
function onAcct(a) { if (!a) return; if (KD.sezonKur(a.sz)) try { refreshProfile(); } catch { /* */ } window.SC_SA?.(a.sans); setTimeout(() => RPS.hesap(a.rp), 0); setTimeout(() => { kisiSon = ''; kisiYolla(); }, 0); const eskiAd = [prof.name, prof.adT || 0]; if (a.prof?.ay && ayarAl(a.prof.ay)) toast('Kayıtlı ayarların yüklendi'); if (a.prof && typeof a.prof === 'object') delete a.prof.ay; if (a.prof && typeof a.prof === 'object' && (a.prof.sv || 0) > (prof.sv || 0)) { Object.assign(prof, a.prof); if (eskiAd[1] > (a.prof.adT || 0)) { prof.name = eskiAd[0]; prof.adT = eskiAd[1]; setTimeout(saveProf, 0); } profDuzelt(); store.set('profil', prof); try { refreshProfile(); } catch {} } else { if (a.prof) adAl(a.prof.name, a.prof.adT); saveProf(); } if (a.prof) { prof.kp = +a.prof.kp || 0; prof.kpEn = Math.max(prof.kp, +a.prof.kpEn || 0); for (const k of ['kn', 'enk', 'cv', 'cr', 'hk']) if (a.prof[k] != null) prof[k] = a.prof[k]; if (DS.ortakGoc(prof, ozelMi())) saveProf(); try { refreshProfile(); benDs(); } catch {} } }
addEventListener('sc-acct', e => onAcct(e.detail)); if (window.SC_ACCT) setTimeout(() => onAcct(window.SC_ACCT), 0);
const xpFor = l => 400 + (l - 1) * 150;
function addXp(n) { prof.xp += n; while (prof.xp >= xpFor(prof.level) && prof.level < 100) { prof.xp -= xpFor(prof.level); prof.level++; } }
window.claude?.hot?.snapshot?.(() => ({ prof, settings }));

// ------------------------------------------------------------------ çizim
const canvas = $('c');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: settings.aa, alpha: true, powerPreference: 'high-performance' });
renderer.setClearColor(0x000000, 0);
canvas.addEventListener('webglcontextlost', e => { e.preventDefault(); BEKCI.ekranKoptu(); /* (133) açılınca maça kendiliğinden dönülür */ const ac = () => setTimeout(() => location.reload(), 400); if (document.hidden) document.addEventListener('visibilitychange', ac, { once: true }); else ac(); }); // bırakılan doku kopyaları geri yüklenemez: temiz açılış
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.debug.checkShaderErrors = false; // hata denetimi her yeni gölgelendiricide ekran kartını bekletir (anlık donma)
renderer.toneMapping = THREE.CustomToneMapping; // ACES + gece görüşü (gece.js)
renderer.toneMappingExposure = 1.05;
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap; golgeTuru(renderer, TOUCH);
let kaliteB = { olcek: 1, golge: 1 }, detayK = 0;
function mesafeAyar() {
  const lv = gfxDuzey(), mobil = TOUCH && gfxCtx === 'savas';
  SEHIR.mesafe?.(mesafeOrani(DUZEY[lv].uzak, mobil && (lv < 2 || kalite.koruma), mobil ? detayK : 0, isiK));
}
function oranAyarla(pr) {
  // Three.js aynı değerle de çizim yüzeyini baştan boyutlandırır.
  if (renderer.getPixelRatio() !== pr) renderer.setPixelRatio(pr);
}
let sonIs = 0, isiK = 0, isiT = 0; const ISI = new Isi(k => { isiK = k; mesafeAyar(); }, { al: () => { try { return localStorage.getItem('sc_isi0'); } catch { return 0; } }, koy: v => { try { localStorage.setItem('sc_isi0', v); } catch {} } });
const INIS_OLC = new InisOlcum();
document.addEventListener('visibilitychange', () => INIS_OLC.ara());
const TEMPO = new Tempo(); let netK = 1.15, sonDok = 0, /* netK (142): Çanakkale'nin toprağı üçte bire hafifledi, kazanılan payın bir bölümü netliğe verilir; çözünürlüğün üst ve alt sınırı orada yukarıdadır */ sonGun = 0; for (const t of ['pointerdown', 'pointermove', 'pointerup', 'wheel', 'keydown', 'resize']) addEventListener(t, () => { sonDok = performance.now(); }, { passive: true, capture: true });
const sayfaOrter = () => { if (!SAYFA?.acik || SAYFA.acik === 'prof') return false; const c = $('sayfa')?.classList; return !!c && c.contains('on') && !c.contains('onz'); }; // 3B önizlemesi olmayan sayfa sahneyi bütünüyle örter
const kalite = new Kalite(b => { kaliteB = b; if (gfxCtx === 'savas') oranAyarla(pikselOran(prSinir(), b.olcek)); }, TOUCH ? k => { detayK = k; mesafeAyar(); golgeAyar(); } : null);
// Otomatik düzey: cihazın ekran kartı, belleği ve çekirdeğine göre (denemelerde en yüksek; ?oto ile gerçek algılama)
const CIHAZ = cihazDuzey(cihazBilgi(renderer.getContext(), TOUCH)); CIHAZ.ios = cihazBilgi(renderer.getContext(), TOUCH).ios; /* yeni iPad kendini Mac diye tanıtır */ if (TEST && !location.search.includes('oto')) CIHAZ.d = CIHAZ.bas = ULTRA; if (CIHAZ.bas <= 1) THREE.ShaderChunk.common = '#define AZ_AYRINTI\n' + THREE.ShaderChunk.common; /* (115) zayıf telefonda ek ayrıntı okuması yapılmaz */
// Eski kayıtta elle seçilmiş en yüksek FPS ile varsayılan aynı görünür. Kayıtlı seçimi koru.
if (_st.fpsElle == null && _st.fpsS != null) settings.fpsElle = true;
let displayHz = 60, ekrHz = clamp(+store.get('ekranHz', 60) || 60, 60, 360); // bu telefonun ekranında kesin olarak ölçülen en yüksek hız
const enFps = () => window.SC_VSYNC === false ? 120 : enYuksekFps(TOUCH ? ekrHz : displayHz), fpsSec = (c = gfxCtx) => { const en = enFps(); return c === 'lobi' ? (settings.fpsLO ? en : Math.min(settings.fpsL, en)) : savasFps(settings, en, TOUCH, CIHAZ.bas); };
const gfxHam = c => c === 'lobi' ? settings.gfxL : settings.gfxS, VARS_D = TOUCH && !TEST ? Math.min(4, CIHAZ.bas) : CIHAZ.bas, gfxDuzey = (c = gfxCtx) => Math.min(gfxHam(c) === OTO ? VARS_D : gfxHam(c), duzeySinir(fpsSec(c)));
const prSinir = () => DUZEY[gfxDuzey()].pr * (TOUCH && gfxCtx === 'savas' && gfxDuzey() < 3 ? netK : 1), kisilir = () => !!DUZEY[gfxDuzey('savas')].kis;
// uyarlama en çok buraya kadar iner: görüntü bulanıklaşmaz. Kullanıcının seçtiği grafik düzeyi hiçbir zaman kendiliğinden değişmez.
function pikselOran(pr, olcek) { const t = Math.min(devicePixelRatio, pr) * (window.SC_COZ || 1); /* SC_COZ: Windows uygulamasında seçilen çözünürlük (pencere.js) */ return Math.max(t * (gfxCtx === "savas" && TEMPO.hal === 3 ? Math.min(olcek, .72) : olcek), Math.min(t, oranSiniri(gfxDuzey('savas'), TOUCH, TEMPO.hal === 2 && !kaliteB.derin, !!kaliteB.derin || TEMPO.hal === 3, CIHAZ.ios) * (!TOUCH ? 1 : netK > 1 ? 1.25 : kaliteB.derin || TEMPO.hal === 3 ? 1.1 : 1))); }
renderer.shadowMap.autoUpdate = false; stilBagla(renderer);
// Mobil koruma gölgeyi derleme yapmadan kapatır: geçiş çizilmez (golge.js), ışığın bias'ı 9 olunca gölge haritası hiç okunmaz. shadowMap.enabled ya da castShadow değişse
// bütün ışıklı malzemeler o anda yeniden derlenirdi (Çanakkale'de 20 program, tam yere inerken: testler/v63/golgegecis.cjs).
let golgeKap = false, golgeBias = null;
function golgeAyar() {
  const acik = !!settings.shadows && DUZEY[gfxDuzey()].golge > 0;
  golgeKap = acik && gfxCtx === 'savas' && kalite.koruma;
  renderer.shadowMap.enabled = acik;
  if (sun) { sun.castShadow = acik && gfxCtx === 'savas'; golgeBias ??= sun.shadow.bias; sun.shadow.bias = golgeKap ? 9 : golgeBias; }
}
function applyQuality() {
  const lv = gfxDuzey(), sh = TOUCH ? Math.min(1280, DUZEY[lv].golge) : DUZEY[lv].golge, pr = prSinir(); /* telefonda en çok 1280: ana görüntüyü küçültmeden gölge belleğini ve kopyalama yükünü azalt */ if (gfxCtx === 'savas' && !kisilir()) kaliteB = { olcek: 1, golge: 1 }; TON.hdr = DUZEY[lv].hdr ? 1 : 0; // Ultra: hiçbir kısma yok
  oranAyarla(pikselOran(pr, gfxCtx === 'savas' ? kaliteB.olcek : 1)); mesafeAyar();
  golgeAyar();
  if (sun) { if (sun.shadow.mapSize.x !== sh || sun.shadow.mapSize.y !== sh) {
      sun.shadow.mapSize.set(sh, sh); sun.shadow.map?.dispose(); sun.shadow.map = null;
    } }
  stilAyar(renderer, settings.stil === 'renkli' && (SEHIR.buyuk || gfxCtx === 'lobi') ? STIL_NO.savas : STIL_NO[settings.stil] ?? STIL_NO.renkli, gfxCtx === 'savas' && (lv < 2 || (lv <= 3 && settings.stil === 'renkli'))); for (const k in STIL) document.body.classList.toggle('st-' + k, k === settings.stil); // renk stili çizimin içinde (gece.js); lobi fotoğrafının aynı renge çevrilmiş hâli img/lobi_us_*.jpg
  resize();
}
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(70, 1, 0.1, 700);
function resize() { ekranOlc(); const w = EK.W, h = EK.H; if (canvas.width !== Math.floor(w * renderer.getPixelRatio()) || canvas.height !== Math.floor(h * renderer.getPixelRatio())) renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (typeof vmCam !== 'undefined') { vmCam.aspect = w / h; vmCam.updateProjectionMatrix(); } if (gfxCtx === 'lobi' && lobby) { if (!SAYFA?.acik) lobby.hv = { ...VLOBI }; dizil(); lobbyCam(); }  if (typeof lobby !== 'undefined' && lobby?.v && !SAYFA?.acik && !SOS?.acik) { lobby.hv = { ...VLOBI }; lobby.v = { ...VLOBI }; lobbyCam(); } }
addEventListener('resize', resize); addEventListener('orientationchange', () => setTimeout(resize, 250)); kenarKur({ ios: CIHAZ.ios, don: () => EK.don });

// gökyüzü: güneş yüksekliğine göre renk değiştiren küre
const skyU = { top: { value: new THREE.Color() }, mid: { value: new THREE.Color() }, bot: { value: new THREE.Color() }, sunDir: { value: new V3(0, 1, 0) }, sunCol: { value: new THREE.Color() }, stars: { value: 0 }, nvg: { value: 0 }, sisC: { value: new THREE.Color() } };
const sky = new THREE.Mesh(new THREE.SphereGeometry(600, 32, 16), new THREE.ShaderMaterial({
  side: THREE.BackSide, depthWrite: false, fog: false, uniforms: skyU,
  vertexShader: 'varying vec3 vp;void main(){vp=normalize(position);gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);gl_Position.z=gl_Position.w;}',
  fragmentShader: `uniform vec3 top,mid,bot,sunDir,sunCol,sisC;uniform float stars,nvg;varying vec3 vp;
  float h(vec3 p){return fract(sin(dot(p,vec3(12.9898,78.233,45.164)))*43758.5453);}
  void main(){float y=vp.y;vec3 c=y>0.?mix(mid,top,pow(clamp(y,0.,1.),.6)):mix(mid,bot,clamp(-y*4.,0.,1.));
  float s=max(dot(vp,sunDir),0.);c+=sunCol*(pow(s,600.)*4.+pow(s,8.)*.35);
  vec3 q=floor(vp*260.);float st=step(.9975,h(q))*stars*clamp(y*3.,0.,1.);c+=vec3(st);
  vec3 sc=sisC; // ufuk, sisle aynı renge döner: havadan bakınca yerin bittiği çizgi görünmez
  c=mix(linearToOutputTexel(vec4(sc,1.)).rgb,c,smoothstep(-.01,.13,y));
  float l=dot(c,vec3(.34,.5,.16));c=mix(c,vec3(.12,.95,.27)*(pow(l,.8)*1.7+.05),nvg);
  gl_FragColor=vec4(stilRenk(c),1.);}`
}));
sky.renderOrder = -1; sky.frustumCulled = false;
scene.add(sky);
scene.fog = new THREE.Fog(0x8a6a50, 60, 330); skyU.sisC.value = scene.fog.color;
const pmrem = new THREE.PMREMGenerator(renderer); scene.environment = pmrem.fromScene(new RoomEnvironment(), 0.04).texture; pmrem.dispose(); // ara yüzey (6 MB) bir kez gerekir
const hemi = new THREE.HemisphereLight(0xffd9b0, 0x3a3128, 0.8); scene.add(hemi);
var sun = new THREE.DirectionalLight(0xffc58a, 2.2);
sun.castShadow = true;
Object.assign(sun.shadow.camera, { left: -45, right: 45, top: 45, bottom: -45, near: 1, far: 260 });
sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.04;
scene.add(sun, sun.target);
applyQuality();

// ------------------------------------------------------------------ yükleme
const loader = new GLTFLoader();
const ASSETS = {}, PEND = {};
const LOBBY_SET = ['Erkek', 'Can', 'Techizat', 'AnimEk', 'AnimTabanca', 'M416', 'Kask']; // Erkek: yalnız iskelet + klipler; Can: başka karakter inene kadar görünen gövde. Seçiliyse öteki karakterler ve Kopek de eklenir
const GAME_SET = ['Kopek', 'Durbunler', 'Harabe_Apt_1', 'Harabe_Apt_2', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'M1911', ...UZUN.filter(g => g !== 'M416'), 'Bicak', 'ElBombasi', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1',
  'ZirhliArac', 'Toros', 'Uaz', 'Motosiklet', 'NakliyeUcagi', 'Helikopter', 'KucukUcak', 'Helikopter_Enkaz_1', 'Kum_Torbasi_Siper_1', 'Ucak_Parca_1', 'Traktor', 'SiperTanki', 'Uzak', 'Ganimet_Sandigi', ...KITLER.map(k => 'Kit_' + k)];
const SIZE = { // metre: [ölçüt, değer]  (Tripo/araç ölçüleri Unity projesinden)
  Erkek: ['h', 1.8], Can: ['h', 1.8], Elif: ['h', 1.7], Ali: ['h', 1.8], Askim: ['h', 1.7], Ahu: ['h', 1.7], Aysun: ['h', 1.7], Kumru: ['h', 1.7], Kopek: ['h', 0.85], Kask: ['m', 0.3], M1911: ['m', 0.239],
  Harabe_Apt_1: ['m', 30.85], Harabe_Apt_2: ['m', 26.95], Harabe_Apt_3: ['m', 19.5], Harabe_Ev_1: ['m', 10.06], Tugla_Bina_1: ['m', 20], Depo_Tripo_1: ['m', 30],
  Su_Kulesi_1: ['h', 18], Kamyon_Enkaz_1: ['m', 8], Otobus_Enkaz_1: ['m', 11], Tank_Enkaz_1: ['m', 9.5], Ucak_Enkaz_1: ['m', 34], PatlamisAraba: ['m', 4.6],
  ZirhliArac: ['m', 6.2], AskeriKamyon: ['m', 7], Toros: ['m', 4.4], Uaz: ['m', 4.4], SporAraba: ['m', 4.5], Hatchback: ['m', 4.1], Motosiklet: ['m', 2.1], HiperAraba: ['m', 4.5], UstuAcikBuz: ['m', 4.8], UstuAcikGun: ['m', 4.2], PembeCabrio: ['m', 4.377], TaksiKlasik: ['m', 4.4], TaksiSpor: ['m', 4.6], TaksiLuks: ['m', 5.2], MotoSpor: ['m', 2.1], MotoKafe: ['m', 2.1], MotoKros: ['m', 2.1], TankCol: ['m', 6.8], TankKutup: ['m', 6.8], TankKizil: ['m', 6.8], NakliyeUcagi: ['m', 36], Helikopter: ['m', 16], KucukUcak: ['m', 10.18], Helikopter_Enkaz_1: ['m', 17], Kum_Torbasi_Siper_1: ['m', 4.2], Ucak_Parca_1: ['m', 13], Traktor: ['m', 3.7], Ganimet_Sandigi: ['m', .96]
};
// Bir dosya bozuksa oyun yine açılır: yerine sade bir vekil konur. Bağlantı kesikse hata + TEKRAR DENE gösterilir.
function vekilModel(n) { if (n === 'Kopek' || n === 'AnimTabanca') return null; if (n === 'Durbunler') return { scene: new THREE.Group(), animations: [] }; if (n === 'Kask' || n === 'Bicak' || n === 'ElBombasi') { const g = new THREE.Group(); g.add(new THREE.Mesh(new THREE.SphereGeometry(n === 'Kask' ? 0.15 : 0.035, 14, 8), new THREE.MeshStandardMaterial({ color: 0x3f443a, roughness: 0.8 }))); return { scene: g, animations: [] }; } if (n.startsWith('Kit_') || n === 'Uzak' || HARITALAR.canakkale.ek.includes(n) && !KARLAR[n] && n !== 'AskeriKamyon') return { scene: new THREE.Group(), animations: [] };
  if (n === 'Can') return undefined; if (KARLAR[n]) return ASSETS.Can; if (n === 'Fuzeatar') return undefined; if (SILAH[n]) return ASSETS.M416; if (!SIZE[n] || n === 'Erkek') return undefined; const s = new THREE.Group(); s.add(new THREE.Mesh(new THREE.BoxGeometry(1, 0.6, 1), new THREE.MeshStandardMaterial({ color: 0x6d6a64, roughness: 0.95 }))); return { scene: s, animations: [] }; }
async function modelAl(n) {
  if (n === 'PembeCabrio') { ASSETS[n] = await rpAracYukle(); return; } // RP Sezon 01 arabası (rparac.js)
  try { const A = await modelIndir(n, async buf => modelHafiflet(n, await modelAc(buf, glbAc, loader, renderer, TOUCH), renderer)); oluKemik(A.scene); ASSETS[n] = A; if (n === 'Kask') kaskAyir(A.scene, normalized('Kask')); else if (n === 'Durbunler') DR.paketKur(A); else if (n === 'Fuzeatar') FUZE.hazirla(); else if (SILAH[n]) DR.modelKur(n, A.scene, normalized); }
  catch (e) { const v = e.dosya ? vekilModel(n) : undefined; if (v === undefined) throw e; console.warn('model açılamadı, vekil kullanılıyor:', e.message); if (v) ASSETS[n] = v; } }
const VEK = new Set(); // telefona inmemiş paketin modeli: yerine geçen sade model (paket inince bırakılır)
async function vekilKoy(n) { if (KARLAR[n] && n !== 'Can') await loadSet(['Can'], '', () => {}); const v = vekilModel(n); if (v) ASSETS[n] = v; VEK.add(n); }
function vekilSil() { for (const n of [...VEK]) if (!DEPO.yok(n)) { VEK.delete(n); delete ASSETS[n]; delete PEND[n]; } }
async function loadSet(names, label, onP) { const top = toplam(names), say = () => onP(inen(names, n => !!ASSETS[n]), top), z = setInterval(say, 150); say();
  try { await Promise.all(names.map(n => ASSETS[n] ? null : (PEND[n] ??= (DEPO.yok(n) ? vekilKoy(n) : sirada(() => modelAl(n), n)).catch(e => { delete PEND[n]; throw e; })))); } finally { clearInterval(z); } onP(top, top); }
// (153) açılışta da maça girerken de aynı görsel durur: img/y/acilis.webp (stil152.css). Yazı yalnız hatada ve sunucu doluyken sıra beklerken çıkar.
// (158) altta yükleme çubuğu, üstünde solda '40/100'. Her aşamanın payı bellidir: bas(nereden, nereye) aşamayı açar, oran(0…1) inen gerçek bayta bağlar. Ölçülemeyen işte (sahne kurma, gölgelendirici) çubuk aşamanın sonuna
// yaklaşarak yavaşça sürer ama onu aşmaz; hiç geri gitmez. Uzun işler ana kanalı tutarken bile CSS geçişi ekran kartında sürer.
const YUK = (() => { const L = $('load'), e = document.createElement('div'); e.id = 'loadCub'; e.innerHTML = '<b></b><i><u></u></i>'; L.append(e); const b = e.firstChild, u = e.querySelector('u'); let g = 0, a = 0, z_ = 0, h = 0, t = 0, son = 0, kayar = false;
  const ciz = () => { b.textContent = Math.floor(g + .001) + '/100'; u.style.transform = `scaleX(${(g / 100).toFixed(4)})`; }, gorunen = () => { const m = /matrix\(([\d.e-]+)/.exec(getComputedStyle(u).transform); return m ? m[1] * 100 : 0; };
  const kare = () => { const n = performance.now(), d = Math.min(.5, (n - son) / 1000); son = n; if (!L.classList.contains('on')) { clearInterval(t); t = 0; return; } const ust = z_ - .6; if (kayar) { kayar = false; g = Math.max(g, Math.min(ust, gorunen())); u.style.transition = ''; } g = Math.max(g, Math.min(z_, g + Math.max(0, h - g) * (1 - Math.exp(-d * 7)))); if (g < ust) g += (ust - g) * (1 - Math.exp(-d * .05)); ciz(); };
  const is = () => { if (!t) { son = performance.now(); t = setInterval(kare, 80); } };
  return { sifirla() { g = a = h = 0; z_ = 1; kayar = false; u.style.transition = 'none'; ciz(); void u.offsetWidth; u.style.transition = ''; is(); }, bas(x, y) { a = Math.max(x, 0); z_ = Math.max(y, z_); h = Math.max(h, a); is(); }, oran(k) { h = Math.max(h, a + (z_ - a) * Math.max(0, Math.min(1, k))); }, bitti() { kayar = false; u.style.transition = ''; g = h = z_ = 100; ciz(); }, get g() { return g; },
    // ana kanalı uzun süre tutacak işten hemen önce: çubuk aşamanın sonuna doğru kendi kendine kayar, iş bitince sayı çubuğun geldiği yerden sürer
    kay(sn = 7) { kayar = true; u.style.transition = `transform ${sn}s cubic-bezier(.1,.6,.3,1)`; u.style.transform = `scaleX(${((z_ - .8) / 100).toFixed(4)})`; } }; })();
const yukGoster = (x, y) => { YUK.bas(x, y); return (n, top) => YUK.oran(top ? n / top : 1); }; // loadSet'in bildirdiği inen bayt
const yukYazi = t => { $('loadTxt').textContent = t; $('load').classList.toggle('yazi', !!t); };
function yukHata(e, tekrar, lobi) { yukYazi(e.ag ? `Bağlantı sorunu: ${e.message}. İnternetini denetleyip tekrar dene; inen dosyalar baştan inmez.` : 'Yükleme hatası: ' + e.message); $('load').classList.add('hata'); $('loadBtn').onclick = () => { $('load').classList.remove('hata'); yukYazi(''); YUK.sifirla(); tekrar(); }; $('loadLobi').style.display = lobi ? '' : 'none'; $('loadLobi').onclick = () => { $('load').classList.remove('hata'); lobi(); }; }
const enCok = (p, ms) => Promise.race([p, new Promise(r => setTimeout(r, ms))]);
const OLCU = new WeakMap();
function normalized(name, opts = {}) {
  const g = ASSETS[name]; const skinned = !!g.animations?.length || ['Erkek', 'Kopek'].includes(name) || !!KARLAR[name];
  const src = skinned ? SkeletonUtils.clone(g.scene) : g.scene.clone();
  const holder = new THREE.Group(); holder.add(src);
  const hz = OLCU.get(g); let sz, b2, c; // iskeletli modelin sınır kutusu 20 ms sürüyordu; model başına bir kez hesaplanır
  if (hz) sz = hz.sz; else { src.updateMatrixWorld(true); sz = new THREE.Box3().setFromObject(src).getSize(new V3()); }
  const ham = !SIZE[name] && SILAH[name]; // yeni silahlar gerçek ölçüde ve silah uzayında: ortalanmaz
  const [m, v] = SIZE[name] || ['m', 1];
  const s = v / (m === 'h' ? sz.y : Math.max(sz.x, sz.y, sz.z));
  if (!ham) src.scale.multiplyScalar(s);
  if (hz) { b2 = hz.b2; c = hz.c; src.updateMatrixWorld(true); src.traverse(o => { if (o.isSkinnedMesh && hz.kt[o.name]) o.boundingBox ||= hz.kt[o.name].clone(); }); } else { src.updateMatrixWorld(true); b2 = new THREE.Box3().setFromObject(src); c = b2.getCenter(new V3()); const kt = {}; src.traverse(o => { if (o.isSkinnedMesh && o.boundingBox) kt[o.name] = o.boundingBox.clone(); }); OLCU.set(g, { sz, b2, c, kt }); }
  if (!ham) { src.position.x -= c.x; src.position.z -= c.z; src.position.y -= b2.min.y; }
  holder.userData.size = b2.getSize(new V3());
  src.traverse(o => { if (o.isMesh) { o.castShadow = opts.shadow !== false; o.receiveShadow = true; if (o.material) { o.material.envMapIntensity = 0.6; if (o.material.metalness > 0.6) o.material.metalness = 0.4; } if (o.isSkinnedMesh) o.frustumCulled = false; } });
  return holder;
}

// ------------------------------------------------------------------ ses (Web Audio, 3B konumlu)
const SESLER = seslerKur({ settings, camera, V3, TEL: TOUCH, engel: (a, b) => { const x = b.x - a.x, y = b.y - a.y, z = b.z - a.z, L = Math.hypot(x, y, z); return !!worldBuilt && L > 1 && rayBoxes(a, { x: x / L, y: y / L, z: z / L }, L - 0.6).t < L - 0.7; }, icerde: (x, z, y) => state !== 'lobby' && binaIci(x, z, y), arkada: () => typeof SOH !== 'undefined' && SOH.acik });
{ const o = SESLER.adim; SESLER.adim = (pos, zm, tur, ben) => { SEHIR.ayakIzi?.(pos, tur); return o(pos, zm, tur, ben); }; } // kumda ayak izi (sürüm 126)
const initAudio = () => { SESLER.baslat(); if (state === 'lobby') SESLER.muzik(true); return SESLER.AC; };
for (const ev of ['pointerdown', 'touchend', 'click', 'keydown']) window.addEventListener(ev, () => initAudio(), { passive: true, capture: true }); // iPhone ve Android sesi yalnız dokunuş BİTİNCE açtırabilir
const TELSIZ = telsizKur({ SESLER, sesDosya, paketBirak, settings, durum: () => state === 'loading' ? { yuk: 1 } : (state === 'game' || state === 'spec') && dunyaAd === 'canakkale' && !AR.acik && player ? { faz: GIRIS.faz, canli: state === 'game' && player.alive, tutuk: !!(ZAFER.acik || ZAFER.sahne) } : null }); // Çanakkale fon müziği ve telsiz (telsiz56.js)
const HAYKIR = haykirKur({ SESLER, sesDosya, settings, el: () => $('haykir126'), durum: () => state === 'game' && dunyaAd === 'canakkale' && !AR.acik && player ? { on: player.alive && player.state === 'ground' && !player.vehicle && GIRIS.faz === 'savas', ucak: GIRIS.faz === 'ucak' && player.state === 'ucak' || performance.now() < yerBas /* süren maça yerden katılanda söz ekran açılınca söylenir */ && !yukPerde.t0, can: player.hp, yere: player.alive && player.downed, sus: !!(TELSIZ.konus && !TELSIZ.konus.arka), tut: !!(ZAFER.acik || ZAFER.sahne), p: player } : null,
  nades: () => nades, hucum: () => HUCUM.L, siperb: () => SBOMBA.L, kirmizi: () => KIRMIZI.L, top: () => [...HAVAN.uc, ...OBUS.uc], dusmanlar: () => units.bots, bak: u => { camera.getWorldDirection(_hkB); _hkY.set(u.pos.x, u.pos.y + 1.2, u.pos.z).sub(camera.position); return _hkY.dot(_hkB) / (_hkY.length() || 1); }, gorur: u => { _hkY.set(u.pos.x, u.pos.y + (u.stance === 2 ? .3 : 1.4), u.pos.z); return los(camera.position, _hkY) && !(SISLER.L.length && SISLER.kapali(camera.position, u.pos)); } }), _hkB = new V3(), _hkY = new V3(); // haykir126.js
const play = (...a) => SESLER.cal(...a), loop = (ad, v, o) => SESLER.dongu(ad, v, o);
// (145) oyunun sahibinin isteği: Çanakkale'de geçen uçakların motoru, atılan bombanın ve füzenin ıslığı çalmaz (rüzgâr, kuş, gece ve uzak uğultu da: ortamSes). Patlama, silah, ayak, araç, müzik ve konuşma sesleri durur; oyuncunun kullandığı uçak ve füzeatar buraya girmez
const SUS145 = new Set(['ucak_motor', 'jet_motor', 'bomba_islik', 'fuze_islik', 'fuze_atis']), sus145 = ad => dunyaAd === 'canakkale' && SUS145.has(ad), playC = (ad, ...a) => sus145(ad) ? null : play(ad, ...a), loopC = (ad, ...a) => sus145(ad) ? null : loop(ad, ...a);
function binaIci(x, z, y = 0) { if (z > 5000) return false; for (const [a, b, c, d, f, t = 0] of HOUSES) if (x > a && x < c && z > b && z < d) return y > t - 1.5 && y < t + 3.2 * (Array.isArray(f) ? f.length : f || 1) + 1; return false; }
// ayağın altındaki yüzey: eşya/araç üstü kutunun malzemesi, bina içi, yer
function zeminAd(x, z, y) { if (z > 5000) return 'beton'; if (y - (buyukH ? SEHIR.yerY(x, z, y) : 0) > 0.3) { for (const b of boxesNear(x, z, 0)) if (!b.ray && x >= b.x0 && x <= b.x1 && z >= b.z0 && z <= b.z1 && Math.abs(b.h - y) < 0.12) return { metal: 'metal', tahta: 'tahta', toprak: 'toprak' }[b.mat] || 'beton'; return binaIci(x, z, y) ? 'tahta' : 'beton'; } return binaIci(x, z, y) ? 'beton' : SEHIR.zeminTur(x, z, y); }
// adım sesi animasyondaki gerçek ayak basışına bağlıdır: klipte her ayağın yere değdiği anlar bir kez ölçülür
const BASIS = {}; function basisAn(ad) { if (BASIS[ad]) return BASIS[ad]; const c = CLIPS[ad], A = ASSETS.Erkek; if (!c || !A) return []; const kok = A.scene.clone(true), K = {}; kok.traverse(o => { if (o.isBone) K[o.name] = o; }); const L = [K.Left_Foot || K.LeftFoot, K.Right_Foot || K.RightFoot].filter(Boolean), mx = new THREE.AnimationMixer(kok), a = mx.clipAction(c), N = 40, w = new V3(), out = []; a.play(); const Y = L.map(() => []); for (let i = 0; i < N; i++) { a.time = c.duration * i / N; mx.update(0); kok.updateMatrixWorld(true); L.forEach((b, k) => Y[k].push(b.getWorldPosition(w).y)); }
  for (const y of Y) { const en = Math.min(...y), es = en + (Math.max(...y) - en) * 0.22; for (let i = 0; i < N; i++) if (y[(i + N - 1) % N] > es && y[i] <= es) out.push(c.duration * i / N); } return BASIS[ad] = out.length ? out.sort((p, q) => p - q).filter((t, i, L) => !i || t - L[i - 1] > 0.2) : [0.05, c.duration / 2]; }
const ADIM_K = /^(Walk|Run|Sprint|Rifle_Sprint|Crouch_Walk|Prone_Crawl|Downed_Crawl)/;
// yüzme sesi: her kulaçta (klipte iki kol) ve suya girince; merdivende her basamakta. Kendi sesin kısık, ötekilerinki geldiği yerden
function suSes(rig, pos, ben) { const su = /^Swim/.test(rig.curName || ''), a = rig.cur; if (su && rig._su === false && !ben) SESLER.cal('su_sicrama', pos, .6, rand(.95, 1.08), 40, { ref: 4 }); rig._su = su; if (rig.curName !== 'Swim_F' || !a) { rig._kt = null; return; } const f = Math.floor(a.time / a.getClip().duration * 2 + .5) % 2; if (rig._kt != null && rig._kt !== f) SESLER.cal('su_kulac', ben ? null : pos, ben ? .3 : .5, rand(.92, 1.1), 26, { ref: 3 }); rig._kt = f; }
SV.basamak = rig => { const ben = rig === player?.rig, q = rig.root.position; if (!ben && camera.position.distanceTo(q) > 26) return; SESLER.cal(SV.acik ? 'ad_tahta' : 'ad_metal', ben ? null : q, ben ? .2 : .42, rand(.95, 1.15), 26, { ref: 2.6 }); };
function adimSes(rig, pos, ben, u) { suSes(rig, pos, ben); const ad = rig.curName, a = rig.cur; if (!a || !ADIM_K.test(ad || '')) { rig._at = null; return; } const t = a.time, s = rig._at; rig._at = t; if (s == null || rig._ak !== ad) { rig._ak = ad; return; } if (t === s || (u && (u.state === 'air' || u.onGround === false))) return; const L = basisAn(a.getClip().name); let v = false; for (const q of L) if (s < t ? q > s && q <= t : q > s || q <= t) v = true; if (!v) return;
  if (/^Prone|^Downed/.test(ad)) { SESLER.cal('surun', pos, ben ? 0.2 : 0.35, rand(0.9, 1.1), 14, { ref: 2 }); return; } const tur = /^Crouch/.test(ad) ? 0 : /^Walk/.test(ad) ? 1 : /^Run/.test(ad) ? 2 : 3; if (!tur) SEHIR.ayakIzi?.(pos, 0); if (!tur) return; /* çömelerek yürüyen ses çıkarmaz: kendinde de ötekilerde de */ SESLER.adim(pos, zeminAd(pos.x, pos.z, pos.y), tur, ben); if (tur > 0 && !ben && u && u !== player && u.team !== 'oyuncu') GOS.iz('adim', pos, u); }

// ------------------------------------------------------------------ karakter (animasyonlu)
let CLIPS = {};
const HELMET_OFF = new V3(0, -0.07, 0.015).multiplyScalar(KAFA); const HELMET = { yaw: Math.PI / 2, scale: 1.25 * KAFA };

// Ortak animasyon kütüphanesi (mj/AnimEk): Quaternius CC0 + CMU mocap klipleri, Erkek iskeletine aktarılmış (Tools/Animasyon).
// Askım ve düşmanlar aynı klipleri kullanır. Değerler: ayağın kaymadığı doğal hız (iskelet birimi / sn).
const LIB_SPEED = { Downed_Crawl: 0.0543, Swim_F: 1.1057 };
// aynı adlı eski (prosedürel) kliplerin yerine geçenler; Death_Forward eski kalır (kütüphanedeki dalış)
const LIB_OVERRIDE = new Set(['Idle', 'Vehicle_Driver', 'Grenade_Throw']);
// kliplerin ölçülen gerçek gidiş yönü (0 ileri, + sağ; radyan): bacak yönü bu farkla düzeltilir, ayak yana kaymaz
const KLIP_YON = { Walk_F: 0, Run_F: 0, Crouch_Walk_F: 0, Walk_R: Math.PI / 2, Walk_L: -Math.PI / 2, Walk_B: Math.PI, Run_B: Math.PI };
let LIBC = null;
function libClips() { if (LIBC) return LIBC; const A = ASSETS.AnimEk; if (!A) return null; LIBC = {};
  for (const c of [...A.animations, ...(ASSETS.AnimTabanca?.animations || [])]) { c.tracks = c.tracks.filter(t => !t.name.startsWith('neutral_bone') && !t.name.endsWith('.scale') && (!t.name.endsWith('.position') || t.name.startsWith('Hips.'))); c.userData = { lib: 1, natZ: LIB_SPEED[c.name] || 0 }; LIBC[c.name] = c; }
  klipEk(LIBC); klip51Kur(LIBC); // selam, dans, yüzme, araca binme… (sosyalklip.js)
  return LIBC; }
// başaşağı dalış: serbest düşüş klibinin gövde yönü, ayakta duruşun düz bacakları ve yana yapışık kollarıyla
function dalisKlip(ff, id) { const t = [], q = new THREE.Quaternion(), h = new THREE.Quaternion(); for (const k of ff.tracks) { const i = id.tracks.find(x => x.name === k.name), y = k.clone(); if (i && k.name.endsWith('.quaternion') && !/hips|root|armature|pelvis/i.test(k.name)) { h.fromArray(i.values, 0); const pay = /arm|hand|leg|foot|toe/i.test(k.name) ? 0.86 : 0.6; for (let n = 0; n < y.values.length; n += 4) { q.fromArray(y.values, n).slerp(h, pay); q.toArray(y.values, n); } } t.push(y); } return new THREE.AnimationClip('Dive', ff.duration, t); }
// bıçak klibi: gövde ve baş dik duruşa yaklaştırılır (yana kapanmasın); dönüşü kavrama.js verir
function bicakKlip(k, id) { const q = new THREE.Quaternion(), h = new THREE.Quaternion(), c = k.clone(); for (const t of c.tracks) { const pay = /^(Neck|Head)\.q/.test(t.name) ? 0.85 : /^(Spine|Chest|UpperChest)\.q/.test(t.name) ? 0.72 : 0; if (!pay) continue; const i = id.tracks.find(x => x.name === t.name); if (!i) continue; h.fromArray(i.values, 0); t.values = t.values.slice(); for (let n = 0; n < t.values.length; n += 4) { q.fromArray(t.values, n).slerp(h, pay); q.toArray(t.values, n); } } return c; }
let SELAM = null; function selamEk(o) { if (!o.Idle) return; try { SELAM ||= selamKlip(o.Idle, ASSETS.Erkek.scene); } catch (e) { console.warn('selam klibi', e); } if (SELAM) o.Asker_Selami = SELAM; }
function clipsFrom(name) { const o = {}; for (const c of ASSETS[name].animations) { c.tracks = c.tracks.filter(t => !t.name.startsWith('neutral_bone')); o[c.name] = c; }
  if (o.Freefall && o.Idle && !o.Dive) o.Dive = dalisKlip(o.Freefall, o.Idle);
  const L = name === 'Erkek' && libClips(); if (L) { for (const n in L) if (!o[n] || LIB_OVERRIDE.has(n)) o[n] = L[n]; }
  if (o.Lobby_FoldArms && o.Zafer && !o.Firavun_Selami) o.Firavun_Selami = firavunKlip(o);
  if (o.Knife_Attack && !o.Knife_Stab) { if (o.Idle) o.Knife_Attack = bicakKlip(o.Knife_Attack, o.Idle); for (const n of ['Knife_Slash_L', 'Knife_Stab']) { const c = o[n] = o.Knife_Attack.clone(); c.name = n; } } // kol yolu bicakvur.js'ten gelir; bacaklar ortak
  if (name === 'Erkek' && !o.Pencere_Gec) o.Pencere_Gec = pencereKlip(o.Climb_1m); // pencereden geçme (tirman.js)
  if (name === 'Erkek') hareketKur(o, ASSETS.Erkek.scene), savas55Kur(o), a62Kur(o), selamEk(o); // yürüme, koşma, zıplama, eğilme, sürünme: gerçek kayıtlar (anim62.js)
  return o; }
// yön kliplerinden biri: hareket açısına (0 ileri, + sağ) göre F/B/L/R ve kalan açı (bacak yönü)
function dirClip(clips, base, a, fwdOnly) { const F = base + '_F'; if (!clips[base + '_L']) return [F, a - (KLIP_YON[F] || 0)];
  // koşarken yanlara gövde dönerek koşulur (PUBG gibi), geri geri yürüme klibiyle
  const fw = fwdOnly ? 1.62 : 0.8; if (Math.abs(a) <= fw) return [F, a - KLIP_YON[F]]; if ((fwdOnly || Math.abs(a) >= 2.35) && clips[base + '_B']) return [fwdOnly && clips.Run_B ? 'Run_B' : base + '_B', a > 0 ? a - Math.PI : a + Math.PI];
  return a > 0 ? [base + '_R', a - KLIP_YON[base + '_R']] : [base + '_L', a - KLIP_YON[base + '_L']]; }
const RIMK = { value: 0 }; rpModelKur({ rimk: RIMK, dusuk: () => TOUCH && gfxDuzey('savas') < 2 }); uniKur({ rimk: RIMK, kucuk: () => TOUCH && gfxDuzey('savas') < 2, iskelet: k => { let s = null; ASSETS[k]?.scene.traverse(o => { if (o.isSkinnedMesh && !s) s = o.skeleton; }); return s; }, asil: () => { let m = null; ASSETS.Can?.scene.traverse(o => { if (o.isSkinnedMesh && !m) m = o.material; }); return m; } }); sivilKur({ rimk: RIMK, kucuk: () => TOUCH && gfxDuzey('savas') < 2 }); kostumKur({ rimk: RIMK, kucuk: () => TOUCH && gfxDuzey('savas') < 2 }); fcantaKur({ rimk: RIMK, kucuk: () => TOUCH && gfxDuzey('savas') < 2 });
function rimify(name) { const A = ASSETS[name]; if (!A || A._rim) return; A._rim = true; if (inceMi(name)) incelt(A.scene); /* yeni asker zaten doğal ölçüde */ const col = 0xfff1dc, st = 0.14, us = 3.0; // dost karakterde kenar ışığı ince: geniş olunca gövdenin çevresinde saydam ikinci bir gövde gibi duruyordu
  A.scene.traverse(o => { if (!o.isMesh) return; for (const m of Array.isArray(o.material) ? o.material : [o.material]) { if (!m || m._rim) continue; m._rim = 1;
    m.onBeforeCompile = sh => { sh.uniforms.rimC = { value: new THREE.Color(col) }; sh.uniforms.rimK = RIMK; sh.uniforms.rimZ = RIMZ; sh.fragmentShader = 'uniform vec3 rimC; uniform float rimK, rimZ;\n' + sh.fragmentShader.replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
      ${name === 'Can' ? `{ float uu = smoothstep(16.0, 46.0, vViewPosition.z * rimZ), ll = dot(diffuseColor.rgb, vec3(0.3, 0.59, 0.11)); diffuseColor.rgb = mix(diffuseColor.rgb, vec3(0.60, 0.72, 0.40) * (0.030 + 0.42 * ll), 0.92 * uu); roughnessFactor = mix(roughnessFactor, 1.0, uu); } /* uzakta üniforma koyu zeytin olur: turuncu toprakta ve gökyüzü önünde kişi hemen seçilir; aydınlık kenar da koyu yerde ayırır */` : ''}
      { normal = normalize(mix(normal, normalize(vNormal) * faceDirection, smoothstep(10.0, 32.0, vViewPosition.z * rimZ))); float rr = 1.0 - clamp(abs(dot(normal, normalize(vViewPosition))), 0.0, 1.0); float uz = smoothstep(6.0, 55.0, vViewPosition.z * rimZ); /* karakter ortamdan ayrılsın: kendi renginden aydınlık, koyu giysiye az taban ışığı, uzakta güçlenen kenar ışığı */
        totalEmissiveRadiance += rimK * (max(mix(vec3(dot(diffuseColor.rgb, vec3(0.3, 0.59, 0.11))), diffuseColor.rgb, 1.45), 0.0) * ${name === 'Can' ? '0.26 + vec3(0.010)' : '(0.30 + 0.38 * uz) + vec3(0.012 + 0.018 * uz)'}) + rimC * (rimK * ${st.toFixed(2)} * (1.0 ${name === 'Can' ? '- 0.9' : '+ 2.2'} * uz)) * pow(rr, ${us.toFixed(1)} - 0.9 * uz); }`); };
    m.customProgramCacheKey = () => 'rim82b' + name; m.needsUpdate = true; } }); }
// klipler kalça dışında yalnız dönüş taşır: karakter kendi kol, omuz ve boyun ölçüsünü korur
const _kb = new WeakMap(); function kendiBoyu(S) { let o = _kb.get(S); if (o) return o; _kb.set(S, o = {}); for (const n in S) { const c = S[n], y = new THREE.AnimationClip(c.name, c.duration, c.tracks.filter(t => t.name.endsWith('.quaternion') || t.name === 'Hips.position')); y.userData = c.userData; o[n] = y; } return o; }
const adimli = (a, n) => { const u = a.getClip().userData; return u?.a62 ? !!u.adim : EVRE.test(n); }; // adım evresi sol ayağa bağlı klipler: geçişte ayaklar karışmaz
class Rig {
  constructor(name, clipSet) {
    rimify(name); this.root = normalized(name); this.model = this.root.children[0];
    this.mixer = new THREE.AnimationMixer(this.model); this.clips = kendiMi(name) ? kendiBoyu(clipSet) : clipSet; this.actions = {}; this.cur = null;
    this.bones = {}; this.model.traverse(o => { if (o.isBone) this.bones[o.name] = o; });
    this.legYaw = 0; this.carry = 'nisan'; this.holstered = false; this.muz = new V3(); this.kar = name; if (KV.KAR[name]) { KV.kur(this, name); kemikSakla(this); kemikKur(this); }
    if (KV.KAR[name]) sadeKur(this); // (132) bütün karakterler Ali'nin hareketleriyle oynar; (103, 106) aliSade.js, aliAnim.js
  }
  natSpeed(n) { const c = this.clips[n] || n === 'Crouch_Walk_B' && this.clips.Crouch_Walk_F; if (!c?.userData?.natZ) return 0; if (!this.hs) { this.root.updateMatrixWorld(true); this.hs = this.bones.Hips?.parent ? this.bones.Hips.parent.getWorldScale(new V3()).z / this.root.scale.z : 1; } return c.userData.natZ * this.hs * boyu(this); }
  act(n) { if (!this.clips[n]) return null; return this.actions[n] ??= this.mixer.clipAction(this.clips[n]); }
  play(n, fade = 0.2, speed = 1, once = false) {
    if (this.sade) { this.curName = n; return; } // yalnız durum adı tutulur
    if (!this.clips[n] && n !== 'Crouch_Walk_B') return;
    const sv=sec62(this,n,speed), bas=sv?.bas||0;
    const a=sv?this.act(sv.ad):this.act(n)||(n==='Crouch_Walk_B'&&this.act('Crouch_Walk_F'));
    if(!a)return;
    if(sv){speed=sv.hiz;once=sv.tek;if(sv.fade)fade=sv.fade;}
    a.timeScale=speed;
    if (this.cur === a) { this.curName = n; const e = this.esE; if (e) { if (e.getEffectiveWeight() > 0.01 && e.isRunning()) e.time = a.time / a.getClip().duration * e.getClip().duration; else this.esE = null; } return; } const o = this.cur, es = !!o && adimli(a, n) && adimli(o, this.curName || ''), ev = es ? o.time / o.getClip().duration % 1 : 0;
    this.esE = es ? o : null; const w0 = !once && a.enabled && a.isScheduled() && this.canli?.has(a) ? a.getEffectiveWeight() : 0; if (w0 < 0.02) { a.reset(); a.time = (ev || bas) * a.getClip().duration; } a.paused = false; a.setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, Infinity); a.clampWhenFinished = once; a.enabled = true; a.setEffectiveWeight(1); a.play();
    // yarıda kesilen geçiş: herkes o anki ağırlığından söner, toplam hep 1 kalır (ağırlık 1'e atlayınca gövde tek karede dönüyordu)
    { const C = this.canli ||= new Set(), g = w0 < 0.02 ? 0 : w0, D = []; let t = 0; C.delete(a); for (const b of C) { const w = b.enabled && b.isScheduled() ? b.getEffectiveWeight() : 0; if (w > 0.001) { D.push([b, w]); t += w; } else { b.stop(); C.delete(b); } } C.add(a); for (const [b, w] of D) if (fade > 0) { b.setEffectiveWeight(w * (1 - g) / t); b.fadeOut(fade); } else { b.stop(); C.delete(b); } if (D.length && fade > 0) { a._scheduleFading(fade, g, 1); a._effectiveWeight = g; } } this.cur = a; this.curName = n;
  }
  // anim: eski silah sırta gider, yenisi sırttan/kılıftan ele gelir. Tutuş profili ve el pozları silahla birlikte değişir (kavrama.js)
  attachWeapon(wName, anim = false) { if (!this.T || !ASSETS[wName]) return; const T = this.T; let l = anim ? [...T.tasi.filter(x => x !== wName).slice(-2), wName] : [wName]; if (this.yuvalar) l = this.yuvalar.filter(x => ASSETS[x]); if (!l.includes(wName)) l.push(wName); l = l.map((x, i) => l.indexOf(x) < i ? x + '~' : x); /* aynı silahın ikincisi sırtta ayrı durur */
    const o = KV.silahTak(this, wName, normalized, anim); KV.tasinan(this, l, normalized, x => !!ASSETS[x]); this.weapon = this.weaponModel = o.w; this.pistol = SILAH[wName].tur === 'tabanca'; this.muz.set(...SILAH[wName].muz); DS.rigUygula(this); if (!anim) KV.tutus(this, 0, 0.016); }
  attachHelmet() {
    if (!ASSETS.Kask || !this.bones.Head) return; if (this.helmetMesh) this.helmetMesh.parent?.remove(this.helmetMesh);
    const head = this.bones.Head, h = normalized('Kask'); this.root.updateMatrixWorld(true);
    const ws = head.getWorldScale(new V3()).x || 1, pivot = new THREE.Group(); pivot.add(h);
    const hq = head.getWorldQuaternion(new THREE.Quaternion()), rq = this.root.getWorldQuaternion(new THREE.Quaternion());
    pivot.quaternion.copy(hq.invert().multiply(rq)); pivot.scale.setScalar(1 / ws);
    pivot.position.copy(HELMET_OFF).applyQuaternion(pivot.quaternion).divideScalar(ws);
    h.rotation.y = HELMET.yaw; h.scale.multiplyScalar(HELMET.scale); head.add(pivot); this.helmetMesh = pivot; this.kaskVar = true; pivot.visible = !settings.hideHelmet;
  }
  // kıyafet ve teçhizat (kiyafet.js); eq verilmezse oyuncunun kendi seçimi
  botGiy(i) {
    if (this.kar !== 'Can' || this.uniB) return;
    const ust = ['t_mavi', 't_kirmizi', 't_sari', 't_beyaz'][i % 4];
    this.giy({ ust, pantolon: 's_siyah', ayakkabi: 'a_beyaz' });
  }
  giy(eq = prof.eq, kaskYok = false) { this.eq = eq; giydir(this, eq, ASSETS.Techizat, { kaskGizli: settings.hideHelmet, kaskYok }); }
  muzzleWorld(out) { if (!this.weaponModel) return this.root.getWorldPosition(out).add(new V3(0, 1.4, 0)); return this.weaponModel.localToWorld(out.copy(this.muz)); }
}

// ------------------------------------------------------------------ silah tutuşu (ayrıntısı kavrama.js, el/parmak verisi tutus.js)
// eldeki bomba: el bombası ya da sis bombası gövdesi
function bombaGorunum(w, sis) { const u = w.userData; if (!!u.sisli === sis) return; if (sis && !u.sm) { w.updateWorldMatrix(true, true); const c = w.worldToLocal(new THREE.Box3().setFromObject(w).getCenter(new V3())); u.sm = sisModel(); u.sm.position.copy(c); w.add(u.sm); } u.sisli = sis; for (const o of w.children) o.visible = (o === u.sm) === sis; }
function holdWeapon(rig, pitch = 0, dt = 1 / 60, lod = 0) { if (!rig.T) return; if (rig.sade) { sadeSilah(rig); if (rig.kosM) kostumKare(rig); return; } if (rig.yt) pitch -= rig.yt.f; const e = KV.EL_ISI[rig.curName] || (rig.bmb ? 'ElBombasi' : rig.bicakT > 0 ? 'Bicak' : null); if (e && !rig.T.esya[e] && ASSETS[e]) KV.esyaTak(rig, e, e === 'Bicak' ? () => DS.bicakKur(rig.ds) : normalized); if (e === 'ElBombasi' && rig.T.esya[e]) { const s = rig.bombaTur === 'sis'; bombaGorunum(rig.T.esya[e], s); DS.bombaUygula(rig.T.esya[e], rig.ds, s); } KV.tutus(rig, pitch, dt, lod); if (rig.kutu || rig.curName === 'Icecek') icecek(rig); if (rig.kosM) kostumKare(rig); }
const silahAd = g => SILAH[g]?.ad || g;
// ölenin silahı yere düşer; bot silahları alınabilir
const dusen = [], yerSil = new Set(); // yerSil: 15 sn sonra kalkacak silahlar; maç daha önce biterse lobiye taşınmaz
function yerSilBosalt() { for (const w of yerSil) scene.remove(w); yerSil.clear(); dusen.length = 0; }
function silahDusur(u, alinir, id) { if (u.rig.yok) return; const ad = u.rig.T?.ad, d = ad && KV.birak(u.rig, scene, groundAt(u.pos.x, u.pos.z, u.pos.y + 0.3)); u.rig.weapon = u.rig.weaponModel = null; if (!d) return; d.w.traverse(o => { if (o.isMesh) o.frustumCulled = true; }); dusen.push(d); if (dusen.length > 24) dusen.shift(); if (alinir) { d.w.userData.yerde = 1; lootEkle({ m: d.w, kind: 'w_' + ad, n: 1, id: id || yeniId() }); } else { yerSil.add(d.w); setTimeout(() => { yerSil.delete(d.w); scene.remove(d.w); }, 15000); } }
function updateDusen(dt) { for (let i = dusen.length - 1; i >= 0; i--) { KV.dusenGuncelle(dusen[i], dt); if (dusen[i].t > 2) dusen.splice(i, 1); } }

// ------------------------------------------------------------------ dünya
const BEK_Z = 5000; // bundan ötesi bekleme alanı
let WORLD = haritaBilgi().WORLD, HALF = WORLD / 2, HALFZ = haritaBilgi().HALFZ; // seçili haritanın sınırları (haritaSec değiştirir); şehir: 824 m × 1.804 m
const boxes = []; // çarpışma kutuları {x0,x1,z0,z1,h,mat}
// hızlı çarpışma için ızgara (40 m hücre)
const BG = 40, bgrid = new Map(), NOBOX = [];
const fgrid = new Map();
function pushFloor(f) { for (let gx = Math.floor(f.x0 / BG); gx <= Math.floor(f.x1 / BG); gx++) for (let gz = Math.floor(f.z0 / BG); gz <= Math.floor(f.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = fgrid.get(k); if (!a) fgrid.set(k, a = []); a.push(f); } }
function yama(f, x, z) { const u = clamp((x - f.x0) / f.a, 0, f.n - 1.001), v = clamp((z - f.z0) / f.a, 0, f.n - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * f.n + i, H = f.hf; return (H[k] * (1 - a) + H[k + 1] * a) * (1 - b) + (H[k + f.n] * (1 - a) + H[k + f.n + 1] * a) * b; } // tepe: yükseklik yaması (sunucudaki harita.js ile aynı hesap)
function groundAt(x, z, y) { // ayağın altındaki en yüksek yüzey (0,45 m basamak)
  let g = buyukH && z < BEK_Z ? SEHIR.yerY(x, z, y) : 0; const a = fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)); if (!a) return g;
  for (const f of a) { if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const top = f.hf ? yama(f, x, z) : f.axis ? f.y0 + (f.y1 - f.y0) * clamp(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y; if (top <= y + 0.45 && top > g) g = top; }
  return g; }
function pushBox(b) { boxes.push(b); for (let gx = Math.floor(b.x0 / BG); gx <= Math.floor(b.x1 / BG); gx++) for (let gz = Math.floor(b.z0 / BG); gz <= Math.floor(b.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = bgrid.get(k); if (!a) bgrid.set(k, a = []); a.push(b); } }
function boxesNear(x, z, r) { const gx0 = Math.floor((x - r) / BG), gx1 = Math.floor((x + r) / BG), gz0 = Math.floor((z - r) / BG), gz1 = Math.floor((z + r) / BG); if (gx0 === gx1 && gz0 === gz1) return bgrid.get(gx0 * 1000 + gz0) || NOBOX; const out = []; for (let gx = gx0; gx <= gx1; gx++) for (let gz = gz0; gz <= gz1; gz++) { const a = bgrid.get(gx * 1000 + gz); if (a) for (const b of a) out.push(b); } return out; }
scene.matrixAutoUpdate = false; // sahne kökü sabit: yoksa three her karede bütün alt nesneleri zorla yeniden hesaplar
const worldGroup = new THREE.Group(); // şehir sabittir: dünya matrisleri eklenirken bir kez hesaplanır, her karede dolaşılmaz
worldGroup.matrixWorldAutoUpdate = false; { const ek = worldGroup.add; worldGroup.add = function (...a) { ek.apply(this, a); for (const o of a) o.updateMatrixWorld(true); return this; }; }
const lamps = [];
let buyukH = !!SEHIR.buyuk; // arazili büyük harita (buyuk.js): yer yüksekliği, su ve mermi engeli araziden de okunur
// akışla gelen çarpışma: parça yaklaşınca eklenir, dönen işlev uzaklaşınca siler
function akisKat(kutu, kat) { const Y = [], koy = (gr, o) => { for (let gx = Math.floor(o.x0 / BG); gx <= Math.floor(o.x1 / BG); gx++) for (let gz = Math.floor(o.z0 / BG); gz <= Math.floor(o.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = gr.get(k); if (!a) gr.set(k, a = []); a.push(o); Y.push([gr, k]); } }; for (const b of kutu) koy(bgrid, b); for (const f of kat) koy(fgrid, f); const S = new Set([...kutu, ...kat]);
  const H = new Map(); for (const [gr, k] of Y) { let s = H.get(gr); if (!s) H.set(gr, s = new Set()); s.add(k); } return () => { for (const [gr, s] of H) for (const k of s) { const a = gr.get(k); if (!a) continue; const y = a.filter(o => !S.has(o)); if (y.length) gr.set(k, y); else gr.delete(k); } }; }
function canvasTex(w, h, draw, rep) { const c = document.createElement('canvas'); c.width = w; c.height = h; draw(c.getContext('2d'), w, h); const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; if (rep) t.repeat.set(rep, rep); t.anisotropy = 4; return t; }
function noiseFill(g, w, h, base, v, n) { g.fillStyle = base; g.fillRect(0, 0, w, h); for (let i = 0; i < n; i++) { const c = Math.random() * v - v / 2 | 0, s = Math.random() * 3 + 1; g.fillStyle = `rgba(${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${Math.abs(c) / 255})`; g.fillRect(Math.random() * w, Math.random() * h, s, s); } }
let roadsX = SEHIR.ANA_X, roadsZ = SEHIR.ANA_Z, NR = roadsX.length;
let worldBuilt = false;
function buildWorld() { mapCv = null;
  scene.add(worldGroup); if (worldBuilt) return; worldBuilt = true;
  // sınır duvarı
  if (!buyukH) for (const [x, z, w, d] of [[0, -HALFZ - 2, WORLD + 8, 4], [0, HALFZ + 2, WORLD + 8, 4], [-HALF - 2, 0, 4, HALFZ * 2], [HALF + 2, 0, 4, HALFZ * 2]]) pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h: 30, mat: 'beton' });
  // şehir: plan, bölgeler, modeller, çarpışma (ayrıntısı sehir.js)
  const MOB = [];
  const ozet = SEHIR.kur({ grup: worldGroup, ASSETS, modelBirak: L => { for (const n of L) { delete ASSETS[n]; delete PEND[n]; } }, modelSade: n => ASSETS[n] || modelIndir(n, buf => modelAc(buf, glbAc, loader, renderer, TOUCH)) /* yalnız Çanakkale'nin modelleri */, normalized, footprint, pushBox, pushFloor, lamps, HALF, WORLD, TOUCH, mobilya: MOB,
    ganimet: (x, y, z) => HLOOT.push([x, y, z]), addHouse: (x, z, o) => addHouse(x, z, { ...o, mobilya: MOB }), evleriBitir: () => evUzak = flushHouses(), akis: akisKat, evler: () => HOUSES });
  MRD.kur(dunyaAd, worldGroup);
  if (TEST) window.__sehir = ozet;
  lampLights = [0, 1, 2, 3].map(() => { const l = new THREE.PointLight(0xffb066, 0, 26, 1.6); l.visible = false; /* yalnız karanlıkta: sönük ışık bile her pikselde %6-8 yük (ölçüldü) */ scene.add(l); return l; });
}
let lampLights = [], dunyaAd = 'canakkale';
// harita değişimi: eski dünyanın ağları, dokuları ve çarpışması silinir (iki harita aynı anda bellekte durmaz); bekleme alanı (z > 5000) kalır
function haritaSec(ad) { ad = haritaTemiz(ad); if (ad === dunyaAd) return; if (worldBuilt) dunyaYik(); const B = haritaAc(dunyaAd = ad); buyukH = !!SEHIR.buyuk; netK = ad === 'canakkale' ? 1.15 : 1; WORLD = B.WORLD; HALF = WORLD / 2; HALFZ = B.HALFZ; roadsX = SEHIR.ANA_X; roadsZ = SEHIR.ANA_Z; NR = roadsX.length; mapCv = null; birakModel(lobby?.dog ? B.haric.filter(n => n !== 'Kopek') : B.haric); } // lobideki köpek yükleme ekranında hâlâ çiziliyor; sahnesi kapanınca maç sonu temizliği bırakır
// yerel depo: uygulamada dosyalar paketin içindedir, kendi sunucumuzda sw.js diske yazar. İkisinde de lobide hiçbir maç modeli RAM'e açılmaz; maç yüklenirken okunur, maç bitince bırakılır.
const YEREL = !!window.Capacitor || !!window.SC_KABUK || (!!window.SC_VPS && 'serviceWorker' in navigator && isSecureContext && window.top === window) || (TEST && location.search.includes('yerel'));
const LOBI_KORU = ['M1911', ...UZUN.filter(g => g !== 'M416'), 'Bicak', 'ElBombasi', 'Ganimet_Sandigi']; // envanterde ve garajda gösterilenler
function birakModel(adlar) { const kal = new Set(Object.keys(ASSETS).filter(n => !adlar.includes(n)).map(n => ASSETS[n]?.scene)); ARAC.modelBirak(); if (adlar.includes('Durbunler')) { DR.birak(); OPTIK.birak(); for (const k in _lm) if (durbunMu(k)) delete _lm[k]; } modelBirak(ASSETS, PEND, adlar.filter(n => ASSETS[n] && !kal.has(ASSETS[n].scene))); }
// sahneden çıkan karakterin iskelet dokusu ve ışıkların gölge yüzeyi çöp toplayıcı beklenmeden silinir
function kokSil(r) { r?.traverse(o => { if (o.isSkinnedMesh) o.skeleton?.dispose(); else if (o.isLight) o.dispose(); }); }
const AKIS = new DokuAkis({ ASSETS, renderer, kirp, oku: async n => { const g = await modelIndir(n, buf => modelAc(buf, glbAc, loader, renderer, TOUCH)); g.parser = null; return g; } }); let akT = 0;
function dokuAkis() { const n = performance.now(); if (n - akT < 1000 || !SEHIR.yakinlik) return; AKIS.acik = gfxDuzey('savas') !== ULTRA; AKIS.guncelle(Math.min(2, (n - akT) / 1000), SEHIR.yakinlik(), SEHIR.uzakSinir()); akT = n; } // Ultra: bütün dokular hep tam
const lobiKor = () => new Set([...SALON.modeller(), ...LOBBY_SET, ...LOBI_KORU, benimKar(prof.char), prof.weapon, prof.eq?.kopek ? 'Kopek' : '', ...(LB2?.aracModel() || [])]), baskaHarita = h => { const k = lobiKor(); for (const n of macSeti(h)) k.add(n); const L = Object.keys(ASSETS).filter(n => !k.has(n)); if (L.length) birakModel(L); }; // yalnız seçili haritanın modelleri bellekte kalır
const modelDoku = () => { const k = new Set(); for (const n in ASSETS) ASSETS[n]?.scene?.traverse(o => { if (o.isMesh) for (const m of [].concat(o.material)) for (const a in m) if (m[a]?.isTexture) k.add(m[a]); }); return k; }; // bellekte kalan modellerin ortak dokuları: maç sahnesi silinirken korunur
function macBirak() { const yarim = [...AKIS.D].filter(([, e]) => e.az).map(([n]) => n); if (AKIS.is) yarim.push(AKIS.is); /* uzakta küçültülmüş dokular: bu modeller yeniden okunur */ AKIS.sifirla(); ONH.sifirla(); /* (121) eski maçın nesneleri hazırlık sırasında kalmaz */ GOLGE.birak(); chute?.sil(); chute = null; GIRIS.sil(modelDoku()); if (worldBuilt) dunyaYik(); boxes.length = 0; bgrid.clear(); fgrid.clear(); _yelek = null; SESLER.birak?.(); dokuBirak(); DS.desenBirak(); if (VM.gun) VM.root.remove(VM.gun); VM.gun = null; VM.guns = {}; HAVUZ.bosalt(); AKIS.sik = 1; azN = 0;
  if (YEREL && !ramKal()) { const kor = lobiKor(); birakModel(Object.keys(ASSETS).filter(n => !kor.has(n))); } else if (YEREL) { if (yarim.length) birakModel(yarim); baskaHarita(secHarita()); rameAc(secHarita()); } kostumTemizle([prof.eq?.kostum, 'sivil|' + benimKar(prof.char)]); fcantaTemizle(prof.eq?.canta); rpTemizle(); renderer.renderLists.dispose(); }
// düşük bellek uyarısı (uygulama köprüsü scBellekAz olayını yollar): önce görünmeyen kopyalar atılır, uyarı sürerse çözünürlük kısılır ve sonraki açılış küçük dokularla başlar. Oyun durmaz, eşya/oyuncu silinmez.
let azT = -1e9, azN = 0, ramDar = false; const arkKar = () => { try { return NET.sqPeers.map(m => karTemiz(m.ch)); } catch { return []; } };
function bellekAz() { const n = performance.now(); if (n - azT < 15000) return; azT = n; azN++; HAVUZ.bosalt(); renderer.renderLists.dispose(); AKIS.sik = .6; ramDar = true; if (state === 'lobby') { SESLER.birak?.(); if (YEREL) { ++isinT; const kor = new Set([...SALON.modeller(), ...LOBBY_SET, ...LOBI_KORU, benimKar(prof.char), prof.weapon, ...arkKar(), 'Kopek']); birakModel(Object.keys(ASSETS).filter(a => !kor.has(a))); } }
  if (azN === 1 && state === 'game' && kisilir()) kalite.gec(Math.min(5, kalite.i + 1)); if (azN > 1) { if (state === 'game' && kisilir()) kalite.gec(Math.min(5, kalite.i + 2)); if (!settings.bellek) { settings.bellek = true; saveSet(); } } }
addEventListener('scBellekAz', bellekAz);
document.addEventListener('visibilitychange', () => { if (document.hidden && worldBuilt) { HAVUZ.bosalt(); GOLGE.birak(); } }); // arka planda gölge yüzeyi tutulmaz (dönünce ilk karede kurulur)
let isinT = 0; async function disk(names) { const no = ++isinT; try { if (window.Capacitor || window.SC_KABUK) return; await Promise.race([navigator.serviceWorker?.ready, new Promise(r => setTimeout(r, 6000))]); for (const n of names) { if (no !== isinT || state !== 'lobby') return; if (!ASSETS[n]) { const r = await fetch(modelYol(n)), o = r.body?.getReader(); if (o) while (!(await o.read()).done); else await r.blob(); } } } catch {} } // yalnız diske iner, belleğe açılmaz
// uygulamada maçın modelleri lobideyken telefondan belleğe açılır ve maçlar arasında bellekte kalır: maça her girişte yeniden yüklenmez. Bellek tasarrufu açıksa, telefon bellek uyarısı verdiyse ya da oyun önceki maçta kapandıysa yapılmaz.
const APP = !!window.Capacitor || !!window.SC_KABUK || (TEST && location.search.includes('uygulama')), ramKal = () => APP && !settings.bellek && !ramDar && !BEKCI.coktu && Bellek.duzey < 2;
let ramT = 0; async function rameAc(h) { const no = ++ramT; await new Promise(r => setTimeout(r, 2500)); if (no !== ramT || state !== 'lobby' || !ramKal()) return; BEKCI.basladi(); /* bu sırada kapanırsa sonraki açılışta bellek tasarrufuna geçilir */ try { await loadSet(macSeti(h), 'oyun', () => {}); } catch { /* maç başlarken yeniden denenir */ } setTimeout(() => { if (state === 'lobby') BEKCI.bitti(); }, 4000); }
const onYukle = h => !DEPO.hazir(haritaTemiz(h)) ? Promise.resolve() : ramKal() ? (rameAc(h), Promise.resolve()) : YEREL ? disk(macSeti(h)) : loadSet(macSeti(h), 'oyun', () => {});
function dunyaYik() { MRD.sil(); KAPI.birak(); CAM.birak(); const kb = boxes.filter(b => b.z0 > BEK_Z), kf = new Set([...fgrid.values()].flat().filter(f => f.z0 > BEK_Z)); boxes.length = 0; bgrid.clear(); fgrid.clear(); for (const b of kb) pushBox(b); for (const f of kf) pushFloor(f);
  for (const h of evHucre.values()) if (h.L) for (const L of h.L.values()) for (const g of L) g.dispose(); for (const a of [HOUSES, HLOOT, HOBJ, lamps]) a.length = 0; evHucre.clear(); hUzak.clear(); evUzak = []; evIs = null; evSay = evT = 0; hSeed = 1; for (const l of lampLights) { scene.remove(l); l.dispose(); } lampLights = [];
  SEHIR.sifirla(modelDoku()); if (HMAT) for (const m of [...Object.values(HMAT), HTAS?.ext]) if (m?.isMaterial) { m.map?.dispose(); m.dispose(); } HMAT = HTAS = null; worldGroup.clear(); scene.remove(worldGroup); mapCv = null; worldBuilt = false; }
settings.harita = haritaSecili(settings.harita); const secHarita = () => haritaTemiz(settings.harita), macSeti = h => [...GAME_SET.filter(n => !HARITALAR[haritaTemiz(h)].haric.includes(n)), ...(HARITALAR[haritaTemiz(h)].ek || []), benimKar(prof.char)];
function addRoad(x, z, w, d, m, walk, vertical) {
  const r = new THREE.Mesh(new THREE.PlaneGeometry(w, d), m); r.rotation.x = -Math.PI / 2; r.position.set(x, 0.02, z); r.receiveShadow = true;
  const t = m.map.clone(); t.needsUpdate = true; t.repeat.set(vertical ? 1 : w / 28, vertical ? d / 28 : 1); if (!vertical) { t.rotation = Math.PI / 2; t.repeat.set(1, w / 28); } r.material = m.clone(); r.material.map = t; worldGroup.add(r);
  for (const s of [-1, 1]) { const k = new THREE.Mesh(new THREE.BoxGeometry(vertical ? 3 : w, 0.18, vertical ? d : 3), walk); k.position.set(x + (vertical ? s * (w / 2 + 1.5) : 0), 0.09, z + (vertical ? 0 : s * (d / 2 + 1.5))); k.receiveShadow = true; worldGroup.add(k); }
}
function addBlock(x, z, w, h, d, color, mat) { const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat || new THREE.MeshStandardMaterial({ color, roughness: 0.9 })); m.position.set(x, h / 2, z); m.castShadow = m.receiveShadow = true; worldGroup.add(m); pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }
function scorch(x, z) { const t = canvasTex(256, 256, (g, w, h) => { const gr = g.createRadialGradient(w / 2, h / 2, 10, w / 2, h / 2, w / 2); gr.addColorStop(0, 'rgba(10,8,6,.9)'); gr.addColorStop(1, 'rgba(10,8,6,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); }); const m = new THREE.Mesh(new THREE.PlaneGeometry(46, 46), new THREE.MeshBasicMaterial({ map: t, transparent: true, depthWrite: false })); m.rotation.x = -Math.PI / 2; m.position.set(x, 0.05, z); worldGroup.add(m); }
const rubM = () => new THREE.MeshStandardMaterial({ color: 0x8a8278, roughness: 1, flatShading: true });
const rubL = [];
function flushRubble() { if (!rubL.length) return; const im = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), rubM(), rubL.length); rubL.forEach((m, i) => im.setMatrixAt(i, m)); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); worldGroup.add(im); rubL.length = 0; }
function rubble(x, z) { for (let i = 0; i < 14; i++) { const s = rand(0.6, 2.6), r = new THREE.Object3D(); r.position.set(x + rand(-9, 9), s * 0.4, z + rand(-9, 9)); r.rotation.set(rand(0, 3), rand(0, 3), 0); r.scale.set(s, s * 0.6, s); r.updateMatrix(); rubL.push(r.matrix.clone()); if (s > 0.85) pushBox({ x0: r.position.x - s * 0.66, x1: r.position.x + s * 0.66, z0: r.position.z - s * 0.66, z1: r.position.z + s * 0.66, h: s * 0.9, mat: 'beton' }); } }
const PARKS = []; let mapCv = null;
function park(x, z) { PARKS.push([x, z]); const trunk = new THREE.MeshStandardMaterial({ color: 0x3b2a1e }), leaf = new THREE.MeshStandardMaterial({ color: 0x34452a, roughness: 1, flatShading: true });
  for (let i = 0; i < 26; i++) { const px = x + rand(-40, 40), pz = z + rand(-40, 40), h = rand(4, 8); const t = new THREE.Mesh(new THREE.CylinderGeometry(0.15, 0.3, h, 5), trunk); t.position.set(px, h / 2, pz); t.castShadow = true; worldGroup.add(t);
    const c = new THREE.Mesh(new THREE.IcosahedronGeometry(rand(1.8, 3), 0), leaf); c.position.set(px, h + 0.8, pz); c.castShadow = true; c.userData.sway = Math.random() * 6; worldGroup.add(c); trees.push(c); pushBox({ x0: px - 0.35, x1: px + 0.35, z0: pz - 0.35, z1: pz + 0.35, h, mat: 'agac' }); } }
const trees = [];
const FP = {};
function footprint(name, mesh, M) { // modelin 0,25–2 m yükseklikteki gerçek taban alanı → dikdörtgenler (0,5 m ızgara)
  if (FP[name]) return FP[name]; const C = 0.5, P = mesh.geometry.attributes.position, I = mesh.geometry.index, n = I ? I.count : P.count, a = new V3(), b = new V3(), c = new V3(), q = new V3();
  mesh.geometry.computeBoundingBox(); const bb = mesh.geometry.boundingBox.clone().applyMatrix4(M); const x0 = bb.min.x - C, z0 = bb.min.z - C, W = Math.ceil((bb.max.x - x0) / C) + 2, H = Math.ceil((bb.max.z - z0) / C) + 2;
  if (W * H > 400000) return FP[name] = [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]];
  const occ = new Uint8Array(W * H); const mark = v => { if (v.y < 0.25 || v.y > 2.0) return; const i = Math.floor((v.x - x0) / C), j = Math.floor((v.z - z0) / C); if (i >= 0 && j >= 0 && i < W && j < H) occ[j * W + i] = 1; };
  for (let t = 0; t + 2 < n; t += 3) { a.fromBufferAttribute(P, I ? I.getX(t) : t).applyMatrix4(M); b.fromBufferAttribute(P, I ? I.getX(t + 1) : t + 1).applyMatrix4(M); c.fromBufferAttribute(P, I ? I.getX(t + 2) : t + 2).applyMatrix4(M);
    if (Math.max(a.y, b.y, c.y) < 0.25 || Math.min(a.y, b.y, c.y) > 2.0) continue; const m = Math.min(24, Math.ceil(Math.max(a.distanceTo(b), b.distanceTo(c), c.distanceTo(a)) / 0.35));
    for (let u = 0; u <= m; u++) for (let v = 0; u + v <= m; v++) { q.copy(a).multiplyScalar(1 - (u + v) / m).addScaledVector(b, u / m).addScaledVector(c, v / m); mark(q); } }
  const ext = new Uint8Array(W * H), st = []; for (let i = 0; i < W; i++) { st.push(i, (H - 1) * W + i); } for (let j = 0; j < H; j++) st.push(j * W, j * W + W - 1);
  while (st.length) { const k = st.pop(); if (ext[k] || occ[k]) continue; ext[k] = 1; const i = k % W, j = (k / W) | 0; if (i > 0) st.push(k - 1); if (i < W - 1) st.push(k + 1); if (j > 0) st.push(k - W); if (j < H - 1) st.push(k + W); }
  const used = new Uint8Array(W * H), out = []; const solid = k => !ext[k] && !used[k];
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { if (!solid(j * W + i)) continue; let w = 1; while (i + w < W && solid(j * W + i + w)) w++; let h = 1; for (;;) { if (j + h >= H) break; let ok = true; for (let t = 0; t < w; t++) if (!solid((j + h) * W + i + t)) { ok = false; break; } if (!ok) break; h++; }
    for (let jj = 0; jj < h; jj++) for (let t = 0; t < w; t++) used[(j + jj) * W + i + t] = 1; out.push([x0 + (i + w / 2) * C, z0 + (j + h / 2) * C, w * C / 2, h * C / 2]); }
  return FP[name] = out.length ? out : [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]]; }
function placeRects(rects, x, z, yaw, h, mat) { const c = Math.cos(yaw), s = Math.sin(yaw), q90 = Math.abs(Math.sin(2 * yaw)) < 0.04;
  for (const [lx, lz, hx, hz] of rects) { // nesne yerelinden dünyaya: (x,z) + R(yaw)·(lx,lz)
    const nx = q90 ? 1 : Math.max(1, Math.ceil(hx * 2 / 1.0)), nz = q90 ? 1 : Math.max(1, Math.ceil(hz * 2 / 1.0)), px = hx / nx, pz = hz / nz;
    for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) { const ux = lx - hx + px * (2 * i + 1), uz = lz - hz + pz * (2 * j + 1); const wx = x + ux * c + uz * s, wz = z - ux * s + uz * c;
      const ex = px * Math.abs(c) + pz * Math.abs(s), ez = px * Math.abs(s) + pz * Math.abs(c), sh = q90 ? 1 : 0.86; pushBox({ x0: wx - ex * sh, x1: wx + ex * sh, z0: wz - ez * sh, z1: wz + ez * sh, h, mat }); } } }
const HOUSES = [], HLOOT = [], HOBJ = []; let HMAT = null, HTAS = null, hSeed = 1; const evHucre = new Map(), hUzak = new Map(); let evUzak = [];
function addHouse(x, z, o = {}) { // yer, yön ve tür şehir planından gelir (herkeste aynı şehir)
  HMAT ??= haritaBilgi().temiz ? temizMalzeme() : makeMaterials(); if (o.tas) HTAS ??= { ...HMAT, ext: SEHIR.tasMalzeme() }; const style = o.style || 'ev', floors = o.floors || 1, w = o.w || 10, d = o.d || 10, yaw = o.yaw || 0;
  const tarif = { x, z, yaw, w, d, floors, style, seed: hSeed++, damage: o.damage ?? 0.4, mats: o.tas ? HTAS : HMAT, cati: o.cati }; let H; try { H = buildHouse({ ...tarif, mobilya: o.mobilya, kabuk: true }); } catch (e) { console.warn('ev', e); return false; }
  const Y = o.y || 0; if (Y) { for (const b of H.boxes) { b.h += Y; b.y0 = b.y0 == null ? Y - 2 : b.y0 + Y; } for (const f of H.floors) f.y += Y; for (const r of H.ramps) { r.y0 += Y; r.y1 += Y; } for (const s of H.spawn || []) s[1] += Y; } // yükseltilmiş şehir
  for (const b of H.boxes) pushBox(b);
  for (const f of H.floors) { pushFloor(f); if (f.y > Y + 0.3) pushBox({ x0: f.x0, x1: f.x1, z0: f.z0, z1: f.z1, y0: f.y - 0.22, h: f.y, mat: 'beton', ray: 1 }); }
  for (const rp of H.ramps) pushFloor(rp);
  const half = yaw % Math.PI ? [d / 2, w / 2] : [w / 2, d / 2]; HOUSES.push([x - half[0], z - half[1], x + half[0], z + half[1], floors, Y]);
  for (const sp of H.spawn || []) HLOOT.push(sp);
  if (TEST) HOBJ.push({ x, z, yaw, w, d, floors, style, doors: H.doors, ramps: H.ramps, height: H.height, nav: H.nav });
  const eH = SEHIR.EVO || HALF, key = Math.floor((x + eH) / 115) + '|' + Math.floor((z + eH) / 115); let ch = evHucre.get(key); if (!ch) { const [i, j] = key.split('|').map(Number); evHucre.set(key, ch = { i, j, evler: [], n: 0, L: null, sil: null }); } ch.evler.push(tarif);
  H.group.updateMatrixWorld(true); if (H.uzak) { let u = hUzak.get(key); if (!u) hUzak.set(key, u = []); u.push(H.uzak.applyMatrix4(H.group.matrixWorld)); }
  return H.nav?.out ? [H.nav.out[0], H.nav.out[1]] : []; }
function evAgi(g, m) { const me = new THREE.Mesh(g, m); me.userData.ev = 1; me.receiveShadow = true; me.matrixAutoUpdate = false; return me; }
function flushHouses() { const out = []; // uzak görünüm hep bellekte (ev başına ~40 üçgen)
  for (const [key, list] of hUzak) { const g = list.length > 1 ? mergeGeometries(list, false) : list[0], h = evHucre.get(key); out.push(h.uzak = { o: evAgi(g, HMAT.ext), i: h.i, j: h.j }); if (list.length > 1) for (const q of list) q.dispose(); }
  hUzak.clear(); return out; }
// ev akışı: yaklaşılan 115 m'lik parçanın ayrıntılı evleri kare başına bir ev kurularak yüklenir, uzaklaşınca silinir
let evT = 0, evIs = null, evSay = 0; function bosalt() { this.array = null; } // ekran kartına geçen veri işlemci belleğinden silinir
function evAkis(dt, hizli = 1) { if (!evHucre.size) return; const HALF = SEHIR.EVO || WORLD / 2, cx = camera.position.x, cz = camera.position.z, ac = SEHIR.EV_MES() + 35, kapa = ac + 35, uz = h => Math.hypot(Math.max(h.i * 115 - HALF - cx, 0, cx - h.i * 115 + HALF - 115), Math.max(h.j * 115 - HALF - cz, 0, cz - h.j * 115 + HALF - 115));
  if ((evT -= dt) <= 0) { evT = 0.25; let en = null, enD = ac; const cy = Math.max(0, camera.position.y - 25 - (buyukH ? 12 : 0)); for (const h of evHucre.values()) { const d = Math.hypot(uz(h), cy); if (h.sil && d > kapa) { h.sil(); h.sil = null; evSay--; } else if (!h.sil && h !== evIs && d < enD) { en = h; enD = d; } }
    if (evIs && Math.hypot(uz(evIs), cy) > kapa) { for (const L of evIs.L.values()) for (const g of L) g.dispose(); evIs.L = null; evIs.n = 0; evIs = null; } if (!evIs && en) { evIs = en; en.L = new Map(); en.n = 0; } }
  for (let k = 0; k < hizli && evIs; k++) { const h = evIs;
    if (h.n < h.evler.length) { const H = buildHouse({ ...h.evler[h.n++], mobilya: [] }); H.uzak.dispose(); H.group.updateMatrixWorld(true); H.group.traverse(o => { if (!o.isMesh) return; o.geometry.applyMatrix4(o.matrixWorld); let a = h.L.get(o.material); if (!a) h.L.set(o.material, a = []); a.push(o.geometry); }); continue; }
    const m = h.L.keys().next(); h.ag ??= []; if (!m.done) { const list = h.L.get(m.value), g = list.length > 1 ? mergeGeometries(list, false) : list[0]; if (list.length > 1) for (const q of list) q.dispose(); g.computeBoundingSphere(); for (const a of Object.values(g.attributes)) a.onUpload(bosalt); h.ag.push({ o: evAgi(g, m.value), ic: !(m.value === HMAT.ext || m.value === HMAT.conc || m.value === HMAT.metal || m.value === HMAT.cati || m.value === HTAS?.ext) }); h.L.delete(m.value); continue; } // malzeme başına bir kare
    h.sil = SEHIR.evYukle(h.uzak.p, h.ag, h.uzak.kayit); h.ag = h.L = null; evSay++; evIs = null; evT = 0; } }
function instanced(name, list) {
  const h = normalized(name); let mesh = null; h.traverse(o => { if (o.isMesh && !mesh) mesh = o; }); if (!mesh) return;
  h.updateMatrixWorld(true); const local = mesh.matrixWorld.clone(), sz = h.userData.size;
  const m = new THREE.Matrix4(), q = new THREE.Quaternion(), CH = 230, groups = new Map();
  for (const it of list) { const k = Math.floor((it[0] + HALF) / CH) * 100 + Math.floor((it[1] + HALF) / CH); let a = groups.get(k); if (!a) groups.set(k, a = []); a.push(it); }
  for (const part of groups.values()) { const im = new THREE.InstancedMesh(mesh.geometry, mesh.material, part.length); im.userData.tripo = name; im.castShadow = im.receiveShadow = true;
  part.forEach(([x, z, yaw], i) => { m.compose(new V3(x, 0, z), q.setFromAxisAngle(new V3(0, 1, 0), yaw), new V3(1, 1, 1)).multiply(local); im.setMatrixAt(i, m); });
  im.computeBoundingSphere(); worldGroup.add(im); }
  const mat = /Enkaz|Araba|Helikopter|Ucak|Kamyon|Tank/.test(name) ? 'metal' : 'beton', rects = footprint(name, mesh, local);
  for (const [x, z, yaw] of list) placeRects(rects, x, z, yaw, sz.y, mat);
}
function blocked(x, z, r = 0.4) { for (const b of boxesNear(x, z, r)) if (x > b.x0 - r && x < b.x1 + r && z > b.z0 - r && z < b.z1 + r) return true; return false; }
function engelY(x, z, r = 0.4, y = 0) { for (const b of boxesNear(x, z, r)) if (!b.ray && !b.kapi && b.h > y + 0.12 && !(b.y0 > y + 0.7) && x > b.x0 - r && x < b.x1 + r && z > b.z0 - r && z < b.z1 + r) return true; return false; } // o yükseklikte eşya konacak yer dolu mu (sunucudaki H.engel ile aynı)
// merdivenin altı: baş basamaklara değecek kadar alçaksa oraya girilmez (yoksa karakter basamakların içinden görünür)
const MRD = merdiven95Kur({ zemin: (x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y)), collide });
const M56K = merdiven56Kur({ fgrid, BG, collide: (p, r, y) => collide(p, r, y), zemin: (x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y)) }), _m56 = new THREE.Vector3();
function merdivenAlti(p, boy, o) { const a = fgrid.get(Math.floor(p.x / BG) * 1000 + Math.floor(p.z / BG)); if (!a) return; for (const f of a) { if (f.mer) { M56K.alti(f, p, boy, o); continue; } if (!f.axis || p.x < f.x0 || p.x > f.x1 || p.z < f.z0 || p.z > f.z1) continue; const X = f.axis === 'x', a0 = X ? f.x0 : f.z0, a1 = X ? f.x1 : f.z1, u = ((X ? p.x : p.z) - a0) / (a1 - a0), t = f.y0 + (f.y1 - f.y0) * u; if (p.y > t - 0.5 || p.y + boy < t - 0.36 || p.y < Math.min(f.y0, f.y1) - 1) continue; const h = p.y + boy + 0.36, v = (h - f.y0) / (f.y1 - f.y0), q = f.y1 > f.y0 ? Math.min(1.02, v) : Math.max(-0.02, v), y = a0 + (a1 - a0) * q; if (X) p.x = y; else p.z = y; } }
// harita sınırı (sürüm 64): ötesine geçilmez. Havadaki oyuncu yere inene kadar içeri çekilir; içeriden dışarı süzülemez.
let sinirT = 0; const sinirYaz = () => { const t = performance.now(); if (t < sinirT || state !== 'game') return; sinirT = t + 4000; msg('Harita sınırı', 1.4); };
function sinirCek(p, alt, dt) { const d = SEHIR.sinir(p.pos.x, p.pos.z) + 8; if (d <= 0) return; const q = _snr.copy(p.pos); if (!SEHIR.icte(q)) { q.x -= p.av.x * .5; q.z -= p.av.z * .5; } const x = q.x - p.pos.x, z = q.z - p.pos.z, l = Math.hypot(x, z) || 1, sn = Math.max(.6, alt / Math.max(4, -p.vel.y) * .65), dis = Math.max(0, -(p.av.x * x + p.av.z * z) / l), y = Math.min(d, (d / sn + dis) * dt); p.pos.x += x / l * y; p.pos.z += z / l * y; if (dis > 3 && d < 60) sinirYaz(); }
const _snr = new THREE.Vector3();
let boyAli = 0; // (108) Ali çömelirken gövde boyu, çömelme miktarına göre
function collide(p, r, yMin = 0, skip = null) { const boy = boyAli || player && !AR.acik && p === player.pos && player.stance && !player.vehicle && player.state === 'ground' ? BOY98[player.stance] - .02 : 1.6; // dairesel itme; (98) çömelen ve yatan oyuncu alçak engelin altına girer
  for (const v of vehicles) { if (v === skip || !v.root.parent || !v.hx) continue; const dx = p.x - v.pos.x, dz = p.z - v.pos.z; if (dx * dx + dz * dz > (v.len * 0.6 + r + 1) ** 2 || yMin > v.pos.y + v.hgt - 0.3 || yMin < v.pos.y - 3) continue;
    const co = Math.cos(v.yaw), si = Math.sin(v.yaw); let lx = dx * co - dz * si, lz = dx * si + dz * co; const cx = clamp(lx, -v.hx, v.hx), cz = clamp(lz, -v.hz, v.hz), ex = lx - cx, ez = lz - cz, d2 = ex * ex + ez * ez; if (d2 >= r * r) continue;
    if (d2 > 1e-6) { const d = Math.sqrt(d2); lx = cx + ex / d * r; lz = cz + ez / d * r; } else { const pxx = v.hx - Math.abs(lx), pzz = v.hz - Math.abs(lz); if (pxx < pzz) lx = Math.sign(lx || 1) * (v.hx + r); else lz = Math.sign(lz || 1) * (v.hz + r); }
    p.x = v.pos.x + lx * co + lz * si; p.z = v.pos.z - lx * si + lz * co; }
  for (const b of boxesNear(p.x, p.z, r)) { if (b.ray || yMin > b.h - 0.3 || (b.y0 != null && yMin + boy < b.y0)) continue; const cx = clamp(p.x, b.x0, b.x1), cz = clamp(p.z, b.z0, b.z1); const dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz;
    if (d2 < r * r) { if (d2 > 1e-6) { const d = Math.sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; } else { const l = p.x - b.x0, rr = b.x1 - p.x, t = p.z - b.z0, bb = b.z1 - p.z, m = Math.min(l, rr, t, bb); if (m === l) p.x = b.x0 - r; else if (m === rr) p.x = b.x1 + r; else if (m === t) p.z = b.z0 - r; else p.z = b.z1 + r; } } }
  gemiIt(p, r, yMin); if (buyukH && p.z < BEK_Z) SEHIR.siperIt?.(p, r, yMin, skip); if (!KL56.d) KL56.it(p, r, yMin);
  if (p.z < BEK_Z) { p.x = clamp(p.x, -HALF + 1, HALF - 1); p.z = clamp(p.z, -HALFZ + 1, HALFZ - 1); if (buyukH && skip !== 'hava' && !skip?.T?.hava /* uçanların sınırı hava51 sinirla */ && SEHIR.icte(p) && player && (p === player.pos || skip && skip === player.vehicle)) sinirYaz(); } // BEK_Z'den ötesi bekleme alanı
}
let _rs = 0;
function rayBoxes(o, d, maxT) { // ilk engel mesafesi (ızgara hücreleri boyunca)
  let best = maxT, hitB = null; const st = ++_rs;
  let gx = Math.floor(o.x / BG), gz = Math.floor(o.z / BG); const sx = d.x > 0 ? 1 : -1, sz = d.z > 0 ? 1 : -1, adx = Math.abs(d.x), adz = Math.abs(d.z);
  const tdx = adx > 1e-9 ? BG / adx : Infinity, tdz = adz > 1e-9 ? BG / adz : Infinity; let tmx = adx > 1e-9 ? (sx > 0 ? (gx + 1) * BG - o.x : o.x - gx * BG) / adx : Infinity, tmz = adz > 1e-9 ? (sz > 0 ? (gz + 1) * BG - o.z : o.z - gz * BG) / adz : Infinity, tc = 0;
  for (let it = 0; it < 64 && tc <= best; it++) { const cell = bgrid.get(gx * 1000 + gz);
  if (cell) for (const b of cell) { if (b._rs === st) continue; b._rs = st; let t0 = 0, t1 = best;
    for (let e = 0; e < 3; e++) { const oo = e === 0 ? o.x : e === 1 ? o.z : o.y, dd = e === 0 ? d.x : e === 1 ? d.z : d.y, lo = e === 0 ? b.x0 : e === 1 ? b.z0 : b.y0 ?? -1, hi = e === 0 ? b.x1 : e === 1 ? b.z1 : b.h; if (Math.abs(dd) < 1e-8) { if (oo < lo || oo > hi) { t0 = 1; t1 = 0; break; } } else { let a = (lo - oo) / dd, c = (hi - oo) / dd; if (a > c) { const q = a; a = c; c = q; } t0 = Math.max(t0, a); t1 = Math.min(t1, c); if (t0 > t1) break; } }
    if (t0 <= t1 && t0 < best) { best = t0; hitB = b; } }
  if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } }
  if (buyukH && o.z < BEK_Z) { const tg = SEHIR.isin(o.x, o.y, o.z, d.x, d.y, d.z, best); if (tg < best) { best = tg; hitB = { mat: 'toprak' }; } }
  else if (d.y < 0) { const tg = -o.y / d.y; if (tg < best) { best = tg; hitB = { mat: 'toprak' }; } }
  if (!KL56.d && o.z < BEK_Z) { const q = KL56.isin(o, d, best); if (q < best) { best = q; hitB = KL56.B; } } // karargâh kalkanı
  { const q = gemiIsin(o, d, best); if (q < best) { best = q; hitB = GEMIB; } } return { t: best, b: hitB };
}
function los(a, b) { const d = new V3().subVectors(b, a), L = d.length(); d.divideScalar(L); return rayBoxes(a, d, L).t >= L - 0.3; }

// ------------------------------------------------------------------ efektler
const fx = [], HAVUZ = havuzKur(scene), ATES = atesKur(scene);
const IZ_AK = new THREE.Color(0xffffff), _izC = new THREE.Color();
function tracer(a, b, s) { if (SV.acik) SV.mermi(a, b); _izC.set(s && CAP[s] ? mermiRenk(s) : 0xffe2a0).lerp(IZ_AK, .35); ATES.mermi(a, b, _izC); }
const flashTex = canvasTex(64, 64, (g, w, h) => { const gr = g.createRadialGradient(32, 32, 0, 32, 32, 32); gr.addColorStop(0, 'rgba(255,240,200,1)'); gr.addColorStop(0.3, 'rgba(255,170,60,.8)'); gr.addColorStop(1, 'rgba(255,120,0,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); });
const smokeTex = canvasTex(64, 64, (g, w, h) => { const gr = g.createRadialGradient(32, 32, 0, 32, 32, 32); gr.addColorStop(0, 'rgba(120,115,110,.7)'); gr.addColorStop(1, 'rgba(120,115,110,0)'); g.fillStyle = gr; g.fillRect(0, 0, w, h); });
// (115) aynı anda görünen alev, duman ve toz sayısı cihaza göre sınırlıdır: sınır dolunca en eskisi söner; zayıf telefonda uzaktaki daha kısa sürer
const FX_EN = CIHAZ.bas <= 1 ? 70 : CIHAZ.bas <= 3 ? 130 : 240; function fxSinir() { let n = 0, e = null; for (const f of fx) if (f.kind === 'sprite' && f.t > 0) { n++; if (!e || f.life - f.t > e.life - e.t) e = f; } if (n >= FX_EN && e) e.t = 0; }
function sprite(tex, pos, size, life, opts = {}) { if (fx.length >= FX_EN) fxSinir(); if (CIHAZ.bas <= 1 && life > .3 && camera && camera.position.distanceToSquared(pos) > 6400) life *= .6; const s = HAVUZ.sprite(tex, opts); s.position.copy(pos); s.scale.setScalar(size); fx.push({ o: s, t: life, life, kind: 'sprite', grow: opts.grow || 0, vy: opts.vy || 0, op: opts.op }); return s; }
const flashLight = new THREE.PointLight(0xffaa55, 0, 14, 2); scene.add(flashLight); let flashT = 0;
const FLAS0 = new THREE.Color(0xffaa55);
// namlu alevi: namlu doğrultusunda uzar (ates.js). Uzaktaki alev en az ~5 nokta kalır: kim nereden ateş ediyor seçilir
const _md = new V3();
const PEMBE0 = new THREE.Color(0xff6fc0), kelebekMi = (ds, gun) => gun === 'M416' && !!ds && DS.silahDesen(ds, 'M416') === 'M416.6'; // Kelebek Kraliçesi: pembe namlu alevi, şarjör ve incelemede kelebekler (yalnız görünüm)
const kelebekSac = (r, gun, sure) => { if (!kelebekMi(r.ds, gun)) return; const v = new V3(), at = (n, o) => { if (!r.root.parent && !(player && r === player.rig)) return; r.muzzleWorld(v); if (v.distanceToSquared(camera.position) > 1600) return; const y = r.root.rotation.y; v.x -= Math.sin(y) * .42; v.z -= Math.cos(y) * .42; v.y -= .06; KEL.sac(v, n, o); }; at(5, { boy: .032, hiz: .5, sure: 1.2, yay: .06 }); if (sure) KEL.sonra(sure * .68, () => at(9, { boy: .042, hiz: .75, sure: 1.5, yay: .08 })); };
function muzzle(pos, dir, gun, kis = 1, ds) { const pem = kelebekMi(ds, gun); flashLight.color.copy(pem ? PEMBE0 : FLAS0); const px = pikselBoy(pos, .55); if (dir) _md.copy(dir).normalize(); else _md.set(0, 0, 1); ATES.alev(pos, _md, (ALEV_BOY[gun] || 1) * kis * (px >= 5 ? 1 : Math.min(2.7, 5 / Math.max(px, .1))), 1, pem); if (gun) KOVAN.at(pos, _md, gun); if (kis < .5) return;
  flashLight.position.copy(pos); flashLight.intensity = 6; flashT = 0.05; }
function impact(pos, mat) { const blood = mat === 'et'; for (let i = 0; i < (blood ? 3 : 2); i++) sprite(smokeTex, pos.clone().add(new V3(rand(-.1, .1), rand(0, .2), rand(-.1, .1))), blood ? 0.5 : 0.7, 0.5, { color: blood ? 0x8a0b0b : 0xb0a898, grow: 1.5, vy: 0.3 });
  play(blood ? 'carpma_et' : mat === 'metal' ? 'carpma_metal' : mat === 'tahta' ? 'carpma_tahta' : mat === 'toprak' ? 'carpma_toprak' : 'carpma_beton', pos, 0.5, rand(0.9, 1.15), 50); if (!blood && (mat === 'metal' || mat === 'beton') && Math.random() < 0.22) play('sekme', pos, 0.35, rand(0.9, 1.15), 40); }
// ağdaki kişinin atışı
function uzakAtis(mz, d, gun, ds, susturucu) { if (!susturucu) muzzle(mz, d, gun, 1, ds); else KOVAN.at(mz, d, gun); const L = mz.distanceToSquared(camera.position) < 8100 ? rayBoxes(mz, d, 70).t : 70; tracer(mz, mz.clone().addScaledVector(d, L), gun); }
const _tn = new V3(), shake = { t: 0, a: 0 }, BULAN = bulanikKur({ canvas, perde: $('bulan133'), tel: TOUCH, fps: () => kalite.fps, etkin: () => state === 'game' && !!player?.alive });
function explosion(pos, radius, maxDmg, by, dumanN = 10) { SV.patla(pos); CAM.patla(pos, radius);
  play('patlama', pos, 1.3, rand(0.9, 1.05), 400);
  sprite(flashTex, pos.clone().add(new V3(0, 1, 0)), 9, 0.35, { add: true, grow: 6 });
  for (let i = 0; i < dumanN; i++) sprite(smokeTex, pos.clone().add(new V3(rand(-2, 2), rand(0.5, 2.5), rand(-2, 2))), rand(3, 5), rand(1.5, 3), { color: 0x4a4540, grow: haritaBilgi().hucum ? .6 : 2 /* Çanakkale: sık patlamada duman göğü kaplamasın */, vy: 1.2 });
  flashLight.position.copy(pos).add(new V3(0, 2, 0)); flashLight.intensity = 40; flashLight.distance = 40; flashT = 0.25;
  const d = camera.position.distanceTo(pos); shake.t = 0.5; shake.a = Math.max(shake.a, clamp(1 - d / 60, 0, 1) * 0.5); if (player?.alive) BULAN.patla(player.pos.distanceTo(pos));
  const eye = pos.clone().add(new V3(0, 0.6, 0));
  if (maxDmg > 0) for (const u of allUnits()) { if (!u.alive) continue; const up = u.pos.clone().add(new V3(0, 1, 0)), dist = up.distanceTo(eye); if (dist > radius) continue; if (!los(eye, up)) continue; u.damage(maxDmg * (1 - dist / radius) ** 1.2, by, eye, 'patlama'); }
  noise(pos, 200);
}
// uçak bombası: uzaktan da (uçağın içinden) seçilen ateş topu, yükselen kara duman ve savrulan toprak. Boy, kameraya uzaklıkla büyür; çizilen parça sayısı 17'yi geçmez
function bombaPatla(pos, radius = 13, maxDmg = 0, by = null) { const d = camera.position.distanceTo(pos), k = clamp(d / 90, 1, 3), az = gfxDuzey('oyun') < 2, n = az ? 3 : 5; explosion(pos, radius, maxDmg, by, az ? 1 : 3);
  sprite(flashTex, pos.clone().add(new V3(0, 3, 0)), 15 * k, .32, { add: true, grow: 3 }); for (let i = 0; i < n; i++) sprite(flashTex, pos.clone().add(new V3(rand(-4, 4), rand(1, 6), rand(-4, 4)).multiplyScalar(k * .8)), rand(6, 9) * k, rand(.5, 1.05), { add: true, color: i & 1 ? 0xff7a28 : 0xffa642, grow: 1.1, vy: 4 });
  for (let i = 0; i < n + 1; i++) sprite(smokeTex, pos.clone().add(new V3(rand(-3, 3) * k, (2 + i * 2.6) * k, rand(-3, 3) * k)), rand(8, 11) * k, rand(3.2, 5), { color: i < 2 ? 0x2a2622 : 0x4b443c, grow: .28, vy: 2.6 });
  for (const [x, z] of [[0, 0], [2.6, -1.8], [-2.2, 2.4]]) HUCUM?.toprak?.(pos.x + x, pos.y, pos.z + z); }
function updateFx(dt) {
  ATES.guncelle(dt); KOVAN.guncelle(dt);
  for (let i = fx.length - 1; i >= 0; i--) { const f = fx[i]; f.t -= dt;
    if (f.kind === 'sprite') { const k = f.t / f.life; f.o.material.opacity = clamp(k, 0, 1) * (f.op ?? 1); f.o.scale.multiplyScalar(1 + f.grow * dt); f.o.position.y += f.vy * dt; }
    if (f.t <= 0) { HAVUZ.birak(f.o); fx.splice(i, 1); } }
  if (flashT > 0) { flashT -= dt; if (flashT <= 0) { flashLight.intensity = 0; flashLight.distance = 14; } }
}

// ------------------------------------------------------------------ ses olayları (botlar duyar)
const noises = [];
function noise(pos, r) { noises.push({ pos: pos.clone(), r, t: performance.now() }); if (noises.length > 20) noises.shift(); }

// ------------------------------------------------------------------ birimler
// semi: tabanca (dürbün takılmaz), tek: her dokunuşta bir atış, durbun: silahın kendi dürbünü, sacma: saçma sayısı
// YOK: elde silah yok (uçaktan silahsız atlanır). Listelerde görünmez, yalnız adıyla bulunur.
for (const [o, v] of [[GUNS, { dmg: 0, rate: 1, mag: 0, yed: 0, spread: 0.02, snd: '', range: 0, reload: 1, tek: true }], [SILAH, { ad: 'Silahsız', tur: 'taarruz' }], [YUVALAR, []]]) Object.defineProperty(o, 'YOK', { value: v });
const gst = g => player?.gst?.[g] || GUNS[g]; // oyuncunun eklentili silah değerleri
const units = { bots: [] };
let player = null, dog = null;
// takım arkadaşlarının düşmanlar için vekili: isabet eden hasar o oyuncunun cihazına bildirilir
class Vekil { constructor(o) { this.o = o; this.team = 'oyuncu'; this.radius = 0.3; this.recoil = 0; } get pos() { return this.o.rig.root.position; } get g() { return this.o.m.g; } get alive() { return !!this.g.al && this.g.f === 2; } get downed() { return !!this.g.dn; } get stance() { const c = this.o.rig.curName || ''; return /^Prone|Downed/.test(c) ? 2 : /^Crouch|Revive/.test(c) ? 1 : 0; } get no() { return TAK.no(this.o.m.gid); }
  damage(n, by, from, kind) { if (!this.alive || kind === 'patlama') return 0; TAK.olay('h', this.no, n, from?.x ?? this.pos.x, from?.z ?? this.pos.z, kind || ''); return n; } }
const vekiller = () => TAK.acik ? [...NET.mates.values()].filter(o => o.m?.g && o.m.mi === TAK.mi).map(o => o.vk ||= new Vekil(o)).filter(v => v.alive) : [];
const sahada = () => !!player && (GIRIS.faz === 'savas' || (player.state !== 'ucak' && player.pos.z < BEK_Z)); // bekleme alanı ve uçakta savaş yok
function allUnits() { return [player, ...units.bots].filter(Boolean); }
class Unit {
  constructor(rig, team, hp) { this.rig = rig; this.pos = rig.root.position; this.team = team; this.hp = this.maxHp = hp; this.alive = true; this.yaw = 0; this.radius = 0.3; this.armor = 0; this.lastHit = 0; }
  damage(n, by, from, kind) {
    if (!this.alive || n <= 0 || (this === player && !sahada())) return 0;
    if (MC.acik) { if (this === player && !by && !from && !kind) MC.m({ k: 'dus', n: Math.round(n) }); return 0; } // canı maç sunucusu hesaplar
    if (this.kukla) { TAK.olay('d', 'b', units.bots.indexOf(this), n, kind || ''); this.lastHit = performance.now(); return n; } // takımda düşmanın canını yetkili cihaz hesaplar
    if (this.downed) { this.bleed -= kind === 'mermi' && by === player ? yaraliHasar(by.gun, n) : n * 0.6; this.lastAttacker = by; return n; }
    if (this.armor > 0 && kind !== 'bolge') { const a = Math.min(this.armor, n * 0.5); this.armor -= a; n -= a; } if (kind === 'mermi' && by && by === player) n = keskinHasar(by.gun, n, this.hp, this.sonKf); if (this === player && EGT.acik) n = Math.min(n, this.hp - 1); // eğitim alanında ölünmez
    if (this.rig.sade && this !== player) vurul(this.rig, hitYon(this.pos, this.yaw, by?.pos || from), n);
    this.hp -= n; this.lastHit = performance.now(); this.lastAttacker = by;
    if (this.onHit) this.onHit(n, by, from);
    if (this.hp <= 0) { this.hp = 0; this.alive = false; this.die(by, kind); }
    return n;
  }
  die(by, kind) { let c = this.deathClip || 'Death_Forward';
    // ölüm çeşitleri (kütüphane): patlamada geriye savrulma, kurşunda öne ya da arkaya düşme
    if (c === 'Death_Forward' && (this.rig.sade || this.rig.clips.Olum_Sag)) { ol(this.rig, this.pos, this === player ? this.yaw + Math.PI : this.yaw, this.olK || by?.pos, kind, this.hiz || 0, this.stance === 2); this.olK = null; return; }
    if (c === 'Death_Forward' && this.rig.clips.Death_Back) c = kind === 'patlama' || kind === 'bomba' ? 'Hit_Knockback' : Math.random() < 0.5 ? 'Death_Back' : 'Death_Forward';
    this.rig.play(c, 0.15, 1, true); }
}

// oyuncu
class Player extends Unit {
  get auto() { return !this.tekM?.[IKZ.elYuva(this)]; } set auto(v) { (this.tekM ||= [0, 0, 0])[Math.max(0, IKZ.elYuva(this))] = v ? 0 : 1; } /* (129) atış modu her yuvanın kendisinindir: aynı silahtan iki tane varken biri tekli, öbürü oto olabilir */
  get meds() { return this.esya.med; } set meds(v) { this.esya.med = v; } get bombaTur() { const e = this.esya, t = this._bt || 'nade'; return e[t] > 0 ? t : e.sis > 0 ? 'sis' : 'nade'; } get nades() { return this.esya[this.bombaTur] || 0; }
  constructor(rig) {
    super(rig, 'oyuncu', 100); this.vel = new V3(); this.pitch = -0.05; this.stance = 0; this.onGround = true; this.ammo = {}; this.slots = [UZUN.includes(prof.weapon) ? prof.weapon : 'M416', prof.weapon2, 'M1911']; for (const g of this.slots) mermiEkle(this.ammo, g, GUNS[g].mag, GUNS[g].yed); this.gun = this.slots[0]; IKZ.duzelt(this, GUNS[this.gun]?.mag); rig.yuvalar = this.slots; rig.ds = DS.kodla(prof, ozelMi()); rig.attachWeapon(this.gun);
    this.esya = { med: 2, bandaj: 3, enerji: 1, nade: 2 }; this.ekler = {}; this.gst = {}; this.kapasite = KAPASITE[prof.eq.canta || ''] || 150; this.heal = null; this.en = 0; this.cool = 0; this.reload = 0; this.kills = 0; this.dmgDone = 0; this.spawnT = performance.now(); this.fpp = false; this.state = 'air'; this.chute = false;
    this.deathClip = 'Death_Forward'; this.stepT = 0; this.vehicle = null; this.recoil = 0; this.helmet = { lvl: 1, dur: 100 }; rig.attachHelmet();
    this.scopes = []; this.tk = {}; this.scope = 'kirmizi'; DB.hazir(this, this.slots, 'kirmizi'); /* bekleme alanında denenir; uçağa binince sıfırlanır */ this.auto = true; this.kick = 0; this.trigPrev = false; this.lean = 0; this.leanS = 0; this.knifeT = 0;
  }
  onHit(n, by, from) { if (this.rig.sade) vurul(this.rig, hitYon(this.pos, this.yaw + Math.PI, by?.pos || from), n); OPTIK.vuruldu(); if (by || from) { BULAN.isabet(n); HAYKIR.sonHasar = performance.now(); } $('vig').style.boxShadow = 'inset 0 0 110px rgba(0,0,0,.62)'; setTimeout(() => $('vig').style.boxShadow = 'inset 0 0 110px rgba(0,0,0,0)', 220);
    if (settings.vibrate && navigator.vibrate && n > 8) try { navigator.vibrate(40); } catch {} }
  yarala() { this.alive = true; this.downed = true; this.hp = 0; this.bleed = 60; this.stance = 2; this.reload = 0; this.heal = null; this.en = 0; this.vehicle = null; act = null; CANTA.kapat(); if (this.rig.clips.Death_Forward) { this.rig.play('Death_Forward', 0.12, 1.3, true); this.animLock = 0.7; } feed('Yaralandın! Takım arkadaşın seni kaldırabilir'); msg('YARALANDIN · arkadaşına doğru sürün', 3); updateHud(true); }
  die(by, kind) {
    // takımda ayakta bir arkadaş varsa önce yaralanır: 45 sn içinde kaldırılabilir
    if (kind !== 'aracPatlama' && !MC.acik && !this.bledOut && !this.kaldirildi && ayakta().length) return this.yarala();
    CUB.sifirla(); if (joy.auto) kosKilit(false); /* (121) doğunca kendiliğinden koşmaz */ this.downed = false; super.die(by, kind); this.rig.root.visible = true; silahDusur(this, false); CANTA.kapat(); if (MC.acik) MC.m({ k: 'sn', L: oyuncuIcerik(this).map(([k, n]) => [agAd(k), n]) }); else { const L = oyuncuIcerik(this), no = TAK.no(NET.gid) || 1; sandikBirak('p' + no, this, prof.name + ' · sandık', L, DS.sandikHarf(this.rig.ds, this.gun)); const s = SANDIK.L.find(s => s.id === 'p' + no); if (s) TAK.olay('sn', no, s.pos.x, s.pos.y, s.pos.z, paketle(L)); } if (AR.acik) { feed('Etkisiz hale getirildin · tur bitene kadar takımını izle'); AR.oldu(); return; } feed(this.kaldirildi && !MC.acik ? 'Etkisiz hale getirildin (maçta bir kez kaldırılabilirsin)' : 'Etkisiz hale getirildin'); setTimeout(() => { if (state !== 'game' || C55.revirde) return; if (GOS.izlenecek().length) izle(); else endMatch(false); }, 2200); }
}

// takımda ayakta olan (yaralı olmayan) arkadaşlar
const ayakta = () => TAK.acik ? [...NET.mates.values()].filter(o => o.m?.g && o.m.mi === TAK.mi && o.m.g.al && !o.m.g.dn) : [];
// düşman botu
class Bot extends Unit {
  constructor(rig, diff) {
    super(rig, 'dusman', 100); this.diff = diff; this.state = 'devriye'; this.target = null; this.goal = null; this.ammo = 30; this.cool = rand(0, 1); this.think = 0; this.strafe = 0; this.burst = 0; this.seenT = 0; this.reloadT = 0; this.speedMul = rand(0.9, 1.1); this.react = 0; this.engT = 0; this.pref = rand(18, 34);
    if (!uni55.acik && !AR.acik) rig.botGiy(units.bots.length);
    const r0 = Math.random(); this.gun = r0 < .36 ? 'AKM' : r0 < .5 ? 'Uzi' : r0 < .64 ? 'UMP' : r0 < .76 ? 'R870' : r0 < .9 ? 'M16' : 'M249'; if (buyukH && SEHIR.ozelGan?.()) this.gun = CNK_SILAH[r0 * CNK_SILAH.length | 0]; /* Çanakkale: yalnız kendi silahları */ if (!ASSETS[this.gun]) this.gun = 'AKM'; rig.attachWeapon(this.gun); rig.du = DR.ANA.indexOf(botDurbun(units.bots.length, this.gun)) + 1; if (!SILAHLI) { this.yokT = 0; rig.yok = rig.holstered = true; }
  }
  // takım maçında bir kez bayılır (ayakta başka düşman varsa): sürünür, yakındaki arkadaşı kaldırabilir; tek kişilikte doğrudan ölür
  bayil(by) { this.alive = this.downed = this.bayildi = true; this.hp = 0; this.stance = 2; this.bleed = 35; this.bayiltan = by; this.target = null; this.state = 'devriye'; this.goal = null; this.reloadT = this.stagger = 0; this.dusT = 0.9; this.rig.play('Death_Forward', 0.12, 1.3, true); if (by === player) { feed(`${prof.name} bir düşmanı bayılttı`); hitMarker(true); HAYKIR.bayilt(); } else if (by?.o) feed(`${by.o.m.n} bir düşmanı bayılttı`); }
  kalk() { this.downed = false; this.stance = 0; this.hp = 40; this.bayiltan = null; this.rig.play('Rifle_Hold', 0.4); }
  die(by, kind) { const no = units.bots.indexOf(this); if (TAK.acik && !this.uzak && !this.bayildi && units.bots.some(b => b !== this && b.alive && !b.downed)) return this.bayil(by);
    if (this.downed) { this.downed = false; by = this.bayiltan || by; } super.die(by, kind); this.rig.root.rotation.x = this.rig.root.rotation.z = 0; if (this.stance === 2) this.rig.play('Prone_Idle', 0.2); this.oldK = by === player ? TAK.no(NET.gid) || 1 : by?.no || 0; silahDusur(this, false); sandikBirak('s' + no, this, 'Düşman · sandık', [...botIcerik(this.gun, tohumla((TAK.mi || match.tohum || 1) % 1e9 * 31 + no * 7919)), ...(botDurbun(no, this.gun) ? [[botDurbun(no, this.gun), 1]] : [])], DS.sandikHarf(null, null, by === player ? player.rig.ds : by?.o?.m.ds, by?.gun, kind, by?.vehicle?.gor)); if (by?.o) SERIT.at({ kim: by.o.m.n, olen: 'Düşman', silah: by.o.m.w, desen: DS.silahDesen(by.o.m.ds, by.o.m.w), tur: 'mermi', dost: 1 }); if (by === player) oldurEfekt(this.pos, player.rig.ds, player.gun, kind, player.vehicle?.gor); else if (by?.o) oldurEfekt(this.pos, by.o.m.ds, by.o.m.w, 'mermi'); if (by === player) { player.kills++; SERIT.at({ kim: prof.name, olen: 'Düşman', silah: player.gun, desen: DS.oldurenDesen(player.rig.ds, player.gun, kind, player.vehicle?.gor), tur: kind, ben: 1, kafa: this.sonKf, sayi: player.kills }); hitMarker(true); }
    setTimeout(() => { scene.remove(this.rig.root); }, 7000); checkWin(); }
  onHit(n, by, from) { const src = by && by.pos ? by.pos : from; if (by && by.alive) { if (this.state !== 'catisma') { this.react = rand(0.45, 0.9); this.engT = 0; } this.target = by; this.state = 'catisma'; this.seenT = 6; this.strafe = 0; } const hc = this.rig.clips.Hit_Front ? hitClip(this.pos, this.yaw, src) : 'Hit_React'; this.rig.play(hc, 0.08, 1.3, true); this.stagger = 0.35; }
}

// ------------------------------------------------------------------ birinci şahıs nişan görünümü (silah + nişangâh modeli)
var vmScene = new THREE.Scene(), vmCam = new THREE.PerspectiveCamera(50, EK.W / EK.H, 0.01, 10); vmScene.environment = scene.environment;
vmScene.add(new THREE.HemisphereLight(0xfff0e0, 0x3a3530, 1.5)); { const l = new THREE.DirectionalLight(0xffe4c8, 2.2); l.position.set(1.5, 2, 1); vmScene.add(l); }
const VM = { on: false, root: new THREE.Group(), guns: {}, kick: 0, t: 0, flashT: 0 }; vmScene.add(VM.root); const KOVAN = kovanKur(scene, vmScene, { silah: g => SILAH[g], cap: g => CAP[g], kurma: g => KURMA_SN[g] || 0, zemin: (x, z, y) => groundAt(x, z, y), goz: () => camera.position }), VMA = atesKur(vmScene, false), _vf = new V3(), _vd = new V3();
function rrect(path, x, y, w, h, r) { path.moveTo(x + r, y); path.lineTo(x + w - r, y); path.quadraticCurveTo(x + w, y, x + w, y + r); path.lineTo(x + w, y + h - r); path.quadraticCurveTo(x + w, y + h, x + w - r, y + h); path.lineTo(x + r, y + h); path.quadraticCurveTo(x, y + h, x, y + h - r); path.lineTo(x, y + r); path.quadraticCurveTo(x, y, x + r, y); return path; }
function vmGun(name) { if (VM.guns[name]) return VM.guns[name]; const holder = new THREE.Group(), g = normalized(name, { shadow: false }); g.rotation.y = Math.PI; holder.add(g); g.updateMatrixWorld(true);
  const b = new THREE.Box3().setFromObject(g), S = SILAH[name]; g.position.set(0, -0.04 - b.max.y * 0.92, -0.1 - b.max.z); if (!S.dip && S.tur !== 'tabanca') g.position.z = -0.37 + S.kabza[2]; KV.parcala(g, name); holder.userData.o = { ad: name, w: g, S };
  const pis = !!GUNS[name].semi; if (pis) { g.position.set(0, 0.001 - b.max.y, -0.37 - b.max.z); holder.userData.pis = { slide: [] }; // kendi gez-arpacığı ekran ortasına gelir
    g.traverse(o => { if (/^Pistol_(Slide|Slide4)$/.test(o.name)) holder.userData.pis.slide.push([o, o.position.x]); }); }
  g.traverse(o => { if (o.isMesh) { o.castShadow = o.receiveShadow = false; } });
  if (name === 'Fuzeatar') g.position.set(.07, -.27, -.70); /* boru sağda ve aşağıda: nişangâhı kapatmaz */ const fl = new THREE.Object3D(); fl.position.set(g.position.x, g.position.y + S.muz[1], g.position.z - S.muz[2]); if (pis) fl.position.set(0, -0.016, -0.36 - (b.max.z - b.min.z)); holder.add(fl);
  holder.userData.flash = fl; VM.guns[name] = holder; return holder; }
const TEP = tepmeKur(), tepEk = g => (gst(g).kick || 1) / (GUNS[g].kick || 1); // eklentilerin geri tepmeyi azaltması
function vmShot() { const g = itme(player.gun) * tepEk(player.gun); VM.slide = 1; VM.pompaT = 0; VM.kick = Math.min(VM.kick + 0.03 * g, 0.045 + 0.022 * g); VM.ky = (Math.random() - .5) * Math.min(.05, .026 * g); VM.flashT = 0.05; }
// nişan: silahın gözle hizalanan noktası (dürbünün optik ekseni ya da gez-arpacık hattı, durbun.js) tam ekran ortasına, gözden ölçülü uzaklığa gelir
const _nq = new THREE.Quaternion(), _nq2 = new THREE.Quaternion(), _np = new V3(), _nz = new V3(0, 0, 1);
function vmNisan(h, ad, k) { const p = player, t = p.tk?.[ad], H = DR.hat(ad, t?.a || 'kirmizi', p.scope === 'yan'); if (!H) return; const e = k * k * (3 - 2 * k), G = h.children[0].position; _nq2.setFromEuler(_ve.set(-H.rx, 0, 0)); _nq.setFromAxisAngle(_nz, H.rz).multiply(_nq2); _np.set(G.x - H.p[0], G.y + H.p[1], G.z - H.p[2]).applyQuaternion(_nq).negate(); _np.z -= H.d; h.quaternion.identity().slerp(_nq, e); h.position.set(0, 0, 0).lerp(_np, e); const f = 50 + ((p.scope === 'demir' ? 42 : 36) - 50) * e; if (Math.abs(vmCam.fov - f) > 0.01) { vmCam.fov = f; vmCam.updateProjectionMatrix(); } }
function vmUpdate(dt) { const p = player, gad = p.gun === 'YOK' ? 'M416' : p.gun, h = vmGun(gad); DS.uygula(h.userData.o.w, gad, DS.silahDesen(p.rig.ds, gad)); VM.bcK = (VM.bcK || 0) + ((p.bicakta ? 1 : 0) - (VM.bcK || 0)) * (1 - Math.exp(-dt * 16)); h.visible = VM.bcK < 0.85 && p.gun !== 'YOK' && !p.holstered; VM.pompaT = (VM.pompaT ?? 9) + dt; if (VM.gun !== h) { if (VM.gun) VM.root.remove(VM.gun); VM.root.add(h); VM.gun = h; VM.cek = 1; } VM.cek = Math.max(0, (VM.cek || 0) - dt / (p.rig.hizAl > 0 ? .15 : .34));
  { const t = p.tk?.[gad]; DR.tak(h.userData.o.w, gad, t?.a || 'kirmizi', !!t?.y); DR.bsAyir(h.userData.o.w); }
  VM.t += dt; VM.kick *= Math.exp(-dt * 13); VM.ky = (VM.ky || 0) * Math.exp(-dt * 12); VMA.guncelle(dt); if (VM.flashT > 0) { VM.flashT = 0; const nm = gst(p.gun).namlu, f = h.userData.flash; f.updateWorldMatrix(true, false); VMA.alev(f.getWorldPosition(_vf), _vd.set(0, 0, -1).applyQuaternion(f.getWorldQuaternion(_vq)), 1.05 * (ALEV_BOY[p.gun] || 1) * (nm === 'susturucu' ? .22 : nm === 'alev' ? .5 : 1), 1, kelebekMi(p.rig.ds, p.gun)); KOVAN.gozde(_vf, p.gun); }
  const jx = aliYaya() ? CUB.x : joy.x, jy = aliYaya() ? CUB.y : joy.y, mv = Math.hypot(jx + ((keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0)), jy + ((keys.KeyW ? 1 : 0) - (keys.KeyS ? 1 : 0))) > 0.1 ? 1 : 0;
  const aliK = aliYaya(), rahat = !adsOn() && !(p.reload > 0) && !(p.nisT > 0) && !mouseDown && !btnHeld.fire, spr = aliK ? rahat && p.onGround && !p.stance ? p.depG && p.curSpeed > 4 ? 1 : p.curSpeed > 3.4 ? .42 : 0 : 0 : !adsOn() && !(p.reload > 0) && p.rig.curName === 'Rifle_Sprint' ? 1 : 0, run = !adsOn() && (aliK ? rahat && p.curSpeed > 3.4 : p.rig.curName === 'Run_F') ? 1 : 0; /* (127) Ali koşarken silahı indirir, hızlı koşarken göğsüne çeker; ateş ve nişanda hemen öne alır */ VM.run = (VM.run || 0) + (run - (VM.run || 0)) * (1 - Math.exp(-dt * 8)); VM.hip = 1 - OPTIK.s.k; VM.spr = (VM.spr || 0) + (spr - (VM.spr || 0)) * (1 - Math.exp(-dt * (aliK && !rahat ? 24 : 8))); VM.iy = (VM.iy || 0) + ((aliK && p.heal ? 1 : 0) - (VM.iy || 0)) * (1 - Math.exp(-dt * 9)); const hp = VM.hip, sw = (hp * 2.2 + 1) * mv;
  vmNisan(h, gad, 1 - hp); { const s = VM.yst ||= { sn: 0, yur: 0, kos: 0, faz: 0, g: 0 }, v = p.onGround ? p.curSpeed || 0 : 0, e = 1 - Math.exp(-dt * 8); s.sn += dt; s.k = p.yu?.k || null; s.t = p.yu?.t || 0; s.on = p.yu?.on; s.g = clamp(s.g + (p.yumG > 0.3 ? dt / 0.09 : -dt / 0.3), 0, 1); s.yur += ((v > 0.3 ? 1 : 0) - s.yur) * e; s.kos += ((v > 5.2 ? 1 : 0) - s.kos) * e; s.faz += dt * (5 + v * 1.1); }
  const hz = 7 + VM.run * 3 + VM.spr * 4, bx = 1 + VM.run * 2.5 + VM.spr * 5; VM.ph = aliK && mv && p.rig.anim ? p.rig.anim.faz * 2 * Math.PI : (VM.ph || 0) + dt * hz; /* (132) adım gövdeninkiyle aynı evrede */ vmGercek(p, dt);
  // şarjör: 0→1→0 eğri; silah yana yatar, sol el şarjöre gider, iner, geri gelir
  const rl = p.reload > 0 ? 1 - clamp(p.reload / (VM.rlT = Math.max(VM.rlT || 0, p.reload)), 0, 1) : (VM.rlT = 0); VM.rl = rl; const rk = p.reload > 0 ? Math.min(1, Math.sin(rl * Math.PI) * 1.8) : 0; VM.rk = (VM.rk || 0) + (rk - (VM.rk || 0)) * (1 - Math.exp(-dt * 14));
  const kk = VM.kick * (0.22 + 0.78 * hp); _vq.setFromEuler(_ve.set(kk * 1.1 - VM.spr * 0.3 - VM.run * 0.05 + VM.rk * 0.16, hp * 0.09 + VM.spr * 0.72 + VM.run * 0.08 + VM.ky * (.3 + .7 * hp), VM.spr * 0.3 - VM.rk * 0.38 + VM.ky * 1.6 * (.35 + .65 * hp), 'YXZ'));
  { const yx = clamp(jx + ((keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0)), -1, 1) * mv * Math.min(1, (p.curSpeed || 0) / 4), k = 1 - Math.exp(-dt * 7), vy = p.onGround ? 0 : clamp(p.vel.y, -7, 5); VM.yan = (VM.yan || 0) + (yx - (VM.yan || 0)) * k; VM.hvy = (VM.hvy || 0) + (vy - (VM.hvy || 0)) * (1 - Math.exp(-dt * 10));
    if (p.onGround && VM.havada > .12) VM.inis = Math.min(1, VM.havada * 1.6); VM.havada = p.onGround ? 0 : (VM.havada || 0) + dt; VM.inis = (VM.inis || 0) * Math.exp(-dt * 9); const g = hp; _vq.multiply(_ku.setFromEuler(_ve.set(VM.hvy * .012 * g - VM.inis * .07 * g, -VM.yan * .035 * g, -VM.yan * .085 * g, 'YXZ'))); }
  // dönüş kabzanın etrafında: silah koşarken ekrandan çıkmaz
  _vp.copy(VM_PIV).applyQuaternion(_vq).negate().add(VM_PIV);
  VM.root.position.set(Math.sin(VM.ph) * 0.0012 * sw * bx + hp * 0.105 - VM.spr * 0.03, Math.abs(Math.cos(VM.ph)) * -0.0014 * sw * bx - kk * 0.25 - hp * 0.005 + VM.spr * 0.0, VM.kick * (0.45 + 0.55 * hp) - hp * 0.2 - VM.spr * 0.02).add(_vp);
  { const g = hp; /* nişan alınca nişangâh ortada kalır */ VM.root.position.x += VM.yan * .014 * g; VM.root.position.y -= (VM.hvy * .0045 + VM.inis * .03 + Math.abs(VM.yan) * .004) * g; const s3 = VM.s3; if (s3) { VM.root.position.x += s3.x * g; VM.root.position.y += s3.y * g; VM.root.position.z += s3.z * g; } }
  if (h.userData.o.S.dip) { VM.root.position.x += hp * 0.01; VM.root.position.y -= hp * 0.02; VM.root.position.z += hp * 0.13; } // dipçik omuzda: ekranda arkası görünmez
  const pis = h.userData.pis; if (pis) { VM.root.position.x -= hp * 0.03; VM.root.position.y -= hp * 0.045; VM.root.position.z += hp * 0.08;
    // sürgü: her atışta geri gider; şarjör boşsa geride kilitli kalır
    const lock = (p.ammo[p.gun]?.[0] ?? 1) <= 0 && !(p.reload > 0 && VM.rl > 0.8); VM.slide = lock ? 1 : (VM.slide || 0) * Math.exp(-dt * 22); for (const [o, x] of pis.slide) o.position.x = x - VM.slide * 0.036; }
  { const c = VM.cek * VM.cek * (3 - 2 * VM.cek), oz = vmOzel(dt); VM.alc = (VM.alc || 0) + ((oz ? 1 : 0) - (VM.alc || 0)) * (1 - Math.exp(-dt * 14)); VM.root.position.y -= c * 0.34 + VM.alc * 0.13 + VM.bcK * 0.4 + VM.iy * .11; VM.root.position.x -= VM.alc * 0.05; _vq.multiply(_ku.setFromEuler(_ve.set(-c * 0.7 - VM.alc * 0.18 - VM.iy * .34, VM.alc * 0.25, 0, 'YXZ'))); }
  VM.root.quaternion.copy(_vq); { const j = p.jest?.k === 'Silah_Incele' ? p.jest : null; if (j || VM.inc51?.w) fppIncele(VM, inceEgri, j ? j.t : -1, j ? j.T : 3.2, dt, VM_PIV); if (VM.arms) VM.arms.bosS = p.rig.bosS; } vmArms(h); }
// (132) üçüncü şahısta eldeki silahın gövdeye göre salınımı (adım, zıplama, iniş) birinci şahıs silahına aktarılır; duruş değişimi süzülür
function vmGercek(p, dt) { const S = p.rig.anim?.S, o = VM.s3 ||= new V3(), m = VM.s3m ||= new V3(NaN, 0, 0); if (!S?.v || !(S.w > .9) || p.reload > 0) { m.x = NaN; o.multiplyScalar(Math.exp(-dt * 12)); return; } const e = S.M.elements; _vt.set(e[12], e[13], e[14]); if (!(m.distanceToSquared(_vt) < .09)) m.copy(_vt); m.lerp(_vt, 1 - Math.exp(-dt / .22)); _vt.sub(m); _vt.set(clamp(-_vt.x, -.03, .03), clamp(_vt.y, -.03, .03), clamp(-_vt.z, -.025, .025)).multiplyScalar(.6); o.lerp(_vt, 1 - Math.exp(-dt / .03)); }
const _ku = new THREE.Quaternion(), BOSVUR = { k: null, t: 0 };
// birinci şahıs kolları: karakterin kendi modelinden yalnız kol/el üçgenleri, eller silahın kabza ve kundağında (iki kemikli IK)
const hpArm = () => VM.hip ?? 1;
const VM_PIV = new V3(0, -0.12, -0.38), _vq = new THREE.Quaternion(), _ve = new THREE.Euler(), _vp = new V3(), _vt = new V3();
function buildArms(ch) { const r = new Rig(ch, CLIPS); r.play('Rifle_Hold'); r.mixer.update(0.01);
  const keep = /^(Left|Right)_(LowerArm|Hand|Thumb|Index|Middle|Ring|Pinky)/, ust = /^(Left|Right)_(Shoulder|UpperArm)/; // üst kol yalnız silah incelenirken çizilir: namlu yukarı kalkınca dirsek ekrana giriyor (vmArms)
  r.model.traverse(o => { if (!o.isSkinnedMesh) { if (o.isMesh) o.visible = false; return; } const g = o.geometry, si = g.attributes.skinIndex, sw = g.attributes.skinWeight, ok = o.skeleton.bones.map(b => keep.test(b.name) ? 1 : ust.test(b.name) ? 2 : 0), n = si.count, v = new Uint8Array(n);
    for (let i = 0; i < n; i++) { let t = 0, y = 0; for (let k = 0; k < 4; k++) { const c = ok[si.getComponent(i, k)]; if (c === 1) t += sw.getComponent(i, k); else if (c) y += sw.getComponent(i, k); } v[i] = t > 0.5 ? 1 : t + y > 0.5 ? 2 : 0; }
    const ix = g.index, m = ix ? ix.count : n, out = [], ek = []; for (let i = 0; i < m; i += 3) { const a = ix ? ix.getX(i) : i, b = ix ? ix.getX(i + 1) : i + 1, c = ix ? ix.getX(i + 2) : i + 2; if (v[a] && v[b] && v[c]) (v[a] + v[b] + v[c] === 3 ? out : ek).push(a, b, c); }
    const ng = new THREE.BufferGeometry(); for (const k in g.attributes) ng.setAttribute(k, g.attributes[k]); ng.setIndex(out.concat(ek)); ng.userData.kol = 1; ng.userData.kisa = out.length; ng.setDrawRange(0, out.length); (r.kolG ||= []).push(ng); o.geometry = ng; o.castShadow = o.receiveShadow = false; });
  r.root.rotation.y = Math.PI - 0.5; r.pose0 = Object.values(r.bones).map(b => [b, b.quaternion.clone()]); r.kolRig = 1; return r; }
// eski kollar bırakılır: köşe verisi karakterin kendisiyle ortak olduğu için önce ayrılır, yalnız kolun kendi üçgen listesi ve iskelet dokusu silinir
function kolBirak(r) { r.root.traverse(o => { if (!o.isSkinnedMesh) return; const g = o.geometry; if (g.userData.kol) { for (const k of Object.keys(g.attributes)) g.deleteAttribute(k); g.dispose(); } o.skeleton.dispose(); }); }
function vmArms(h) { const p = player, ch = p.rig === undefined ? 'Can' : p.rig.kar, kos = !uni55.acik /* üniformada kollar da asker */ && kostumMu(prof.eq.kostum) ? prof.eq.kostum : '', ak = ch + kos + (uni55.acik ? 'u55' : '') + (sivilMi(ch) || sivilVar(ch, prof.eq) ? 's' + prof.eq.ust : '');
  if (VM.armsCh !== ak) { if (VM.arms) { vmScene.remove(VM.arms.root); kolBirak(VM.arms); VM.arms = null; } VM.arms = buildArms(ch); VM.armsCh = ak; if (!VM.arms) return; if (sivilMi(ch) || !kos && sivilVar(ch, prof.eq)) giydir(VM.arms, prof.eq, null); else if (kos) kostumGiy(VM.arms, kos, true); else if (uni55.acik) uniYenile(VM.arms); /* 1915: kolda da üniforma */ vmScene.add(VM.arms.root); }
  if (!VM.arms) return; eldivenGiy(VM.arms, DS.eldivenId(p.rig.ds)); const r = VM.arms, w = h.children[0], tab = !!h.userData.pis; for (const [b, q] of r.pose0) b.quaternion.copy(q);
  const uk = (VM.inc51?.w || 0) > .02; for (const g of [...r.kolG || [], r.kosM?.geometry]) if (g?.userData.kisa) g.drawRange.count = uk ? Infinity : g.userData.kisa;
  VM.root.updateMatrixWorld(true); const C = r.bones.UpperChest || r.bones.Chest;
  // gövde silahla dönmez: göğüs kameranın altında durur, sol omuz önde; eller silahı izler
  _vt.set(hpArm() * 0.05 - 0.02, -0.43, 0.02 - hpArm() * 0.24); if (tab) _vt.set(hpArm() * 0.04, -0.5, -0.1 - hpArm() * 0.06);
  r.root.position.set(0, 0, 0); r.root.updateMatrixWorld(true); C.getWorldPosition(_vp); r.root.position.subVectors(_vt, _vp); r.root.updateMatrixWorld(true);
  const z = VM.ozel, oz = z && z.w > 0.02 ? z.m : null; if (elHal(p) === 'yumruk' && !oz) { YM.fpp(r, VM.yst); return; } YM.fppSon(r); r.root.rotation.set(0, Math.PI - 0.5, 0); KV.fppEller(r, p.gun === 'YOK' ? 'M416' : p.gun, w.matrixWorld, p.reload > 0 ? VM.rl : -1, 0.016, { o: h.userData.o, tetik: p.shotT > 0 || adsOn(), pompaT: VM.pompaT, sag: oz, sagAd: z?.ad, sagTur: z?.ad === 'Bicak' ? DS.bicakTur(p.rig.ds?.[10]) : '', ac: z?.ac || 0, solIn: Math.max(VM.bcK, p.holstered ? 1 : 0) }); }
// birinci şahısta bıçak ve bomba: sağ el silahı bırakır, eşya elde hareket eder, sonra el silaha döner. [zaman, x, y, z, eğim, dönüş, yatış]
const VM_YOL = {
  ElBombasi: [[0, .20, -.44, -.36, 0, 0, 0], [.2, .17, -.20, -.44, .15, .2, 0], [.45, .20, -.07, -.47, .5, .25, 0], [.62, .12, .06, -.56, -.6, 0, 0], [.80, .02, -.22, -.56, -1.1, 0, 0], [1, .12, -.44, -.30, 0, 0, 0]] };
// yolun neresinde: 0,2 elde bekler, 0,45 kol geride, sonra atış
function vmBomba(dt) { const n = player.nd, h = n.f === 'tut' ? .2 : n.f === 'ger' ? .45 : 1, u = VM.bmU ?? 0; VM.bmU = n.f === 'at' ? Math.min(1, Math.max(u, .2) + dt * 1.15) : u < h ? Math.min(h, u + dt * 1.1) : Math.max(h, u - dt * 1.1); return VM.bmU; }
function vmBicak(dt, Z) { const p = player, tur = bTur(p); let w = Z.e.Bicak; if (!w || w.userData.tur !== tur) { if (w) vmScene.remove(w); w = Z.e.Bicak = DS.bicakKur(p.rig.ds); w.traverse(o => { if (o.isMesh) o.castShadow = o.receiveShadow = false; }); w.matrixAutoUpdate = false; vmScene.add(w); } DS.bicakUygula(w, tur, DS.bicakDesen(p.rig.ds)); const s = VM.bst ||= { sn: 0, yur: 0, kos: 0, faz: 0 }; s.sn += dt; s.k = p.bc?.k || null; s.t = p.bc?.t || 0; s.tur = tur; s.ters = !!DS.BICAK[tur].ters; const v = p.onGround ? p.curSpeed || 0 : 0, e = 1 - Math.exp(-dt * 8); s.yur += ((v > 0.3 ? 1 : 0) - s.yur) * e; s.kos += ((v > 5.2 ? 1 : 0) - s.kos) * e; s.faz += dt * (5 + v * 1.1);
  BV.fppPoz(s, Z.m); Z.ac = BV.incele(s, w, Z.m, w.matrix); w.matrixWorldNeedsUpdate = true; w.visible = true; return true; }
function vmOzel(dt) { const p = player, ad = p.knifeT > 0 || p.bicakta || p.bc ? 'Bicak' : p.nd ? 'ElBombasi' : null, Z = VM.ozel ||= { m: new THREE.Matrix4(), w: 0, e: {} }; for (const k in Z.e) Z.e[k].visible = false; if (!ad || !ASSETS[ad]) { Z.w = 0; return false; }
  Z.ad = ad; Z.w = 1; if (ad === 'Bicak') return vmBicak(dt, Z); Z.ac = 0; const u = vmBomba(dt), Y = VM_YOL[ad]; let i = 0; while (i < Y.length - 2 && u > Y[i + 1][0]) i++; const A = Y[i], B = Y[i + 1], k0 = clamp((u - A[0]) / (B[0] - A[0]), 0, 1), k = k0 * k0 * (3 - 2 * k0), L = j => A[j] + (B[j] - A[j]) * k;
  Z.m.compose(_vt.set(L(1), L(2), L(3)), _ku.setFromEuler(_ve.set(L(4), Math.PI + L(5), L(6), 'YXZ')), _vp.set(1, 1, 1)); let w = Z.e[ad]; if (!w) { w = Z.e[ad] = normalized(ad, { shadow: false }); w.matrixAutoUpdate = false; vmScene.add(w); } w.matrix.copy(Z.m); if (ad === 'ElBombasi') { bombaGorunum(w, p.nd?.tur === 'sis'); DS.bombaUygula(w, p.rig.ds, p.nd?.tur === 'sis'); } w.matrixWorldNeedsUpdate = true; w.visible = !(ad === 'ElBombasi' && p.nd?.cikti); return true; }

// ------------------------------------------------------------------ silah
const _o = new V3(), _d = new V3(), _t = new V3();
function rayUnit(u, origin, dir, best) { if (u.vehicle?.T.mgT && !u.vehicle.bozuk) return null; /* taramalıdakini zırh korur: mermi araca değer (tarama83.js) */ if (u !== player && u.team !== 'oyuncu') return govdeIsin(u, origin, dir, best); // düşman: gerçek gövde (isabet.js); oyuncu tarafı: düşman ateşi için dikey silindir
  const top = u.stance === 2 ? 0.5 : u.stance === 1 ? 1.2 : 1.75, oc = _t.subVectors(origin, u.pos);
  const a = dir.x * dir.x + dir.z * dir.z; if (a < 1e-8) return null; const b = 2 * (oc.x * dir.x + oc.z * dir.z), cc = oc.x * oc.x + oc.z * oc.z - 0.16, disc = b * b - 4 * a * cc; if (disc < 0) return null;
  const t = (-b - Math.sqrt(disc)) / (2 * a); if (t < 0 || t > best) return null; const y = origin.y + dir.y * t - u.pos.y; if (y < 0 || y > top) return null; return { t, head: y > top - 0.28 }; }
// nişangâhın gösterdiği nokta (kamera ışını; duvarlar ve karakterler)
function crossPoint(maxT = 250) { const o = GBK.yer(), d = camDir(), minT = o.distanceTo(player.pos) * 0.9; let best = rayBoxes(o, d, maxT).t;
  for (const u of allUnits()) { if (u === player || !u.alive) continue; const h = rayUnit(u, o, d, best); if (h && h.t > minT) best = h.t; }
  { const v = vehicles.length ? ARAC.isin(o, d, best, player.vehicle) : null; if (v && v.t > minT) best = v.t; }
  return o.clone().addScaledVector(d, Math.min(best, maxT)); }
// nişan yardımı mermiyi bükmez: nişangâh görünen düşmanın üstündeyken bakış hızı düşer (yalnız dokunmatik)
// (118) kurmalı tüfek ve pompalıda "Bırak": basılıyken yalnız nişan alınır, parmak kalkınca ateş edilir. Parmağı kaldırmadan (menü, silah değişimi) kesilen basış ateş etmez
function birakAtes(p, tet, dt) { const G = GUNS[p.gun]; if (!G?.tek || G.fuze || p.vehicle || (G.sacma ? settings.pomAtes : settings.kurAtes) !== 'birak') { p.brkB = 0; p.brkP = ''; return false; } if (p.brkB > 0) p.brkB -= dt; if (tet) p.brkP ||= p.gun; /* basış hangi silahla başladıysa */ else { if (p.brkP === p.gun && ATS.kalk && !(mouseDown || btnHeld.fire) && !p.atesK && !p.holstered && !p.downed && !p.bicakta) p.brkB = .35; p.brkP = ''; } return true; }
// (118) duvar engeli: üçüncü şahısta namlunun önü kapalıysa (mermi duvara gidecekse) nişangâhta kırmızı çarpı
const DVE = { n: 0, on: false, e: null, a: new V3(), b: new V3() }; function duvarBak() { if (++DVE.n % 5) return; const p = player; let o = null; if (settings.duvarE !== false && p?.alive && !p.downed && !p.vehicle && !p.climb && p.state === 'ground' && !p.fpp && elHal(p) === 'silah' && !GUNS[p.gun]?.fuze && !(OPTIK.s.ads && OPTIK.tppGec() >= .6)) { const h = crossPoint(GUNS[p.gun].range), a = DVE.a.set(p.pos.x, p.pos.y + (p.stance === 2 ? .35 : p.stance === 1 ? 1.05 : 1.45), p.pos.z), d = DVE.b.copy(h).sub(a), L = d.length(), t = L > 1.2 ? rayBoxes(a, d.divideScalar(L), L).t : L; if (t < L - .6 && t < 12) o = 1; } if (!!o !== DVE.on) { DVE.on = !!o; (DVE.e ||= $('duvX')).classList.toggle('on', DVE.on); } }
const YVS = { on: false, n: 0 }; function yavasBak() { duvarBak(); if (!TOUCH || settings.aimAssist === false || !player?.alive || player.downed || elHal(player) !== 'silah') { YVS.on = false; return; } if (++YVS.n % 4) return; const o = GBK.yer(); YVS.on = yavaslat(units.bots.filter(u => u.alive && u.team !== 'oyuncu' && u.rig.root.visible), o, camDir(), u => { const q = u.pos.clone(); q.y += u.stance === 2 ? 0.3 : 1.2; return los(o, q) && !(SISLER.L.length && SISLER.kapali(o, u.pos)); }); }
function spreadMul(p, moving) { const z = SCOPES[p.scope][1]; return (adsOn() ? (z >= 2 ? 0.19 : 0.32) : p.fpp ? 0.85 : 1) * (moving ? 1.4 : 1) * (p.stance ? 0.7 : 1) * (p.onGround ? 1 : 2.5) * (1 + p.recoil) * (GUNS[p.gun].sacma ? 1 : !moving && p.recoil < 0.06 ? 0.22 : 0.6); } // duran oyuncunun ilk mermisi nişangâhın gösterdiği yere gider
function shoot(shooter, origin, dir, gun, spreadMul = 1, tracerFrom = null) {
  if (shooter === player) xhAc(gun);
  const g = shooter === player ? gst(gun) : GUNS[gun]; dir = dir.clone(); const sp = g.spread * spreadMul;
  dir.x += rand(-sp, sp); dir.y += rand(-sp, sp); dir.z += rand(-sp, sp); dir.normalize();
  const wb = rayBoxes(origin, dir, g.range); let best = wb.t, hitU = null, head = false;
  for (const u of shooter.team === 'dusman' ? [...allUnits(), ...vekiller()] : allUnits()) { if (u === shooter || !u.alive || shooter.team === u.team) continue; // takım içi hasar yok
    const h = rayUnit(u, origin, dir, best); if (h) { best = h.t; hitU = u; head = h.head; } }
  const va = vehicles.length ? ARAC.isin(origin, dir, best, shooter.vehicle) : null; if (va) { best = va.t; hitU = null; }
  const hd = EGT.acik ? EGT.isin(origin, dir, best) : null; if (hd) { best = hd.t; hitU = null; } // eğitim alanının hedefleri
  let helmetCut = 1;
  const end = origin.clone().addScaledVector(dir, best);
  if (wb.b?.kapi && best === wb.t && !hitU && (shooter === player || !MC.acik)) KAPI.mermi(wb.b.kapiNo, origin, dir);
  if (shooter === player || origin.distanceTo(camera.position) < 170) tracer(tracerFrom || origin, end, shooter.gun, DS.silahDesen(shooter.rig?.ds, gun)); if (CAM.acik && (shooter === player || !MC.acik)) CAM.mermi(origin, end, shooter === player);
  if (hitU && MC.acik) { impact(end, sahada() ? 'et' : 'beton'); if (shooter === player && sahada()) MC.vur(hitU, origin, dir, head); }
  else if (hitU) { const mesafe = Math.max(0, (best / g.range - .5) * 2);
    const dmg = g.dmg * (1 - .25 * mesafe) * (head ? 2.2 : 1) * (shooter.team === 'dusman' && hitU.team === 'oyuncu' ? .21 * (g.bot || g.dmg) / g.dmg : 1);
    let dd = dmg; if (head && hitU.helmet && hitU.helmet.dur > 0) { dd *= 1 - [0, 0.3, 0.4, 0.55][hitU.helmet.lvl]; hitU.helmet.dur = Math.max(0, hitU.helmet.dur - dmg * 0.6); if (hitU.helmet.dur <= 0 && hitU === player) msg('Kask kırıldı!', 1.5); }
    if (shooter === player && hitU.kukla && !hitU.downed) dd = keskinHasar(gun, dd, 999, head); hitU.sonKf = head; const done = hitU.damage(dd, shooter, origin, 'mermi'); impact(end, 'et'); if (shooter === player) { player.dmgDone += Math.min(done, 120); hitMarker(!hitU.alive, undefined, head); DUS.isabet(hitU, best); vurEfekt(hitU, DS.silahDesen(player.rig.ds, gun)); } }
  else if (hd) { impact(end, hd.h.tur === 'daire' ? 'beton' : 'metal'); if (shooter === player) hitMarker(false, undefined, EGT.vuruldu(hd)); }
  else if (va) { impact(end, 'metal'); if (sahada() && (shooter === player || !MC.acik)) { ARAC.vuruldu(va.v, g.bot || g.dmg, shooter === player ? origin : null, dir, va.las); } }
  else if (best < g.range - 0.5) impact(end, wb.b?.mat === 'metal' ? 'metal' : 'beton');
  // mermi vızıltısı (oyuncunun yakınından geçerse)
  if (shooter !== player && player && player.alive) { const pc = player.pos.clone().add(new V3(0, 1.5, 0)); const t = clamp(_t.subVectors(pc, origin).dot(dir), 0, best); const cp = origin.clone().addScaledVector(dir, t); if (cp.distanceTo(pc) < 2.5 && !hitU) play('mermi_vizilti', cp, 0.6); }
  noise(origin, g.namlu === 'susturucu' ? 32 : 150);
}
let hitTO = 0, kafaT = 0;
// kafa: merminin kafaya geldiğini sunucu (çevrimdışında oyun) söyler. İşaret kırmızı ve biraz büyük olur, kısa metalik tık çalar
function hitMarker(kill, id, kafa) { const h = $('hit'), p = player, t = performance.now(); if (kafa) { if (t - kafaT > 60) play('kafa_tik', null, .95, rand(.97, 1.04)); kafaT = t; } const kz = t - kafaT < 260; id ??= p ? DS.oldurenDesen(p.rig.ds, p.gun, elHal(p) === 'silah' ? 'mermi' : elHal(p)) : ''; h.style.filter = id ? `drop-shadow(0 0 2px ${DS.renkler(id)[0]}) drop-shadow(0 0 5px ${DS.renkler(id)[0]})` : ''; if (kz) h.style.filter = 'drop-shadow(0 0 3px #ff1a12)'; h.className = 'hit on' + (kill ? ' k' : '') + (kz ? ' kf' : ''); clearTimeout(hitTO); hitTO = setTimeout(() => h.className = 'hit', kz ? 260 : 140); }

// el bombası
const nades = [], BMBD = { zemin: (x, z, y) => groundAt(x, z, y - .1), kutular: (x, z) => boxesNear(x, z, .1), siper: (p, v) => buyukH && p.z < BEK_Z ? SEHIR.siperBomba?.(p, v) : 0 };
const nadeM = new THREE.MeshStandardMaterial({ color: 0x3b4a2c, roughness: 0.6 });
function throwNade(from, dir, by, uzak, tur = 'nade', ds = by?.rig?.ds) { const sis = tur === 'sis'; if (!uzak && sahada() && MC.acik) MC.m({ k: 'nd', ...(sis ? { tur } : {}), x: from.x, y: from.y, z: from.z, a: dir.x, b: dir.y, c: dir.z }); else if (!uzak && sahada()) TAK.olay('nd', from.x, from.y, from.z, dir.x, dir.y, dir.z); const m = sis ? sisModel() : ASSETS.ElBombasi ? normalized('ElBombasi') : new THREE.Mesh(new THREE.SphereGeometry(0.06, 8, 6), nadeM); if (sis || ASSETS.ElBombasi) DS.bombaUygula(m, ds, sis); m.position.copy(from); scene.add(m); nades.push({ m, v: dir.clone().multiplyScalar(BMB.FIZ.hiz).add(new V3(0, BMB.FIZ.yukari, 0)), t: sis ? SIS.ac : 3.2, by, uzak, sis }); }
function updateNades(dt) {
  for (let i = nades.length - 1; i >= 0; i--) { const n = nades[i], p = n.m.position; n.m.rotation.x += dt * n.v.length() * 0.9; n.m.rotation.z += dt * n.v.length() * 0.4;
    for (let k = Math.max(1, Math.ceil(dt * 60 - .01)), q = dt / k; k > 0; k--) { const vy = n.v.y, c = BMB.ucus(p, n.v, q, BMBD); if (c === 1) { if (vy < -1.5) play('bomba_sekme', p, 0.6); n.v.y = Math.abs(n.v.y) * 0.38; n.v.x *= 0.7; n.v.z *= 0.7; if (n.v.y < .4) n.v.y = 0; } else if (c === 2) { if (n.v.nx) n.v.x *= -0.45; else n.v.z *= -0.45; play('bomba_sekme', p, 0.6); } if (!KL56.d) KL56.sek(p, n.v); }
    n.t -= dt; if (n.t <= 0) { scene.remove(n.m); nades.splice(i, 1); if (n.sis) { if (!MC.acik || !sahada()) SISLER.ekle(p.clone()); } else if (!MC.acik || !sahada()) explosion(p.clone(), 8, n.uzak ? 0 : 120, n.by); } }
}


// yağma
const loot = [];
const LOOT_T = { med: ['İlk yardım çantası', 0xd23b3b], ammo: ['Mermi kutusu', 0xc9a33a], nade: ['El bombası', 0x4b6b2e], armor: ['Zırh (Sv.2)', 0x3d6fb3], armor3: ['Zırh (Sv.3)', 0x2b3036], helmet1: ['Kask Sv.1', 0x7a7458], helmet2: ['Kask Sv.2', 0x6b6f45], kamo_t: ['Kamuflaj · Toprak', 0x8a6a45], kamo_y: ['Kamuflaj · Yeşil', 0x5d6b38], helmet3: ['Kask Sv.3', 0x2f3a2a], x3: ['3x dürbün', 0x1e2a33], x4: ['4x dürbün', 0x1e2a33], x6: ['6x dürbün', 0x1e2a33], x8: ['8x dürbün', 0x1e2a33], ...Object.fromEntries(Object.entries(ESYA).filter(([k]) => k !== 'med' && k !== 'nade' && k[0] !== 'x').map(([k, v]) => [k, [v[0], 0x555555]])) };
const CANTA_KAP = { canta2: 250, canta3: 350 }; LOOT_T.canta2 = ['Sırt çantası Sv.2 · 250 yer', 0x2b2f33]; LOOT_T.canta3 = ['Sırt çantası Sv.3 · 350 yer', 0x8a7a5a];
const LOOT_MODEL = { med: 'Ilkyardim_Kutu', ammo: 'Mermi_Kutusu', enerji: 'Enerji_Icecegi' }, _lm = {};
// yerdeki eşyanın gerçek modeli (tek kez kurulur, sonra paylaşılır)
function lootModel(kind) { if (!_lm[kind]) { let o; const k = kind.startsWith('m_') ? 'mermi' : kind; if (kind === 'm_Fuzeatar') o = FUZE.fuzeModel(); else if (k === 'mermi') o = fisekYigini(CAP[kind.slice(2)], mermiRenk(kind.slice(2))); else if (k === 'bandaj') o = sargiBezi(); else if (CANTA_KAP[k]) o = sirtCantasi(k === 'canta2' ? 'kucuk_siyah' : 'buyuk_col'); else if (LOOT_MODEL[k]) o = ASSETS.Techizat.scene.getObjectByName(LOOT_MODEL[k]).clone(); else if (k === 'nade') o = normalized('ElBombasi'); else if (k === 'sis') o = sisModel(); else if (k.startsWith('kamo_')) o = kamoModel(k); else if (k.startsWith('helmet')) { o = ASSETS.Kask.scene.clone(true); if (k === 'helmet1') o.traverse(m => { if (m.isMesh) { m.material = m.material.clone(); m.material.color.set(0xc9b48a); } }); if (k === 'helmet3') o.traverse(m => { if (m.isMesh) { m.material = m.material.clone(); m.material.color.set(0x59614a); } }); } else if (k === 'armor') o = yelekModel(); else if (k === 'armor3') { o = yelekModel().clone(true); o.traverse(m => { if (m.isMesh) { m.material = m.material.clone(); m.material.color?.multiplyScalar(.45); } }); } else if (durbunMu(k) && DR.hazir()) o = DR.model(k); else o = ekModel(k === 'yan' ? 'kirmizi' : k);
    const b = new THREE.Box3().setFromObject(o), c = b.getCenter(new V3()), z = b.getSize(new V3()), hedef = k === 'armor' || k === 'armor3' ? 0.6 : kind === 'm_Fuzeatar' ? .95 : k === 'mermi' ? 0.31 : k === 'bandaj' ? 0.21 : k === 'canta2' ? 0.5 : k.startsWith('kamo_') ? 0.62 : k === 'canta3' ? 0.62 : k.startsWith('helmet') ? 0.38 : LOOT_MODEL[k] === 'Mermi_Kutusu' ? 0.34 : k === 'med' ? 0.38 : { kirmizi: 0.17, yan: 0.18, x6: 0.32, x8: 0.36 }[k] || 0.27, g = new THREE.Group(), f = hedef / Math.max(z.x, z.y, z.z); o.position.sub(c); g.add(o); g.scale.setScalar(f); g.traverse(m => { if (m.isMesh) m.castShadow = true; }); g.userData.yar = z.y * f / 2; _lm[kind] = g; }
  const m = new THREE.Group(); m.add(_lm[kind].clone()); m.children[0].position.y = _lm[kind].userData.yar + 0.004; return m; }
// yerdeki eşya modelleri maç başlamadan kurulur ve dokuları yüklenir: ilk yeleğe yaklaşınca 22 ms'lik takılma oluyordu
const dokuIsit = m => { for (const a in m) if (m[a]?.isTexture && m[a].image) renderer.initTexture(m[a]); };
function ganIsindir(g) { for (const k of new Set(loot.map(l => l.kind))) { if (k.startsWith('w_')) continue; try { const m = lootModel(k); m.traverse(o => { if (!o.isMesh) return; for (const q of [].concat(o.material)) dokuIsit(q); }); g?.add(m); } catch (e) { console.warn('eşya modeli', k, e.message); } } }
const lootAd = k => k === 'm_Fuzeatar' ? 'Güdümlü füze' : k.startsWith('m_') ? CAP[k.slice(2)] + ' mermi' : k.startsWith('w_') ? SILAH[k.slice(2)].ad + ' · ' + KV.turAd[SILAH[k.slice(2)].tur] : LOOT_T[k][0];
let lootNo = 0, lootCanli = false; const yeniId = () => (lootCanli ? (TAK.no(NET.gid) || 1) + '_' : '') + ++lootNo;
function spawnLoot(kind, x, z, y = 0, n = 1, id = null, tembel = 0) { kind = yerelAd(kind); const uzak = id != null; id ??= yeniId(); if (MC.acik && lootCanli && !uzak && z < BEK_Z) return void MC.m({ k: 'at', e: agAd(kind), n, x, y, z }); if (lootCanli && !uzak && z < BEK_Z) TAK.olay('dr', kind, x, z, y, n, id); const w = kind.startsWith('w_'); if (w && !ASSETS[kind.slice(2)]) return; const l = { m: yerTut(x, y, z), kind, n: w ? 1 : n, id, tembel }; lootEkle(l); if (!tembel) lootKur(l); }
// Maç başındaki binlerce eşyanın modeli yalnız yaklaşınca kurulur, uzaklaşınca silinir (telefon belleği ve çizim sayısı)
const yerTut = (x, y, z) => ({ yok: 1, position: new V3(x, y, z), rotation: { y: 0 }, userData: {} }), _ls = {};
const adaAlt = new Map();
function lootKur(l) { const { x, z } = l.m.position;
  // Yakına gelince akıştaki kat/rampa verisini kullan. Üst kattaki eşyayı araziye indirme.
  const hamY = l.m.position.y, ada = dunyaAd === 'ada' && !l.masa && z < BEK_Z;
  const kat = ada ? groundAt(x, z, hamY - .34) : hamY;
  const y = ada && kat >= hamY - 2.4 ? kat : hamY, w = l.kind.startsWith('w_'), ad = l.kind.slice(2); let m; if (w) { m = (_ls[ad] ||= normalized(ad)).clone(); DR.tak(m, ad, 'kirmizi', false, false, true); m.rotation.set(0, rand(0, 6.28), Math.PI / 2, 'YXZ'); m.position.set(x, y + 0.012 - SILAH[ad].kutu[0][0], z); m.userData = { yerde: 1 }; } else { m = lootModel(l.kind); m.position.set(x, y, z); m.rotation.y = l.donus ??= rand(0, 6.28); } if (l.masa) { m.rotation.y = l.aci || 0; if (!w) m.children[0].position.y -= .004; else m.position.y -= .012; scene.add(m); l.m = m; return; } if (ada) {
    // Düşey eksendeki dönüş taban yüksekliğini değiştirmez. Modeli bir kez ölç.
    let alt = adaAlt.get(l.kind);
    if (alt === undefined) {
      alt = new THREE.Box3().setFromObject(m, true).min.y - m.position.y;
      if (Number.isFinite(alt)) adaAlt.set(l.kind, alt);
    }
    if (Number.isFinite(alt)) m.position.y = y + .004 - alt;
  }
  m.userData.zy = hamY; scene.add(m); l.m = m; }
function lootBirak(l) { if (l.masa) { const [x, y, z] = l.yer; lootModelSil(l); l.m = yerTut(x, y, z); return; } const p = l.m.position; lootModelSil(l); l.m = yerTut(p.x, l.m.userData.zy, p.z); }
const lootAlindi = l => { if (lootCanli && l.id != null) TAK.olay('al', String(l.id)); };
let alSay = 0; const esyaCikar = l => { alSay++; if (l.masa) return YERDE.alindi(l); lootAlindi(l); YERDE.alindi(l); if (l.sandik) return; lootSil(l); loot.splice(loot.indexOf(l), 1); }; // sandık eşyasını sandık kendi listesinden düşer
const lootYakin = new Set();
// Ganimetin x/z konumu sabittir. Hücre, model boşaltıldığında da kaydı tutar.
// Önceki karede görünür olanları da işle ki hızlı yolculukta eski modeller kalksın.
const lootHucre = new Map(), LT_BOY = 32;
function lootEkle(l) {
  loot.push(l);
  const p = l.m.position, k = Math.floor(p.x / LT_BOY) * 65536 + Math.floor(p.z / LT_BOY);
  let grup = lootHucre.get(k);
  if (!grup) lootHucre.set(k, grup = new Set());
  grup.add(l);
  l.hucre = k;
  if (!l.tembel) lootYakin.add(l);
}
function lootSil(l) {
  const grup = lootHucre.get(l.hucre);
  if (grup && grup.delete(l) && !grup.size) lootHucre.delete(l.hucre);
  lootModelSil(l);
}
function lootModelSil(l) { lootYakin.delete(l); if (!l.m.yok) scene.remove(l.m); }
function lootAday(bak, p, mesafe) {
  let n = 0;
  for (const l of lootYakin) bak[n++] = l;
  const x1 = Math.floor((p.x + mesafe) / LT_BOY), z1 = Math.floor((p.z + mesafe) / LT_BOY);
  for (let x = Math.floor((p.x - mesafe) / LT_BOY); x <= x1; x++) {
    for (let z = Math.floor((p.z - mesafe) / LT_BOY); z <= z1; z++) {
      const grup = lootHucre.get(x * 65536 + z);
      if (grup) for (const l of grup) if (!lootYakin.has(l)) bak[n++] = l;
    }
  }
  bak.length = n;
}
const alZorla = l => { l.at = l.dolu = l.ist = l.oto = 0; keys.KeyF = true; try { pickUp(l); } finally { keys.KeyF = false; } }; // oyuncu kendisi seçti
const LT_O = [], LT_Y = [], LT_B = [], LT_N = []; // her karede yeniden kullanılır
function updateLoot(dt) {
  let near = null, ws = null, wo = null; const ote = LT_O, Y = LT_Y, bak = LT_B, mesafe = TOUCH ? 42 : 56, lg2 = mesafe * mesafe;
  ote.length = Y.length = 0;
  lootAday(bak, player.pos, mesafe);
  let kur = TOUCH ? (kalite.inisSn > 0 || kalite.koruma ? 1 : 3) : 5;
  const ilkKur = kur, sonKur = TOUCH ? performance.now() + 1 : Infinity;
  for (const l of bak) { const w = l.kind.startsWith('w_'), ldx = l.m.position.x - player.pos.x, ldz = l.m.position.z - player.pos.z, ld2 = ldx * ldx + ldz * ldz, lg = ld2 < (l.masa ? EGT.acik ? 625 : 256 : lg2) && (ld2 < 36 || Math.abs(l.m.position.y - player.pos.y) < 2.6); if (l.m.yok) { if (!lg) continue;
      // Hemen alınabilecek eşya uzaktaki modelleri beklemez.
      if ((kur <= 0 || (TOUCH && kur < ilkKur && performance.now() >= sonKur)) && (ld2 >= 4.84 || Math.abs(l.m.position.y - player.pos.y) >= 2.2)) continue;
      kur--; lootKur(l); } else if (!lg && l.tembel && (ld2 > lg2 * 1.2 || player.state === 'air')) { lootBirak(l); continue; } if (lg || l.tembel) lootYakin.add(l); else lootYakin.delete(l); if (l.m.visible !== lg || l.m.matrixWorldAutoUpdate !== lg) { l.m.visible = l.m.matrixWorldAutoUpdate = lg; } if (lg && !l.m.yok) nesneLod(l.m); if (ld2 < 4.84 && player.alive && (l._d = l.m.position.distanceTo(player.pos)) < 2.2) { Y.push(l); if (w) { if (!ws || l._d < ws._d) ws = l; if (settings.autoPick && !(l.ist && performance.now() - l.ist < 900) && silahOto(l) && (!wo || l._d < wo._d)) wo = l; } else { if (!near || l._d < near._d) near = l; if (l.dolu && l.doluT && performance.now() - l.doluT > 3000) l.dolu = l.doluT = 0; /* (121) çantada yer açıldıysa yeniden denenir */ if (settings.autoPick && !l.at && !l.dolu && !(l.kind.startsWith('helmet') && !settings.autoHelmet) && !(l.ist && performance.now() - l.ist < 900) && otoAlinir(player, l.kind, DB.uyar)) ote.push(l); } } }
  yakinSilah = near ? null : ws; YERDE.guncelle(player.downed ? LT_N : Y); yakinEsya = Y[0] || null; // liste yakından uzağa sıralı
  if (keys.KeyF && yakinEsya) alSirala(yakinEsya, true); else if (!player.downed) otoTopla(wo, ote, Y); alAdim(dt); }
// (115) kendiliğinden toplama sakin: eşyanın yanında kısa süre durulur, sonra teker teker alınır (elle dokunulan hemen alınır)
const OTO_AL = { silah: 700, esya: 450, araSilah: 1100, ara: 650, son: 0, kare: 0 };
function otoTopla(wo, ote, Y) { const n = performance.now(); OTO_AL.kare++; for (const l of Y) { if (l.gorS !== OTO_AL.kare - 1) l.gorI = n; l.gorS = OTO_AL.kare; } if (n < OTO_AL.son || ALS.is || ALS.L.length || mouseDown || btnHeld.fire || adsOn()) return; let l = wo && n - wo.gorI >= OTO_AL.silah ? wo : null; if (l) player.silIst = n; else { let d = 1e9; for (const o of ote) if (n - o.gorI >= OTO_AL.esya && o._d < d) { d = o._d; l = o; } } if (!l) return;
  l.oto = 1; OTO_AL.son = n + (l === wo ? OTO_AL.araSilah : OTO_AL.ara); if (!alSirala(l, false)) { l.gorI = n + 1500; if (l.dolu) { l.doluT = n; OTO_AL.son = n + 60; } } // alınamayan eşya sırayı tıkamaz
}
let yakinSilah = null, yakinEsya = null;
// yerdeki silah: eldeki uzun silahın yerine geçer, eski silah yere bırakılır
function silahAl(l) { const p = player, ad = l.kind.slice(2); if (!p.alive || (!l.onay && (p.downed || p.vehicle || p.state !== 'ground'))) return; const var_ = p.slots.indexOf(ad); esyaCikar(l); play('esya_al', null, 0.7); alHareket(p, l);
  if (var_ === 2) { const once = p.ammo[ad][1]; p.ammo[ad][1] += GUNS[ad].mag * 2; mermiKirp(p, 'm_' + ad, l.el, once); msg(SILAH[ad].ad + ' mermisi alındı', 1.4); updateHud(true); return; }
  // aynı silahtan iki tane taşınabilir: ikincisi kendi şarjörü ve eklentileriyle öbür yuvaya girer (ikiz.js)
  const bosY = ad === 'M1911' ? 2 : p.slots[0] ? p.slots[1] ? -1 : 1 : 0, ey = l.yv ?? IKZ.elYuva(p), i = bosY >= 0 ? bosY : ey === 1 ? 1 : 0, eski = p.slots[i], eldeki = p.gun === 'YOK' || (!!eski && ey === i), f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw));
  if (eski) { yuvaBosalt(p, i); (p.elle ||= {})['w_' + eski] = performance.now() + 30000; if (!EGT.acik) spawnLoot('w_' + eski, p.pos.x + f.x * 0.8, p.pos.z + f.z * 0.8, p.pos.y); } p.slots[i] = ad; const ikz = IKZ.ikizMi(p); if (ikz) p.ikz = { i, mag: GUNS[ad].mag, ek: {}, tk: {} }; else if (!p.ammo[ad]) mermiEkle(p.ammo, ad, GUNS[ad].fuze ? 0 : GUNS[ad].mag, ad === 'AWM' && MC.B?.hr === 'canakkale' && String(l.id)[0] === 'h' ? 0 /* 15 yedek sandıktaki mermi kutusunda */ : Math.min(60, Math.round(GUNS[ad].yed * 0.6))); if (AR.acik) AR.mermi(ad, l.mer);
  if (ad === 'AWM' && MC.B?.hr === 'canakkale' && String(l.id)[0] === 'h') { p.scopes.push('x8'); if (!p.tk?.AWM?.a) DB.tak('AWM', 'x8', false); } /* yardım sandığındaki AWM 8x takılı gelir */ p.rig.yuvalar = p.slots; IKZ.uygula(p, IKZ.isaret(p, i), g => donat(p, g, DB, ekDegisti)); DB.yenile(); yuvaUi();
  if (eldeki) { if (ikz && p.ikz.i === i) IKZ.degis(p); silahSec(ad); p.drawT = .16; p.rig.hizAl = .4; /* yerden alınan silah anında elde: 0,16 sn sonra ateşe hazır */ } else p.rig.attachWeapon(p.gun, true); if (ikz) msg(SILAH[ad].ad + ' · ikinci silah alındı', 1.4); updateHud(true); }
// yuvadaki silahın eklentileri ve dürbünü çantaya iner; aynı silahtan ikincisi varsa onun durumu öne geçer
function yuvaBosalt(p, i) { const g = p.slots[i], z = IKZ.bekleyen(p, i); if (z) IKZ.ile(p, ekSok); else { ekSok(g); if (IKZ.ikizMi(p)) IKZ.degis(p); } p.slots[i] = null; p.ikz = null; if (p.tekM) p.tekM[i] = 0; }
// yuva numarasıyla silaha geç (iki yuvada aynı silah olabilir)
function yuvaSec(i) { const p = player, g = p?.slots[i]; if (!g) return; if (!IKZ.bekleyen(p, i)) return switchGun(g); if (p.downed || ARAC.kilitli(p)) return; if (p.holstered) holster(false); IKZ.degis(p); ekDegisti(g); silahSec(g); }
// yerden kendiliğinden alınacak silah: boş yuva varken; eldeki silah asla kendiliğinden değişmez
function silahOto(l) { const p = player, ad = l.kind.slice(2); if (l.masa || p.vehicle || p.state !== 'ground' || (p.elle?.[l.kind] || 0) > performance.now() || performance.now() - (p.silIst || -9e9) < 900) return false; return ad === 'M1911' ? !p.slots[2] : !p.slots[0] || !p.slots[1]; }
// çevrim içi maçta eşyayı ilk alan sunucuda belirlenir: önce sorulur, onay gelince çantaya girer
// (129) yerden alma sıralı ve sakindir: önce eğilir, el eşyaya değdiği an eşya çantaya girer, sonra doğrulur; sıradaki ancak ondan sonra başlar. Elle, F ile, sandıktan ve kendiliğinden almanın hepsi buradan geçer
const ALS = { is: null, L: [] }, alSil = () => { ALS.is = null; ALS.L.length = 0; };
const alVar = l => l.sandik ? true : loot.includes(l) && l.m.position.distanceTo(player.pos) < 3.8;
function alSirala(l, zor) { const p = player; if (!p?.alive || p.downed || p.vehicle || p.state !== 'ground' || ALS.is?.l === l || ALS.L.some(o => o.l === l) || ALS.L.length > 7) return false; const f = keys.KeyF; keys.KeyF = !!zor; let ok; try { ok = alinirMi(p, l); } finally { keys.KeyF = f; } if (ok) ALS.L.push({ l, zor, t: 0, bit: false, sure: l.kind.startsWith('w_') ? AL129.silah : AL129.sure }); return ok; }
function alHareket(p, l, sure) { const n = performance.now(); if (!sure && n - (l.hrk || -9e9) < 4000 || p.state !== 'ground' || p.vehicle) return; const m = l.m?.position, x = m ? m.x : p.pos.x - Math.sin(p.yaw) * .5, y = m ? m.y : p.pos.y, z = m ? m.z : p.pos.z - Math.cos(p.yaw) * .5; if (sure) l.hrk = n; if (p.rig.sade || p.stance === 2 || p.curSpeed >= .1) { al98(p.rig, x, y, z, sure); const D = p.rig.al98; if (D && l.kind.startsWith('w_')) { D.tur = 'silah'; D.ele = p.gun === 'YOK' || !l.kind.endsWith('_M1911') && !!p.slots[0] && !!p.slots[1]; } } else if (p.rig.clips.Pickup && !(p.animLock > 0)) { if (l.sandik && !p.stance && p.rig.clips.Loot_Open) { p.rig.play('Loot_Open', .14, 1.5, true); p.animLock = .85; } else { p.rig.play('Pickup', .12, 1.2, true); p.animLock = .75; } } }
function alAdim(dt) { const p = player; if (!p.alive || p.downed || p.vehicle || p.state !== 'ground') return alSil(); let o = ALS.is; if (!o) { while ((o = ALS.L.shift()) && !alVar(o.l)); if (!o) return; ALS.is = o; alHareket(p, o.l, o.sure); } o.t += dt; if (!o.bit && o.t >= o.sure * AL129.an) { o.bit = true; const l = o.l, c = alSay, n = performance.now(); if (alVar(l)) { if (o.zor && !l.sandik) alZorla(l); else pickUp(l); if (alSay !== c) { if (l.sandik) SANDIK.cikar(l.id); } else if (!o.zor) { l.gorI = n + 1500; if (l.dolu) l.doluT = n; } } } if (o.t >= o.sure) ALS.is = null; }
function alinirMi(p, l) { const k = l.kind, zor = keys.KeyF || l.sandik; if (!p.alive || p.downed || p.vehicle || p.state !== 'ground') return false; if (k.startsWith('w_')) return true; if (zor ? elleDolu(p, k) : p.esya[k] >= TASI[k] || (k.startsWith('m_') && mermiDolu(p, k))) { if (zor) msg('Bundan daha fazla taşınmaz', 1.4); return false; } /* sınır yalnız kendiliğinden toplamada; elle alınan her zaman girer */ if (!zor && (ESYA[k] && !sigar(p, k, l.n || 1, otoYuk(p)) || ((k === 'ammo' || k.startsWith('m_')) && otoYuk(p) >= p.kapasite))) { if (!l.dolu) msg('Çanta dolu', 1.2); l.dolu = 1; return false; }
  if ((k === 'armor' && p.armor >= 50) || (k === 'armor3' && p.armor >= 100)) { if (zor) msg('Zırhın sağlam', 1.2); return false; } if (k.startsWith('helmet') && +k.slice(-1) <= p.helmet.lvl && p.helmet.dur > (+k.slice(-1) === p.helmet.lvl ? 60 : 0)) { if (zor) msg('Daha iyi bir kaskın var', 1.2); return false; } if (durbunMu(k) && !DB.alinir(p, k)) { if (zor) msg('Bu dürbün sende var', 1.2); return false; } if (k.startsWith('kamo_') && p.kamo === kamoNo(k)) { if (zor) msg('Bu kamuflaj üstünde', 1.2); return false; } if (CANTA_KAP[k] <= p.kapasite) { if (zor) msg('Çantan bundan küçük değil', 1.2); return false; } return true; }
function pickUp(l) { const p = player, k = l.kind; if (MC.acik && !l.onay && !l.deneme) { const n = performance.now(); if (n - (l.ist || -9e9) > 900 && alinirMi(p, l)) { l.ist = n; l.yv = IKZ.elYuva(p) === 1 ? 1 : 0; MC.m({ k: 'al', id: String(l.id), yv: l.yv, el: keys.KeyF || l.sandik ? 1 : undefined }); } return; } if (!l.onay) l.el = keys.KeyF || l.sandik ? 1 : 0; /* elle mi alındı */ if (l.onay && k.startsWith('helmet')) { p.helmet = { lvl: 0, dur: 0 }; } if (l.onay && (k === 'armor' || k === 'armor3')) p.armor = 0; if (k.startsWith('w_')) return silahAl(l); if (!MC.acik && !alinirMi(p, l)) return;
  if (k === 'ammo') { for (const g of p.slots) if (g && !GUNS[g].fuze) p.ammo[g][1] += Math.ceil(GUNS[g].mag * (g === 'M249' ? 0.5 : 2)); } else if (k.startsWith('m_')) { mermiEkle(p.ammo, k.slice(2), 0, l.n); mermiKirp(p, k, l.el, p.ammo[k.slice(2)][1] - l.n); } else if (k === 'armor') { if (l.sandik && p.armor >= 50) return msg('Zırhın sağlam', 1.2); p.armor = 50; } else if (k === 'armor3') { if (l.sandik && p.armor >= 100) return msg('Zırhın sağlam', 1.2); p.armor = 100; } else if (ESYA[k] && !durbunMu(k)) { { const v = p.esya[k] || 0; p.esya[k] = Math.max(v, Math.min(l.el ? TAVAN : TASI[k] || TAVAN, v + (l.n || 1))); } if (EK_YUVA[k]) { const y = EK_YUVA[k], g = [p.gun, ...p.slots].find(g => g && YUVALAR[g].includes(y) && !p.ekler[g]?.[y]); if (g) { p.esya[k]--; (p.ekler[g] ||= {})[y] = k; ekDegisti(g); msg(`${ESYA[k][0]} · ${SILAH[g].ad} silahına takıldı`, 1.6); } else if (IKZ.ikizMi(p) && YUVALAR[p.slots[0]].includes(y) && !p.ikz?.ek[y]) { p.esya[k]--; IKZ.ile(p, g => { (p.ekler[g] ||= {})[y] = k; ekDegisti(g); }); msg(`${ESYA[k][0]} · ikinci ${SILAH[p.slots[0]].ad} silahına takıldı`, 1.6); } } }
  if (CANTA_KAP[k]) { if (CANTA_KAP[k] <= p.kapasite) { if (keys.KeyF || l.sandik) msg('Çantan bundan küçük değil', 1.2); return; } p.kapasite = CANTA_KAP[k]; for (const q of loot) q.dolu = 0; p.rig.canta55 = 1; p.rig.giy({ ...p.rig.eq, canta: ayiMi(p.rig.eq?.canta) ? (k === 'canta2' ? 'ayi1' : 'ayi3') : fcantaMi(p.rig.eq?.canta) ? (k === 'canta2' ? 'firavun1' : 'firavun3') : k === 'canta2' ? 'kucuk_siyah' : 'buyuk_col' }); msg(`${lootAd(k).split(' · ')[0]} takıldı`, 1.6); }
  if (k.startsWith('kamo_')) { p.kamo = kamoNo(k); kamoGiy(p.rig, p.kamo); msg(`${lootAd(k)} giyildi`, 1.8); }
  if (l.kind.startsWith('helmet')) { const lv = +l.kind.slice(-1); if (lv <= p.helmet.lvl && p.helmet.dur > 0) { if (l.sandik) return msg('Daha iyi bir kaskın var', 1.2); if (!keys.KeyF) return; } p.helmet = { lvl: lv, dur: 100 }; if (!settings.hideHelmet && !p.fpp && !(mouseDown || btnHeld.fire || aimHeld)) JST.is(p, 'Kask_Tak', 1.15); if (uni55.acik) { (MC.KASK55 ||= {})[MC.B?.ben] = lv; kask55(p.rig, lv); } msg('Kask Sv.' + lv + ' takıldı' + (settings.hideHelmet ? ' (gizli)' : ''), 1.6); }
  if (durbunMu(k)) { if (!DB.alinir(p, k)) { if (l.sandik) return msg('Bu dürbün sende var', 1.2); if (!keys.KeyF && !l.onay) return; p.scopes.push(k); } else DB.al(k); }
  esyaCikar(l); play('esya_al', null, 0.6); alHareket(p, l); updateHud(true); }

// ------------------------------------------------------------------ araçlar
const vehicles = [];
// Modeller, sürüş, koltuklar, kamera ve araç HUD'u arac.js'te; burada yalnız oyuna bağlanır
const ARAC = aracKur({ uzK: () => sinir(settings.tppUz, .7, 1.6, 1), harita: () => dunyaAd, yukle: a => SESLER.yukle(a), katman: (...a) => SESLER.katman(...a), bombaPatla: (...a) => bombaPatla(...a), iz: (q, b, t) => sprite(smokeTex, q, b, t, { color: 0xb9b2a6, grow: .9, vy: .2, op: .55 }), get toprak55() { return HUCUM?.toprak; }, topKat: () => C55.topKat(), kilit1: () => BAK.k, iyiles: () => useMed(), dok: () => DOK, tabanFov: () => tabanFov(), THREE, scene, camera, $, clamp, rand, msg, play, loop, vehicles, units, ASSETS, normalized, loadSet, collide, groundAt, rayBoxes, settings, TOUCH, prof, nok, kutu, get keys() { return keys; }, player: () => player, MC: () => MC, GOS: () => GOS, ozelMi: () => ozelMi(),
  ates: () => mouseDown || btnHeld.fire, aim: () => aimHeld, sars(a, t) { shake.a = Math.max(shake.a, a); shake.t = Math.max(shake.t, t); }, gurultu: q => noise(q, 90), duman: q => sprite(smokeTex, q, 0.9, 1.5, { color: 0x2c2a28, grow: 1.1, vy: 1.5 }),
  boxTop: (x, z, y) => boxTopAt(x, z, y), taslar: (x, z, r, L) => { if (buyukH && z < BEK_Z) SEHIR.taslar?.(x, z, r, L); }, sinir: () => [HALF, HALFZ], disari: (x, z) => buyukH && z < BEK_Z ? SEHIR.sinir(x, z) : -1e3, icte: p => buyukH && p.z < BEK_Z && SEHIR.icte(p), derin: (x, z) => buyukH && z < BEK_Z ? SEHIR.derin(x, z) : 0, havayaBirak(h) { const p = player; p.state = 'air'; p.vel.set(0, -4, 0); p.av = h; p.chute = false; p.climb = null; p.rig.root.visible = true; p.pitch = -.35; $('bChute').innerHTML = PARASUT; $('bChute').style.display = 'block'; }, state: () => state, sahada: () => sahada(), crossPoint: m => crossPoint(m), allUnits: () => allUnits(), rayUnit: (...a) => rayUnit(...a), alev: (...a) => muzzle(...a), tracer: (a, b) => tracer(a, b), impact: (q, m) => impact(q, m), hitMarker: k => hitMarker(k), patla: (q, r, n, u) => explosion(q, r, n, u), duman2: (q, b, t) => sprite(smokeTex, q, b, t, { color: 0x8d8a84, grow: 1.6, vy: .5, op: .75 }), // araç topu, makineli ve uçuş (top51.js, hava51.js)
  birak() { NISK = performance.now() + 450; mouseDown = false; btnHeld.fire = false; aimHeld = false; $('bAim').classList.remove('on'); $('bCrouch').classList.remove('on'); $('bProne').classList.remove('on'); kosKilit(false); joyBirak(); CUB.sifirla(); ARAC.sifirla(); } });
const Vehicle = ARAC.Vehicle;
function updateVehicle(v, dt, inp) { ARAC.sur(v, dt, inp); }

// ------------------------------------------------------------------ giriş
const keys = {}; let mouseDown = false, aimHeld = false, NISK = 0; // NISK: (127) araçtan inince nişan düğmesi bu ana kadar basış almaz (gaz pedalındaki parmak yanlışlıkla nişan açmasın)
// iki kare arasında basılıp bırakılan ateş yutulmasın: bırakma, basışı bir kare gördükten sonra işlenir (kısa dokunuş, düşük kare hızı)
const ATS = { say: 0, an: -1, bek: false, kalk: false, bas() { this.an = this.say; this.bek = this.kalk = false; }, birak() { this.kalk = true; if (this.an === this.say) this.bek = true; else mouseDown = btnHeld.fire = false; }, kare() { this.say++; if (this.bek) { this.bek = false; mouseDown = btnHeld.fire = false; } } };
function tusBas(c, e) { // c: iş adı (tuslar.js); gerçek tuş ayarlardaki eşleşmeden gelir
  keys[c] = true; if (c === 'Ates') { if (state === 'game' && !editing) { mouseDown = true; ATS.bas(); } return; } if (c === 'Nisan') { if (state === 'game' && !editing) aimHeld = true; return; }
  if (state !== 'game' || editing) return; const r = e.repeat; if (ARAC.klavye({ code: c, repeat: r, shiftKey: e.shiftKey })) return; if (r && !/^Key[WASD]$/.test(c)) return;
  if (c === 'KeyR') { if (player.bicakta) bicakBak(); else reloadGun(); } if (c === 'KeyC') setStance(player.stance === 1 ? 0 : 1); if (c === 'KeyZ') setStance(player.stance === 2 ? 0 : 2);
  if (/^Digit[123]$/.test(c)) yuvaSec(+c.slice(5) - 1); if (c === 'SilahSon' || c === 'SilahOnc') { const L = [0, 1, 2].filter(i => player.slots[i]), i = L.indexOf(IKZ.elYuva(player)); if (L.length > 1 || (L.length && i < 0)) yuvaSec(L[(i + (c === 'SilahSon' ? 1 : -1) + L.length) % L.length]); }
  if (c === 'KeyG') nade(); if (c === 'KeyJ') bombaDegis(); if (c === 'KeyH') useMed(); if (c === 'KeyF') { if (!startAct()) useVehicle(); } if (c === 'KeyX') holster(); if (c === 'Goz' && !r) gozBas('fare'); if (c === 'Omuz' && !r) omuzDegis(); if (c === 'ElDurbun' && !r) ELD.bas(); if (c === 'KeyO' && !r) JST.ac(); if (c === 'Incele' && !r && state === 'game') JST.incele(player); if (c === 'KeyQ') egilBas(-1); if (c === 'KeyE') egilBas(1); if (c === 'KeyK' && !r) bicakAl(!player.bicakta); if (c === 'Tab') openBag();
  if (c === 'KeyV') player.fpp = !player.fpp; if (c === 'OtoKos') otoKos(); if (c === 'Space') jump(); if (c === 'KeyM') toggleMap(); if (c === 'KeyB') cycleScope(); if (c === 'YanNisan') DB.yan(); if (c === 'KeyT') toggleFireMode(); if (c === 'Mik' || c === 'Hop') sesDugme(c === 'Mik' ? 'bMic' : 'bSpk'); }
function tusBirak(c) { keys[c] = false; if (c === 'Goz') gozBirak(); if (c === 'Ates') ATS.birak(); if (c === 'Nisan') aimHeld = false; if (c === 'KeyQ') egilBirak(-1); if (c === 'KeyE') egilBirak(1); }
// klavyeden mikrofon/hoparlör: butona dokunmakla aynı yol (izin penceresi ve kanal seçimi dahil)
function sesDugme(id) { const b = $(id); for (const t of ['pointerdown', 'pointerup']) b.dispatchEvent(new PointerEvent(t, { bubbles: true, cancelable: true, pointerId: 77, pointerType: 'mouse' })); b.click(); }
const arayuzAcik = () => editing || CANTA.acik || SANDIK.acik || HARITA.acik || SAYFA.acik || !!document.querySelector('.onay, .arayuzPen.on'); // açıkken fare serbest kalır
const TUS = tuslarKur({ canvas, TOUCH, settings, toast: t => toast(t), oyunda: () => state === 'game' || state === 'spec', arayuz: arayuzAcik, bas: tusBas, birak: tusBirak, kaydet: () => saveSet(), kapat() { if (HARITA.acik) return HARITA.ac(false); if (CANTA.acik) return CANTA.kapat(); if (SANDIK.acik) return SANDIK.kapat(); if (!SAYFA.acik) openPause(); } });
addEventListener('mousemove', e => { if (state === 'game' && document.pointerLockElement === canvas && !arayuzAcik()) look(e.movementX, e.movementY, 0.0022 * settings.fareHiz, 'fare'); });
function adsOn() { return !!(player && aimHeld && !player.bicakta && !player.holstered && player.gun !== 'YOK' && player.alive && player.state === 'ground' && (!player.vehicle || ARAC.silahli(player))); }
function sensNow() { const sx = settings.sx, fp = player.fpp, firing = mouseDown || btnHeld.fire; if (ELD.acik) return (sx.x8 || sx.kirmizi)[0] / 100 * Math.min(1, camera.fov / tabanFov() * 1.25);
  if (OPTIK.s.ads) { const v = sx[player.scope] || sx.kirmizi; return (firing ? v[1] : v[0]) / 100 * (camera.fov / tabanFov()); }
  return (firing ? (fp ? sx.fppOmuz : sx.tppOmuz) : (fp ? sx.fpp : sx.tpp)) / 100 * (player?.vehicle ? ARAC.mg.duyar() : 1); }
// göz butonu (gozbak.js): kendi parmağı yalnız kamerayı çevirir; öteki parmaklar nişan almayı sürdürür
const ELD = elDurbunKur({ $, camera, player: () => player, state: () => state, editing: () => editing || SAYFA.acik, ates: () => mouseDown || !!btnHeld.fire, nisan: () => aimHeld, kosu: () => joy.auto || joy.ust || CUB.depar || !!keys.ShiftLeft, nisanBirak: () => nisanBirak(), ses: on => play('kumas', null, on ? 0.35 : 0.22, on ? 1.15 : 0.95), isin(o, d, en) { let u = Math.min(en, rayBoxes(o, d, en).t); const q = new V3(); for (let t = 2; t < u; t += Math.max(1, t * 0.012)) { q.copy(o).addScaledVector(d, t); if (groundAt(q.x, q.z, 300) > q.y) { u = t; break; } } for (const b of units.bots) { if (!b.alive || !b.rig?.root.visible) continue; q.copy(b.pos).sub(o); q.y += b.stance === 2 ? 0.3 : 1; const t = q.dot(d); if (t > 2 && t < u && q.addScaledVector(d, -t).lengthSq() < 0.7) u = t; } return u < en ? Math.round(u) : 0; } });
const GBK = gozBakKur({ camera, vmCam, rayBoxes, groundAt, uygun: () => state === 'game' && !ELD.acik && !editing && !!player?.alive && player.state !== 'ucak' && !adsOn() && settings.gozB !== false }), gozP = new Set();
// (105) Ali'nin 3. şahıs kamerası (kamera105.js): yaya, serbest düşüş ve paraşüt. 1. şahıs, dürbün ve araç kamerası ortaktır
const suAlt = () => player?.su && player.dalD > .3; /* (131) su altında zemin çarpışması gerçek dipten yüksektir */
const KAM = kamera105({ isin: (o, d, en) => { if (suAlt()) return en; let t = rayBoxes(o, d, en).t; if (vehicles.length) t = Math.min(t, ARAC.isin(o, d, t, null)?.t ?? t); return t; }, zemin: (x, z, y) => suAlt() ? SEHIR.al(x, z) : groundAt(x, z, y - .3), kat: katKes, katYer, it: kamIt });
// kamera duvardan, kirişten, siper toprağından r kadar açıkta tutulur: ince ışın duvara yatık gidince yakın düzlem duvarın içine giriyordu. Kamera geri çekilmez, yalnız yana kayar; sıçrama olmaz
const _kS = new V3();
function kamIt(c, r) { if (suAlt()) return; for (let n = 0; n < 3; n++) { let v = false; for (const b of boxesNear(c.x, c.z, r)) { const y0 = b.y0 ?? -1, dx = c.x - clamp(c.x, b.x0, b.x1), dy = c.y - clamp(c.y, y0, b.h), dz = c.z - clamp(c.z, b.z0, b.z1), d = Math.hypot(dx, dy, dz); if (d >= r - 1e-4 || d < 1e-5) continue; const k = (r - d) / d; c.x += dx * k; c.y += dy * k; c.z += dz * k; v = true; } if (!v) break; }
  if (!buyukH || !SEHIR.siperYer) return; const h = SEHIR.al(c.x, c.z), ust = c.y > h - .46; if (c.y > h + .48 /* torba sırtı .35 */) return; _kS.copy(c); SEHIR.siperYer(_kS, r, ust ? h - .46 : c.y); /* gözü siper ağzının hizasında olan da: yakın düzlemin altı toprağa değmesin */ const d = Math.hypot(_kS.x - c.x, _kS.z - c.z); if (d > 0 && d < (ust ? r + .02 : .4)) { c.x = _kS.x; c.z = _kS.z; } }
// döşeme, rampa ve engebeli zemin: a yüzeyin hangi yanındaysa a'dan b'ye giden nokta o yanda, pay kadar açıkta kalır. Dönen: gidilebilen oran (0-1). Yol döşemenin üstünden geçip öbür ucundan çıksa da bakılır
function katKes(a, b, pay = .2) { let k = 1; const dx = b.x - a.x, dy = b.y - a.y, dz = b.z - a.z, c0 = Math.floor(a.x / BG) * 1000 + Math.floor(a.z / BG), c1 = Math.floor(b.x / BG) * 1000 + Math.floor(b.z / BG); for (let c = c0, n = 0; n < (c1 === c0 ? 1 : 2); n++, c = c1) { const L = fgrid.get(c); if (L) for (const f of L) {
  let t0 = 0, t1 = 1; if (Math.abs(dx) < 1e-9) { if (a.x < f.x0 || a.x > f.x1) continue; } else { const u = (f.x0 - a.x) / dx, v = (f.x1 - a.x) / dx; t0 = Math.max(t0, Math.min(u, v)); t1 = Math.min(t1, Math.max(u, v)); } if (Math.abs(dz) < 1e-9) { if (a.z < f.z0 || a.z > f.z1) continue; } else { const u = (f.z0 - a.z) / dz, v = (f.z1 - a.z) / dz; t0 = Math.max(t0, Math.min(u, v)); t1 = Math.min(t1, Math.max(u, v)); } if (t0 > t1) continue;
  const p = a.y + dy * t0 - katUst(f, a.x + dx * t0, a.z + dz * t0), q = a.y + dy * t1 - katUst(f, a.x + dx * t1, a.z + dz * t1); if (t0 > 0 && Math.abs(p) < pay) { if (p > 0 ? q < p : q > p) k = Math.min(k, t0); continue; } /* kenarına çok yakın girer: yaklaşıyorsa döşemeye girmez */ if (p > 0 ? q < pay : q > -pay && p < 0) k = Math.min(k, p === q ? 1 : clamp(t0 + (t1 - t0) * (p - (p > 0 ? pay : -pay)) / (p - q), t0, 1)); } } return k; }
// kameranın yolunu (a→b) döşeme ya da ince kiriş kesiyorsa: b en çok 1,1 m yükseltilip alçaltılarak açık yol aranır, en az kaydıran seçilir. Duvarda yol bulunmaz: kamera eskisi gibi yaklaşır
const _kY = new V3(), _kD = new V3(), _kL = [];
function katYer(a, b, h) { _kL.length = 0; const ek = y => { const d = y - b.y; if (Math.abs(d) > 1.1) return; for (const q of _kL) if (Math.abs(q - d) < .04) return; _kL.push(d); }, L = fgrid.get(Math.floor(b.x / BG) * 1000 + Math.floor(b.z / BG));
  if (L) for (const f of L) { if (b.x < f.x0 - .3 || b.x > f.x1 + .3 || b.z < f.z0 - .3 || b.z > f.z1 + .3) continue; const t = katUst(f, b.x, b.z); ek(t + .21); ek(t - .21); } for (const q of boxesNear(b.x, b.z, .2)) { const y0 = q.y0 ?? -1; if (q.ray || q.h - y0 > .4) continue; ek(q.h + .21); ek(y0 - .21); }
  _kL.sort((p, q) => Math.abs(p - h) - Math.abs(q - h)); _kY.copy(b); for (const d of _kL) { _kY.y = b.y + d; if (katKes(a, _kY) < 1) continue; _kD.copy(_kY).sub(a); const l = _kD.length(); if (l > .01 && rayBoxes(a, _kD.divideScalar(l), l + .1).t >= l + .1) return d; } return null; }
const katUst = (f, x, z) => { x = clamp(x, f.x0, f.x1); z = clamp(z, f.z0, f.z1); return f.hf ? yama(f, x, z) : f.axis ? f.y0 + (f.y1 - f.y0) * (f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0)) : f.y; };
let kamAli = false; const kamQ = new THREE.Quaternion(), kamG = { x: 0, y: 0, z: 0, yaw: 0, pitch: 0, omuz: 1, uzak: 1, gec: 0, geri: 0, comel: 0, yat: false, hava: 0, havaUzak: 3.9 };
function gozBas(id) { if (kamAli) { if (!GBK.uygun()) return; KAM.tut = true; } else if (!GBK.bas()) return; gozP.add(id); $('bGoz').classList.add('on'); } function gozBirak() { gozP.clear(); GBK.birak(); if (KAM.tut) KAM.birak(); $('bGoz').classList.remove('on'); }
function look(dx, dy, k, id) { if (!player || editing) return; const s = sensNow() * k * (YVS.on ? 0.62 : 1);
  if (kamAli) { const y = -dx, d = -dy * settings.vertMul * (settings.invert ? -1 : 1); // serbest bakışta ateş parmağı dışındaki bütün parmaklar yalnız kamerayı çevirir: karakterin yönü değişmez
    if (KAM.tut && DOK.P.get(id)?.k !== 'fire') { const g = settings.sx.tpp / 100 * k * 1.15; return KAM.serbestBak(y * g, d * g, player.pitch); } return KAM.bak(player, y * s, d * s); }
  if (GBK.tut && gozP.has(id)) { const g = (player.fpp ? settings.sx.fpp : settings.sx.tpp) / 100 * k * 1.3, mt = player.vehicle?.T.tip === 'motor' && !player.koltuk; return GBK.cevir(dx * g, dy * g * settings.vertMul * (settings.invert ? -1 : 1), player.pitch, player.fpp && player.state === 'ground' ? mt ? 1.65 : 2.9 : 0); }
  const ya = -dx * s, pa = -dy * s * settings.vertMul * (settings.invert ? -1 : 1);
  player.yaw += ya; player.pitch = clamp(player.pitch + pa, -1.2, 1.0); }
// (80) Ali: dokunmatik bakış birkaç kareye yayılır (ekran 120 kare, dokunuş 60 kez gelir: kamera kesik dönmesin). Hareketin tamamı uygulanır, kaybolmaz; nişan ve ateşte gecikme çok daha kısadır. Fare ham kalır
// dokunmatik
// joystick: x,y birim çember içinde; büyüklüğü (0-1) hızı belirler: yürüyüşten normal koşuya. Yarım itiş hızlı koşuyu açmaz.
// Parmak üstteki çentiğe (hız çizgisi) kadar YUKARI çekilip orada tutulunca depar başlar, çizginin altına inince biter; çizginin üstündeyken bırakılırsa koşu sürer (joystick'e ya da KOŞ'a dokununca biter). Çizgi oyunda görünmez.
const joy = { id: null, x: 0, y: 0, cx: 0, cy: 0, R: 55, o: 1, auto: false, sprint: false, kilit: false, ust: false, ustT: 0, hz: 88, bx: 0, by: 0, yan: null }; // auto: kendi kendine ileri koşu (KOŞ butonu ya da kilit) · kilit: çizginin üstünde bırakıldı (depar) · ust: parmak şu an çizginin üstünde · hz: çizginin joystick ortasından yüksekliği (px) · yan: dairenin hemen dışında başlayan parmak
const JOYM = joystikMotoru(), aliYaya = () => !!player && player.rig?.sade && !player.vehicle && player.state === 'ground'; // (104) Ali yayayken kendi joystick'i (cubuk104.js) çalışır; araçta ve paraşütte ortak çubuk
const kosEsik = () => 0.86 - 0.0051 * settings.kosHas; // çubuğun ne kadar itilince tam koşuya yaklaşılır: %0: %86, varsayılan %45: %63, %100: %35
function kosUi() { const k = $('bKos'); k.classList.toggle('on', joy.auto); k.setAttribute('aria-pressed', joy.auto); }
function kosKilit(on) { joy.auto = joy.kilit = !!on; kosUi(); }
function otoKos() { const p = player; if (aliYaya() && p.alive && !p.downed) { if (aimHeld) { nisanBirak(); if (CUB.S.kos && CUB.id !== null) return; } return CUB.kos(); } /* (115) · (127) KOŞ'a basınca açık kalan nişan kapanır: ağır yürüyüşte takılmaz */ if (!p || aliYaya() || p.vehicle || p.downed || p.state !== 'ground') return; if (joy.auto) return kosKilit(false); joy.auto = true; joy.kilit = false; kosUi(); } // KOŞ: çömelirken ve yatarken kaldırmaz, sürünmeyi hızlandırır; bırakana kadar ileri koşar; bakış yönü çevirir, çubuğa dokununca biter
const hizEsik = j => Math.max(joy.R + 3, j.height * 0.5); // (84) parmak çentiğin tam üstüne, dairenin dış kenarına çıkmalı; yarım çekmek hızlı koşu açmaz. (76) hızlı koşu çizgisi joystick'in üstündeki çentiktir: herkeste aynı
const joyOlu = () => clamp(settings.joyOlu ?? .12, .04, .3); // ölü bölge: çubuk bundan az itilince karakter kıpırdamaz
const joyUst = () => joy.ust && performance.now() - joy.ustT > 90; // çentikte çok kısa tutulunca hızlı koşar, bırakılınca koşu sürer; değip geçmek açmaz
// koşu hızı herkeste aynı ve sabittir: silah eldeyken %130, silah yokken %140 (istek 117). Ayarı yoktur; yürüyüş, nişan, çömelme ve sürünme etkilenmez
const YAN_DON = .92; // (99) tam yana giderken vücudun döndüğü açı (radyan, ~53°)
const SURUN_K = 1.6; // yatarken KOŞ: sürünme hızı çarpanı
const KOS_K = Object.freeze({ silah: 1.3, bos: 1.4 });
function joyTut(t, serbest) { if (aliYaya()) return; const N = nok(t); let r = kutu($('joy')); if (settings.joyTur === 'sabit') serbest = false; else if (settings.joyTur === 'kayan') { const o = r.width / ($('joy').offsetWidth || r.width) || 1, k = (N.x - r.left - r.width / 2) / o, l = (N.y - r.top - r.height / 2) / o; $('joy').style.translate = `${k}px ${l}px`; r = { left: N.x - r.width / 2, top: N.y - r.height / 2, width: r.width, height: r.height }; serbest = false; } /* kayan: çubuk parmağın bastığı yere gelir */ joy.id = t.identifier; joy.cx = serbest ? N.x : r.left + r.width / 2; joy.cy = serbest ? N.y : r.top + r.height / 2; joy.R = Math.max(34, r.width * 0.39); joy.o = r.width / ($('joy').offsetWidth || r.width) || 1; joy.hz = hizEsik(r); joy.ust = joy.surer = false; joy.bx = N.x; joy.by = N.y; kosKilit(false); joyCek(N); }
function joyCek(N) { let dx = N.x - joy.cx, dy = N.y - joy.cy; const L = Math.hypot(dx, dy), m = joy.R;
  const ust = (joy.ust || Math.hypot(N.x - joy.bx, N.y - joy.by) > 12) && -dy > joy.hz * (joy.ust ? 0.95 : 1) && Math.abs(dx) < -dy * (joy.ust ? 1.1 : 0.75); // yalnız yukarı: yana ya da geri çekmek hızı açmaz
  if (ust && !joy.ust) { const p = player; if (p && p.state === 'ground' && !p.vehicle && !p.downed) { if (p.lean && egKil) leanTo(p.lean); if (settings.vibrate) navigator.vibrate?.(15); } joy.ustT = performance.now(); } const cd = joyUst(); joy.ust = ust; joy.surer = cd || !!joy.surer && L > m * .6; /* (84) hızlı koşarken çubuk hangi yöne kaydırılırsa kaydırılsın hız düşmez; ortaya çekince biter */ // (101) joystik hiçbir karakterde duruşu değiştirmez
  if (L > m) { dx *= m / L; dy *= m / L; } joy.x = dx / m; joy.y = -dy / m; const b2 = Math.min(1, L / m), es = kosEsik(); joy.sprint = b2 >= (joy.sprint ? es - 0.05 : es); $('joyK').style.transform = `translate(${dx / joy.o}px,${dy / joy.o}px)`; }
// dairenin dışında kalan köşe (sol ve alt kenar dahil): buraya basan parmak da joystick'tir; yönü bastığı yerden çekildikçe belli olur
function joyBolge(N) { const r = kutu($('joy')); return r.width > 0 && N.x < r.left + r.width * 1.3 && N.y > r.top - r.height * .35; }
const joyYakin = N => { const r = kutu($('joy')); return r.width > 0 && Math.hypot(N.x - r.left - r.width / 2, N.y - r.top - r.height / 2) < r.width * 0.675; }; // dairenin hemen dışına basan başparmak da joystick sayılır
function joyBirak(kilitle) { const p = player, k = kilitle && joyUst() && p && p.state === 'ground' && !p.vehicle && !p.downed && !p.stance; joy.id = joy.yan = null; joy.x = joy.y = 0; joy.sprint = joy.ust = joy.surer = false; $('joyK').style.transform = ''; $('joy').style.translate = ''; if (k) kosKilit(true); }
const lookT = { id: null, x: 0, y: 0 }, lookTs = new Map(), dugK = new Map(); // dugK: düğmeye basan parmak → başladığı yer; 12 px kayınca kamerayı da çevirir (79)
const btnHeld = {}, DOK = dokunKur({ oyunda: () => state === 'game' || state === 'spec' });
DOK.iz((c, hepsi) => { if (joy.id != null && !c.has(joy.id)) joyBirak(!hepsi); for (const i of lookTs.keys()) if (!c.has(i)) lookTs.delete(i); for (const i of dugK.keys()) if (!c.has(i)) dugK.delete(i); }); // kalkan ya da kaybolan parmak
// (104) Ali'nin joystick'i #joy'un yerinde ve boyutunda durur (yer düzenleme ve boy ayarı ona da geçer)
const CUB = cubuk104Kur({ kap: $('joy'), nok, kutu, olu: () => joyOlu(), tur: () => settings.joyTur || 'serbest', acik: () => state === 'game' && !editing && player?.alive && aliYaya() && $('hud').classList.contains('ali103'), avuc: t => DOK.AVUC.mi(t),
  zemin: h => h === canvas || h === document.body || h === document.documentElement || h.id === 'hud' || h.id === 'look' || h.id === 'joy', kosUi: on => { const k = $('bKos'), v = !!(on || joy.auto); if (k.classList.contains('on') !== v) { k.classList.toggle('on', v); k.setAttribute('aria-pressed', v); } }, titre: () => { if (settings.vibrate) navigator.vibrate?.(12); }, basla: () => { for (const i of [CUB.id]) lookTs.delete(i); } });
DOK.iz((c, hepsi) => { if (hepsi) CUB.sifirla(); }); // uygulama arka plana geçti
function bindTouch() {
  const J = $('joy');
  for (const ev of ['gesturestart', 'gesturechange', 'gestureend']) document.addEventListener(ev, e => e.preventDefault(), { passive: false });
  J.addEventListener('touchstart', e => { for (const t of DOK.benim(e, J)) if (joy.id == null || joy.id === t.identifier || ![...e.touches].some(q => q.identifier === joy.id)) joyTut(t); /* (79) joystick'i tutan parmak dururken değen ikinci parmak onu elinden alamaz */ e.preventDefault(); }, { passive: false });
  // kayan bir listenin (oyunun herhangi bir sayfasında) içinde başlayan parmak engellenmez
  const KAYAR = new WeakMap(); addEventListener('touchstart', e => { for (const t of e.changedTouches) if (!t.target.closest?.('#look,#joy')) KAYAR.set(t.target, !!kaydirilan(t.target)); }, { capture: true, passive: true });
  // Bakış alanı joystick'in soluna ve altına uzanmaz: orada parmak çizim yüzeyine (ya da tıklanmayan bir katmana) değer. Eskiden bu dokunuş boşa gidiyordu, joystick ara sıra tutmuyordu.
  addEventListener('touchstart', e => { if (editing || (state !== 'game' && state !== 'spec') || !player || player.vehicle || aliYaya()) return; for (const t of e.changedTouches) { if (joy.id != null && [...e.touches].some(q => q.identifier === joy.id)) return; /* bırakıldığı duyulmamış eski parmak yeni parmağı engellemez */ const h = t.target; if (h !== canvas && h !== document.body && h !== document.documentElement && h.id !== 'hud') continue; const N = nok(t); if (settings.joyTur === 'sabit' ? !joyYakin(N) : !joyBolge(N)) continue; joyTut(t, !joyYakin(N)); joy.yan = t.identifier; if (e.cancelable) e.preventDefault(); } }, { passive: false });
  $('look').addEventListener('touchstart', e => { for (const t of DOK.benim(e, $('look'))) { if (t.identifier === CUB.id) continue; const N = nok(t), av = DOK.AVUC.yeni(t); if (joy.id == null && !aliYaya() && joyYakin(N) && !DOK.AVUC.mi(t)) { DOK.AVUC.M.delete(t.identifier); joyTut(t); joy.yan = t.identifier; } else if (!av) lookTs.set(t.identifier, N); } e.preventDefault(); }, { passive: false });
  // (115) hangi düğmeye ya da göstergeye basılırsa basılsın, parmak 12 px kayınca kamerayı çevirir (kayan listeler, araç okları ve basılı tutulan mikrofon dışında)
  addEventListener('touchstart', e => { if (editing || state !== 'game' || !player || player.vehicle) return; for (const t of e.changedTouches) { const h = t.target; if (!h.closest?.('#hud') || h.closest('#look,#joy,#bMic,input') || kaydirilan(h) || settings.nisKam === false && h.closest('#bAim') || settings.egKam === false && h.closest('#bLeanL,#bLeanR')) continue; dugK.set(t.identifier, nok(t)); } }, { capture: true, passive: true });
  addEventListener('touchmove', e => { for (const t of e.changedTouches) { if (t.identifier === CUB.id) continue; const N = nok(t);
    if (t.identifier === joy.id) joyCek(N); else if (joy.id == null && J.contains(t.target) && !DOK.AVUC.mi(t)) joyTut(t); // sahipsiz kalan joystick parmağı kıpırdayınca yeniden tutulur
    else { const q = lookTs.has(t.identifier) ? null : dugK.get(t.identifier); if (q) { if (Math.hypot(N.x - q.x, N.y - q.y) < 12) continue; dugK.delete(t.identifier); lookTs.set(t.identifier, N); continue; } const L = lookTs.get(t.identifier); if (L) { look(N.x - L.x, N.y - L.y, 0.0048, t.identifier); L.x = N.x; L.y = N.y; } else if ($('look').contains(t.target) && !DOK.AVUC.bekler(t, lookTs.size > 0)) lookTs.set(t.identifier, N); } } if (!e.target.closest?.('#pbox, .box, .kay, #hudEd, input, textarea') && !KAYAR.get(e.target)) e.preventDefault(); }, { passive: false });
  const hold = (id, key, alsoLook) => DOK.tut($(id), key, t => { const bas = () => { btnHeld[key] = true; ATS.bas(); }, kal = player?.vehicle ? 0 : NISK - 150 - performance.now(); if (kal > 0) setTimeout(() => { if ([...DOK.P.values()].some(q => q.k === key)) bas(); }, kal); /* (127) araçtan inerken üst üste basılan "in" düğmesi ateş etmez; basılı tutulan ateş sürer */ else bas(); if (alsoLook) lookTs.set(t.identifier, nok(t)); }, () => ATS.birak()); // yalnız ateş düğmeleri
  hold('bFire', 'fire', true); hold('bFire2', 'fire', false);
  const tap = (id, fn) => $(id).addEventListener('touchstart', e => { for (const t of DOK.benim(e, $(id))) dugK.set(t.identifier, nok(t)); fn(); e.preventDefault(); e.stopPropagation(); }, { passive: false });
  for (const [id, d] of [['bLeanL', -1], ['bLeanR', 1]]) DOK.tut($(id), id, (t, e, ilk) => { if (ilk) egilBas(d); if (settings.egKam !== false) lookTs.set(t.identifier, nok(t)); }, () => egilBirak(d)); // basılı tutarken aynı parmakla nişan da çevrilir
  DOK.tut($('bGoz'), 'goz', (t, e, ilk) => { if (ilk) gozBas(t.identifier); lookTs.set(t.identifier, nok(t)); }, gozBirak); // basılı tutup sürükle: etrafa bak
  const bA = $('bAim'), aimUi = () => bA.classList.toggle('on', aimHeld); let nisT0 = 0; DOK.tut(bA, 'nisan', (t, e, ilk) => { if (settings.nisKam !== false) dugK.set(t.identifier, nok(t)); if (ilk && (player?.vehicle || performance.now() > NISK)) { const m = settings.aimMode; nisT0 = m === 'karma' && !aimHeld ? performance.now() : 0; aimHeld = m === 'tut' ? true : !aimHeld; } queueMicrotask(aimUi); }, () => { if (settings.aimMode === 'tut' || nisT0 && performance.now() - nisT0 > 260) aimHeld = false; aimUi(); }); // karma: kısa dokunuş açık bırakır, basılı tutunca bırakınca kapanır
  tap('bJump', jump); tap('bCrouch', () => setStance(player.stance === 1 ? 0 : 1)); tap('bProne', () => setStance(player.stance === 2 ? 0 : 2)); tap('bReload', () => { if (player?.bicakta) bicakBak(); else reloadGun(); });
  ARAC.dokun(); tap('bUse', useVehicle); tap('bJest', () => JST.ac()); tap('bAct', startAct); tap('bCam', () => player.fpp = !player.fpp); tap('bChute', openChute); tap('bElD', () => ELD.bas());
  tap('bKos', otoKos); tap('bDur', () => DSEC.ac()); tap('bKnife', () => bicakAl(!player?.bicakta)); tap('bBag', openBag);
}
for (const [id, si] of [['s1', 0], ['s2', 1], ['s3', 2]]) { const fn = e => { if (!player) return; const g = player.slots[si]; const el = !!g && IKZ.elYuva(player) === si && !player.holstered; if (e.target.closest('.fm') && el) toggleFireMode(); else if (e.target.closest('.drb') && el) DSEC.ac(); else if (el) holster(true); else yuvaSec(si); };
  // eldeki silahın yuvasına uzun basınca silah incelenir, kısa dokununca sırta gider
  let uz = 0, ye = false; const elde = e => player?.slots[si] && IKZ.elYuva(player) === si && !player.holstered && !e.target.closest('.fm,.drb'), kur = () => { clearTimeout(uz); ye = false; uz = setTimeout(() => { uz = 0; ye = JST.incele(player); }, 420); }, birak = () => { const b = uz; clearTimeout(uz); uz = 0; return b; };
  $(id).addEventListener('mousedown', e => { ye = false; if (elde(e)) kur(); }); $(id).addEventListener('mouseleave', birak); $(id).addEventListener('click', e => { birak(); if (ye) { ye = false; return; } fn(e); });
  $(id).addEventListener('touchstart', e => { e.preventDefault(); if (elde(e)) kur(); else fn(e); }, { passive: false }); $(id).addEventListener('touchend', e => { if (birak()) fn(e); ye = false; }); $(id).addEventListener('touchcancel', birak); }
const kartAdi = g => { if (g === 'Fuzeatar') return 'img/esya/agir_Fuzeatar.webp'; const e = g && KATALOG.find(k => k.silah === g); return e ? `img/esya/${e.kat}_${e.id}.webp` : ''; };
function yuvaUi() { const p = player; if (!p) return; updateFm(); ['s1', 's2', 's3'].forEach((id, i) => { const g = p.slots[i], w = $(id).querySelector('.wp'); const bb = w.querySelector('b'); if (bb) bb.textContent = g ? SILAH[g].ad : 'Boş'; $(id).classList.toggle('bos', !g); const c = kartAdi(g), q = w.querySelector('img'); if (g && c) { if (q) { q.src = c; q.style.display = ''; } else { w.querySelector('svg')?.remove(); w.insertAdjacentHTML('afterbegin', `<img src="${c}" alt="" draggable="false">`); } } else if (q) q.style.display = 'none'; }); }
for (const [id, fn] of [['sMed', e => e?.target?.closest?.('#mTur,#mList') ? IYIS.dokun(e) : useMed()], ['sNade', e => e?.target?.closest?.('#nTur,#nList') ? BMBS.dokun(e) : nade()]]) { $(id).addEventListener('click', fn); $(id).addEventListener('touchstart', e => { fn(e); e.preventDefault(); }, { passive: false }); }
$('mm').addEventListener('click', toggleMap); $('mm').addEventListener('touchstart', e => { toggleMap(); e.preventDefault(); }, { passive: false });
$('pauseBtn').addEventListener('click', openPause); $('pauseBtn').addEventListener('touchstart', e => { openPause(); e.preventDefault(); }, { passive: false });

const DAL = dalisKur({ $, play: (...a) => play(...a), msg: (...a) => msg(...a), dokunmatik: TOUCH, al: (x, z) => SEHIR.al?.(x, z) ?? -9, suYuzu: a => SEHIR.suAlti?.(a), hasar: n => { if (player?.alive) player.damage(n, null); }, baloncuk: p => { const y = p.yaw; for (let i = 0; i < 3; i++) sprite(smokeTex, new V3(p.pos.x - Math.sin(y) * .5 + rand(-.12, .12), Math.min(-.3, .1 - p.dalD) + rand(-.1, .1), p.pos.z - Math.cos(y) * .5 + rand(-.12, .12)), rand(.04, .09), Math.min(1.6, .35 + p.dalD * .5), { color: 0xe6f7ff, vy: 1.1, op: .8 }); } }); // (97)
// (98) üstü alçaksa ayağa kalkamaz; en çok çömelir ya da yatık kalır
const altta = (P, s = 0) => { const q = { x: P.x, y: P.y, z: P.z }; merdivenAlti(q, s ? 1.36 : 1.78, P); return Math.hypot(q.x - P.x, q.z - P.z) > .01; }; // (108) merdiven kolunun altında mı: ayakta sığmaz
function kalkar98(s) { const p = player, ali = p.rig.sade, R = ali ? p.radius - .03 : .22, L = boxesNear(p.pos.x, p.pos.z, .3), tv = buyukH && SEHIR.tavan ? SEHIR.tavan(p.pos.x, p.pos.z, p.pos.y) : null; if (yerVar98(L, tv, p.pos, R, s) && !(ali && altta(p.pos, p.stance === 2 ? s : 0))) return true; if (!ali && s === 0 && p.stance === 2 && yerVar98(L, tv, p.pos, .22, 1)) { setStance(1); return false; } msg(s ? 'Üstün alçak: çömelemezsin' : 'Üstün alçak: ayağa kalkamazsın', 1.2); return false; }
function setStance(s) { if (player.rig.sade) { if (s && !player.climb?.m95 && !(aliYaya() && ALI103.S.yerde && player.alive && !player.downed && !(suDerin(player.pos.x, player.pos.z) > 1.15 && player.pos.y < -.85))) return; } /* (108, 109) Ali çömelir ve yere yatar. Havada ve derin suda çömelinmez, yatılmaz */ if (player.su && s && player.alive) return DAL.asagi(); /* suda EĞİL ve YAT: dalar */ if (player.climb?.m95) return MRD.kay(player); /* merdivende eğil: kayarak iner */ if (!player.alive || player.su && s || player.vehicle || player.state !== 'ground') return; if (player.downed) return; if (s < player.stance && !kalkar98(s)) return; if (s === 2 && player.stance === 0) oneAtil(player); /* (79) duruş değişince otomatik koşu sürer: çömelmek, yatmak, kalkmak karakteri durdurmaz */ player.stance = s; $('bCrouch').classList.toggle('on', s === 1); $('bProne').classList.toggle('on', s === 2); }
// depar + yat: öne atılıp yere kapaklanır (hız depardakini aşmaz). Ateş, zıplama ve kalkma anında keser
const suDerin = (x, z) => buyukH && z < BEK_Z && SEHIR.derin ? SEHIR.derin(x, z) : 0; // suya dalışta gövde yüksekliği (anim51.js)
function oneAtil(p) { if (!p.depG || !(p.hiz > 5) || !p.onGround || p.climb || p.animLock > 0 || !p.rig.clips.One_Atil) return; p.reload = 0; pozGecis(p.rig, 0.14); p.rig.play('One_Atil', 0.1, 1, true); if (p.rig.cur) p.rig.cur.time = 0; p.animLock = 1.0; p.atil = { t: 0, v: Math.min(p.hiz, 7.2), y: p.yaw, x: p.yon?.x || 0, z: p.yon?.y ?? 1 }; p.yatO = true; play('yumruk_savur', null, 0.35, 0.8); }
function jump() { if (AR.don) return; if (aliYaya() && player.climb?.m95) return MRD.zipla(player); if (aliYaya() && buyukH && !player.stance && player.alive && !player.downed && ALI103.S.yerde && SEHIR.merdivende?.(player.pos, player.yaw) && tryClimb(player, 1)) { player.climb.oto = 1; return; } /* siper merdiveninin önünde zıpla: kendiliğinden çıkar */ if (aliYaya() && player.su) { if (player.alive) { if (player.dalD < .3 && ALI103.tirman(player)) { YUZ131.birak(player); player.suH && holster(false); player.suH = false; } else DAL.yukari(); } return; } /* (131) yüzerken: iskeleye, kayaya tırmanır; su altındaysa yüzeye çıkar */ if (aliYaya()) { if (player.alive && !player.downed) { const s0 = player.stance; if (s0) setStance(0); if (!player.stance && s0 !== 2) ALI103.zipla(player, s0 === 1); } return; } /* (110) çömelikten: doğrulur ve zıplar; yerdeyken yalnız ayağa kalkar; üstü alçaksa ikisi de olmaz */ if (player.su && player.alive && !player.vehicle) return DAL.yukari(); if (player.state === 'air' && !player.chute) return openChute(); if (!player.onGround || player.su || player.vehicle || !player.alive || player.climb) { if (player.climb?.m95) MRD.zipla(player); else if (player.climb?.mer) player.climb.oto = 1; return; } if (player.stance) return setStance(0); if (player.downed) return;
  if (tryClimb(player, 0, MRD.bul(player, -Math.sin(player.yaw), -Math.cos(player.yaw))) || tryClimb(player)) return; { const zt = buyukH && SEHIR.ziplaTavan ? SEHIR.ziplaTavan(player.pos.x, player.pos.z, player.pos.y) - player.pos.y : 9; player.vel.y = zt > .97 ? 5.2 : Math.sqrt(28 * Math.max(.02, zt)); } /* siperde duvara dönük zıplayan kenara tutunup çıkar (siper52.js duvarTir); düz zıplama siperden çıkarmaz */ player.onGround = false;
}
// ------------------------------------------------------------------ tırmanma / engel aşma (PUBG gibi: zıplama tuşu)
// Pencere boşluğu, alçak duvar, çit, sandık: yeri tirman.js bulur (Ayarlar > Genel > Tırmanma). Klipler gerçek kayıt: Climb_1m ve Pencere_Gec.
function boxTopAt(x, z, y) { let g = -1; for (const b of boxesNear(x, z, 0)) { if (b.ray || x < b.x0 || x > b.x1 || z < b.z0 || z > b.z1) continue; if (b.h <= y + 0.45 && b.h > g && (b.y0 == null || b.y0 < b.h - 0.05)) g = b.h; } return g; }
function playerGround(p) { return Math.max(groundAt(p.pos.x, p.pos.z, p.pos.y), boxTopAt(p.pos.x, p.pos.z, p.pos.y)); }
const CESET_C = { zemin: (x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y)), collide }, CESET = cesetKur(CESET_C), DUS98 = (rig, dt) => { if (!rig.gc?.on || rig.dus98?.s) dusKare98(rig, dt, CESET_C); }; // düşen gövde yokuşa ve duvara uyar
// kaskı elle takma / çıkarma: koruması değişmez, yalnız görünüşü (ayar: Kaskı gizle)
function kaskDegis(p) { if (!p || !(p.helmet?.lvl > 0) || !p.rig.helmetMesh) return msg('Kaskın yok', 1.2); const tak = settings.hideHelmet; if (p.rig.sade ? !JST.olur(p) : !JST.is(p, tak ? 'Kask_Tak' : 'Kask_Cikar', 1.28)) return msg('Ayakta ve dururken yapılır', 1.2); settings.hideHelmet = !tak; if (p.rig.sade) p.rig.helmetMesh.visible = p.rig.kaskVar && tak; settings.ts = Date.now(); store.set('ayarlar', settings); }
const TIRMAN = tirmanKur({ Vec: V3, boxesNear, groundAt, boxTopAt, collide, siper: (p, bos) => buyukH ? SEHIR.siperTirman?.(p, bos) : null });
const KAPI = kapiKur({ grup: () => worldGroup, camera, akis: akisKat, $, get settings() { return settings; }, player: () => player, state: () => state, play, msg, MC: () => MC, arac: p => ARAC.yakin(p), GOS: () => GOS, SEHIR, harita: () => dunyaAd, IMG: DOKU_IMG, TOUCH, botlar: () => units.bots || [], keys, cek: () => CEK, evTarif }); // açılıp kapanan kapılar (kapi50.js)
const CAM = camKur({ grup: () => worldGroup, camera, play, player: () => player, state: () => state, botlar: () => units.bots || [], MC: () => MC, harita: () => dunyaAd, TOUCH, groundAt, evler: () => SEHIR.veriAl().J.EV.map(e => { const t = evTarif(e); return { ...t, y: t.y + .05 }; }) }); // kırılan pencere camları (cam89.js)
const yanTirman = p => { const y = p.yon, a = y && p.hiz > .6 ? Math.atan2(y.x, y.y) : 0; return Math.abs(a) > .5 && Math.abs(a) < 1.9 ? TIRMAN.basla(Object.create(p, { yaw: { value: p.yaw - a } })) : null; }; // (118) yana yürürken önündeki değil gittiği yöndeki engel
function tryClimb(p, mer, m95) { if (m95 === null || p.rig.sade && !m95 && !mer) return false; /* (114) Ali demir merdivene tutunur; engelleri kendi motoru (aliTir.js) geçer */ if (settings.tirman === false && !mer && !m95 || p.stance !== 0 || !p.onGround || p.vehicle || p.state !== 'ground' || p.downed) return false; const sm = p.rig.sade && !m95 && SEHIR.siperMer?.(p.pos), so = sm && TIRMAN.basla(p); /* Ali siper merdivenine de aynı hareketle çıkar */ if (p.rig.sade && !m95 && !(sm && so?.mer)) return false; const c = sm ? MRD.basla(p, { m: MRD.siper(sm, { ile: so.d[2], y: so.g }), ust: 0 }) : m95 ? MRD.basla(p, m95) : TIRMAN.basla(p) || yanTirman(p); if (!c) return false; if (c.mer && !mer) c.oto = 1; /* zıplayarak tutunan kendiliğinden çıkar */
  if (p.rig.sade) { p.climb = c; p.vel.set(0, 0, 0); p.reload = 0; p.heal = null; p.animLock = 0; if (p.lean) leanTo(p.lean); p.rig.play(c.klip); play('tirman', null, .6, 1.05); return true; }
  if (!p.rig.clips[c.klip]) c.klip = 'Climb_1m'; pozGecis(p.rig, 0.2); p.climb = c; c.ly0 = p.rig.legYaw || 0; p.vel.y = 0; p.reload = 0; p.heal = null; p.animLock = 0; if (p.lean) leanTo(p.lean); p.rig.play(c.klip, 0.1, c.mer && c.klip === 'Merdiven_Tirman' ? 1.35 : p.rig.clips[c.klip].duration / c.dur, !(c.mer && c.klip === 'Merdiven_Tirman')); /* merdiven klibi döner */ if (p.rig.cur) p.rig.cur.time = 0; play('tirman', null, 0.6, c.tip === 'pencere' ? 0.9 : 1.05); return true; }
function merdKare(p, dt, my, L) { const c = p.climb, r = p.rig, s = MRD.kare(p, c, dt, my, L, !!(keys.ShiftLeft || joy.auto || joyUst() || joy.surer)); r.legYaw *= Math.exp(-dt * 14); r.root.rotation.set(0, MRD.aci(c), 0, 'YXZ'); p.curSpeed = 0; p.kosu = false; p.hiz = 0; p.cool = Math.max(p.cool, 0.1); if (r.curName !== c.klip && (r.sade || r.clips[c.klip])) r.play(c.klip, .15, 1, false); if (r.sade && !s && c.faz === 'tir') { const b = Math.floor((p.pos.y - c.m95.y0) / (c.m95.ad || .28)); if (c.bs !== undefined && b !== c.bs) SESLER.adim(p.pos, c.m95.ahsap ? 'tahta' : 'metal', 1, 1); c.bs = b; }
  if (!s) return;
  p.climb = null; if (r.sade) { ALI103.S.sifirla?.(p.pos); r.play('Idle'); } r.legYaw = 0; p.m95T = performance.now() + 450; pozGecis(r, .25); p.vel.set(0, s === 'hava' ? Math.min(0, c.vy || 0) : 0, 0); p.onGround = s === 'yer'; p.landT = 0; if (p.alive && !p.downed) collide(p.pos, p.radius, p.pos.y); if (s === 'yer' && p.alive) SESLER.adim(p.pos, zeminAd(p.pos.x, p.pos.z, p.pos.y), 2, 1); } // demir merdiven (merdiven95.js)
function updateClimb(p, dt, my = 0, L = 0) { if (p.climb.m95) return merdKare(p, dt, my, L); const c = p.climb, r = p.rig, dc = M56K.asili(c, my, L, dt); c.t = Math.max(0, c.t + dc / c.dur); const son = c.t >= c.bit || dc < 0 && !c.t || !p.alive || p.downed, t = !p.alive || p.downed ? (c.t < 0.45 ? 0 : 1) : Math.min(c.bit, c.t);
  c.goz = TIRMAN.yer(c, t, p.pos); if (c.kenar) { c.kenar.t = t; r.tutun = son ? null : c.kenar; } const ly = Math.atan2(Math.sin(p.yaw - c.yaw), Math.cos(p.yaw - c.yaw)), k = smooth(clamp(t / 0.2, 0, 1)); r.legYaw = c.ly0 + (clamp(ly, -1.7, 1.7) - c.ly0) * k; r.root.rotation.set(0, c.yaw + Math.PI + (ly - r.legYaw), 0, 'YXZ'); p.curSpeed = 0; p.kosu = false; p.cool = Math.max(p.cool, 0.1);
  if (son) { p.climb = null; r.legYaw = 0; p.vel.set(0, c.dus && c.t >= c.bit ? -3.2 : 0, 0); p.onGround = !c.dus || t < 0.5; p.landT = 0; p.hiz = Math.min(p.hiz || 0, 4.5); collide(p.pos, p.radius, p.pos.y); if (c.tip !== 'tirman' && !c.dus && p.alive && !p.downed) play('inis', null, 0.45); } }
function smooth(x) { return x * x * (3 - 2 * x); }
function reloadGun() { if (player.downed || player.holstered || ARAC.kilitli(player)) return; const a = player.ammo[player.gun]; if (player.reload > 0 || a[0] >= gst(player.gun).mag || a[1] <= 0) return; player.rig.bosS = a[0] <= 0; player.reload = player.reloadT = gst(player.gun).reload || 2.2; sarjorSes(player.gun, null, 0.75, player.reload); kelebekSac(player.rig, player.gun, player.reload); }
function sarjorSes(g, pos, v, sure) { const ad = 'sarjor_' + (SARJOR[g] || 'tufek'), b = SESLER.BUF[ad]; play(ad, pos, v, b && sure ? clamp(b.duration / sure, 0.75, 1.5) : 1, 26, { ref: 3 }); }
const nisanBirak = () => { aimHeld = egDurbun = false; $('bAim').classList.remove('on'); }; // silah sırta gidince dürbün/nişan kapanır
function holster(on) { const p = player; if (!p || !p.alive || ARAC.sofor(p) || p.state !== 'ground' || p.downed || (p.su && p.holstered)) return; if (p.gun === 'YOK') return msg('Silahın yok · evlerden silah bul', 1.4); on = on ?? !p.holstered; if (on === p.holstered) return; p.holstered = p.rig.holstered = on; p.reload = 0; if (on) nisanBirak(); else { p.drawT = 0.34; p.rig.yum = p.yu = null; p.yumG = 0; } play('silah_cek', null, 0.5, on ? 0.85 : 1.05); $('bHol')?.classList.toggle('on', on); msg(on ? 'Silah sırtta · daha hızlı koşarsın' : 'Silah elde', 1.2); updateHud(true); }
function switchGun(g) { if (!player || !g) return; if (player.holstered) { holster(false); if (g === player.gun) return; } if (g === player.gun || ARAC.sofor(player) || player.downed) return; silahSec(g); }
// elde silah yok: gövde silahı sırtta sayar ama çizmez, ateş yerine bıçak vurulur
function silahsiz(p) { p.gun = 'YOK'; p.reload = 0; p.shotT = 0; p.holstered = p.rig.holstered = true; p.rig.yok = true; p.rig.yuvalar = p.slots; DB.yenile(); }
function silahSec(g) { const p = player; if (p.gun === 'YOK') { p.rig.yok = false; p.holstered = p.rig.holstered = false; } p.gun = g; p.reload = 0; p.shotT = 0; p.drawT = 0.4; p.rig.yuvalar = p.slots; p.rig.attachWeapon(g, true); p.yanA = false; DB.yenile(); play('silah_cek', null, 0.6); updateHud(true); }
// her silahın kendi dürbünü ve yan nişangâhı vardır (durbuncanta.js); dürbün yoksa silahın kendi gez-arpacığı kullanılır
const DB = durbunCantaKur({ $, GUNS, SCOPES, SILAH, msg, play, oyuncu: () => player });
// nişandaki görüntü ve kademesiz yakınlaştırma (optik.js). Şarjör ve silah değişirken silah gözden iner.
const nisanda = () => { const p = player; return adsOn() && !(p.reload > 0) && !(p.drawT > 0) && !p.nd && !(p.vehicle && !((p.sark || 0) > 0.55)); };
const OPTIK = optikKur({ $, settings, SCOPES, player: () => player, ads: nisanda, kaydet: () => saveSet() });
// bomba butonu: ele alır (silah sırta gider) ya da vazgeçer. Atış yalnız ateş düğmesiyle: basılı tutunca nişan, bırakınca atılır
function nade() { const p = player; if (p.nd) { if (p.nd.f !== 'at') bombaBirak(); return; } if (AR.don || p.su || p.downed || p.nades <= 0 || !p.alive || p.vehicle || p.climb || p.state !== 'ground' || p.knifeT > 0 || p.yuT > 0) return; const n = { f: 'tut', tur: p.bombaTur, bicak: !!p.bicakta, silah: p.bicakta ? !!p.bcSilah : !p.holstered && p.gun !== 'YOK' }; if (p.bicakta) { p.bicakta = false; p.bc = null; p.rig.bicakT = 0; } if (!p.holstered) holster(true); nisanBirak(); p.heal = null; p.rig.yum = p.yu = null; p.yumG = 0; p.nd = n; p.atesK = true; VM.bmU = 0; BMB.al(p.rig, n.tur); play('silah_cek', null, 0.35, 1.4); msg(TOUCH ? 'Ateşe basılı tut: nişan al · bırak: at · bombaya bas: vazgeç' : 'Sol tık basılı: nişan al · bırak: at · sağ tık: vazgeç', 2.6); updateHud(true); }
// don: eldeki silaha (ya da bıçağa) dönsün mü
function bombaBirak(don = true) { const p = player, n = p?.nd; if (!n) return; p.nd = null; p.nadeAn = 0; if (n.f !== 'at') BMB.birak(p.rig); BMBC.gizle(); if (don && p.alive && !p.downed && !p.vehicle && p.state === 'ground' && p.holstered && !p.su && !p.climb) { if (n.silah && p.gun !== 'YOK' && !n.bicak) holster(false); else if (n.bicak) { bicakAl(true); p.bcSilah = n.silah; } } updateHud(true); }
function bombaDegis() { const p = player, e = p?.esya; if (!e || p.nd?.f === 'at') return; const y = p.bombaTur === 'sis' ? 'nade' : 'sis'; if (!(e[y] > 0)) return msg(ESYA[y][0] + ' yok', 1); p._bt = y; if (p.nd) p.nd.tur = p.rig.bombaTur = y; play('ui_tik', null, 0.5); updateHud(true); }
function vmHazir() { for (const n of player.slots) if (n && ASSETS[n]) DS.uygula(vmGun(n).userData.o.w, n, DS.silahDesen(player.rig.ds, n)); const is = DR.isinma(); for (const [s, c] of [[vmScene, vmCam], [scene, camera]]) { s.add(is); renderer.compile(s, c); s.remove(is); } is.traverse(o => { for (const k of ['map', 'normalMap', 'roughnessMap']) if (o.material?.[k]) renderer.initTexture(o.material[k]); }); }
const BMBC = BMB.cizgiKur(scene);
// atışın çıkış yeri: önizleme çizgisi de gerçek bomba da buradan başlar
function atisYeri(p) { const y = p.yaw, sx = Math.cos(y), sz = -Math.sin(y), o = new V3(p.pos.x + sx * .22, p.pos.y + (p.eyeS ?? 1.6) + .08, p.pos.z + sz * .22), f = new V3(-Math.sin(y), 0, -Math.cos(y)), a = rayBoxes(o, f, .6).t; return o.addScaledVector(f, Math.max(0, Math.min(.38, a - .15))); }
function updateNadeHand(dt) { const p = player, n = p?.nd; if (!n) { if (BMBC.L.visible) BMBC.gizle(); return; }
  if (p.climb && n.f !== 'at') { if (n.f === 'ger') { n.f = 'tut'; p.atesK = true; BMB.indir(p.rig); } BMBC.gizle(); return; } if (p.heal && n.f !== 'at') return bombaBirak();
  if (!p.alive || p.downed || p.vehicle || p.su || p.state !== 'ground' || p.bicakta || (!p.holstered && n.f !== 'at') || (n.f !== 'at' && !(p.esya[n.tur] > 0))) return bombaBirak(p.esya[n.tur] > 0 ? false : true);
  const bas = mouseDown || btnHeld.fire; if (n.f === 'tut') { if (!bas) p.atesK = false; else if (!p.atesK && !AR.don && !editing) { n.f = 'ger'; BMB.ger(p.rig); play('silah_cek', null, 0.25, 1.9); } }
  if (n.f !== 'at' && aimHeld) { aimHeld = false; $('bAim').classList.remove('on'); if (n.f === 'ger') { n.f = 'tut'; p.atesK = true; BMB.indir(p.rig); BMBC.gizle(); msg('Atış iptal', 1); } else return bombaBirak(); }
  if (n.f === 'tut') BMBC.goster(atisYeri(p), camDir(), BMBD, camera, dt, true); if (n.f === 'ger') { BMBC.goster(atisYeri(p), camDir(), BMBD, camera, dt); if (!bas) { n.f = 'at'; n.t = 0; n.d = camDir(); p.atesK = true; BMB.at(p.rig, n.tur); BMBC.gizle(); } }
  if (n.f === 'at') { n.t += dt; p.nadeAn = Math.max(.01, .9 - n.t); const b = p.rig.bmb; if (!n.cikti && (p.rig.esyaGitti || !b || n.t > .4)) { n.cikti = true; p.rig.esyaGitti = true; if (p.esya[n.tur] > 0) { p.esya[n.tur]--; throwNade(atisYeri(p), n.d, p, false, n.tur); play('bicak', p.pos, 0.35, 0.7); } updateHud(true); } if (b && n.cikti) b.devam = p.esya[n.tur] > 0; if (n.t >= (b?.devam ? .74 : .82)) { if (p.esya[n.tur] > 0) { n.f = 'tut'; n.t = 0; n.cikti = false; p.nadeAn = 0; p.atesK = false; if (!b) BMB.al(p.rig, n.tur); play('silah_cek', null, 0.3, 1.5); updateHud(true); } else bombaBirak(); } } }
const IYIK = { med: 'Revive_Kneel', bandaj: 'Heal_Use', enerji: 'Icecek' }; // iyileştirme hareketleri: diz çöküp çanta açma, sarma, içme
const ENERJI = enerjiKur({ $ }), healIptal = s => { player.heal = null; msg(s ? 'İyileşme iptal: ' + s : 'İyileşme iptal edildi', 1); };
const kullanilir = k => { const p = player; return !!p && p.alive && !p.su && !p.downed && !p.heal && p.state === 'ground' && p.esya[k] > 0 && (k === 'enerji' ? !(p.en > 90) : p.hp < IYI[k][2]); };
function kullan(k) { if (!kullanilir(k)) return; const p = player; if (p.climb) return; p.reload = 0; p.heal = { g: p.gun, k, t: 0, sure: IYI[k][0], hp: IYI[k][1], ad: ESYA[k][0] }; play('iyiles', null, 0.6); updateHud(true); }
const IYIS = iyiSecKur({ $, ESYA, IYI, settings, saveSet, player: () => player, msg, play, duzen: () => editing });
const BMBS = bombaSecKur({ $, ESYA, player: () => player, msg, play, duzen: () => editing, sec: k => { const p = player; if (!p || p.nd?.f === 'at') return; if (p.bombaTur !== k) bombaDegis(); if (!p.nd) nade(); } });
function useMed() { const p = player; if (p.heal) return healIptal(); const k = IYIS.secili(); if (kullanilir(k)) kullan(k); else IYIS.neden(k); }
var nvgOn = false, nvgK = 0, nvgGece = null; const nvgLight = new THREE.HemisphereLight(0xd8ffd8, 0x203020, 0); scene.add(nvgLight);
function toggleNvg(force) { const on = force === undefined ? !nvgOn : force; if (on && state !== 'game') return; nvgOn = on; $('nvg').classList.toggle('on', on); if (force === undefined) { play(on ? 'nvg_ac' : 'nvg_kapa', null, 0.6); msg(on ? 'Gece görüşü açık (N)' : 'Gece görüşü kapalı', 1); } }
function openChute() { if (player.state === 'ucak') { GIRIS.iste = true; GIRIS.atla(); return; } if (player.state !== 'air' || player.chute) return; player.chute = true; player.vel.y = -5; play('parasut_ac', null, 0.9); $('bChute').style.display = 'none'; chute.acil(); }
function useVehicle() { if (!KAPI.bas()) ARAC.use(); } // araç yakında değilse aynı düğme kapıyı açar/kapatır
const DSEC = secmeKur({ $, oyuncu: () => player, SCOPES, DB, msg, play, EK: { kutu, get W() { return EK.W; }, get H() { return EK.H; } } });
const cycleScope = () => DB.cevir(), scopeBtn = () => DB.yenile();
function updateFm() { ['s1', 's2'].forEach((id, i) => { const g = player?.slots[i], f = $(id)?.querySelector('.fm'), t = (player?.tekM?.[i] || (g && GUNS[g]?.tek) ? 'Tekli' : 'Oto') + ' <span>&#x21E2;</span>'; if (f && f.dataset.t !== t) { f.dataset.t = t; f.innerHTML = t; } }); }
function toggleFireMode() { if (!player || player.gun === 'YOK') return; if (GUNS[player.gun].semi || GUNS[player.gun].tek) return msg('Bu silah yalnız tek atış yapar', 1.2); player.auto = !player.auto; /* (129) yalnız eldeki yuvanın modu */ updateFm(); msg(player.auto ? 'Atış modu: otomatik' : 'Atış modu: tek atış', 1); }
// basılı tutunca eğilir ve dürbün açılır, bırakınca ikisi de kapanır (Ayarlar > Genel > "Eğilince dürbün açılsın"); kapalıysa eski aç/kapa
let egDurbun = false, egKil = false, egT = 0; // egKil: dokunup bırakılan eğilme, ikinci dokunuşa kadar kalır
const egKapa = () => { if (egDurbun) { aimHeld = egDurbun = false; $('bAim').classList.remove('on'); } };
function egilBas(d) { const p = player; if (settings.dikiz === false || !p || p.vehicle || p.state !== 'ground' || !p.alive || p.downed) return; if (p.lean === d && egKil) { leanTo(d); egKil = false; return egKapa(); } if (p.lean !== d) leanTo(d); egKil = settings.egMod === 'dokun'; egT = performance.now(); if (!settings.leanAds || p.holstered) return; /* eğilmek sırttaki silahı ele almaz */ if (!aimHeld) { aimHeld = egDurbun = true; $('bAim').classList.add('on'); } }
function egilBirak(d) { const p = player; if (!p) return; if (p.lean !== d) { if (!p.lean) egKapa(); return; } if (egKil) return; if (settings.egMod === 'karma' && performance.now() - egT < 260) { egKil = true; return; } leanTo(d); egKapa(); }
function leanTo(d) { if (!player || player.vehicle || player.state !== 'ground' || !player.alive) return; player.lean = player.lean === d ? 0 : d; $('bLeanL').classList.toggle('on', player.lean === -1); $('bLeanR').classList.toggle('on', player.lean === 1); }
// bıçak: hafif vuruş sırayla sağdan/soldan, ağır vuruş saplama. Vuruş anı hareketin içindedir; hasar ve menzili çevrim içinde sunucu denetler.
const bTur = p => DS.bicakTur(p.rig.ds?.[10]), bSure = (p, k) => BV.VURUS[k].T * (DS.BICAK[bTur(p)].agir || 1);
function knife(agir = false) { const p = player; if (!p || p.su || !p.alive || p.downed || p.vehicle || p.state !== 'ground' || p.knifeT > 0 || p.nd) return; const k = agir === true ? 'agir' : (p.bcY = !p.bcY) ? 'sag' : 'sol', T = bSure(p, k); p.bc = { k, t: 0, T }; p.knifeT = T; p.reload = 0; p.rig.esyaGitti = false; p.rig.play(BV.KLIP[k], 0.06, 0.5 / T * 1.4, true); p.animLock = T * 0.8; play('bicak', p.pos, k === 'agir' ? 0.75 : 0.6, k === 'agir' ? 0.78 : k === 'sag' ? 1.12 : 1.0); }
function bicakAl(on) { const p = player; if (!p || p.su || !p.alive || p.vehicle || p.downed || p.state !== 'ground' || !!p.bicakta === on) return; if (!on) { if (p.knifeT > 0) return; p.bicakta = false; p.bc = null; p.rig.bicakT = 0; if (p.bcSilah && p.gun !== 'YOK') holster(false); else { play('silah_cek', null, 0.3, 1.3); msg('Bıçak kında · ateş: yumruk', 1.4); } return; } p.bcSilah = !p.holstered && p.gun !== 'YOK'; if (p.bcSilah) holster(true); p.bicakta = true; p.rig.yum = p.yu = null; p.yumG = 0; nisanBirak(); if (!(p.knifeT > 0)) { p.bc = { k: 'cek', t: 0, T: BV.VURUS.cek.T }; play('silah_cek', null, 0.35, 1.5); } msg('Bıçak elde · ateş: savur · nişan: sapla · şarjör: incele', 2.2); }
function bicakBak() { const p = player; if (!p?.bicakta || p.knifeT > 0 || p.bc?.k === 'bak') return; p.bc = { k: 'bak', t: 0, T: BV.VURUS.bak.T }; play('silah_cek', null, 0.2, 1.8); }
function bicakAdim(dt) { const p = player; if (p.bicakta && !p.holstered) p.bicakta = false; if (p.bicakta && p.state === 'ground' && !p.vehicle && !p.downed) p.rig.bicakT = 1; p.bcIs = Math.max(0, (p.bcIs || 0) - dt * 3.2);
  const b = p.bc; if (!b) return; b.t += dt / b.T; const V = BV.VURUS[b.k]; if (V.an && !b.vurdu && b.t >= V.an) { b.vurdu = 1; bicakIsabet(V); } if (b.t >= 1) p.bc = null; }
// yumruk: elde silah ve bıçak yokken ateş düğmesi. Sağ ve sol sırayla; hasar kolun en uzun olduğu anda, çok oyunculuda sunucu doğrular
const elHal = p => !p ? '' : p.nd ? 'bomba' : p.bicakta ? 'bicak' : p.holstered || p.gun === 'YOK' ? 'yumruk' : 'silah';
function yumruk() { const p = player; if (!p || p.su || !p.alive || p.downed || p.vehicle || p.climb || p.heal || act || p.state !== 'ground' || p.stance === 2 || p.yuT > 0 || p.knifeT > 0 || p.nd) return; p.yuB = p.yuB ? 0 : 1; const k = p.yuB ? 'sag' : 'sol', T = YM.YUM[k].T; p.yu = { k, t: 0, T, on: p.yu && p.yu.t > .2 ? { k: p.yu.k, t: p.yu.t } : null }; p.yuT = T * 0.86; p.yumG = 1.5; YM.vur(p.rig, k); play('yumruk_savur', p.pos, 0.5, k === 'sag' ? 0.96 : 1.08); }
function yumrukAdim(dt) { const p = player; p.yuT = Math.max(0, (p.yuT || 0) - dt); p.yumG = Math.max(0, (p.yumG || 0) - dt); const b = p.yu; if (!b) return; b.t += dt / b.T; if (!b.vurdu && b.t >= YM.YUM[b.k].an) { b.vurdu = 1; yumrukIsabet(); } if (b.t >= 1) p.yu = null; }
function yumrukIsabet() { const p = player; if (!p.alive || !p.holstered) return; const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); let hit = null, bd = YM.YUM.erim; const goz = p.pos.clone().add(new V3(0, p.stance ? 1 : 1.4, 0));
  for (const u of allUnits()) { if (u === p || !u.alive || u.vehicle) continue; const d = new V3().subVectors(u.pos, p.pos); if (Math.abs(d.y) > 1.6) continue; d.y = 0; const L = d.length(); if (L < bd && (L < 0.45 || d.normalize().dot(f) > 0.55) && los(goz, u.pos.clone().add(new V3(0, u.stance === 2 ? 0.4 : 1.1, 0)))) { bd = L; hit = u; } }
  if (hit) { p.dmgDone += hit.damage(YM.YUM.hasar, p, p.pos, 'yumruk'); p.bcIs = 0.6; impact(hit.pos.clone().add(new V3(0, 1.35, 0)).addScaledVector(f, -0.2), 'et'); play('yumruk', null, 0.95, rand(0.94, 1.08)); hitMarker(!hit.alive); if (!MC.acik) vurEfekt(hit, DS.eldivenId(p.rig.ds)); return; }
  const d = f.clone(); d.y = Math.tan(clamp(p.pitch, -0.9, 0.7)); d.normalize(); const w = rayBoxes(goz, d, 1.1); if (w.t < 1.05) { p.bcIs = 0.4; impact(goz.addScaledVector(d, w.t - 0.02), w.b?.mat === 'metal' ? 'metal' : 'beton'); play('yumruk', null, 0.5, 1.2); } }
function bicakIsabet(V) { const p = player; if (!p.alive) return; const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); let hit = null, bd = V.erim;
  for (const u of allUnits()) { if (u === p || !u.alive) continue; const d = new V3().subVectors(u.pos, p.pos); if (Math.abs(d.y) > 1.9) continue; d.y = 0; const L = d.length(); if (L < bd && (L < 0.5 || d.normalize().dot(f) > (V.ag ? 0.7 : 0.45))) { bd = L; hit = u; } }
  if (hit) { const done = (p.bcAg = V.ag, hit.damage(V.ag ? 105 : 60, p, p.pos, 'bicak')); p.dmgDone += done; p.bcIs = 1; impact(hit.pos.clone().add(new V3(0, 1.2, 0)), 'et'); play('carpma_et', null, V.ag ? 1 : 0.85, V.ag ? 0.8 : 1.15); hitMarker(!hit.alive); if (!MC.acik) vurEfekt(hit, DS.bicakDesen(p.rig.ds)); return; }
  const o = p.pos.clone().add(new V3(0, p.stance === 2 ? 0.4 : p.stance === 1 ? 1 : 1.45, 0)), d = f.clone(); d.y = Math.tan(clamp(p.pitch, -1.1, 0.9)); d.normalize(); const w = rayBoxes(o, d, 1.5); if (w.t < 1.45) { p.bcIs = 0.7; impact(o.addScaledVector(d, w.t - 0.02), w.b?.mat === 'metal' ? 'metal' : 'beton'); play('carpma_metal', null, 0.5, 1.35); } }
function ekDegisti(g) { const p = player; p.gst[g] = silahDegeri(GUNS[g], p.ekler[g]); const a = p.ammo[g], f = a ? a[0] - p.gst[g].mag : 0; if (f > 0) { a[0] -= f; a[1] += f; } updateHud(true); }
function ekSok(g) { const p = player, e = p.ekler[g]; DB.sok(g); if (!e) return; for (const y in e) p.esya[e[y]] = (p.esya[e[y]] || 0) + 1; delete p.ekler[g]; delete p.gst[g]; } // silah bırakılınca eklentiler ve dürbün çantada kalır
function yereAt(kind, n = 1) { const p = player, a = p.yaw + rand(-0.7, 0.7), x = p.pos.x - Math.sin(a) * 1.1, z = p.pos.z - Math.cos(a) * 1.1; spawnLoot(kind, x, z, groundAt(x, z, p.pos.y + 0.3), n); if (!MC.acik) loot[loot.length - 1].at = 1; play('esya_al', null, 0.5, 0.85); }
const esyaGorsel = k => k.startsWith('w_') ? kartAdi(k.slice(2)) : 'img/esya/' + (k.startsWith('m_') ? mermiImg(k.slice(2)) : k === 'ammo' ? 'diger_Mermi_Kutusu' : k === 'armor' ? 'ek_yelek' : k === 'armor3' ? 'ek_yelek3' : k === 'helmet1' ? 'kask_col' : k.startsWith('kamo_') ? k : k === 'helmet2' ? 'kask_orman' : k === 'helmet3' ? 'kask_gece' : k === 'canta2' ? 'canta_kucuk_siyah' : k === 'canta3' ? 'canta_buyuk_col' : ESYA[k]?.[2] || 'diger_Mermi_Kutusu') + '.webp';
// "Yakında" listesinde sarı: boş yuvaya silah, taşınan silahın mermisi, daha iyi zırh/kask/çanta, eksik iyileştirme ve takılabilir dürbün
function yerOner(l) { const p = player, k = l.kind; if (!p?.alive) return false; if (k.startsWith('w_')) return k === 'w_M1911' ? !p.slots[2] : !p.slots[0] || !p.slots[1]; if (k.startsWith('m_')) return p.slots.some(g => g && CAP[g] === CAP[k.slice(2)]) && !mermiDolu(p, k); if (k === 'armor') return p.armor < 50; if (k === 'armor3') return p.armor < 100; if (k.startsWith('helmet')) return +k.slice(-1) > p.helmet.lvl || (+k.slice(-1) === p.helmet.lvl && p.helmet.dur <= 60); if (CANTA_KAP[k]) return CANTA_KAP[k] > p.kapasite; if (durbunMu(k)) return DB.alinir(p, k); if (/^(med|bandaj|enerji|nade|sis)$/.test(k)) return (p.esya[k] || 0) < (TASI[k] ?? 3); return false; }
const YERDE = yerdeKur({ $, nokta: e => nok(e), oner: yerOner, alt: k => k.startsWith('w_') ? (CAP[k.slice(2)] || '') + ' mermi kullanır' : k.startsWith('m_') ? '' : { med: 'Canı yeniler', bandaj: 'Canın bir kısmını yeniler', enerji: 'Enerji verir', armor: 'Gövdeyi korur', armor3: 'Gövdeyi en iyi korur', helmet1: 'Başı biraz korur', kamo_t: 'Toprakta seçilmen zorlaşır', kamo_y: 'Otta seçilmen zorlaşır', helmet2: 'Başı korur', helmet3: 'Başı en iyi korur', canta2: 'Daha çok eşya taşır', canta3: 'En çok eşya taşır' }[k] || '', dokunmatik: TOUCH, ad: k => lootAd(k), gorsel: k => esyaGorsel(k), renk: k => k.startsWith('m_') ? mermiRenk(k.slice(2)) : k.startsWith('w_') ? '#7fc4ff' : /^(med|bandaj|enerji)$/.test(k) ? '#7de07f' : '#ffc94d', al: l => { if (state !== 'game' || !player?.alive || player.downed) return; alSirala(l, true); } });
// sandığın üstündeki heykelin pozu: asker, tüfeği nişanda (heykel.js bir kez pişirir)
function heykelAsker() { if (!ASSETS.Can || !ASSETS.M416) return null; const r = new Rig('Can', clipsFrom('Erkek')); if (!uni55.acik || !heykelGiy(r)) { r.giy({}, true); r.attachHelmet(); if (r.helmetMesh) r.helmetMesh.visible = true; } r.attachWeapon('M416'); r.play('Idle', 0); r.mixer.update(0.4); lodSec(r, 40, 0); for (let i = 0; i < 3; i++) holdWeapon(r, 0, 0.3); return r.root; }
const SANDIK = new Sandiklar({ asker: heykelAsker, model: () => ASSETS.Ganimet_Sandigi ? normalized('Ganimet_Sandigi') : null, scene, el: $, oyuncu: () => player, msg, ad: k => lootAd(k), gorsel: k => esyaGorsel(k),
  al(i) { if (player?.alive && !player.downed) alSirala(i, true); return false; } }); // (129) sandıktan da sırayla: eşya alınınca listeden alAdim düşürür
const esyaGecer = k => !!(LOOT_T[k] || (/^[wm]_/.test(k) && GUNS[k.slice(2)]));
function sandikBirak(id, u, ad, L, sk) { const x = u.pos.x + 0.7, z = u.pos.z + 0.3, y = groundAt(x, z, u.pos.y + 0.4); SANDIK.ekle(id, x, Math.abs(y - u.pos.y) < 1 ? y : u.pos.y, z, ad, L, sk); }
const CANTA = cantaKur({ nok, kutu, EK, oyuncu: () => player, GUNS, SILAH, SCOPES, msg, kullan, kullanilir, ekDegisti, deger: g => gst(g), kart: g => { const d = player && DS.silahDesen(player.rig.ds, g); return d ? DS.desenResim(g, d) : `<img src="${kartAdi(g)}" alt="" draggable="false">`; }, bicakKart: () => { const ds = player?.rig.ds, d = DS.bicakDesen(ds), t = DS.bicakTur(ds?.[10]); return d || t !== 'komando' ? DS.desenResim('b_' + t, d) : '<img src="img/esya/bicak_Bicak.webp" alt="" draggable="false">'; }, bombaKart: k => { const d = player && DS.bombaDesen(player.rig.ds, k === 'sis'); return d ? DS.desenResim(k === 'sis' ? 'Sis' : 'Bomba', d) : ''; }, kask: () => 'kask_' + (prof.eq.kask || 'std'), canta: () => prof.eq.canta || '', kamo: () => player?.kamo ? ['', 'kamo_t', 'kamo_y'][player.kamo] : '', durbun: DB, silahSec: i => { if (IKZ.elYuva(player) !== i || player.holstered) yuvaSec(i); },
  at(id, n) { const p = player; if (p.state !== 'ground' || p.vehicle) return msg('Eşya yalnız yerdeyken atılır', 1.2); if (id.startsWith('m_')) { const a = p.ammo[id.slice(2)]; n = Math.min(n, a[1]); a[1] -= n; } else if (durbunMu(id)) { const i = p.scopes.indexOf(id); if (i < 0) return; p.scopes.splice(i, 1); n = 1; } else { n = Math.min(n, p.esya[id]); p.esya[id] -= n; } if (n > 0) yereAt(id, n); updateHud(true); },
  silahAt(i) { const p = player, g = p.slots[i]; if (!g || p.state !== 'ground' || p.vehicle || p.downed) return; const el = IKZ.elYuva(p) === i; yuvaBosalt(p, i); (p.elle ||= {})['w_' + g] = performance.now() + 30000; if (el) { const y = p.slots.find(Boolean); y ? silahSec(y) : silahsiz(p); } else { p.rig.yuvalar = p.slots; p.rig.attachWeapon(p.gun, true); } yereAt('w_' + g); yuvaUi(); updateHud(true); } });
function openBag() { if (CANTA.acik) return CANTA.kapat(); const p = player; if (!p || state !== 'game' || !p.alive || editing) return; CANTA.ac(); }
let _yelek = null;
// zırh yeleği: asker modelinin gövde bölgesinden üretilir (kollar hariç)
function yelekModel() { if (_yelek) return _yelek.clone(); const r = new Rig('Can', clipsFrom('Erkek')), G = new THREE.Group(); r.play('Idle'); r.mixer.update(0.1); r.root.updateMatrixWorld(true); const v = new V3();
  r.model.traverse(o => { if (!o.isSkinnedMesh) return; const g = o.geometry, B = o.skeleton.bones.map(b => /Spine|Chest/.test(b.name) ? 1 : 0), si = g.attributes.skinIndex, sw = g.attributes.skinWeight, ok = i => { let t = 0; for (let j = 0; j < 4; j++) if (B[si.getComponent(i, j)]) t += sw.getComponent(i, j); return t > 0.5; }, ix = g.index, out = [], uv = [], map = new Map(), id = [];
    for (let i = 0; i < ix.count; i += 3) { const t = [ix.getX(i), ix.getX(i + 1), ix.getX(i + 2)]; if (!t.every(ok)) continue; for (const q of t) { if (!map.has(q)) { map.set(q, out.length / 3); o.getVertexPosition(q, v); v.applyMatrix4(o.matrixWorld); out.push(v.x, v.y, v.z); uv.push(g.attributes.uv.getX(q), g.attributes.uv.getY(q)); } id.push(map.get(q)); } }
    if (!id.length) return; const h = new THREE.BufferGeometry(); h.setAttribute('position', new THREE.Float32BufferAttribute(out, 3)); h.setAttribute('uv', new THREE.Float32BufferAttribute(uv, 2)); h.setIndex(id); h.computeVertexNormals(); G.add(new THREE.Mesh(h, new THREE.MeshStandardMaterial({ map: o.material.map, roughness: 0.85, side: THREE.DoubleSide }))); });
  _yelek = G; return G.clone(); }
function camDir() { return GBK.yon(); } // göz butonuyla etrafa bakarken de atış yönü değişmez

// ------------------------------------------------------------------ oyun durumu
const GUNDUZ = t => 9.6 + 4.6 * clamp(t / 900, 0, 1); // Yeşil Vadi'de gece olmaz: sabahtan öğleden sonraya
const SAATT = { ortak: false }; // testler saati kendisi seçebilsin diye
let yerBas = 0; /* süren maça yerden katılanda açılış sözünün söylenebileceği son an */
let state = 'load', clockH = 17.5, dayLen = 20 * 60, match = null, chute = null, plane = null, planeSnd = null, amb = {};
function msg(t, s = 2) { const m = $('msg'); m.textContent = t; clearTimeout(m._t); m._t = setTimeout(() => m.textContent = '', s * 1000); }
const SERIT = seritKur({ $, esc: t => esc(t) });
const EMJ = emojiKur(scene, camera), emojiGoster = (r, n, ben) => ben && player?.fpp && state === 'game' ? EMJ.ekranda(n) : EMJ.goster(r, n, state === 'lobby'); const KEL = kelebekKur(scene, { az: () => Bellek.duzey > 1 || CIHAZ.bas <= 1 }); dansOlay.kelebek = (r, v, an) => { if (v.distanceToSquared(camera.position) < 1600) KEL.sac(v, an === 'kalp' ? 12 : 7, { boy: .05, hiz: .62, sure: 1.9, yay: .16 }); }; // Kelebek Dansı: kalpten uçan kelebekler
const EFEKT = efekt50Kur(scene, { camera, az: () => Bellek.duzey > 1 }), oldurEfekt = (pos, ds, silah, tur, arac) => EFEKT.at(pos, DS.oldurenDesen(ds, silah, tur, arac)); // öldürme efekti: hangi aletle öldürüldüyse onun deseninden (efekt50.js)
const vurEfekt = (u, id) => { const t = performance.now(); if (!id || !u?.pos || t - (u.vuT || 0) < 190) return; u.vuT = t; EFEKT.isabet({ x: u.pos.x, y: u.pos.y + (u.stance === 2 || u.downed ? .35 : 1.2), z: u.pos.z }, id); }; // isabet efekti: vurulan kişinin üstünde
function feed(t, ben) { const f = $('feed'), d = document.createElement('div'); d.textContent = t; if (ben) d.className = 'ben'; f.append(d); setTimeout(() => d.remove(), 3000); while (f.children.length > 4) f.firstChild.remove(); } // soldan girer, 3 sn sonra kaybolur

function dunyaKur() { buildWorld(); worldGroup.updateMatrixWorld(true); worldGroup.traverse(o => { if (o.material && o.material.envMapIntensity !== undefined) o.material.envMapIntensity = 0.28; }); }
// (118) Maçın ilk karelerinde ekran kartı programları, doku ve harita resmi ilk kez kullanılır; telefonda bu 1-3 saniye sürüyor ve oyun donmuş gibi görünüyordu (gerçek ölçüm: ucMs). Kareler akıcı gelene kadar yükleme ekranı üstte kalır
const yukPerde = { t0: 0, iyi: 0, n: 0, kapat() { this.t0 = performance.now(); this.iyi = this.n = 0; $('load').classList.add('on', 'perde'); }, ac() { this.t0 = 0; YUK.bitti(); const kapa = () => { if (this.t0) return; $('load').classList.remove('perde'); if (state !== 'loading') $('load').classList.remove('on'); }; if (state === 'game') setTimeout(kapa, 160); /* '100/100' bir an görünür */ else kapa(); INIS_OLC.sifirla(); },
  kare(ms) { if (!this.t0) return; if (state !== 'game') return this.ac(); this.iyi = ms < .1 ? this.iyi + 1 : 0; this.n++; const g = performance.now() - this.t0; YUK.oran(Math.max(this.iyi / 9, Math.min(.9, this.n / 30))); if (this.iyi >= 8 && g > 350 || g > 6000 && this.n > 25 || g > 14000) this.ac(); } };
async function startMatch() { const yerel = HARITALAR[haritaTemiz(settings.harita)].yerel && !MC.donT && !MC.sey && !MC.B; if (!MC.cevrim && HARITALAR[haritaTemiz(settings.harita)].arena) { state = 'lobby'; return toast(HARITALAR[settings.harita].ad + ' yalnız çevrim içi oynanır · başka bir harita seç'); } ODA?.kapat(); kisiYolla(); SAYFA.kapat(); closePanel(); $('invToast').classList.remove('on');
  bellekDuzeyi(); dokuKur(renderer, TOUCH || TEST && location.search.includes('telefon')); /* düzey lobide değiştiyse bu maçın dokuları ona göre açılır */ BEKCI.basladi(); state = 'loading'; YUK.sifirla(); showScr('load'); const hr0 = haritaTemiz(MC.sey?.hr || MC.B?.hr || (MC.donT ? MC.don()?.hr : NET.spawn?.hr) || settings.harita), hAd = HARITALAR[hr0].yukle; yukYazi('');
  try { await loadSet([...new Set(macSeti(hr0))], 'oyun', yukGoster(0, 42)); } catch (e) { return yukHata(e, macaGir, () => { state = 'lobby'; BEKCI.bitti(); showScr('lobby'); }); }
  yukYazi(''); YUK.bas(42, 50); initAudio(); const sesY = SESLER.baslat(); if (hr0 === 'canakkale') TELSIZ.hazirla(); await enCok(Promise.resolve(sesY), 5000); SESLER.muzik(false); // ses dosyası takılırsa maç beklemez
  await dokuYukle(); YUK.bas(50, 72); SANDIK.heykelHazir(); const hazir = async () => { if (!SEHIR.hazirla) return; try { await SEHIR.hazirla(); } catch (e) { console.warn('harita', e.message); await new Promise(r => setTimeout(r, 900)); await SEHIR.hazirla(); } };
  const B = MC.cevrim && !yerel ? await (async () => { try { if (!MC.donT || MC.don()?.hr) haritaSec(hr0); await hazir(); if (!worldBuilt && !MC.B && !MC.donT) { dunyaKur(); scene.remove(worldGroup); /* sıra beklenirken lobide çizilmesin; maç açılırken geri eklenir */ } YUK.bas(72, 76); return await MC.bul(MC.sey ? { is: 'seyret', g: MC.sey.g } : MC.donT ? { is: 'bagla' } : { is: 'ara', hr: hr0, mod: macModu() + (macBak() ? '1' : ''), doldur: settings.doldur ? 1 : 0, zorla: MC.zorla ? 1 : 0 }); } catch (e) { MC.hata = e; return null; } })() : null; MC.donT = false; MC.sey = null;
  if (MC.cevrim && !yerel && !B) { state = 'lobby'; BEKCI.bitti(); showScr('lobby'); const e = MC.hata; MC.hata = null; if (e?.code === 'hazir') { MC.zorT = NET.hazirT = performance.now(); toast(e.message + ' · yine de başlatmak için tekrar bas'); } else if (e) toast(e.message || 'Maç bulunamadı'); return; }
  const hr = haritaTemiz(B ? B.hr : hr0); if (hr !== hr0) try { await loadSet([...new Set(macSeti(hr))], 'oyun', yukGoster(YUK.g, Math.max(YUK.g, 76))); } catch (e) { return yukHata(e, macaGir, () => location.reload()); } haritaSec(hr); try { await hazir(); } catch (e) { return yukHata(e, macaGir, () => location.reload()); } SEHIR.isikSec?.(B?.isk ?? 1); /* ışığı sunucu seçer */ YUK.bas(76, 82);
  if (B) { MC.basla(); } AR.basla(B); EGT.hazirla(yerel); uniBitir(); if (hr === 'canakkale' && !AR.acik) { uni55.acik = await uniYukle(); uniBasla({ rol: () => C55.S.rol, kask: () => MC.KASK55 || {}, kisiler: () => [[player?.rig, MC.B?.ben], ...[...NET.mates.values()].map(o => [o.rig, o.m?.i]), ...units.bots.map(u => [u.rig, u.d?.i])], dusman: i => MC.dusmanMi(i) }); }
  if (SANDIK.heyU !== uni55.acik) { SANDIK.heyU = uni55.acik; SANDIK.hey?.dispose?.(); SANDIK.hey = undefined; } // desensiz ölüm sandığının asker heykeli Çanakkale'de 1915 üniformalı, öteki haritalarda eskisi gibi
  clearLobby(); INIS_OLC.sifirla(); kalite.sifirla(); TEMPO.hazirla(TOUCH && !!store.get('yariHiz', 0)); sonIs = 0; applyQuality(); sky.visible = true; if (worldBuilt) scene.add(worldGroup);
  if (!worldBuilt) dunyaKur();
  CLIPS = clipsFrom('Erkek');
  // oyuncu
  const prig = new Rig(ASSETS[benimKar(prof.char)] ? benimKar(prof.char) : 'Can', CLIPS); scene.add(prig.root);
  player = new Player(prig); DAL.sifirla(player); if (prig.kamo) kamoGiy(prig, 0); AR.acik ? AR.giydir(prig, prof.eq, AR.tk) : prig.giy(); yuvaUi(); bakisKur();
  const yerden = !!B?.yd && !!B.konum; /* (145) süren maça sonradan, uçak gittikten sonra katılan: bekleme alanı ve uçak yok, haritada yerde başlar */ yerBas = 0; ATESKES.sifirla();
  const go = B ? { ...B.go, ...(yerden ? { x: B.konum[0], z: B.konum[2], y: B.konum[3] } : null), t: B.mi, s: B.tohum } : NET.spawn || { ...inisYeri(), t: Date.now(), s: Math.random() * 1e9 | 0 }; NET.spawn = null; const RT = tohumla(go.s), rr = (a, b) => a + RT() * (b - a);
  if (!B) TAK.basla(NET.sq ? go.k || sqMembers().map(m => m.gid) : [NET.gid || prof.id], go.t); const si = Math.max(0, TAK.no(NET.gid) - 1); NET.rd = NET.rv = null; NET.wn = 0; NET.mk = null; NET.isaret = null; lootCanli = false; lootNo = 0;
  const sx = go.x, sz = go.z; player.pos.set(sx + si * 3, GIRIS_VAR ? 0 : 0.5, sz + si * 2); player.yaw = go.y; if (yerden) player.pos.set(sx + (B ? 0 : si * 3), B ? B.konum[1] : groundAt(sx + si * 3, sz, 400), sz);
  // paraşüt
  chute?.sil(); chute = new Parasut(hr === 'canakkale' ? 'askeri' : prof.eq.parasut); prig.root.add(chute.kok);
  // köpek
  if (prof.eq.kopek && !AR.acik && ASSETS.Kopek) { dog = { rig: new Rig('Kopek', clipsFrom('Kopek')), barkT: 3, mode: 'Dog_Idle' }; dog.pos = dog.rig.root.position; dog.pos.set(sx + 2, groundAt(sx + 2, sz + 2, 400), sz + 2); scene.add(dog.rig.root); dog.rig.play('Dog_Idle'); }
  // botlar
  units.bots = [];
  const realN = NET.sq ? sqMembers().length : 1, nBots = go.nb || Math.max(10, (TOUCH ? 18 : 26) - (realN - 1) * 3); if (realN > 1 && !B) feed(`Takımda ${realN} gerçek oyuncu · düşman sayısı ${nBots}`);
  if (EGT.acik) EGT.kisiler(); else for (let i = 0; i < (B ? 0 : nBots); i++) { let x, z; do { x = buyukH ? clamp(sx + rr(-420, 420), -HALF + 20, HALF - 20) : rr(-HALF + 20, HALF - 20); z = clamp(sz + rr(-330, 330), -HALFZ + 20, HALFZ - 20); } while (blocked(x, z, 1) || SEHIR.suda?.(x, z) || Math.hypot(x - sx, z - sz) < (GIRIS_VAR ? 105 : 60));
    spawnBotAt(x, z); }
  // araçlar
  ARAC.temizle();
  if (EGT.acik) EGT.araclar(); else if (!B) for (const [n, x, z, y] of [[dunyaAd === 'ada' ? 'Uaz' : 'ZirhliArac', sx + 8, sz - 6, 0.3], ...SEHIR.ARAC_YER.map(q => q[0] === 'HiperAraba' ? ['Toros', ...q.slice(1)] : q)]) {
    const p = new V3(x, 0, z); let tries = 0; if (buyukH && SEHIR.suda(x, z)) continue; while (blocked(p.x, p.z, 3) && tries++ < 30) { p.x += rr(-6, 6); p.z += rr(-6, 6); } vehicles.push(new Vehicle(n, p.x, p.z, y)); }
  // yağma
  for (const l of loot) lootSil(l); loot.length = 0; yerSilBosalt(); SANDIK.temizle(); EFEKT.temizle(); KEL.temizle(); EMJ.temizle();
  if (EGT.acik) EGT.masalar(); else if (!AR.acik) for (const l of macGanimet(go.s, { nokta: HLOOT, dolu: engelY, X: HALF, Z: HALFZ, dis: haritaBilgi().dis, cnk: buyukH ? SEHIR.ozelGan?.() : null })) spawnLoot(l.kind, l.x, l.z, l.y, l.n || 1, l.id, 1); // sunucu aynı listeyi aynı tohumla çıkarır
  CAM.basla(); KAPI.basla(); // ganimetten sonra: eşyanın yeri kapı kutularından etkilenmesin
  lootCanli = true; BLG.basla(go.s, HALF, HALFZ, haritaBilgi().bolge, buyukH ? (x, z) => SEHIR.kara(x, z) : null);
  // fener
  for (const k in amb) amb[k]?.stop(); amb = {};
  clockH = haritaBilgi().gunduz ? GUNDUZ(0) : TEST && !SAATT.ortak ? 9.0 : macSaat(0); match = { t: 0, toh: go.s | 0, rain: false, rainT: Infinity, flyT: rand(25, 45) }; clearFlyers(); player.state = 'air'; player.chute = false; $('bChute').style.display = 'none'; player.basla = { slots: [...player.slots], ammo: JSON.stringify(player.ammo), esya: { ...player.esya } }; if (!SILAHLI) player.basla = { slots: [null, null, null], ammo: '{}', esya: { ...player.esya, nade: 0, sis: 0 } }; // uçaktan silahsız atlanır; can malzemesi ve bıçak kalır
  rainInit(); YUK.bas(82, 95); const nefes = async k => { YUK.oran(k); await new Promise(r => setTimeout(r, 90)); YUK.kay(); await new Promise(r => setTimeout(r, 40)); }; /* sayı ekrana yansısın, sonra çubuk kendi kaysın */ await nefes(0);
  // gölgelendiriciler maç başlamadan hazırlanır; yoksa her yeni nesne ilk göründüğünde kısa bir donma olur
  yukYazi(''); ATES.isindir(1); VMA.isindir(1); const onN = [HAVUZ.sprite(flashTex, { add: true }), HAVUZ.sprite(smokeTex, {})]; for (const o of onN) if (o.isSprite) o.scale.setScalar(.001); /* ilk ateş ve ilk biniş takılmasın */ try { updateSky(); await ARAC.isindir(() => enCok(renderer.compileAsync(scene, camera), 7000)); await nefes(.45); let dG = null; if (!AR.acik) { DROPS.isindir(o => { dG = o; o.position.copy(player.pos); o.scale.setScalar(.001); scene.add(o); }); KIRMIZI.isindir(o => dG.add(o)); HUCUM.isindir(o => dG.add(o)); HAVAN.isindir(o => dG.add(o)); OBUS.isindir(o => dG.add(o)); GEMI15.isindir(o => dG.add(o)); if (dunyaAd === 'canakkale') SBOMBA.isindir({ add: o => dG.add(o) }); if (buyukH) SEHIR.isindir?.(o => dG.add(o)); ganIsindir(dG); if (B) MC.isindir(o => dG.add(o), dokuIsit); const kE = DS.oldurenDesen(player.rig.ds, prof.weapon); SANDIK.isindir(kE, o => dG.add(o)); EFEKT.hazirla([kE, DS.oldurenDesen(player.rig.ds, prof.weapon2)]); } await nefes(.6); await enCok(renderer.compileAsync(scene, camera), 7000); vmHazir(); if (dG) scene.remove(dG); } catch (e) { console.warn('ön hazırlık atlandı', e.message); } for (const o of onN) HAVUZ.birak(o); ATES.temizle(); VMA.temizle();
  YUK.bas(95, 99.6); state = 'game'; showScr('hud'); yukPerde.kapat(); GOS.basla(); DUS.temizle(); GIRIS.bekle = B?.bek ?? (hr === 'canakkale' ? 30 : 40); GIRIS.ek = ''; if (AR.acik || EGT.acik) { GIRIS.faz = 'savas'; GIRIS.tut = false; player.state = 'ground'; } else if (yerden) { GIRIS.yerde(); player.state = 'ground'; player.spawnT = performance.now(); NET.hz = go.t; NET.bk = 0; if (!B?.don) yerBas = performance.now() + 25000; } else if (GIRIS_VAR || B) { GIRIS.basla(go, si); if (B) { GIRIS.t0 = MC.t0(); if (B.don && B.durum >= 2) GIRIS.atlaGec(); else if (!B.don) { player.pos.x = B.yer[0]; player.pos.z = B.yer[1]; } } GIRIS.tut = TAK.acik && !B; NET.hz = go.t; NET.bk = 0; GIRIS.tutT = performance.now(); } scopeBtn(); updateFm(); $('bLeanL').classList.remove('on'); $('bLeanR').classList.remove('on'); updateHud(true); msg(AR.acik ? '' : EGT.acik ? 'Eğitim alanı: silah ve malzemeyi masalardan al, araçlar arkada' : yerden ? B?.don ? '' : 'Süren maça katıldın · silahını çevrenden topla' : GIRIS_VAR ? 'Bekleme alanı: silahları masalardan al ve dene' : 'Maç başladı', 4);
  kendiAd(); clearMates(); NET.shots = 0; pubNow(); OYAZ.basla(); if (B) { MC.basladi(); SOH.yenile(); }
  if (TEST) window.__sc = { VM, get player() { return player; }, get bots() { return units.bots; }, get cam() { return camera; }, flyers, boxes, DROPS, get clock() { return clockH; }, spawnFlyer, startAct, get act() { return act; }, get match() { return match; }, vehicles, rayBoxes, collide, get settings() { return settings; }, enableGyro, get gstate() { return state; }, get editing() { return editing; }, groundAt, HOUSES, SEHIR, kalite, renderer, blocked, wg: worldGroup, get houseObjs() { return HOBJ; }, hide(k, v) { worldGroup.traverse(o => { if (o.userData[k]) o.visible = v; }); }, stat() { const st = {}; worldGroup.traverse(o => { if (!o.isMesh) return; const k = o.userData.tripo || (o.userData.ev ? 'ev' : 'diger'); const t = (o.geometry.index ? o.geometry.index.count : o.geometry.attributes.position.count) / 3 * (o.count || 1); st[k] = (st[k] || 0) + Math.round(t); }); return st; }, get rinfo() { const ar = renderer.info.autoReset; renderer.info.autoReset = false; renderer.info.reset(); renderer.render(scene, camera); const r = { calls: renderer.info.render.calls, tri: renderer.info.render.triangles }; renderer.info.autoReset = ar; return r; } }; // yalnız yerel test
}

// iniş bölgesi: şehrin kenarında, çevresi en boş nokta; uçuş yönü şehir merkezine doğru
function inisYeri() { if (SEHIR.INIS) { const [x, z, y] = SEHIR.INIS[Math.random() * SEHIR.INIS.length | 0]; return { x, z, y }; } let en = null; for (let i = 0; i < 90; i++) { const k = Math.random() * 6 | 0, a = rand(-330, 330), b = rand(330, 392), x = k < 2 ? a : k & 1 ? -b : b, z = k === 0 ? -rand(800, 880) : k === 1 ? rand(800, 880) : rand(-820, 820); if (Math.abs(z - 422) < 22) continue; if (blocked(x, z, 2)) continue; let n = 0; for (const q of boxesNear(x, z, 26)) if (q.h > 1.2 && q.x1 > x - 26 && q.x0 < x + 26 && q.z1 > z - 26 && q.z0 < z + 26) n++; if (!en || n < en.n) en = { x, z, n }; } en ||= { x: 0, z: 380 }; return { x: Math.round(en.x), z: Math.round(en.z), y: Math.round((Math.atan2(-en.x, -en.z) + rand(-0.4, 0.4)) * 100) / 100 }; }
const ATESKES = ateskesKur({ el: $, msg: (t, s) => msg(t, s), acik: () => MC.acik && state !== 'lobby', sahada: () => state === 'game' && player?.alive });
const macT = () => MC.acik ? MC.savasSn() : GIRIS_VAR ? GIRIS.faz === 'bekle' ? 0 : GIRIS.sure : match.t; // uçağa binildiğinden beri saniye
const BLG = bolgeCizKur({ $, msg: (t, s) => msg(t, s), kutu, scene, camera, TOUCH, player: () => player, T: macT, saha: () => (state === 'game' || state === 'spec') && GIRIS.faz !== 'bekle', hasar(n) { if (MC.acik) return; player.damage(n, null, null, 'bolge'); for (const b of units.bots) if (b.alive && !b.kukla && Math.hypot(b.pos.x - BLG.D.x, b.pos.z - BLG.D.z) > BLG.D.r) b.damage(n, null, null, 'bolge'); } });
const GIRIS = new Giris({ askeri: () => dunyaAd === 'canakkale', rota: () => dunyaAd === 'canakkale' ? karaRota(HALF, HALFZ, (x, z) => SEHIR.suda(x, z), [185, 90]) : rota(HALF, HALFZ), hiz: () => haritaBilgi().ucak, ses: () => MC.acik && SOH?.tur === 'livekit' ? 'Uçakta herkes birbirini duyar' : '', scene, normalized, ASSETS, pushBox, spawnLoot, loot, lootSil, play, loop, sprite, flashTex, smokeTex, explosion, shake, msg, feed, rand, worldGroup, units, el: $, player: () => player,
  birak() { const p = player, B = kitVer(p.basla, !AR.acik && haritaBilgi().hucum); for (let i = loot.length - 1; i >= 0; i--) if (loot[i].m.position.z > BEK_Z) { lootSil(loot[i]); loot.splice(i, 1); } for (const n of nades) scene.remove(n.m); nades.length = 0; SISLER.temizle(); CANTA.kapat(); p.slots = B.slots; p.ammo = mermiKur(JSON.parse(B.ammo)); p.esya = B.esya; p.ekler = {}; p.gst = {}; p.ikz = null; p.elle = {}; IKZ.duzelt(p, GUNS[p.slots[0]]?.mag); DB.sifirla(p); if (SILAHLI) DB.hazir(p, p.slots, 'kirmizi'); p.hp = 100; p.armor = 0; p.heal = null; p.en = 0; p.reload = 0; p.stance = 0; p.lean = 0; p.climb = null; p.holstered = p.rig.holstered = false; p.helmet = { lvl: 1, dur: 100 }; p.dmgDone = 0; NET.shots = 0; p.rig.yuvalar = p.slots; if (p.slots[0]) { p.gun = p.slots[0]; p.rig.yok = false; p.rig.attachWeapon(p.gun); } else silahsiz(p); DB.yenile(); yuvaUi(); updateHud(true); setTimeout(isindir, 60); },
  atla(h) { const p = player; p.state = 'air'; p.vel.set(0, -6, 0); p.av = h; p.chute = false; p.rig.root.visible = true; p.spawnT = performance.now(); p.pitch = -0.35; $('bChute').innerHTML = PARASUT; $('bChute').style.display = 'block'; }, havadan: () => SEHIR.havadan?.() });
const UCAKUI = ucakUiKur({ $, camera, player: () => player, GIRIS: () => GIRIS, MC: () => MC, TAK: () => TAK, get NET() { return NET; }, units, esc: t => esc(t), get RENK() { return GOS.RENK; }, takip: () => TAKIP }); // uçak ve atlayış ekranı
// uçağa binerken (ekran karanlıkken) atlayış ve patlamada ilk kez görünecek malzemeler derlenir: ATLA deyince takılma olmaz
function isindir() { if (!player) return; const kok = player.rig.root, g = [kok, chute?.kok].filter(Boolean).map(o => [o, o.visible]); for (const [o] of g) o.visible = true; const f = [sprite(flashTex, camera.position, 0.001, 0.2, { add: true }), sprite(smokeTex, camera.position, 0.001, 0.2)]; for (const o of [scene, vmScene]) try { renderer.compile(o, camera); } catch {} ARAC.isindir(L => L.forEach(o => renderer.compile(o, camera, scene))).catch(() => {}); try { ZAFER.isindir(o => renderer.compile(o, camera, scene)); } catch {} kok.traverse(o => { for (const m of o.material ? [].concat(o.material) : []) for (const k in m) if (m[k]?.isTexture) renderer.initTexture(m[k]); }); for (const [o, v] of g) o.visible = v; }
const TAK = new Takim({ gid: () => NET.gid, uyeler: () => NET.sqPeers, units, player: () => player, get ANIM_ID() { return ANIM_ID; }, GUN_ID, botOldu(u, k) { const ben = k && k === TAK.no(NET.gid), o = !ben && k ? [...NET.mates.values()].find(o => TAK.no(o.m?.gid) === k) : null; u.kukla = false; u.uzak = true; u.hp = 0; u.alive = false; u.die(ben ? player : o ? { o, no: k } : null, 'mermi'); }, botSilah(b, g) { b.gun = g; if (ASSETS[g]) b.rig.attachWeapon(g); },
  atisGoster(b) { b.lastShot = performance.now(); const mz = b.rig.muzzleWorld(new V3()), y = b.rig.root.rotation.y; muzzle(mz, new V3(Math.sin(y), 0, Math.cos(y)), b.gun, 1, b.rig.ds); tracer(mz, mz.clone().add(new V3(Math.sin(y) * 60, rand(-1, 1), Math.cos(y) * 60)), b.gun); const G = GUNS[b.gun]; play(atisKayit(G), mz, 0.9, rand(0.92, 1.05) * (G.hiz || 1), 260); KV.atis(b.rig); GOS.iz('mermi', b.pos, b); },
  isle: { di(m, i, x, y, z) { if (units.bots[i]?.alive) DUS.ekle(i, m.gid, x, y, z); }, d(m, tur, id, n, kind) { if (!TAK.yetkili()) return; const u = units.bots[id]; if (!u || !u.alive) return; const o = [...NET.mates.values()].find(o => o.m?.gid === m.gid); u.damage(clamp(+n || 0, 0, 1000), o ? (o.vk ||= new Vekil(o)) : null, o?.rig.root.position, kind); if (u.alive && u.state && u.state !== 'catisma' && o) { u.state = 'arama'; u.goal = o.rig.root.position.clone(); } },
    h(m, no, n, x, z, kind) { if (no !== TAK.no(NET.gid) || !player?.alive || !sahada()) return; player.damage(clamp(+n || 0, 0, 120), null, new V3(+x || 0, 1, +z || 0), kind); },
    sn(m, no, x, y, z, L) { if (![x, y, z].every(Number.isFinite)) return; SANDIK.ekle('p' + (no | 0), x, y, z, esc(m.n || 'Oyuncu') + ' · sandık', paketAc(L, esyaGecer)); },
    al(m, id) { if (SANDIK.cikar(id)) return; const i = loot.findIndex(l => String(l.id) === id); if (i >= 0) { lootSil(loot[i]); loot.splice(i, 1); } },
    dr(m, kind, x, z, y, n, id) { if (typeof kind !== 'string' || !(LOOT_T[kind] || (/^[wm]_/.test(kind) && GUNS[kind.slice(2)])) || loot.length > 16000 || loot.some(l => String(l.id) === String(id))) return; spawnLoot(kind, clamp(+x, -HALF, HALF), clamp(+z, -HALFZ, HALFZ), +y || 0, clamp(n | 0, 1, 400), String(id)); if (loot.length) loot[loot.length - 1].at = 1; },
    nd(m, x, y, z, a, b, c) { if ([x, y, z, a, b, c].every(Number.isFinite)) throwNade(new V3(x, y, z), new V3(a, b, c), null, true, 'nade', m?.ds); } } });
const kopekSu = () => { if (buyukH && dog.pos.z < BEK_Z && suDerin(dog.pos.x, dog.pos.z) > .7) dog.pos.y = Math.max(dog.pos.y, -.68); }; // (131) köpek de suyun üstünde yüzer
const tepeli = p => { if (SEHIR.yukseklik) p.y = groundAt(p.x, p.z, p.y); }; // engebeli haritada bot ve köpek yüzeyde kalır
function spawnBotAt(x, z) { const r = new Rig('Can', CLIPS); r.root.position.set(x, SEHIR.yukseklik?.(x, z) ?? 0, z); scene.add(r.root); const b = new Bot(r, 1); b.yaw = rand(0, 6.28); r.play('Rifle_Hold'); units.bots.push(b); return b; }
// takım arkadaşını kaldırma (yakındayken KALDIR butonu)
let act = null, actCand = null;
const yardimVar = p => MC.acik && !p.kaldirildi && performance.now() - (p.yrdT || -1e9) > 6000 && [...NET.mates.values()].some(o => o.m?.g?.al && !o.m.g.dn); // yaralıyken takımdan yardım istenir, 6 saniyede bir
function findAct() { const p = player; if (p?.alive && p.downed) return yardimVar(p) ? { kind: 'yrd', ad: 'YARDIM İSTE' } : null; if (!p || !p.alive || p.vehicle || p.state !== 'ground') return null; if (HAVAN.ben >= 0) return { kind: 'hvn', ad: 'BIRAK' }; if (OBUS.ben >= 0) return { kind: 'obs', ad: 'BIRAK' }; if (GEMI15.ben >= 0) return { kind: 'gm', ad: 'GEMİDEN İN' }; if (ROKET15.ben >= 0) return { kind: 'rk', ad: 'BIRAK' };
  for (const o of NET.mates.values()) { const g = o.m?.g; if (g && g.dn && g.al && !g.kl && o.rig.root.position.distanceTo(p.pos) < 2.6) return { kind: 'rv', o, ad: 'İLK YARDIM', dur: 4 }; }
  const sn = !SANDIK.acik && SANDIK.yakin(p.pos); if (sn) return { kind: 'sn', sn, ad: 'SANDIĞI AÇ' };
  const hv = HAVAN.yakin(p.pos); if (hv) return { kind: 'hvn', hv, ad: 'HAVANI KULLAN' }; const ob = OBUS.yakin(p.pos); if (ob) return { kind: 'obs', ob, ad: ob.ad }; const rk = ROKET15.yakin(p.pos); if (rk) return { kind: 'rk', rk, ad: rk.ad }; const gm = GEMI15.yakin(p.pos); if (gm) return { kind: 'gm', gm, ad: gm.ad };
  return null; }
function startAct() { if (act || !actCand) return false; if (actCand.kind === 'yrd') { player.yrdT = performance.now(); MC.m({ k: 'yrd' }); msg('Takımına yardım çağrısı gitti', 1.6); play('ui_onay', null, .6); return true; } if (actCand.kind === 'sn') { SANDIK.ac(actCand.sn); return true; } if (actCand.kind === 'hvn') { HAVAN.tus(actCand.hv); return true; } if (actCand.kind === 'obs') { OBUS.tus(actCand.ob); return true; } if (actCand.kind === 'gm') { GEMI15.tus(actCand.gm); return true; } if (actCand.kind === 'rk') { ROKET15.tus(actCand.rk); return true; } act = { ...actCand, t: 0, from: player.pos.clone() }; if (act.kind === 'rv') { if (MC.acik) MC.m({ k: 'kal', i: act.o.m.i }); else NET.rv = act.o.m.gid; } if (player.stance === 0) setStance(1); return true; }
function updateAct(dt) {
  actCand = findAct(); const b = $('bAct');
  if (b) { const show = !!(actCand || act); b.style.display = show && !editing ? 'block' : 'none'; if (show) b.textContent = act ? `${act.ad} %${Math.min(100, Math.round(act.t / act.dur * 100))}` : actCand.ad + (TOUCH ? '' : ' (F)'); }
  if (!act) return; const p = player, tp = act.o.rig.root.position;
  if (!p.alive || p.downed || p.pos.distanceTo(act.from) > 1.2 || tp.distanceTo(p.pos) > 3 || !act.o.m?.g?.dn) { if (MC.acik) MC.m({ k: 'kal', i: act.o.m.i, dur: 1 }); act = null; NET.rv = null; msg('İptal edildi', 1.2); return; }
  act.t += dt; if (act.t < act.dur) return;
  if (MC.acik) { if (act.t > act.dur + 2) act = null; return; } // kaldırmayı sunucu onaylar
  NET.rd = act.o.m.gid; NET.rt = Date.now(); NET.rv = null; setTimeout(() => { NET.rd = null; }, 3000); feed(`${act.o.m.n} kaldırıldı`); p.revives = (p.revives || 0) + 1;
  act = null; }
function revivePlayer(by) { if (player.kaldirildi || !player.alive) return; player.kaldirildi = true; player.stance = 0; player.downed = false; player.hp = 30; feed(`${by} seni kaldırdı`); msg('Kaldırıldın! Ayağa kalk', 2); updateHud(true); }
// gökyüzünden geçen uçaklar
const flyers = [];
function spawnFlyer() { if (!ASSETS.NakliyeUcagi) return; /* arenada uçak modeli yüklenmez */ const n = Math.random() < 0.35 ? 2 : 1, a = rand(0, 6.28), d = new V3(Math.sin(a), 0, Math.cos(a)), side = new V3(d.z, 0, -d.x), off = rand(-220, 220), y = rand(125, 170);
  for (let i = 0; i < n; i++) { const m = normalized('NakliyeUcagi'); m.position.copy(player.pos).addScaledVector(d, -780 - i * 45).addScaledVector(side, off + i * 50); m.position.y = y + i * 8; m.rotation.y = a; scene.add(m); flyers.push({ m, d, life: 1560 / 82 + i, snd: i === 0 ? loopC('ucak_motor', 0) : null }); } }
function updateFlyers(dt) { match.flyT -= dt; if (match.flyT <= 0 && player.state === 'ground') { match.flyT = rand(55, 110); spawnFlyer(); }
  for (let i = flyers.length - 1; i >= 0; i--) { const f = flyers[i]; f.m.position.addScaledVector(f.d, 82 * dt); f.life -= dt; f.snd?.set(f.m.position, 1.7, 1); if (f.life <= 0) { scene.remove(f.m); f.snd?.stop(); flyers.splice(i, 1); } } }
function clearFlyers() { for (const f of flyers) { scene.remove(f.m); f.snd?.stop(); } flyers.length = 0; }
function checkWin() { if (MC.acik) return; const alive = units.bots.filter(b => b.alive).length; if (alive === 0 && sahada() && (player.alive || state === 'spec')) setTimeout(() => endMatch(true), 1500); }
function endMatch(won) {
  if (state !== 'game' && state !== 'spec') return; if (MC.acik && !MC.sonuc) return MC.bekleSon(); if (ZAFER.son(won, () => endMatch(won))) { if (won) window.__telsiz?.('kazandik'); SONUC.dugme(); return; } /* kazanınca önce bayrak töreni */ if (MC.acik) return !won && MC.digerIzle() ? undefined : macSonu(MC.sonuc); /* takım bitti: önce öldüren takım izlenir, sonuç sağ üstteki düğmeyle açılır */ if (won) NET.wn = TAK.mi; GOS.izleBitir(); CANTA.kapat(); GIRIS.kapat(); OYAZ.basla(); state = 'end'; document.exitPointerLock?.();
  const surv = (performance.now() - player.spawnT) / 1000, alive = units.bots.filter(b => b.alive).length, place = won ? 1 : alive + 1;
  const xp = Math.round(60 + (player.revives || 0) * 60 + player.kills * 40 + player.dmgDone * 0.15 + surv * 0.4 + (won ? 300 : 0));
  addXp(xp); prof.matches++; if (!won) prof.deaths++; prof.kills += player.kills; prof.wins += won ? 1 : 0; prof.dmg += Math.round(player.dmgDone); prof.time += Math.round(surv); prof.best = Math.max(prof.best, player.kills);
  prof.history.unshift({ d: new Date().toLocaleString('tr-TR'), place, kills: player.kills, dmg: Math.round(player.dmgDone), surv: Math.round(surv), xp, won, boy: 1, takim: units.bots.length + 1, kisi: place, kal: player.revives || 0 }); prof.history = prof.history.slice(0, 20); saveProf();
  SONUC.hazir({ yerel: 1, won, place, takim: units.bots.length + 1, boy: 1, kills: player.kills, dmg: Math.round(player.dmgDone), surv, xp }, SONUC.secti); // pencere kendiliğinden açılmaz: sağ üstte LOBİYE DÖN (sonuc57.js)
}
// çevrim içi maç sonucu: bütün sayılar sunucudan gelir ve hesaba orada yazılır
function macSonu(S) { C55.bitir(); K56.bitir(); OYAZ.basla(); /* maçın takım yazışması silinir, özel mesajlar kalır */ GOS.izleBitir(); CANTA.kapat(); SANDIK.kapat(); GIRIS.kapat(); state = 'end'; document.exitPointerLock?.(); if (S.prof) { for (const k of ['matches', 'wins', 'deaths', 'kills', 'dmg', 'time', 'best', 'level', 'xp', 'history', 'kp', 'kpEn', 'kn', 'enk', 'cv']) if (S.prof[k] != null) prof[k] = S.prof[k]; saveProf(); refreshProfile(); } SONUC.hazir(S, S.terk || SONUC.secti); }
// ölünce hayattaki takım arkadaşları izlenir (numarayla geçiş); hepsi ölünce maç sonu açılır
function izle() { state = 'spec'; $('vig').style.boxShadow = ''; GOS.izleBasla(); }
// (121) lobiye dönüş hiçbir durumda takılmaz: onay penceresi açıkken yeniden doğulsa, izlenen kişi ölse, sonuç gecikse ya da temizlik sırasında bir adım hata verse de oyuncu lobiye geçer
function lobiyeGec() { if (state === 'lobby' || state === 'loading') return; if (MC.B?.sey || EGT.acik) return toLobby(); if (state === 'end' || MC.sonuc) return SONUC.iste(); SONUC.secti = true; document.body.classList.remove('revir'); GOS.izleBitir(); if (player) player.alive = false; const B = MC.B; if (MC.acik && MC.B?.faz === 'bekle' && GIRIS.faz === 'bekle') return toLobby(); endMatch(false); setTimeout(() => { if (MC.B !== B) return; if (state === 'game' || state === 'spec') toLobby(); else if (state === 'end' && !SONUC.acik) SONUC.iste(); }, 3500); }
function toLobby() { for (const e of document.querySelectorAll('.onay')) e.remove(); try { lobiTemiz(); } catch (e) { console.warn('lobiye dönüş', e); try { window.SC_NET?.olc?.({ lobiHata: String(e?.message || e).slice(0, 120) }); } catch { /* bildirim gitmezse de sürer */ }
    for (const is of [() => SONUC.kapat(), () => GOS.kapat(), () => MC.kapat(), () => clearMates(), () => { units.bots = []; player = null; dog = null; }, () => scene.remove(worldGroup), () => macBirak()]) try { is(); } catch (h) { console.warn('lobiye dönüş', h.message); } state = 'lobby'; try { buildLobby(); showScr('lobby'); refreshProfile(); applyQuality(); } catch (h) { location.reload(); } } } // lobi de kurulamazsa sayfa yenilenir: hesap açık kalır, doğrudan lobi gelir
function lobiTemiz() { SONUC.kapat(); BAK.k = false; document.body.classList.remove('bakis1'); uniBitir(); ZAFER.temizle(); C55.bitir(); K56.bitir(); AR.bitir(); EGT.bitir(); BLG.bitir(); BEKCI.bitti(); if (TOUCH && TEMPO.yas > 20) store.set('yariHiz', TEMPO.b > 1 ? 1 : 0); TEMPO.sifirla(); OLC.yeniMac();
  state = 'lobby'; SV.acik = false; OYAZ.basla(); document.body.classList.remove('ucus'); UCAKUI.kapat(); DSEC.kapat(); GOS.kapat(); DUS.temizle(); GIRIS.kapat(); MC.kapat(); $('end').classList.remove('on'); clearMates(); NET.hz = NET.bk = 0; TAK.basla([], 0); NET.sqRoom?.presence({ g: null, go: null, mi: null, ev: null, bt: null }).catch(() => {}); if (MC.cevrim) { sqPres(); SOH.yenile(); setTimeout(() => SOS.yenile(), 300); } SOS.lobide(); setTimeout(pubNow, 50); ODA?.lobi();
  for (const u of allUnits()) { scene.remove(u.rig.root); kokSil(u.rig.root); } ARAC.temizle(); document.body.classList.remove('aracta', 'a-sof', 'a-yol');
  if (dog) { scene.remove(dog.rig.root); kokSil(dog.rig.root); } clearFlyers(); DROPS.temizle(); KIRMIZI.temizle(); HUCUM.temizle(); FUZE.temizle(); HAVAN.temizle(); OBUS.temizle(); GEMI15.temizle(); ROKET15.temizle(); SBOMBA.temizle(); act = null; for (const k in amb) amb[k]?.stop(); for (const l of loot) lootSil(l); loot.length = 0; yerSilBosalt(); SANDIK.temizle(); EFEKT.temizle(); KEL.temizle(); EMJ.temizle();
  for (const n of nades) scene.remove(n.m); nades.length = 0; SISLER.temizle(); TAKIP.kapat();
  toggleNvg(false); units.bots = []; player = null; dog = null;
  scene.remove(worldGroup); if (rain) rain.visible = false;
  macBirak(); SESLER.muzik(true); buildLobby(); showScr('lobby'); refreshProfile(); applyQuality(); setTimeout(() => RUTBE.bekle(), 900); setTimeout(() => SANS.tazele(), 1500);
}

// ------------------------------------------------------------------ güncelleme
const clock = new THREE.Clock();
let lastFrame = 0; const KSINIR = new KareSinir(), HZ = new HzOlcer();
const OLC = olcumKur({ gl: () => renderer.getContext(), hiz: (ms, t) => { ISI.ornek(ms, isiT ? (t - isiT) / 1000 : 9, TEMPO.b > 1 ? TEMPO.sonFps : kalite.fps, Math.min(fpsSec(), displayHz) / TEMPO.b); isiT = t; }, yolla: o => { if (!TEST || location.search.includes('olcum')) window.SC_NET?.olc?.(o); }, bilgi: () => ({ d: gfxDuzey('savas'), oto: settings.gfxS === OTO ? 1 : 0, cizim: olcC, ucgen: olcU, isi: isiK, tem: TEMPO.b, ...INIS_OLC.ms, kor: +kalite.koruma, gol: +(renderer.shadowMap.enabled && !golgeKap), ms: window.SC_PING?.ms != null ? Math.round(SC_PING.ms) : undefined, olcek: +renderer.getPixelRatio().toFixed(2), bsm: kalite.i, krt: kalite.kartli ? 1 : 0, ...parcaSure(), hedef: Math.min(fpsSec('savas'), displayHz), en: screen.width, boy: screen.height, dpr: devicePixelRatio, kisi: allUnits().filter(u => u.alive && u.pos.distanceTo(camera.position) < 150).length, gpu: CIHAZ.ios ? 'iPhone/iPad' : CIHAZ.neden, ist: navigator.standalone || window.SC_KABUK ? 'uygulama' : 'tarayıcı', hr: String(settings.harita || ''), tur: String(MC.B?.mod || '') }) });
let olcC = 0, olcU = 0; const ONH = onHazir98({ renderer, scene, camera });
// oyun hesabının telefonda hangi bölümde beklediği (ms/kare): tuv harita ve pusula çizimi, krk karakterler
const PRC = { n: 0, tuv: 0, krk: 0 }; function parcaSure() { const n = PRC.n || 1, o = { tuv: +(PRC.tuv / n).toFixed(1), krk: +(PRC.krk / n).toFixed(1) }; PRC.n = PRC.tuv = PRC.krk = 0; return o; }
const iskeletler = k => { const S = new Set(); k.traverse(o => { if (o.isSkinnedMesh) S.add(o.skeleton); }); return [...S]; };
// arkadaşının maçını izleyenin kendi gövdesi, silahı ve paraşütü hiçbir anda çizilmez (yükleme, uçak, araç ya da karakter değişimi yeniden açsa bile)
function izleyenGizle() { player.rig.root.visible = false; if (chute?.kok) chute.kok.visible = false; if (player.alive) { player.alive = false; player.hp = 0; } }
function frame(now = 0) {
  requestAnimationFrame(frame); if (HZ.kare(now)) displayHz = HZ.hz; if (HZ.kesin > ekrHz) hzArt(HZ.kesin);
  const cap0 = fpsSec(), lobide = state === 'lobby' && !editing, cap = lobide ? lobiHizi(Math.min(cap0, displayHz), (now - sonDok) / 1000, sayfaOrter(), SALON.duragan) : TOUCH && state === 'spec' ? Math.min(cap0, 30) /* yalnız izlerken 30 kare: telefon dinlenir, ayar değişmez */ : TEMPO.b > 1 ? Math.min(cap0, displayHz) / TEMPO.b : cap0; if (!KSINIR.gec(now, cap, displayHz)) return; const hamDt = (now - lastFrame) / 1000; lastFrame = now; const isT = performance.now();
  if (state === 'game' && !editing && player && sahada()) {
    const hedef = Math.min(cap0, displayHz), eski = TEMPO.hal;
    if (TOUCH) TEMPO.kare(hamDt, hedef, sonIs, isiK, !kisilir() || kalite.sonda);
    if (TEMPO.hal !== eski) {
      kalite.yari();
      if (gfxCtx === 'savas') oranAyarla(pikselOran(prSinir(), kaliteB.olcek));
    } else if (kisilir()) {
      kalite.kare(hamDt, hedef / TEMPO.b, sonIs, TEMPO.b > 1, isiK);
    }
  }
  renderer.shadowMap.needsUpdate = true; GOLGE.her = gfxCtx === 'savas' ? Math.max(kaliteB.golge, isiK + 1, detayK + 1, TOUCH && gfxDuzey() < 2 ? 2 : 1) : 1;
  const dtG = clock.getDelta(), dt = Math.min(dtG, 0.05), dtS = MC.acik ? dtG : dt; // dtS: anını sunucunun verdiği olaylar (bombardıman, hava saldırısı) kare takılsa da geri kalmaz
  yukPerde.kare(hamDt); if (state === 'loading') return; /* (118) yükleme ekranı kapalıyken sahne çizilmez: arka planda süren derlemeyi beklemeye zorluyordu */
  if (RPS.kare(dtG) || SANS.kare(dtG)) return; // RP sayfası açık: lobi yerine onun sahnesi çizilir
  if (SONUC.kare(dtG)) return; // sonuç sayfası açık: maç ne güncellenir ne çizilir
  if (state === 'lobby') updateLobby(dt);
  else if ((state === 'game' || state === 'spec' || state === 'end') && !editing) updateGame(dt, dtS); sonGun = performance.now() - isT;
  ATS.kare();
  const vmC = VM.on && state === 'game' && !!player?.alive; if (vmC) { vmUpdate(dt); vmScene.updateMatrixWorld(); if (VM.arms) GOLGE.onden(VM.arms._isk ||= iskeletler(VM.arms.root)); }
  if (MC.B?.sey && player && state !== 'lobby') izleyenGizle(); if (state !== 'lobby') { UZUV.uygula(dt); GBK.kafa(player?.rig); if (player) gorunmezAl(units.bots, camera, player); } const g1c = state === 'game' && G1.once(performance.now()); try { renderer.render(scene, camera); olcC = renderer.info.render.calls; olcU = renderer.info.render.triangles; } finally { if (g1c) { G1.geri(); player.rig.root.visible = false; } gorunmezVer(); GBK.geri(); UZUV.geri(); }
  DS.ZAMAN.value = (DS.ZAMAN.value + dt) % 3600; if (vmC) { renderer.autoClear = false; renderer.clearDepth(); renderer.render(vmScene, vmCam); renderer.autoClear = true; }
  if (state === 'game' && player && !editing && !document.hidden) INIS_OLC.kare(now, player.state, player.chute);
  else INIS_OLC.ara();
  if (state === 'game' && !editing) ONH.kare(performance.now() - isT, 1000 / Math.min(cap0, displayHz) * TEMPO.b, player.state !== 'ground' || !(player.curSpeed > .1) && !mouseDown && !btnHeld.fire && !aimHeld);
  sonIs = performance.now() - isT; OLC.kare(now, sonIs, state === 'game' && !editing, sonGun);
}
// şehrin gölgesi seyrek, karakter ve araçlarınki her kare çizilir (golge.js)
const GOLGE = golgeKur({ renderer, kapali: () => golgeKap, cizOnce: gorunmezVer, gunes: () => sun, savasta: () => gfxCtx === 'savas' && !!player && state !== 'lobby', merkez: () => sun.target.position, liste(L) { if (player?.rig) L.push(player.rig.root); for (const b of units.bots) L.push(b.rig.root); for (const o of NET.mates.values()) L.push(o.rig.root); if (dog) L.push(dog.rig.root); for (const v of vehicles) { const q = v.root.position, g = v._gl ||= { x: q.x, z: q.z, n: 0 }; if (Math.abs(g.x - q.x) + Math.abs(g.z - q.z) > 1e-3) { g.x = q.x; g.z = q.z; g.n = 20; } if (g.n-- > 0) L.push(v.root); } } });
GOLGE.hafif = golgeGeo; if (TOUCH) GOLGE.EN = 24; /* (142) duran çevrenin gölgesi telefonda 8 yerine 24 karede bir (yürüyünce yine hemen) yenilenir: düzenli aralıklı kare uzaması */ const kendiBoy = () => gfxDuzey('savas') < (TOUCH ? 2 : 1) || detayK === 2 ? 190 : 999;
const yukK = () => Math.max(detayK, isiK, TOUCH && gfxDuzey('savas') < 2 ? 1 : 0);
const camQ = new THREE.Quaternion(), camE = new THREE.Euler(), camBakV = new V3(), camHz = new V3(), camShake = new V3();
const camYan = new V3(), camOff = new V3(), camTarget = new V3(), _ruz = new V3();
const elUi = YM.butonKur($); let gozE = false;
function gozKare(dt) { const p = player; if (state !== 'game' || !p?.alive) GBK.sifirla(); else if (kamAli) GBK.disari(KAM.serbest, KAM.gy, KAM.gp, KAM.asil, camQ); else GBK.kare(dt, p.vehicle ? p.fpp ? null : gozM.copy(p.vehicle.pos).setY(p.vehicle.pos.y + 1.4) : p.fpp && p.state === 'ground' ? null : camTarget); p.gozY = GBK.acik ? GBK.y : 0; if (GBK.acik !== gozE) { gozE = GBK.acik; document.body.classList.toggle('gozde', gozE); } } const gozM = new V3();
// Uzak karakterlerin aynı karede topluca güncellenmesini önle.
// Adımlar farklı karelere dağılır; mikser gerçek birikmiş süreyi kullanır.
let animSaat = 0;
function animSirasi(i, ara, dt) {
  const faz = animSaat / ara + i * .61803398875;
  return Math.floor(faz) !== Math.floor(faz - dt / ara);
}
function updateGame(dt, dtS = dt) {
  elUi(player && player.alive && (state === 'game' || state === 'end') && player.state !== 'air' && player.state !== 'ucak' ? elHal(player) : '');
  match.t += dt; if (haritaBilgi().gunduz) clockH = GUNDUZ(macT()); else if (!TEST || SAATT.ortak) clockH = macSaat(MC.acik ? MC.savasSn() : GIRIS_VAR ? GIRIS.faz === 'bekle' ? 0 : GIRIS.sure : match.t); updateSky(); DAL.ortam(scene, camera, sky, hemi, sun, buyukH && player?.pos.z < BEK_Z && suDerin(camera.position.x, camera.position.z) > 0); // hep gündüz (gece.js)
  if (TAK.acik && GIRIS.faz === 'bekle' && GIRIS.tut) bekleEsitle(); else if (TAK.acik && GIRIS.faz === 'bekle') saatEsitle(); GIRIS.guncelle(dt); ELD.kare(dt); if (player.alive && player.state !== 'ucak') updatePlayer(dt); const sv = sahada();
  // botlar
  TAK.guncelle(dt); if (MC.acik) MC.guncelle(dt); else if (EGT.acik) EGT.guncelle(dt); else if (sv) { for (const b of units.bots) updateBot(b, dt); }
  CESET.basla(); updateDog(dt); netTick(dt); if (chute?.guncelle(dt, player.yonX || 0, player.fren || 0) && player.hs) { const v = Math.hypot(player.av.x, player.av.z); chute.egim(clamp((v - 5) / 9, -.3, 1) * .2, (player.yonX || 0) * .3, dt); }
  if (!MC.acik) for (const v of vehicles) if (v !== player.vehicle) { if (Math.abs(v.speed) > 0.1) updateVehicle(v, dt, { x: 0, y: 0, brake: true }); else { if (v.snd) v.snd.set(v.pos, .35, 0); } }
  ARAC.guncelle(dt); AGS.adim(dt);
  updateNades(dt); updateNadeHand(dt); SISLER.guncelle(dt); TAKIP.guncelle(dt); updateDusen(dt); updateFx(dt); EFEKT.guncelle(dt); KEL.guncelle(dt); EMJ.guncelle(dt); if (player.alive) updateLoot(dt); SANDIK.guncelle(dt); if (sv && EGT.acik) FUZE.guncelle(dtS); else if (sv) { DROPS.guncelle(dt); KIRMIZI.guncelle(dtS); HUCUM.guncelle(dtS); SBOMBA.guncelle(dtS); FUZE.guncelle(dtS); HAVAN.guncelle(dtS); OBUS.guncelle(dtS); GEMI15.guncelle(dtS); ROKET15.guncelle(dtS); } GOS.guncelle(dt); ZAFER.guncelle(dt); C55.guncelle(dt); K56.guncelle(dt); DUS.guncelle(); BLG.guncelle(dt); updateAct(dt);
  // mikserler: yakın ve görünür olanlar her kare, uzaktakiler seyrek
  SV.acik = dunyaAd === 'canakkale' && !AR.acik; if (SV.acik) { SV.L ||= { get bots() { return units.bots; }, oyuncu: () => player }; SV.siperde ||= (x, z, y) => !!SEHIR.siperde?.(x, z, y); player.rig.kendi = true; }
  const camP = camera.position, camNow = performance.now(); durbunNet(BUYUT); kareBasi(camera, EK.H * renderer.getPixelRatio());
  const yuk = yukK();
  animSaat += dt;
  // Oyuncu ilk sırada kalır. Her karede yeni liste ve ikinci uzaklık hesabı gerekmez.
  for (let i = -1; i < units.bots.length; i++) {
    const u = i < 0 ? player : units.bots[i], d = u.pos.distanceTo(camP), ben = u === player;
    if (!ben && GEMI15.acik && u.alive && GEMI15.kisi(u.d?.i, u.rig) === 1) u.rig.root.rotation.y = GEMI15.yonu(u.d?.i); const boy = ben ? 999 : boyMesafe(d), gor = ben || ekranda(u.pos); { const yt = !u.rig.sade && u.alive && !u.vehicle && !u.su && !u.chute && !u.rig.hv && (u.downed || yatar100(u.rig)); if (!u.alive || u.vehicle) yatBirak(u.rig); else if ((yt || u.rig.yt) && (ben || gor && d < 160)) yereYat(u.rig, yt, dt, CESET_C.zemin); }
    if (gor || (!TOUCH && !kalite.koruma)) lodSec(u.rig, ben ? kendiBoy() : lodBoy(boy, yuk), camNow);
    u._mt = (u._mt || 0) + dt;
    const dagit = TOUCH && !ben && d >= 20 && u.alive && !u.vehicle && !u.chute && !u.rig.hv;
    const seyrek = dagit && !gor && d >= 60;
    const step = ben ? 0 : seyrek ? (kalite.koruma ? .75 : .5) : animAra(boy, gor, d, yuk);
    const yen = step <= 0 || u.vehicle && gor && boy > 12 || (gor && u._ekranDisi) ||
      (dagit ? u._mt >= step + dt || animSirasi(i, step, dt) : u._mt >= step);
    u._ekranDisi = !gor;
    if (!ben) { const yk = d < camera.far + 25 && (gor || yen); if (u.rig.root.matrixWorldAutoUpdate !== yk) u.rig.root.matrixWorldAutoUpdate = yk; } if (d < camera.far + 25 && yen) { const mt = u._mt; if (u.rig.sade) { u._mt = 0; sadeKare(u, mt, ben, u.alive, u === player ? u.yaw + Math.PI : u.yaw, u === player ? u.pitch : u.aimP || 0); continue; } boyOnce(u.rig); { const v = u.vehicle || null, rg = u.rig; if (rg.arG !== undefined && rg.arG !== v && u.alive) pozGecis(rg, .3); rg.arG = v; if (rg.ceset && u.alive) CESET.sil(rg); dusOnce98(rg); pozGeri(rg); } if (SV.acik || u.rig.sv || u.rig.curName === MERDIVEN) SV.once(u.rig, mt); u.rig.mixer.update(mt); if (u.rig.hv && !u.rig.sade) havaPoz(u.rig, mt); if (buyukH) suOtur(u.rig, mt, suDerin); u._mt = 0; const ap = u.vehicle ? ARAC.poz(u, mt, u === player ? u.yaw + Math.PI : u.yaw, u === player ? u.pitch : u.aimP || 0) : 0; if (d < 48 && u.alive && !u.vehicle && (u === player || u.rig.root.visible)) adimSes(u.rig, u.pos, u === player, u); if ((u.rig.T?.ad || u.rig.al98 && u.rig.T) && (ben || gor && boy > 9 || d < 60) && u.alive) { DB.rig(u, ben); if (u === player) { u.rig.T.rl = u.reload > 0 ? 1 - u.reload / (u.reloadT || 2.2) : -1; u.rig.nisanda = adsOn() || u.nisT > 0; } holdWeapon(u.rig, u.vehicle ? ap : u === player ? player.pitch : u.aimP || 0, mt, boy > 95 ? 0 : boy > 42 ? 1 : 2); if (u.vehicle) ARAC.eller(u, mt, boy > 70); else if (HAVAN.acik) { const no = ben ? MC.B?.ben : u.d?.i; HAVAN.poz(u.rig, no, mt, ben ? 0 : d); OBUS.poz(u.rig, no, mt, ben ? 0 : d); ROKET15.poz(u.rig, no, mt, ben ? 0 : d); } } else if (!u.alive && u.rig.T && (ben || gor)) { if (d < 70 && !(ben && C55.yatakta)) { CESET.kare(u.rig, mt); if (d < 45) DUS98(u.rig, mt); } KV.yatanSilah(u.rig); } if (u.rig.gc?.on) pozUygula(u.rig, mt); boySon(u.rig, u.vehicle || ben && u.climb, mt); } else if (u.rig.su51) suAra(u.rig); }
  PRC.krk += performance.now() - camNow;
  if (dog) { dog.rig.mixer.update(dt); kopekLod(dog.rig); }
  document.body.classList.toggle('suda', !!player.su && player.alive && !player.vehicle && player.state === 'ground'); /* (131) EĞİL “Dal”, ZIPLA “Çık” olur */ document.body.classList.toggle('ucus', player.state === 'ucak' || player.state === 'air'); { const sy = !!MC.B?.sey, o = sy && GOS.izlenen; document.body.classList.toggle('sey', sy); if (o) { player.pos.copy(o.rig.root.position); player.yaw = o.m.g.r; } } /* arkadaş izlenirken mini harita onu ortalar */ if (ZAFER.kamera(camera) || C55.kamera(camera) || GIRIS.kamera(camera) || HAVAN.kamera(camera, dt) || OBUS.kamera(camera, dt) || GEMI15.kamera(camera, dt) || ROKET15.kamera(camera, dt)) { VM.on = false; GBK.sifirla(); camera.updateMatrixWorld(); } else { OPTIK.kare(dt); GBK.uz = 0; updateCamera(dt); gozKare(dt); } { const hz = player.state === 'air' && player.alive && player.av; RUZGAR.guncelle(dt, camera, hz ? _ruz.set(player.av.x, player.vel.y, player.av.z) : _ruz, hz && !player.chute ? 0.35 + 0.65 * (player.rig.hv?.dal || 0) : 0); } UCAKUI.guncelle(); if (window.__sc?.camHook) window.__sc.camHook(camera, player, dt); SESLER.dinleyici(dt); updateRain(dt); ortamSes(dt);
  if (shake.t > 0) { shake.t -= dt; camera.position.add(camShake.set(rand(-1, 1), rand(-1, 1), rand(-1, 1)).multiplyScalar(shake.a * shake.t)); } else shake.a = 0;
  // fener ve ışıklar
  updateLamps(dt); KAPI.kare(dt); CAM.kare(dt); if (worldGroup.visible) evAkis(dt), camera.buyut = BUYUT, SEHIR.guncelle(dt, camera, match.t, 1 - darkness() * 0.8, macT()), dokuAkis(dt);
  { // gece olunca gözlük kendiliğinden iner, gündüz kalkar; elle açıp kapatılırsa bir sonraki geçişe kadar öyle kalır
    const g = darkness() > (nvgGece ? 0.45 : 0.6); if (g !== nvgGece) { const ilk = nvgGece === null; nvgGece = g; document.body.classList.toggle('gece', g); if (g !== nvgOn && player.alive) { toggleNvg(g); play(g ? 'nvg_ac' : 'nvg_kapa', null, 0.6); if (!ilk || g) msg(g ? 'Hava karardı · gece görüşü indi' : 'Gün ağardı · gece görüşü kalktı', 2); } }
    const h = nvgOn ? 1 : 0; if (nvgK !== h) nvgK = h > nvgK ? Math.min(1, nvgK + dt / 0.5) : Math.max(0, nvgK - dt / 0.5); skyU.nvg.value = nvgK; renderer.toneMappingExposure = pozlama(baseExposure * settings.bright, nvgK); gozlukGuncelle(player.rig, nvgOn, dt); }
  nvgLight.intensity = nvgK ? nvgK * (0.5 + 3.4 * darkness()) : 0;
  { const a = performance.now(); updateHud(false); if (player) izGoz(() => PUS.ciz(player, performance.now())); PRC.tuv += performance.now() - a; PRC.n++; } TUS.kare(); AR.guncelle();
}
// geri sayım: herkes kendinden önceki numaranın saatini izler (sapma 0,25 sn'yi geçerse düzeltilir)
function saatEsitle() { const no = TAK.no(NET.gid); for (let i = 0; i < no - 1; i++) { const m = TAK.uye(TAK.kadro[i]); if (m && m.bs >= 0) { if (m.bs !== GIRIS.sonBs) { GIRIS.sonBs = m.bs; if (Math.abs(m.bs - GIRIS.sure) > 0.25) GIRIS.t0 = performance.now() - m.bs * 1000 - 40; } return; } } }
function bekleEsitle() { const uy = TAK.kadro.filter(g => g !== NET.gid).map(g => NET.sqPeers.find(m => m.gid === g)), hazir = uy.filter(m => m?.hz === TAK.mi).length + 1, t = (performance.now() - GIRIS.tutT) / 1000; GIRIS.t0 = performance.now() - 1;
  if (uy.some(m => m?.bk === TAK.mi) || (TAK.no(NET.gid) === 1 ? hazir === TAK.kadro.length || t > 30 : t > 45)) { NET.bk = TAK.mi; GIRIS.tut = false; GIRIS.t0 = performance.now(); return; } msg(`Takım arkadaşları bekleniyor · ${hazir}/${TAK.kadro.length} hazır`, 0.5); }
const DEPAR_KMS = { bos: 25, silah: 24 }; // (115) hızlı koşu, km/sa: silah sırtta ve silah elde
const HIZ = { yuru: 1.7, ates: 3.2, kosu: 4.23, kosuBos: 4.29, depar: 5.2, deparBos: 5.6 }; // m/sn, asker temposu: yürüyüş 6, koşu 14, hızlı koşu 19-20 km/sa (sunucu sınırı: V/mac.js durumAl)
const _yat = new THREE.Vector3();
// (110) baş üstündeki en alçak yüzey: asılı kutular ve üst kat döşemeleri. Zıplayan gövde içinden geçmez
function ustEngel(x, z, y) { let t = 1e9; const r = .2; for (const b of boxesNear(x, z, r)) if (!b.ray && b.y0 != null && b.y0 > y + 1.2 && b.y0 < t && x > b.x0 - r && x < b.x1 + r && z > b.z0 - r && z < b.z1 + r) t = b.y0;
  const a = fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)); if (a) for (const f of a) { if (f.hf || x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const h = (f.axis ? f.y0 + (f.y1 - f.y0) * clamp(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y) - .12; if (h > y + 1.6 && h < t) t = h; } return t; }
// (103) Ali'nin yeni hareketi. Oyunun kendi yer, engel, merdiven ve su sorgularını kullanır
// (111) önündeki engel: ölçüyü tirman.js verir. Yolun üstü (tavan, balkon) açık değilse geçiş başlamaz
function aliEngel(P, yaw, hiz, radius) { if (settings.tirman === false) return null; const q = { pos: P, yaw, radius, hiz: Math.max(hiz, 3), bas: .42 }, sm = buyukH ? SEHIR.siperTirman?.(q, (x, y, z, r) => { _yat.set(x, y, z); collide(_yat, r, y); return Math.hypot(_yat.x - x, _yat.z - z) < .03; }) : null, o = sm || TIRMAN.bul(q); if (!o || o.yok || o.mer || !o.P) return null; const nx = -Math.sin(o.yaw), nz = -Math.cos(o.yaw); o.yuz = o.tip === 'tirman' ? o.d ? o.d[1] - .1 : NaN : o.d ? 2 * o.d[1] - o.uc : NaN; if (!(o.yuz >= 0)) { const M = o.P[2]; o.yuz = (M.x - P.x) * nx + (M.z - P.z) * nz - .1; o.d ||= [0, o.yuz + .1, (o.P[3].x - P.x) * nx + (o.P[3].z - P.z) * nz]; }
  if (o.tip === 'tirman') for (let d = .1; d < 1; d += .05) { const k = o.yuz + d, yb = Math.max(groundAt(P.x + nx * k, P.z + nz * k, o.s + .5), boxTopAt(P.x + nx * k, P.z + nz * k, o.s + .5)); if (yb > o.s + .06) { o.bas = d; o.basY = yb - o.s; if (Math.abs(d - (o.d[2] - o.yuz)) < .3) { const e = o.yuz + d + .4, x = P.x + nx * e, z = P.z + nz * e, y = Math.max(groundAt(x, z, o.s + .5), boxTopAt(x, z, o.s + .5)); _yat.set(x, y, z); collide(_yat, radius, y); if (o.basY < .42 && Math.abs(y - yb) < .06 && Math.hypot(_yat.x - x, _yat.z - z) < .03) { o.P[3] = { x, y, z }; o.d[2] = e; } } break; } } // kayanın basamağı
  { const S = o.P[3], zem = (x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y)), bos = (x, y, z) => { _yat.set(x, y, z); collide(_yat, radius, y); return Math.hypot(_yat.x - x, _yat.z - z) < .03; }; // (156) Unity: EngelBul.cs
    if (o.tip === 'pencere' && o.uc != null) for (let d = .8; d > o.d[2] - o.uc + .05; d -= .1) { const q = o.uc + d - o.d[2], x = S.x + nx * q, z = S.z + nz * q, y = zem(x, z, o.s); if (Math.abs(y - S.y) > .25 || !bos(x, y, z) || !bos(S.x + nx * q * .5, Math.max(y, S.y), S.z + nz * q * .5)) continue; o.inis = d; S.y = y; break; } // ardı boşsa 0,80 m ileriye inilir
    if (o.tip === 'tirman' && o.h > 1.5 && o.d[2] - o.yuz < .55) { const q = o.yuz + .6 - o.d[2], x = S.x + nx * q, z = S.z + nz * q; if (Math.abs(zem(x, z, o.s + .3) - S.y) < .05 && Math.abs(zem(x + nx * .3, z + nz * .3, o.s + .3) - S.y) < .05 && bos(x, S.y, z)) { S.x = x; S.z = z; o.d[2] += q; } } } // yüksek duvarda üstü yeterince derinse ayaklar kenardan içeride doğrulur
  const S3 = o.P[3], ux = S3.x - P.x - nx * o.d[2], uz = S3.z - P.z - nz * o.d[2], ust = o.s + (o.tip === 'pencere' ? .95 : o.tip === 'atla' ? 1.2 : 1.3); for (const d of [0, o.yuz * .6, o.yuz + .1]) if (Math.min(ustEngel(P.x + nx * d + ux * (d / o.d[2]), P.z + nz * d + uz * (d / o.d[2]), Math.max(P.y, o.s - 1.1)), buyukH && SEHIR.tavan ? SEHIR.tavan(P.x + nx * d, P.z + nz * d, P.y) : 1e9) < ust) return null; return o; }
const ALI103 = ali103Kur({ groundAt, boxTopAt, collide(p, r, y, boy) { boyAli = boy; collide(p, r, y); boyAli = 0; }, siper: (p, r, y) => { if (buyukH && p.z < BEK_Z) SEHIR.siperYer?.(p, r, y); }, kenar: (p, o, dt) => { if (buyukH) M56K.kenar(p, o, dt); }, alti: merdivenAlti, tavan: (x, z, y) => Math.min(buyukH && SEHIR.tavan ? SEHIR.tavan(x, z, y) : 1e9, ustEngel(x, z, y)), derin: (x, z) => buyukH && z < BEK_Z ? SEHIR.derin(x, z) : 0,
  engel: aliEngel, ziplaTavan: (x, z, y) => Math.min(buyukH && SEHIR.ziplaTavan ? SEHIR.ziplaTavan(x, z, y) : y + 9, ustEngel(x, z, y) - 1.93), hasar: (p, n) => p.damage(n, null), ses: (ad, s) => play(ad, null, s, rand(.95, 1.05)), adim: (P, v) => SESLER.adim(P, zeminAd(P.x, P.z, P.y), v > 4 ? 3 : v > 2.4 ? 2 : 1, 1) });
// (131) Ali'nin yüzmesi: aliYuz.js. Silah suya girince sırta gider, kıyıda ele döner
const suSprey = (x, y, z, n, b, g = 1) => { for (let i = 0; i < n; i++) sprite(smokeTex, new V3(x + rand(-.22, .22) * g, y + rand(0, .1), z + rand(-.22, .22) * g), rand(.7, 1.2) * b, rand(.28, .5), { color: 0xf4fcff, vy: rand(.2, .9) * g, op: .55, grow: .9 }); };
const YUZ131 = yuzKur({ derin: suDerin, collide: (p, r, y) => collide(p, r, y), kenar: (p, o, dt) => { if (buyukH) M56K.kenar(p, o, dt); }, dal: DAL,
  gir(p, vy) { aliDik(); p.suH = !p.holstered && p.gun !== 'YOK'; p.su = false; if (p.bicakta) bicakAl(false); if (p.suH) holster(true); p.su = true; p.heal = null; p.reload = 0; nisanBirak(); play('su_sicrama', null, vy < -3 || p.hiz > 4 ? .7 : .4, rand(.95, 1.08)); suSprey(p.pos.x, .02, p.pos.z, vy < -4 ? 10 : 4, vy < -4 ? .6 : .35, vy < -4 ? 2.2 : 1); SEHIR.suIz?.(p.pos.x, p.pos.z, vy < -4 ? 2 : 1.2); },
  cik(p) { if (p.suH && p.holstered) holster(false); p.suH = false; },
  kulac(p, sag, H) { const s = H.dal > .5; if (s) return play('su_kulac', null, .14, rand(.6, .72)); play('su_kulac', null, .3, rand(.92, 1.1)); const y = p.rig.root.rotation.y, k = sag ? .3 : -.3; suSprey(p.pos.x + Math.sin(y) * .75 + Math.cos(y) * k, .02, p.pos.z + Math.cos(y) * .75 - Math.sin(y) * k, 2, .2); },
  kopuk(p) { const y = p.rig.root.rotation.y; suSprey(p.pos.x - Math.sin(y) * .85, .01, p.pos.z - Math.cos(y) * .85, 1, .3, .8); } });
// suda giden herkes halka bırakır: yüzerken kulaçla ve ardında, sığda her adımda, dururken seyrek
function suIz(r, dt, ben) { const P = r.root.position; if (!buyukH || P.y > .1 || P.z > BEK_Z || !SEHIR.suIz) return; const d = suDerin(P.x, P.z); if (d < .12 || P.y < -2.1 || (!ben && P.distanceToSquared(camera.position) > 1600)) return; const h = r.suH ||= { x: P.x, z: P.z, t: 0, y: 0 }, m = Math.hypot(P.x - h.x, P.z - h.z); h.t -= dt; h.y += m; h.x = P.x; h.z = P.z; if (m > 3) return; const yuz = !!r.yz && !r.yz.bit;
  if (h.y > (yuz ? .85 : 1.05)) { h.y = 0; h.t = 1.1; const b = r.root.rotation.y, k = (h.s = !h.s) ? .28 : -.28; SEHIR.suIz(P.x + Math.cos(b) * k + Math.sin(b) * (yuz ? .5 : .1), P.z - Math.sin(b) * k + Math.cos(b) * (yuz ? .5 : .1), yuz ? 1 : .8); if (!yuz) { suSprey(P.x + Math.sin(b) * .25, .03, P.z + Math.cos(b) * .25, 2, .16, .8); if (ben) play('su_kulac', null, .16, rand(1.15, 1.4)); } } else if (h.t <= 0 && P.y < -.3) { h.t = 1.3; SEHIR.suIz(P.x, P.z, .45); } }
// Ali'nin karesi: konum ve yön dışarıdan gelir, iskeleti aliAnim.js kurar (106)
const aliDik = () => { player.stance = 0; $('bCrouch').classList.remove('on'); $('bProne').classList.remove('on'); };
const HAVADA = /Jump|Freefall|Parachute|Dive/, aliZemin = (x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y));
// basamaklı merdiven (f.bas: basamak sayısı): çarpışma düz rampadır, ayak ise görünen basamağın üstüne basar; gövde görseli yarım basamak yukarıda durur, diz çökük kalmaz
const basMer = (x, z, y) => { const L = fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)); if (L) for (const f of L) if (f.bas && x >= f.x0 && x <= f.x1 && z >= f.z0 && z <= f.z1 && Math.abs(katUst(f, x, z) - y) < .03) return f; return null; };
const ayakZemin = (x, z, y) => { const g = aliZemin(x, z, y), f = basMer(x, z, g); if (!f) return g; const a = Math.min(f.y0, f.y1), h = (Math.max(f.y0, f.y1) - a) / f.bas; return a + h * Math.min(f.bas, Math.floor((g - a) / h + 1e-6) + 1); };
const basGor = P => { const f = basMer(P.x, P.z, P.y); if (!f) return 0; const a = Math.min(f.y0, f.y1), b = Math.max(f.y0, f.y1), h = (b - a) / f.bas; return h * .5 * clamp(Math.min(P.y - a, b - P.y) / h, 0, 1); };
// (111) başka oyuncunun Ali'si: hareketin adı ağdan gelir; engel onun geldiği yerden aynı kurallarla ölçülür, gövdenin yeri ağdan gelen yerde kalır, evre o yerden okunur
const TIRAD = /^(Climb_1m|Pencere_Gec|Kenar_Cik)$/;
function otekiTir(u, r, dt, uygun) { const P = r.root.position, G = u.tirG ||= { iz: [], tir: null, bak: 0 }; if (!uygun) { G.iz.length = 0; return G.tir = null; }
  if (!TIRAD.test(r.curName || '')) { G.tir = null; G.bak = .4; G.iz.push([P.x, P.y, P.z, dt]); if (G.iz.length > 14) G.iz.shift(); return null; }
  if (!G.tir && G.bak > 0) { G.bak -= dt; G.iz.push([P.x, P.y, P.z, dt]); if (G.iz.length > 14) G.iz.shift(); const yaw = r.root.rotation.y - Math.PI; for (let i = G.iz.length - 1; i >= -1 && !G.tir; i -= 2) { const q = i < 0 ? G.iz[0] || [P.x, P.y, P.z] : G.iz[i], K = { x: q[0], y: Math.min(q[1], G.iz[0]?.[1] ?? q[1]), z: q[2] }, g = aliZemin(K.x, K.z, K.y + .2); if (Math.abs(g - K.y) < .35) K.y = g; const a = G.iz[Math.max(0, i - 4)] || q; let s = 0; for (let j = Math.max(0, i - 4) + 1; j <= i; j++) s += G.iz[j][3]; const v = s > 0 ? Math.hypot(q[0] - a[0], q[2] - a[2]) / s : 0, o = aliEngel(K, yaw, v, .38); if (o && o.yuz < 1.9) { const T = tirPlan(o, K, Math.min(v, 6.2)); G.tir = { T, t: tirAn(T, P, 0, T.sure * .6) }; } } }
  const t = G.tir; if (t) t.t = Math.max(t.t, Math.min(t.T.sure, tirAn(t.T, P, t.t, Math.max(.05, dt * 3)))); return t; }
// (115) Ali'nin üst gövde girdileri: bakış eğimi, eğilme (yanı duvarsa küçülür), nişan, şarjör evresi. Kendi oyuncunda oyundan, başkasında ağdan gelen aynı alanlardan okunur
const UG = { pitch: 0, egil: 0, ads: false, rl: -1, ben: false, kapali: false, kurtar: false }, UGo = new V3(), UGd = new V3();
function ustG(u, r, ben, canli, yaw, pitch, nisA) { const g = UG; g.ben = ben; g.pitch = pitch || 0; g.ads = nisA; g.kapali = !canli || !!u.vehicle || !!u.downed || !!u.su; g.rl = ben ? u.reload > 0 ? 1 - u.reload / (u.reloadT || 2.2) : -1 : r.T?.rl ?? -1; g.kurtar = canli && (ben ? act?.kind === 'rv' && !(u.curSpeed > .2) : r.curName === 'Revive_Kneel'); let e = g.kapali ? 0 : Math.sign(r.egil || 0); if (e) { const P = r.root.position; UGo.set(P.x, P.y + (r.anim?.com > .5 ? 1 : 1.45), P.z); UGd.set(-Math.cos(yaw) * e, 0, Math.sin(yaw) * e); e *= clamp((rayBoxes(UGo, UGd, .85).t - .30) / .38, 0, 1); } g.egil = e; if (r.bmb && r.T && !r.T.esya.ElBombasi && ASSETS.ElBombasi) KV.esyaTak(r, 'ElBombasi', normalized); if (r.bmb && r.T?.esya.ElBombasi) { const s = r.bombaTur === 'sis'; if (r.bmbG !== s || r.bmbD !== r.ds) { r.bmbG = s; r.bmbD = r.ds; bombaGorunum(r.T.esya.ElBombasi, s); DS.bombaUygula(r.T.esya.ElBombasi, r.ds, s); } } return g; }
// yaralıyı şu anda biri kaldırıyor mu (yanında diz çökmüş)
function kalkiyor156(u) { if (act?.kind === 'rv' && act.o === u) return true; const P = u.rig.root.position, y = o => o !== u && o.rig?.curName === 'Revive_Kneel' && o.rig.root.position.distanceToSquared(P) < 9; if (u !== player && player?.rig?.curName === 'Revive_Kneel' && act?.kind !== 'rv' && y(player)) return true; for (const o of NET.mates.values()) if (y(o)) return true; return units.bots.some(y); }
function sadeKare(u, dt, ben, canli, yaw, pitch) { const r = u.rig, v = u.vehicle || null; boyOnce(r); if (r.ceset) CESET.sil(r); if (v || !canli) r.hv = null; r.gc = null; if (v) ARAC.poz(u, dt, yaw, pitch, false); else if (u.binV) { if (canli) ARAC.inis(u); else u.binV = null; } if (r.T?.ad && canli) DB.rig(u, ben); const nisA = ben ? adsOn() : !!r.nisAg, yuz = canli && !v && (ben ? !!u.su && u.state === 'ground' : !u.downed && /^Swim/.test(r.curName || '')); if (r.yz && !yuz) { if (v || !canli) r.yz = null; else yuzBitti(r); } if (yuz && !ben) { const y = r.root.rotation.y, f0 = r.yz?.f, H = yuzUzak(r, r.root.position, y, dt); if (f0 !== undefined && Math.floor(H.f * 2) !== Math.floor(f0 * 2) && H.git > .5 && H.dal < .5 && r.root.position.distanceToSquared(camera.position) < 900) { SESLER.cal('su_kulac', r.root.position, .5, rand(.92, 1.1), 26, { ref: 3 }); suSprey(r.root.position.x + Math.sin(y) * .75, .02, r.root.position.z + Math.cos(y) * .75, 2, .22); } } if (canli && !v) suIz(r, dt, ben); /* (131) */ r.nisanda = nisA && !r.bmb || (ben ? u.nisT > 0 : performance.now() - (u.lastShot || -1e9) < ((r.anim?.s || 0) > .6 ? 300 : 1100)); /* (112) ateş eden oyuncunun silahı omuzda görünür · (115) nişan alan başka oyuncu da */
  const yaya = ben && aliYaya() && !yuz, hava = ben ? u.state === 'air' || yuz : yuz || HAVADA.test(r.curName || ''), yakin = ben || r.root.position.distanceToSquared(camera.position) < 900;
  const mer = u.climb?.m95 ? u.climb.faz === 'at' ? null : u.climb.m95 : !ben && canli && !v && r.sade && r.curName === 'Merdiven_Tirman' ? u.merS ||= MRD.yakin(r.root.position) || (buyukH && (q => q && MRD.siper(q))(SEHIR.siperMer?.(r.root.position))) || null : u.merS = null; /* (114) demir merdiven */
  const tir = mer ? { mer, T: mer } : yaya ? ALI103.tir : ben ? null : otekiTir(u, r, dt, canli && !v && !u.downed && r.sade);
  const kurtA = ben && act?.kind === 'rv' && !(u.curSpeed > .2);
  if (!ben && canli && !v && r.curName === 'Loot_Open') SANDIK.uzakAcik(r.root.position); // başkasının açtığı sandığın kapağı da kalkar
  sadePoz(r, { olu: !canli, yarali: canli && !!u.downed, kalkiyor: canli && !!u.downed && kalkiyor156(u), sandik: canli && !v && !u.downed && (ben ? yaya && !!SANDIK.acik : r.curName === 'Loot_Open'), fpp: ben && !!u.fpp, duvar: canli ? null : collide, g: ustG(u, r, ben, canli, yaw, pitch, nisA), arac: v && canli ? ARAC.sadeA(v, u) : null, inis: !v && r.inis ? ARAC.INIS : null, gor: ((yaya ? ALI103.S.gorY : 0) + (yakin && !v && canli && !(ben && G1.on) ? basGor(r.root.position) : 0)) / boyu(r), dt, sabit: !canli ? false : ben ? hava : yuz || r.curName === 'Parachute' || r.curName === 'Freefall', yerde: yaya ? ALI103.S.yerde : !hava, hedef: yaya ? ALI103.hedef : undefined, comel: ben ? yaya && (u.stance === 1 || kurtA) : /^Crouch|^Revive/.test(r.curName || ''), zemin: yakin && !v ? ayakZemin : null, ince: yakin, det: ben ? 2 : yakin ? r.root.position.distanceToSquared(camera.position) < 900 ? 2 : 1 : 0, vy: yaya ? ALI103.S.vy : undefined, hazir: yaya ? ALI103.hazir : 0, tir, yatik: canli && !v && !u.downed && (ben ? yaya && u.stance === 2 : /^Prone/.test(r.curName || '')), bas: r.legYaw || 0 }); if (r.kosM) kostumKare(r); boySon(r, v, dt); }
function updatePlayer(dt) {
  const p = player, r = p.rig, ali = aliYaya();
  if (p.nisT > 0) { p.nisT -= dt; if (ali && !mouseDown && !btnHeld.fire && (CUB.L > .05 || keys.KeyW || keys.KeyA || keys.KeyS || keys.KeyD)) p.nisT = Math.min(p.nisT, .12); } /* (115) ateş bitip çubuğa basılınca silah ileride beklemez */ if (p.heal) { p.heal.t += dt; const h = p.heal, net = MC.acik && sahada(), ip = p.downed || !p.alive ? 'yaralandın' : (mouseDown || btnHeld.fire) && !p.holstered && !p.vehicle ? 'ateş' : p.gun !== h.g ? 'silah değişti' : p.nadeAn > 0 ? 'bomba' : p.knifeT > 0 || p.yuT > 0 ? 'vuruş' : p.vel.y > 2 && !p.vehicle ? 'zıplama' : '';
    if (ip) healIptal(ip); else if (h.t >= h.sure) { p.heal = null; p.esya[h.k]--; if (net) MC.m({ k: 'iyi', e: h.k }); if (h.hp) { if (!net) p.hp = Math.max(p.hp, Math.min(IYI[h.k][2], p.hp + h.hp)); } else p.en = 100; updateHud(true); } } ENERJI.halka(p.heal); { enAdim(p, dt, MC.acik && sahada()); }
  // giriş
  if (ali && joy.id != null) joyBirak(); if (joy.auto && ali) kosKilit(false); $('hud').classList.toggle('ali103', ali); if (!ali || p.downed && CUB.kilit || aimHeld && CUB.kilit || CUB.kilit && (keys.KeyW || keys.KeyA || keys.KeyS || keys.KeyD)) CUB.sifirla(); // depar kilidi: nişan alınca, bayılınca, tuşa basınca da biter
  let mx = (keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0) + (ali ? CUB.x : joy.x), my = (keys.KeyW ? 1 : 0) - (keys.KeyS ? 1 : 0) + (ali ? CUB.y : joy.y);
  const tus = keys.KeyD || keys.KeyA || keys.KeyW || keys.KeyS; if (joy.auto && !tus && Math.hypot(joy.x, joy.y) < 0.15) { mx = 0; my = 1; } if (AR.don) mx = my = 0; // tur başı: yer değiştirilemez
  let L = Math.hypot(mx, my); if (L > 1) { mx /= L; my /= L; }
  // (101) yaya: çubuk 360° serbest (joystik100.js). Araçta ve havada çubuk doğrudan okunur
  if (joy.id != null && !tus && !p.vehicle && p.state === 'ground') { const j = JOYM.oku(mx, my, performance.now(), joyOlu()); mx = j.x; my = j.y; L = j.L; } else JOYM.sifirla();
  if (joy.auto && (p.vehicle || p.downed || p.state !== 'ground')) kosKilit(false);
  if (!ali && r.sade && p.stance) aliDik(); // araçta ve havada çömelik kalınmaz
  if (p.vehicle) { if (ARAC.oyuncu(dt, mx, my)) return; mx = my = L = 0; }
  if (GEMI15.oyuncu(dt, L, mx, my) || ROKET15.oyuncu(dt, L) || HAVAN.oyuncu(dt, L) || OBUS.oyuncu(dt, L)) return; OBUS.it(p.pos); ROKET15.it(p.pos); // siper havanında ya da topta
  const fwd = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)), right = new V3(Math.cos(p.yaw), 0, -Math.sin(p.yaw));
  const move = new V3().addScaledVector(fwd, my).addScaledVector(right, mx);
  if (p.state === 'air') { // serbest düşüş / paraşüt: yumuşak ivme, rüzgâr, fren ve iniş süzülmesi
    p.av ||= new V3(); const tkp = TAKIP.ucus(dt), rz = 0.9, hedef = new V3();
    // (130) süzülme, dalış, frenleme ve paraşütün dönüşü havaSur.js'tedir
    const yer = playerGround(p), alt = p.pos.y - yer, hs = havaSur(p.hs ||= {}, { mx, my, yaw: p.yaw, pitch: p.pitch, alt, par: p.chute }, dt); p.dal = p.hs.dal; hedef.set(hs.vx + Math.sin(match.t * 0.11) * rz, 0, hs.vz + Math.cos(match.t * 0.13) * rz);
    if (tkp) { hedef.set(tkp.x, 0, tkp.z); p.hs.y = tkp.yaw; } p.av.lerp(hedef, 1 - Math.exp(-dt * (tkp ? 4 : hs.k))); p.pos.x = clamp(p.pos.x + p.av.x * dt, -HALF + 3, HALF - 3); p.pos.z = clamp(p.pos.z + p.av.z * dt, -HALFZ + 3, HALFZ - 3); if (buyukH && p.pos.z < BEK_Z) sinirCek(p, alt, dt);
    const fren = hs.fren, vy = -hs.vy; if (tkp) { const ys = clamp(tkp.dy * (1 - Math.exp(-dt * 2.6)), -72 * dt, 6 * dt); p.vel.y += (ys / Math.max(dt, 1e-3) - p.vel.y) * Math.min(1, dt * 4); p.pos.y += ys; if (alt < 22) TAKIP.birak(); } else { p.vel.y += (vy - p.vel.y) * (1 - Math.exp(-dt * hs.kd)); p.pos.y += p.vel.y * dt; }
    if (TOUCH && alt <= 65) kalite.iniseHazir();
    if (!p.chute && alt < 88) openChute(); p.yonX = tkp ? mx : hs.yon; p.fren = Math.max(fren, alt < 5 && p.chute ? 0.8 : 0);
    { const yw = p.hs.y, h = havaDurum(r, { vh: Math.hypot(p.av.x, p.av.z), vy: -p.vel.y, yan: p.av.x * Math.cos(yw) - p.av.z * Math.sin(yw) - p.hs.w * (p.chute ? 5 : 9), par: p.chute, fr: p.fren, yon: p.chute ? p.yonX : undefined }, dt); if (r.sade) { r.play(p.chute ? 'Parachute' : 'Freefall'); r.root.rotation.set(0, yw + Math.PI, 0); /* (130) Ali'nin eğimi aliHava.js'te gövdeye verilir */ } else { r.play(p.chute ? 'Parachute' : h.dal > 0.5 ? 'Dive' : 'Freefall', 0.3); r.root.rotation.set(h.x, yw + Math.PI, h.z, 'YXZ'); } } // yatık süzülme / dalış / düzleme pozu (hareket.js)
    if (p.chute) collide(p.pos, 0.45, p.pos.y, 'hava'); GOS.irtifa(alt, Math.abs(p.vel.y) * 3.6);
    const lg = playerGround(p); if (p.pos.y <= lg) { p.pos.y = lg; p.state = 'ground'; p.onGround = true; p.vel.set(0, 0, 0); p.yonX = p.fren = 0; p.hs = null; havaBitti(r); const inH = Math.hypot(p.av.x, p.av.z); r.root.rotation.set(0, p.yaw + Math.PI, 0); GOS.irtifa(-1); if (p.chute) chute.kapan(); p.chute = false; $('bChute').style.display = 'none'; collide(p.pos, 0.6, lg); play('inis_sert', null, 0.7); SESLER.adim(p.pos, zeminAd(p.pos.x, p.pos.z, p.pos.y), 3, 0); if (inH > 7.5 && r.clips.Takla) { p.hiz = 4.5; (p.yon ||= { x: 0, y: 1 }).x = 0; p.yon.y = 1; r.play('Takla', 0.12, 1.25, true); p.animLock = 0.72; } else if (r.clips.Jump_Land) { r.play('Jump_Land', 0.08, 1.15, true); p.animLock = 0.8; } msg('İniş başarılı. Bütün düşmanları etkisiz hale getir!', 3.5); }
    return;
  }
  if (p.climb) { updateClimb(p, dt, my, L); return; }
  let H = p.holstered, ates = mouseDown || btnHeld.fire, sprint = false, speed = 0, walkT = true;
  if (ali && buyukH && L > .12 && my > .5 && !p.stance && !p.downed && !ALI103.tir && ALI103.S.yerde && SEHIR.merdivende?.(p.pos, p.yaw) && tryClimb(p, 1)) return; // (114) siper merdiveni
  if (ali && L > .12 && MRD.liste.length && !p.stance && !p.downed && !(my < -.5 && aimHeld)) { const h = Math.hypot(mx, my) || 1, b = MRD.bul(p, (fwd.x * my + right.x * mx) / h, (fwd.z * my + right.z * mx) / h); if (b && !(b.ust && CUB.depar) && !ALI103.tir && ALI103.S.yerde && tryClimb(p, 1, b)) return; } // (114) demir merdivene yürüyünce tutunur
  if (ali) { // (103) yeni hareket motoru: ali103.js + hareketMotoru.js
    sprint = L > .05 && (keys.ShiftLeft || CUB.depar) && !ates && !adsOn() && !p.downed && !p.heal; p.depG = sprint; if (p.stance && (p.downed || p.pos.y < -.85 && suDerin(p.pos.x, p.pos.z) > 1.15)) aliDik();
    if (!YUZ131.kare(p, dt, my, mx, ALI103, { hizli: sprint, keys, uygun: buyukH && p.pos.z <= BEK_Z && !p.downed && !ALI103.tir })) ALI103.kare(p, dt, my, mx, { hizli: sprint, ates, nisan: adsOn(), dik: ates || adsOn() || p.nisT > 0 || p.nd?.f === 'at', bos: H || p.bicakta || r.yok, silahli: !(H || p.bicakta || r.yok) && p.gun !== 'YOK' && !p.heal, yavas: (p.heal ? .55 : 1) * enHiz(p.en), comel: p.stance === 1, yatik: p.stance === 2 }); speed = p.curSpeed; L = speed > .08 ? 1 : 0; walkT = !p.kosu; r.egil = p.lean || 0;
    if (sprint && p.lean) leanTo(p.lean); p.knifeT -= dt; p.leanS += (p.lean - p.leanS) * Math.min(1, dt * 10);
  } else {
  // hız: joystick'in merkeze uzaklığı kadar (hafif: yürüyüş, orta: koşu, eşik sonrası: depar); yön depara engel değildir
  const mx0 = mx, my0 = my; // elde silah varken de çubuğu sonuna kadar ileri itmek (ya da KOŞ) hızlı koşturur; ateş ve nişan hemen normale döndürür
  const olu = tus || joy.auto ? .12 : joyOlu(), istek = L > olu, k = !istek ? 0 : keys.AltLeft || keys.ControlLeft ? 0.3 : tus || joy.auto ? 1 : JOYM.tempo(L, olu); // çubuk %45'e kadar yürütür (k < .5), sonrası koşturur; depar yalnız çentikte
  const tempo = v => k < .5 ? 1.1 + (HIZ.yuru - 1.1) * k / .5 : HIZ.yuru + (v - HIZ.yuru) * (k - .5) / .5;
  const depar = istek && (keys.ShiftLeft || joy.auto || joyUst() || joy.surer) && !ates && p.stance === 0 && !aimHeld && !p.downed && !p.heal && !(p.lean && egKil); // (100) sekiz yönün hepsinde hız aynıdır
  if (p.atil) { const a = p.atil; a.t += dt; if (p.stance !== 2 || a.t > 0.95 || p.downed || p.su || ates && a.t > 0.12) { p.atil = null; if (r.curName === 'One_Atil') p.animLock = 0; } else { const d = p.yaw - a.y; mx = a.x * Math.cos(d) - a.z * Math.sin(d); my = a.z * Math.cos(d) + a.x * Math.sin(d); } if (a.t >= 0.52 && a.t - dt < 0.52) play('inis', null, 0.6, 0.9); }
  const deparHiz = (H || p.bicakta || r.yok ? DEPAR_KMS.bos : DEPAR_KMS.silah) / 3.6; // hızlı koşu: herkeste aynı
  let hedefHiz = p.atil ? p.atil.v * (p.atil.t < 0.45 ? 1 : Math.max(0, 1 - (p.atil.t - 0.45) / 0.42)) : p.animLock > 0 && r.curName === 'Takla' ? 3.6 : !istek ? 0 : p.su ? (depar ? DEPAR_KMS.bos / 3.6 : tempo(HIZ.kosuBos)) : p.stance === 2 ? (0.6 + 0.4 * k) * (!p.downed && !aimHeld && !ates && (joy.auto || joy.ust || keys.ShiftLeft) ? SURUN_K : 1) : p.stance === 1 && aimHeld ? 1 + 1.4 * k : /* (76) çömelerek gidiş normal koşu hızında */ depar ? deparHiz : aimHeld ? 1 + 1.2 * k : tempo(H ? HIZ.kosuBos * KOS_K.bos : (ates ? HIZ.ates : HIZ.kosu) * KOS_K.silah) * enHiz(p.en) * (p.heal ? 0.55 : 1);
  if (buyukH && istek && my > .5 && p.onGround && !p.stance && SEHIR.merdivende?.(p.pos, p.yaw) && tryClimb(p, 1)) return; // siper merdiveni: çubuk ileri → tırmanır
  if (istek && !(my < -.5 && aimHeld) && MRD.liste.length) { const h = Math.hypot(mx, my) || 1, b = MRD.bul(p, (fwd.x * my + right.x * mx) / h, (fwd.z * my + right.z * mx) / h); if (b && !(b.ust && depar) && tryClimb(p, 1, b)) return; } // demir merdiven: üstüne yürüyünce tutunur, çatının kenarından yürüyünce döner ve iner
  JOYM.yuru(p, mx, my, istek ? hedefHiz : 0, dt); mx = p.yon.x; my = p.yon.y; // hız ve yön: joystik100.js
  if (!istek && p.hiz < 0.35) p.hiz = 0; L = p.hiz > 0 ? 1 : 0; speed = p.curSpeed = p.hiz; sprint = depar; p.kosu = p.stance === 0 && !aimHeld && speed > (p.kosu ? 2.6 : 3); walkT = !p.kosu; // 3 m/sn üstü koşu klibi, altı yürüyüş
  if (p.depG !== depar) { p.depG = depar; $('joy').classList.toggle('dep', depar); }
  _m56.copy(p.pos); if (L) { move.set(0, 0, 0).addScaledVector(fwd, my).addScaledVector(right, mx).normalize(); /* hızlı koşuda bir karedeki yol .25 m'lik adımlara bölünür: ince duvar ve torbadan geçilmez */ const yol = speed * dt, n = p.vehicle ? 1 : Math.min(8, Math.ceil(yol / .25)); for (let i = 1; i <= n; i++) { p.pos.addScaledVector(move, yol / n); if (i < n) collide(p.pos, p.radius, p.pos.y); } } if (buyukH) M56K.kenar(p.pos, _m56, dt); /* merdivenin yanından düşülmez */
  { const de = p.vehicle || p.downed || !buyukH || p.pos.z > BEK_Z ? 0 : SEHIR.derin(p.pos.x, p.pos.z) - (p.su ? 0.95 : 1.15), su = de > 0 && p.pos.y < 0.3 && playerGround(p) < 0.05; // deniz ve göl: su boyu geçince yüzme başlar, sığlaşınca ayağa kalkar
    if (su !== !!p.su) { p.su = su; if (su) { if (p.stance) setStance(0); p.suH = !p.holstered && p.gun !== 'YOK'; if (p.suH) holster(true); if (p.hiz > 4.5 && r.clips.One_Atil) { pozGecis(r, 0.14); r.play('One_Atil', 0.1, .92, true); if (r.cur) r.cur.time = 0; p.animLock = 0.5; } p.heal = null; p.suY = Math.min(0, p.pos.y); play('su_sicrama', null, p.hiz > 4 || p.vel.y < -3 ? 0.7 : 0.4, rand(.95, 1.08)); } else { p.pos.y = buyukH ? groundAt(p.pos.x, p.pos.z, p.pos.y + 1) : Math.max(0, p.pos.y); if (p.suH && p.holstered) holster(false); p.suH = false; } } }
  DAL.kare(p, dt, { keys, mv: L > 0, my, hiz: speed, derin: p.su ? suDerin(p.pos.x, p.pos.z) : 0 });
  if (p.su) { const t = (L || Math.abs(p.dalV) > .35 ? -0.34 : -1.28 + Math.sin(performance.now() / 620) * 0.035) - p.dalD; p.suY += (t - p.suY) * (1 - Math.exp(-dt * 3.2)); p.pos.y = p.suY; p.vel.y = 0; p.onGround = true; }
  else if (!p.vehicle) { const gh = playerGround(p); p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (!p.onGround && buyukH && SEHIR.tavan) { const tv = SEHIR.tavan(p.pos.x, p.pos.z, p.pos.y) - 1.82; if (p.pos.y > tv) { p.pos.y = Math.max(gh, tv); p.vel.y = 0; } } /* tünelde baş tavana değer */ if (p.pos.y <= gh || (p.onGround && p.vel.y <= 0 && p.pos.y - gh < 0.45)) { const vy = p.vel.y; if (vy < -11) p.damage(Math.min(60, (-vy - 11) * 9), null);
      if (!p.onGround && vy < -4 && p.alive && !p.downed) { // iniş: sert düşüşte yuvarlanma, normalde iniş klibi
        if (vy < -9 && p.stance === 0 && r.clips.Roll) { r.play('Roll', 0.06, 1.25, true); p.animLock = 0.75; } else if (p.hiz > 2.5 && p.stance === 0) p.hiz *= 0.82; /* koşarken iniş: adım sürer, dizler çöker (salin.js) */ else if (r.clips.Jump_Land) { r.play('Jump_Land', 0.06, 1.4, true); p.animLock = 0.22; } play(vy < -9 ? 'inis_sert' : 'inis', null, 0.55, rand(0.95, 1.05)); }
      p.pos.y = gh; p.vel.y = 0; p.onGround = true; } else p.onGround = false; }
  if (!p.vehicle) { collide(p.pos, p.radius, p.pos.y); if (buyukH) M56K.kenar(p.pos, _m56, dt); if (p.onGround) merdivenAlti(p.pos, p.stance === 2 || p.downed ? 0.5 : p.stance === 1 ? 1.2 : 1.78, _m56);
    if (p.stance === 2 || p.downed) { const s = Math.sin(p.yaw - r.legYaw) * 0.72, c = Math.cos(p.yaw - r.legYaw) * 0.72; let x = 0, z = 0; for (const k of [1, -1]) { _yat.set(p.pos.x + s * k, p.pos.y, p.pos.z + c * k); const a = _yat.x, b = _yat.z; collide(_yat, 0.2, p.pos.y); const dx = _yat.x - a, dz = _yat.z - b; if (dx * dx + dz * dz < 0.5) { x += dx; z += dz; } } if (x || z) { const e = Math.min(1, dt * 14); p.pos.x += x * e; p.pos.z += z * e; collide(p.pos, p.radius, p.pos.y); } } } /* yatarken baş ve ayak da duvara girmez */
  // ayak sesleri
  if (L > 0.1 && p.onGround) { p.stepT -= dt * (sprint ? 2.6 : p.kosu ? 1.9 : 1.3) * (p.stance ? 0.7 : 1); if (p.stepT <= 0) { p.stepT = 1; } }
  // karakter yönü: kamerayla aynı; eğilme (Q/E)
  if (sprint && p.lean) leanTo(p.lean); p.knifeT -= dt; p.leanS += (p.lean - p.leanS) * Math.min(1, dt * 10);
  { // bacak yönü: hareket yönüne (en çok 80°), geri giderken animasyon tersine oynar
    // yön klipleri (ileri/geri/sol/sağ mocap) varsa bacaklar yalnız kalan açı kadar döner; yoksa eski yöntem (geri = ters oynatma)
    let a = 0; p.moveBack = false; p.dirClip = null;
    r.tek99 = true; r.geri97 = undefined; if (p.su || p.downed || p.stance === 2) { const g = Math.atan2(mx, my), ge = p.geri97 = L > 0.08 && Math.abs(g) > (p.geri97 ? 1.85 : 2.2); /* (97) yana giderken gövde o yöne yarım döner ve yan hareket oynar, geri giderken yüz ileride kalır */ r.geri97 = ge; a = L > 0.08 && !p.atil && !(p.stance === 2 && !p.downed && (aimHeld || ates)) ? (ge ? (g - Math.sign(g) * Math.PI) * .7 : clamp(g * .7, -1.3, 1.3)) : 0; }
    else if (L > 0.08 && p.stance !== 2) { const ang = Math.atan2(mx, my), base = p.stance === 1 ? 'Crouch_Walk' : 'Walk';
      if (!r.kolRig) { // (99) öteki karakterler de: yanı geçince beden ters yöne savrulmaz, yalnız adım geriye döner
        // Adımı gidiş yönüne salin.js çevirir; arkaya giderken ters oynar.
        // Tam yan harekette joystick gürültüsü bacakları 180 derece çevirmesin.
        const geri = Math.abs(ang) > (p.comelGeri ? 2.04 : 2.36);
        p.comelGeri = geri;
        p.dirClip = p.stance === 1 ? geri ? 'Crouch_Walk_B' : 'Crouch_Walk_F' : geri ? p.kosu && r.clips.Run_B ? 'Run_B' : 'Walk_B' : sprint && speed > 3 ? null : p.kosu ? 'Run_F' : 'Walk_F';
        a = geri ? ang - Math.sign(ang) * Math.PI : ang;
      } else if (r.clips[base + '_L']) { const run = p.kosu; const [c, rest] = dirClip(r.clips, base, ang, run); p.dirClip = run && c === 'Walk_F' ? 'Run_F' : c; a = clamp(rest, -1.65, 1.65); }
      else { a = ang; if (my < -0.05) { p.moveBack = true; a = Math.atan2(-mx, -my); } a = clamp(a - (KLIP_YON[base + '_F'] || 0), -1.65, 1.65); } }
    p.yurO = p.yurS; p.yurS = L > 0.08; const dY = p.yawO === undefined ? 0 : Math.atan2(Math.sin(p.yaw - p.yawO), Math.cos(p.yaw - p.yawO)); p.yawO = p.yaw;
    if (!r.kolRig && !p.su && p.stance < 2 && !p.climb && !p.downed && L > .08) { // (73) PUBG'deki gibi: yana giderken bütün vücut (baş, gövde, kalça, bacak) gidilen yöne tek parça döner; tam yanda ALI_DON (tüfek duruşu zaten sağa dönük olduğundan sağda biraz az), geri giderken yine azalır. Nişan ve ateşte karşıya bakar
      const g = L > 0.08 ? Math.atan2(mx, my) : 0, m = Math.abs(g), h = aimHeld || ates || adsOn() || r.nisanda || p.nisT > 0 ? 0 : Math.sign(g) * (sprint ? 1.2 : YAN_DON) * (m < Math.PI / 2 ? m : Math.PI - m) / (Math.PI / 2); p.donA = false; const dn = (h - r.legYaw) * (1 - Math.exp(-dt * (h ? 13 : 16))); r.legYaw += clamp(dn, -dt * 9, dt * 9); } // sağdan sola geçerken gövde savrulmaz: en çok 8 rad/sn
    else if (L <= 0.08 && p.stance < 2 && p.onGround && !p.climb) { if (p.yurO) p.donA = true; /* (99) durunca beden bakılan yöne döner */ // yerinde dönüş: önce baş ve gövde döner, 42°'yi geçince ayaklar adım atarak yetişir
      if (!(Math.abs(r.legYaw) < 0.02 && !dY)) { r.legYaw = clamp(r.legYaw + dY, -1.2, 1.2); if (Math.abs(r.legYaw) > 0.73) p.donA = true; if (p.donA) { r.legYaw -= Math.sign(r.legYaw) * Math.min(Math.abs(r.legYaw), dt * (2.6 + Math.abs(r.legYaw) * 3.2)); if (Math.abs(r.legYaw) < 0.03) p.donA = false; } } }
    else { p.donA = false; const don = (a - r.legYaw) * Math.min(1, dt * 14); r.legYaw += clamp(don, -9, 9); } }
  { const ky = p.yaw + Math.PI - r.legYaw, E = ivmeEgim(r, p.stance ? 0 : p.hiz || 0, move.x, move.z, ky, dt);
    r.root.rotation.set(E.x, ky, E.z, 'YXZ'); r.egil = p.lean || 0; } // eğilme belden (salin.js)
  }
  // ateş
  p.cool -= dt; p.recoil = Math.max(0, p.recoil - dt * 3);
  if (p.reload > 0) { p.reload -= dt; if (p.reload <= 0) { const a = p.ammo[p.gun], need = Math.max(0, gst(p.gun).mag - a[0]), take = Math.min(need, a[1]); a[0] += take; a[1] -= take; updateHud(true); } }
  if (p.downed) { if (!ali) p.stance = 2; p.bleed -= dt; if (!GOS.kurtaran()) msg(`YARALI · kaldırılmazsan ${Math.max(0, Math.ceil(p.bleed))} sn`, 0.4); if (!MC.acik && (p.bleed <= 0 || !ayakta().length)) { p.downed = false; p.bledOut = true; p.alive = false; p.die(p.lastAttacker); return; } }
  if (p.drawT > 0) p.drawT -= dt;
  bicakAdim(dt); if (p.bicakta && aimHeld && !(p.knifeT > 0)) { knife(true); if (settings.aimMode !== 'tut' && TOUCH) { aimHeld = false; $('bAim').classList.remove('on'); } }
  yumrukAdim(dt); { const bas = mouseDown || btnHeld.fire, m = elHal(p); if (m === 'yumruk') aimHeld = false; if (m === 'bomba') ; else if (!bas) p.atesK = false; else if (m !== 'silah') { p.atesK = true; if (m === 'bicak') { if (!(p.knifeT > 0)) knife(); } else yumruk(); } } // silah sırttayken ateş düğmesi yumruk/bıçaktır: silah ne ateş eder ne kendiliğinden ele gelir (atesK: düğme bırakılmadan eldeki silah da ateş etmez)
  const tet = (mouseDown || btnHeld.fire) && !p.atesK && !AR.don && !p.downed && !p.holstered && !p.bicakta && p.gun !== 'YOK' && !(p.drawT > 0), brk = birakAtes(p, tet, dt), trig = brk ? p.brkB > 0 : tet, firing = trig && p.reload <= 0, semi = GUNS[p.gun].semi, tek = semi || GUNS[p.gun].tek, fireNow = firing && ARAC.atesHazir(p) && !(p.knifeT > 0) && !(p.nadeAn > 0) && ((p.auto && !tek) || (p.tkB = trig && (brk || p.tkB || !p.trigPrev))); if (!trig) p.tkB = false; /* sürgü çekilirken basılan tetik yutulmaz: parmak basılıysa silah hazır olunca bir kez ateş eder */ if (trig || tet) p.nisT = 0.9; if (p.shotT > 0) p.shotT -= dt; p.trigPrev = trig;
  TEP.kare(dt, p, trig && !GUNS[p.gun]?.tek); // tepme ve toparlanma (tepme56.js)
  yavasBak(); const sm = spreadMul(p, L > 0.2); xhGap(gst(p.gun).spread * sm);
  if (GUNS[p.gun]?.fuze) FUZE.tetik(dt, trig && !p.vehicle); else if (fireNow && p.cool <= 0) { p.tkB = false; p.brkB = 0; const a = p.ammo[p.gun]; if (a[0] <= 0) { play('bos_tetik', p.pos, 0.5); p.cool = 0.3; reloadGun(); }
    else { a[0]--; p.cool = Math.max(p.cool, -Math.min(dt, .04)) + GUNS[p.gun].rate; /* artan süre sonraki atışa sayılır: ateş hızı kare hızına bağlı değil */ const mz = r.muzzleWorld(new V3()), cd = camDir(); { const nm = gst(p.gun).namlu; if (!VM.on) muzzle(mz, cd, p.gun, nm === 'susturucu' ? .3 : nm === 'alev' ? .6 : 1, r.ds); else { flashLight.color.copy(kelebekMi(r.ds, p.gun) ? PEMBE0 : FLAS0); flashLight.position.copy(mz); flashLight.intensity = 5; flashT = .05; } }
      let origin, dir; if ((OPTIK.s.ads && OPTIK.tppGec() >= 0.6) || p.fpp) { origin = GBK.yer().clone(); dir = cd; } // nişan/FPP: tam ekran ortasına
      else { const tgt = crossPoint(GUNS[p.gun].range); origin = p.pos.clone().add(new V3(0, p.stance === 2 ? 0.35 : p.stance === 1 ? 1.05 : 1.45, 0)); dir = tgt.sub(origin).normalize(); }
      DUS.ates(GBK.yer(), camDir()); for (let k = GUNS[p.gun].sacma || 1; k > 0; k--) shoot(p, origin, dir, p.gun, sm, VM.on ? GBK.namlu(mz.set(.05, -.09, -1.1)) : mz); NET.shots++; EGT.atis(); KV.atis(r);
      TEP.atis(p.gun, { ek: tepEk(p.gun), nisan: adsOn(), zoom: adsOn() ? SCOPES[p.scope][1] : 1, durus: p.stance, arac: !!p.vehicle });
      if (VM.on) vmShot(); OPTIK.atis(gst(p.gun).kick || 1); p.shotT = 0.45; if (semi && r.curName === 'Pistol_Fire') r.cur.time = 0;
      { const ss = gst(p.gun).namlu === 'susturucu'; play(atisKayit(GUNS[p.gun]), null, ss ? 0.2 : 0.75, rand(0.95, 1.05) * (GUNS[p.gun].hiz || 1) * (ss ? 1.35 : 1)); if (!ss) NET.gurultu = (NET.gurultu || 0) + 1; surguSes(p.gun, null, p); if (GUNS[p.gun].mag > 9 && p.mag < 6 && !ss) play('bos_tetik', null, .22 + (5 - p.mag) * .04, 1.15); /* şarjör bitiyor: son mermilerde mekanik tık duyulur */ } p.recoil = Math.min(1.5, p.recoil + 0.15); updateHud(true); } }
  // animasyon
  if (p.vehicle && !ARAC.disari(p)) { r.play('Vehicle_Driver', 0.2); return; }
  if (ali && p.jest && JST.adim(p, dt, L > 0.08 || mouseDown || btnHeld.fire || aimHeld || p.reload > 0 || p.shotT > 0)) { r.play(p.jest.k || JST.liste[p.jest.i][0]); return; } // Kelebek Dansı, silah inceleme: hareket, ateş, nişan, hasar keser
  if (ali) { r.play(act?.kind === 'rv' && !(p.curSpeed > .2) && !p.downed ? 'Revive_Kneel' : SANDIK.acik && !p.downed && !(p.curSpeed > .2) && !p.su ? 'Loot_Open' : p.su ? YUZ131.durum(p) : ALI103.durum(p)); return; } // ağa giden durum adı; animasyonu aliAnim.js hareketten çıkarır
  if (JST.adim(p, dt, L > 0.08 || mouseDown || btnHeld.fire || aimHeld || p.reload > 0 || (p.shotT > 0))) return;
  if (p.animLock > 0 && !(r.curName === 'Seat_Exit' && L > 0.3 && p.animLock < 0.3)) { p.animLock -= dt; return; } p.animLock = 0;
  let clip = H ? 'Idle' : 'Rifle_Hold', sp = 1; const mv = L > 0.08;
  if (p.su) { const dk = Math.abs(p.dalV || 0) > .35; clip = mv || dk ? 'Swim_F' : 'Swim_Idle'; if (mv || dk) sp = clamp(Math.hypot(p.curSpeed, p.dalV || 0) / 1.9, .6, 1.5); r.play(clip, .3, sp); return; }
  if (!p.onGround) clip = 'Jump_Air';
  else if (p.downed) clip = mv && r.clips.Downed_Crawl ? 'Downed_Crawl' : 'Prone_Idle';
  else if (act && act.kind === 'rv' && !mv && r.clips.Revive_Kneel) clip = 'Revive_Kneel';
  else if (p.stance === 2) { const dn = Math.abs(Math.atan2(Math.sin(p.yaw - (p.yatY ?? p.yaw)), Math.cos(p.yaw - (p.yatY ?? p.yaw)))) / Math.max(dt, 1e-3); p.yatY = p.yaw; p.yatD = Math.max(0, Math.min(.35, (p.yatD || 0) + (dn > .6 ? dt * 2 : -dt))); clip = mv || p.yatD > .1 ? 'Prone_Crawl_F' : 'Prone_Idle'; if (!mv) sp = .7; } // yerde dönerken dirsek ve dizleriyle döner
  else if (p.stance === 1) clip = mv ? (p.dirClip || 'Crouch_Walk_F') : 'Crouch_Idle';
  else if (p.heal && !mv && r.clips[IYIK[p.heal.k]]) { clip = IYIK[p.heal.k]; if (clip === 'Icecek') sp = r.clips.Icecek.duration / p.heal.sure; }
  else if (p.reload > 0 && !mv) clip = 'Reload_Rifle';
  else if (mv) clip = sprint && speed > 3 && !p.dirClip ? (H ? (r.clips.Sprint_F ? 'Sprint_F' : 'Run_F') : 'Rifle_Sprint') : p.dirClip || (walkT ? 'Walk_F' : 'Run_F');
  else if (tek ? p.shotT > 0 : firing) clip = 'Fire_Rifle';
  if ((clip === 'Walk_F' || clip === 'Walk_B') && p.hp < 25 && r.clips.Yarali_Yuru) { r.geri97 = clip === 'Walk_B'; clip = 'Yarali_Yuru'; } // canı azken yürüyüşü topallar (hızı aynıdır)
  if (semi && !H) { const pc = { Rifle_Hold: 'Pistol_Hold', Fire_Rifle: 'Pistol_Fire', Reload_Rifle: 'Pistol_Reload' }[clip]; if (pc && r.clips[pc]) { clip = pc; if (pc === 'Pistol_Reload') sp = r.clips[pc].duration / gst(p.gun).reload; } }
  if (mv && p.onGround) { const ns = r.natSpeed(clip); if (ns > 0) sp = clamp(p.curSpeed / ns, 0.55, clip.startsWith('Crouch') ? 3.9 : 3.2); if (p.moveBack) sp = -sp; }
  r.carry = sprint ? 'depar' : 'nisan';
  const ey = r.curName || '', yk = ey.startsWith('Prone') !== clip.startsWith('Prone'), ck = ey.startsWith('Crouch') !== clip.startsWith('Crouch'); r.play(clip, yk ? 0.42 : ck ? 0.26 : 0.18, sp); // yatma ve çömelme geçişi yumuşak
}
const KAMD = { q: new THREE.Quaternion(), e: new THREE.Euler(), v: new V3() }, RUZGAR = ruzgarKur(scene);
const sinir = (v, a, b, y) => Number.isFinite(+v) && v != null ? Math.max(a, Math.min(b, +v)) : y, omuzDegis = () => { if (state !== 'game' || player?.fpp) return; settings.omuz = settings.omuz === 'sol' ? 'sag' : 'sol'; saveSet(); play('ui_tik', null, .4); msg(settings.omuz === 'sol' ? 'Kamera sol omuzda' : 'Kamera sağ omuzda', 1); };
// bakış kilidi: 1. şahıs maçında (tür adı 1 ile biter) kamera hiç 3. şahsa geçmez; düğme, tuş, araç ve hareketler fpp'yi değiştiremez. Uçak ve paraşüt dışarıdan görülür
var BAK = { k: false };
function bakisKur() { BAK.k = !AR.acik && !MC.B?.sey && (MC.B ? /1$/.test(MC.B.mod || '') : !!settings.fp); let f = AR.acik; Object.defineProperty(player, 'fpp', { configurable: true, enumerable: true, get: () => BAK.k || f, set(v) { f = !!v; } }); document.body.classList.toggle('bakis1', BAK.k); }
// (105) Ali'nin 3. şahıs karesi: açı doğrudan bakıştan gelir, konumu kamera105.js bulur. Koşu sallanması ve kare başına takip yumuşatması yoktur
const KAMZ = { y: 0, k: 0, r: 0, yd: true, py: 0, c: 0, p: 0, a: 0, f1: 0, h: 0, W: null, f: .35, b: 0, T: null }, sar129 = a => Math.atan2(Math.sin(a), Math.cos(a)); // (110) zıplarken kamera yükselişin bir kısmını izler; kalkış yüksekliğinin altına düşerken tam izler, inişte sıçramaz
function aliKamera(dt, gec, hava) { const p = player, P = p.pos, g = kamG, tr = !hava && aliYaya() ? ALI103.tir : null; KAMZ.c += ((tr && tr.T.dus && tr.t > .08 ? .85 : 0) - KAMZ.c) * (1 - Math.exp(-dt * 5)); const pn = tr && tr.T.tip === 'pencere' ? tr.T : null; if (pn && KAMZ.W?.T !== pn) KAMZ.W = { T: pn, yaw: p.yaw, pitch: p.pitch }; if (KAMZ.W && !pn) { const T = KAMZ.W.T, d = (P.x - T.x) * T.nx + (P.z - T.z) * T.nz; if (tr || hava || p.fpp || gec > .02 || d > T.w + 1.9 || d < -.8 || Math.abs(P.y - T.g) > 1 || Math.abs(sar129(p.yaw + Math.PI - T.psi)) > 1.1) KAMZ.W = null; }
  KAMZ.p += ((KAMZ.W ? 1 : 0) - KAMZ.p) * (1 - Math.exp(-dt * (KAMZ.W ? 11 + 3 * Math.min(4, KAMZ.W.T.hiz || 0) : 4))); if (KAMZ.p < .001) KAMZ.p = 0; { const W = KAMZ.W, h = W && (pn || !(p.curSpeed > 2.6) && !(p.cool > .1) && Math.abs(sar129(p.yaw - W.yaw)) + Math.abs(p.pitch - W.pitch) < .04) ? 1 : 0; KAMZ.a += (h - KAMZ.a) * (1 - Math.exp(-dt * (h ? 11 : 8))); if (KAMZ.a < .002) KAMZ.a = 0; if (W) KAMZ.f1 = sar129(W.T.psi - Math.PI - p.yaw); } /* (129) pencerede kamera omuzdan ortaya geçer, pencereye hizalanır ve açıklıktan bakar: duvar araya girmez, karakter hep ekrandadır. Geçince bakış eski yönüne döner */ /* (111) tırmanırken kamera gövdeyi yumuşak izler, pencerede alçalır */ if (tr) { const T = tr.T; if (KAMZ.T !== T) { KAMZ.T = T; KAMZ.b = KAMZ.py - KAMZ.k; } if (T.dus && T.h < 1.45) { const s = clamp(tr.t / T.sure, 0, 1); KAMZ.k = P.y - (KAMZ.b + (T.g - KAMZ.b) * s * s * (3 - 2 * s)); KAMZ.f = 1; KAMZ.y = T.g; KAMZ.r = 0; KAMZ.yd = false; } else { KAMZ.k = clamp((KAMZ.k + P.y - KAMZ.py) * Math.exp(-dt * 9), -.6, .6); KAMZ.r = KAMZ.k; KAMZ.y = P.y; KAMZ.yd = true; } } else { const yd = hava || !aliYaya() || ALI103.S.yerde; KAMZ.T = null; if (yd) { KAMZ.y = P.y; KAMZ.f = .35; } const h = yd ? 0 : KAMZ.f * clamp(P.y - KAMZ.y, 0, 1.2); if (yd !== KAMZ.yd) { KAMZ.yd = yd; KAMZ.r = KAMZ.k - h; } KAMZ.r *= Math.exp(-dt * 9); KAMZ.k = hava ? KAMZ.r = 0 : h + KAMZ.r; } KAMZ.py = P.y; g.x = P.x; g.y = P.y - KAMZ.k + (hava ? 0 : ALI103.S.gorY); g.z = P.z; g.yaw = p.yaw + KAMZ.f1 * KAMZ.a; g.pitch = p.pitch * (1 - .85 * KAMZ.a); g.omuz = (p.lean || (settings.omuz === 'sol' ? -1 : 1)) * (1 - KAMZ.p); g.uzak = sinir(settings.tppUz, .7, 1.6, 1) * (1 - .5 * KAMZ.p); g.gec = gec; g.geri = TEP.geri; g.comel = hava ? 0 : Math.max(p.rig.anim?.com || 0, KAMZ.c); g.surun = hava ? 0 : yerdelik(p.rig); if (KAMZ.p && KAMZ.W) KAMZ.h = clamp(KAMZ.W.T.s + .5 - (g.y + 1.96 - .48 * g.comel), -.8, .4); if (KAMZ.p) g.y += KAMZ.h * KAMZ.p; g.acele = KAMZ.W ? 1 : 0; g.taban = KAMZ.W ? Math.max(1.15, KAMZ.W.T.s + .15 - g.y) : 0; if (tr && !tr.T.mer) { const T = tr.T, d = (P.x - T.x) * T.nx + (P.z - T.z) * T.nz, w = T.w < 5 ? T.w : 0, a = clamp(1 - Math.max(-d, d - w, 0) / .45, 0, 1), y = T.s + .3; if (a > 0) { g.y += Math.max(0, y - 1.66 + .48 * g.comel - g.y) * a * a * (3 - 2 * a); g.taban = Math.max(g.taban || 1.15, y - .15 - g.y); } } /* duvarı aşarken dönülen nokta duvarın içinde kalmaz */ g.yat = p.downed || !p.alive; g.hava = hava ? 1 : 0; { const h = hava && !p.chute ? 1 : 0; KAMZ.u = (KAMZ.u || 0) + (h - (KAMZ.u || 0)) * (1 - Math.exp(-dt * 4)); if (!hava) KAMZ.u = 0; g.y -= .95 * KAMZ.u; const c = hava && p.chute ? clamp((P.y - playerGround(p) - 6) / 20, 0, 1) : 0; KAMZ.pr = hava ? (KAMZ.pr || 0) + (c - (KAMZ.pr || 0)) * (1 - Math.exp(-dt * 2)) : 0; g.y += 2.45 * KAMZ.pr; } /* (130) yüzüstü gövde ekranın ortasında kalır */ if (!hava && p.su && p.dalD > 0) g.y -= 1.05 * clamp(p.dalD / .9, 0, 1); g.havaUzak = p.chute ? 6.4 + 3.9 * KAMZ.pr /* kanat ve deseni ekranda; yere yaklaşınca kamera iner */ : 4.5 + .7 * (p.hs?.dal || 0);
  if (KAM.tut && !GBK.uygun()) gozBirak(); KAM.kare(g, dt); kamAli = true; camQ.setFromEuler(camE.set(g.pitch, g.yaw, 0, 'YXZ')); camera.position.copy(KAM.poz); if (!hava && p.su) DAL.kamera(camera, p); camera.quaternion.copy(KAM.serbest ? kamQ.setFromEuler(camE.set(KAM.pitch, KAM.yaw, 0, 'YXZ')) : camQ); GBK.uz = KAM.d; p.rig.root.visible = !KAM.gizli; applyLean(camQ); }
// (132) birinci şahısta kamera ne zaman karakterin gözüne biner: tırmanma, merdiven, su, kaldırma, yaralı ve ölü
const G1 = govde1Kur({ camera, rayBoxes }), g1Har = () => { const p = player; return !p.alive || !!p.climb || !!p.su || !!p.downed || !!(aliYaya() && ALI103.tir) || act?.kind === 'rv' && !(p.curSpeed > .2); };
function updateCamera(dt) {
  if (kamAli) kamAli = false; else if (KAM.d) KAM.sifirla();
  if (KAMD.fs !== !!player?.fpp) { KAMD.fs = !!player?.fpp; document.body.classList.toggle('fppde', KAMD.fs); }
  let target = player; VM.on = false; const g1 = G1.on; G1.on = false; if (state === 'spec' && MC.B?.sey && GIRIS.seyirUcak(camera, MC.B, MC.t0(), MC.U.get(GOS.izlenen?.m.i), GOS.izlenen?.rig.root)) return; if (state === 'spec' && GOS.kamera(dt)) return;
  const p = target.pos;
  if (player.vehicle && target === player && ARAC.kamera(dt, adsOn())) return;
  const yaw = target === player ? player.yaw : target.yaw + Math.PI, pitch = target === player ? player.pitch : -0.15;
  const ads = OPTIK.s.ads && target === player, elD = target === player && ELD.acik, zoom = ads ? OPTIK.zoom() : elD ? ELD.buyut() : 1, gec = OPTIK.tppGec(); const hvd = player.state === 'air' && target === player, hvh = hvd ? player.rig.hv : null, DK = deparKam(KAMD, player.rig, target === player && player.state === 'ground' && !player.vehicle && !ads && player.alive && player.curSpeed > 4.6 && player.stance === 0, player.fpp, dt); KAMD.hava = (KAMD.hava || 0) + ((hvd ? 1 : 0) - (KAMD.hava || 0)) * (1 - Math.exp(-dt * 5)); BUYUT += (zoom - BUYUT) * (1 - Math.exp(-dt * 14)); const fovW = optikFov(zoom) + (player.rig.sade && !player.fpp ? 0 : DK.fov) + (hvh ? hvh.dal * 9 + hvh.il * 3 : 0); camera.fov += (fovW - camera.fov) * (1 - Math.exp(-dt * 14)); camera.updateProjectionMatrix();
  const eyeW = target.su ? (target.dalD > 0 ? DAL.goz(target) : .75) - target.pos.y : target.climb ? target.climb.goz || 1.6 : GOZ[target.stance | 0]; target.eyeS = target.eyeS == null ? eyeW : target.eyeS + (eyeW - target.eyeS) * (1 - Math.exp(-dt * (target.rig?.sade ? 17 : 9))); const eyeH = target.eyeS;
  const q = camQ.setFromEuler(camE.set(pitch, yaw, target === player ? TEP.roll : 0, 'YXZ'));
  VM.on = target === player && player.state === 'ground' && !player.climb && !ARAC.kilitli(player) && player.alive && (!player.holstered || (player.fpp && (player.bicakta || player.yumG > 0 || player.nd))) && !(player.fpp && g1Har()) && OPTIK.silahGor(ads, player.fpp) && !FUZE.durbun() && !elD;
  if ((player.fpp || elD || (ads && gec >= 0.6)) && target === player && player.state === 'ground') { const g1v = player.fpp && !elD && player.rig.sade; if (g1v) { G1.on = g1; const har = g1Har(); G1.kamera(player, dt, { yaw, pitch, yuk: eyeH + 0.05, har, vm: VM.on || !player.holstered && player.gun !== 'YOK' && !har, sol: player.rig.al98 && !player.holstered ? 1 : 0, elb: har && !player.su && player.alive }); if (Math.abs(G1.bak) > .002) q.multiply(KAMD.q.setFromEuler(KAMD.e.set(G1.bak, 0, 0))); if (ads && !VM.on) G1.on = false; /* dürbünden bakarken gövde çizilmez */ } else { camera.position.copy(p); camera.position.y += eyeH + 0.05; const fw = camBakV.set(0, 0, -1).applyQuaternion(q); const hz = camHz.copy(fw).setY(0); const room = hz.lengthSq() > 1e-4 ? rayBoxes(camera.position, hz.normalize(), 0.9).t : 0.9; camera.position.addScaledVector(fw, Math.max(0, Math.min(0.32, room - 0.2))); } basEg(dt); if (DK.k > 0.01) { q.multiply(KAMD.q.setFromEuler(KAMD.e.set(DK.p, 0, DK.z))); camera.position.y += DK.y; camera.position.addScaledVector(KAMD.v.set(1, 0, 0).applyQuaternion(q), DK.x); } if (player.bc || player.bcIs > 0) { BV.kameraTep(player.bc || BOSVUR, player.bcIs || 0, KAMD.e); q.multiply(KAMD.q.setFromEuler(KAMD.e)); } camera.quaternion.copy(q); applyLean(q); player.rig.root.visible = false; return; }
  if (target === player && player.rig.sade && !player.vehicle) return aliKamera(dt, gec, player.state === 'air');
  if (target === player && !player.vehicle) player.rig.root.visible = true;
  const asg = target.dalD > 0 || target.su ? 0 : clamp((-pitch - .2) / .6, 0, 1) * (1 - gec) * (1 - (target === player ? KAMD.hava : 0)); // aşağı baktıkça kamera yaklaşır ve öne kayar: ayaklar yine görünmez
  const kh = target === player ? KAMD.hava : 0, dist = (3.3 * (1 - .36 * asg) * (1 - .12 * clamp((1.45 - eyeH) / .4, 0, 1)) /* (101) 2.1 çok yakındı; (121) 2.6'da karakter ekranda iri duruyordu */ * sinir(settings.tppUz, .7, 1.6, 1) - (target === player ? TEP.geri : 0) + 0.35 * DK.k) * (1 - 0.72 * (ads ? gec / 0.6 : gec * gec)) + kh * (hvd && player.chute ? 6.2 : 3.9); KAMD.uz = (KAMD.uz ?? dist) + (dist - (KAMD.uz ?? dist)) * (1 - Math.exp(-dt * 4));
  camTarget.copy(p); camTarget.y += eyeH - kh * 0.35 + (hvh ? hvh.salla * 0.3 : 0); // paraşüt açılınca kamera da hafif sarsılır
  { const om = target === player && player.lean ? player.lean : settings.omuz === 'sol' ? -1 : 1; KAMD.om = (KAMD.om ?? om) + (om - (KAMD.om ?? om)) * (1 - Math.exp(-dt * 9)); } // sola eğilince kamera sol omza geçer
  camOff.set(0.53 * KAMD.om * (1 - 0.6 * gec) * (1 - kh), 0.25 + .34 * asg + kh * 0.9, kh > 0.01 ? KAMD.uz : dist).applyQuaternion(q); if (kh <= 0.01) KAMD.uz = dist;
  const dir = camBakV.copy(camOff).normalize(), want = camOff.length(); let hit = target.dalD > .3 ? want : rayBoxes(camTarget, dir, want).t; /* su altında zemin çarpışması gerçek dipten yüksektir */ if (vehicles.length && !target.vehicle) hit = Math.min(hit, ARAC.isin(camTarget, dir, want, null)?.t ?? want); /* kamera aracın içine girmez */ const d = Math.max(0.4, Math.min(want, hit - 0.25));
  camera.position.copy(camTarget).addScaledVector(dir, d); if (d < 1.1 && !target.vehicle) { camYan.set(KAMD.om || 1, 0, 0).applyQuaternion(q); const y = Math.min(.42, rayBoxes(camera.position, camYan, .6).t - .18) * Math.min(1, (1.1 - d) / .5); if (y > 0) camera.position.addScaledVector(camYan, y); } /* sırtı duvardayken baş ekranı kapatmasın */ if (target === player) DAL.kamera(camera, target); GBK.uz = want; camera.quaternion.copy(q); applyLean(q);
}
// görüş açısı: ayar yatay (16:9) derecedir, dikeye çevrilir; geniş ekran yanlarda daha çok görür ama kişiler küçülmez. Dürbün gerçek optik büyütmedir.
const tabanFov = () => { const y = player?.fpp && !(state === 'spec') ? clamp(settings.fovF || 90, 80, 103) : clamp(settings.fovT || 80, 70, 95); return 2 * Math.atan(Math.tan(y * Math.PI / 360) * 9 / 16) * 180 / Math.PI; };
const optikFov = z => z === 1 ? tabanFov() : 2 * Math.atan(Math.tan(tabanFov() * Math.PI / 360) / z) * 180 / Math.PI;
let BUYUT = 1; // o anki dürbün büyütmesi: sis ve çevre ayrıntısı buna göre uzar
const _lnB = new V3();
// birinci şahısta alçak döşemenin, kirişin, lentonun altından geçerken baş eğilir: göz (1,85 m) tahtanın içine girmez. Yaklaştıkça yumuşak iner
let basD = 0;
function basEg(dt) { const C = camera.position, P = player.pos; let y = C.y; const in_ = (a, d) => { if (d < .45 && a > P.y + 1.2 && a - .17 < y) y = Math.min(y, C.y - (C.y - a + .17) * clamp((.45 - d) / .28, 0, 1)); }; if (!player.su) { for (const b of boxesNear(C.x, C.z, .45)) if (b.y0 != null && b.h > C.y - .1) in_(b.y0, Math.max(b.x0 - C.x, C.x - b.x1, b.z0 - C.z, C.z - b.z1, 0)); const L = fgrid.get(Math.floor(C.x / BG) * 1000 + Math.floor(C.z / BG)); if (L) for (const f of L) if (f.axis) in_(katUst(f, C.x, C.z) - .1, Math.max(f.x0 - C.x, C.x - f.x1, f.z0 - C.z, C.z - f.z1, 0)); }
  const h = C.y - y; basD += (h - basD) * (1 - Math.exp(-dt * (h > basD ? 30 : 9))); if (basD < .001) basD = 0; C.y -= basD; }
function applyLean(q) { const l = player?.leanS || 0; if (Math.abs(l) < 0.01) return kamIt(camera.position, .18); const sd = new V3(Math.sign(l), 0, 0).applyQuaternion(q).setY(0).normalize(); { let u = Math.max(0, Math.min(Math.abs(l) * 0.66, rayBoxes(camera.position, sd, 1.1).t - 0.2)); if (u > .01) u *= katKes(camera.position, _lnB.copy(camera.position).addScaledVector(sd, u), .12); /* 3. şahısta yana yatarken kamera duvar köşesinin arkasına geçmez */ if (u > .01 && player && !player.fpp && _lnB.copy(camera.position).distanceTo(KAM.bas) < 6) { const ac = k => { _lnB.copy(camera.position).addScaledVector(sd, k).sub(KAM.bas); const n = _lnB.length(); return n < .3 || rayBoxes(KAM.bas, _lnB.divideScalar(n), n + .1).t >= n + .1; }; if (!ac(u)) { let a = 0, e = u; for (let i = 0; i < 5; i++) { const m = (a + e) / 2; if (ac(m)) a = m; else e = m; } u = a; } } camera.position.addScaledVector(sd, u); } kamIt(camera.position, .18); camera.quaternion.multiply(new THREE.Quaternion().setFromAxisAngle(new V3(0, 0, 1), -l * 0.21)); }
// silahsız inen düşman en yakın silaha koşar; silah bulana kadar ateş edemez
function botSilahAl(b, g) { const r = b.rig; if (g && ASSETS[g]) b.gun = g; r.yok = r.holstered = false; r.attachWeapon(b.gun); b.ammo = GUNS[b.gun].mag; b.react = 0.8; }
function botSilahAra(b, dt) { const r = b.rig; r.legYaw = 0; r.root.rotation.y = b.yaw; if (GIRIS.faz === 'bekle' && GIRIS_VAR) { r.play('Idle', 0.3); return; } b.yokT += dt; b.araT = (b.araT || 0) - dt; const uy = l => l.kind.startsWith('w_') && l.kind !== 'w_Kar98' && l.kind !== 'w_M24' && l.m.position.z < BEK_Z;
  if (b.sil && !loot.includes(b.sil)) b.sil = null; if (!b.sil && b.araT <= 0) { b.araT = 2; b.silT = 0; let d = 220; for (const l of loot) { if (!uy(l) || (l.sahip && l.sahip !== b && l.sahip.alive && l.sahip.rig.yok)) continue; const q = Math.hypot(l.m.position.x - b.pos.x, l.m.position.z - b.pos.z); if (q < d) { d = q; b.sil = l; } } if (b.sil) b.sil.sahip = b; }
  const l = b.sil; if (l) { const d = Math.hypot(l.m.position.x - b.pos.x, l.m.position.z - b.pos.z); b.silT += dt; if (d < 1.6 || (d < 6 && b.silT > 14)) { b.sil = null; const g = l.kind.slice(2); esyaCikar(l); return botSilahAl(b, g); } moveBot(b, l.m.position, 3.4, dt); r.root.rotation.y = b.yaw; r.play('Run_F', 0.2, 3.4 * b.speedMul / (r.natSpeed('Run_F') || 4.9)); } else r.play('Idle', 0.3);
  if (b.yokT > 75) botSilahAl(b); } // çevrede silah kalmadıysa evlerden birinden bulmuş sayılır
function updateBot(b, dt) {
  const r = b.rig; if (!b.alive) return;
  if (b.kukla) return;
  if (r.yok && !b.downed) return botSilahAra(b, dt);
  if (b.downed) { b.bleed -= dt; if (b.dusT > 0) { b.dusT -= dt; return; } if (b.bleed <= 0 || !units.bots.some(q => q.alive && !q.downed)) { b.alive = false; b.hp = 0; b.die(b.lastAttacker, 'mermi'); return; }
    const k = b.lastAttacker?.pos || b.bayiltan?.pos; if (k && !b.kurtaran && b.bleed > 8) { b.yaw = Math.atan2(b.pos.x - k.x, b.pos.z - k.z); b.pos.x += Math.sin(b.yaw) * 0.45 * dt; b.pos.z += Math.cos(b.yaw) * 0.45 * dt; collide(b.pos, b.radius); r.play(r.clips.Downed_Crawl ? 'Downed_Crawl' : 'Prone_Crawl_F', 0.3, 0.8); } else r.play('Prone_Idle', 0.3); b.kurtaran = null; r.legYaw = 0; r.root.rotation.y = b.yaw; return; }
  if (TAK.acik && b.state !== 'catisma') { b.yarT = (b.yarT || 0) - dt; if (b.yarT <= 0) { b.yarT = 0.6; b.yar = units.bots.find(q => q !== b && q.downed && q.alive && q.pos.distanceTo(b.pos) < 28) || null; } // yakındaki bayılan arkadaşını kaldırır
    const y = b.yar; if (y?.downed && y.alive) { const d = Math.hypot(y.pos.x - b.pos.x, y.pos.z - b.pos.z); if (d > 1.5) { b.kalT = 0; moveBot(b, y.pos, 3.4, dt); r.legYaw = 0; r.root.rotation.y = b.yaw; r.play('Run_F', 0.2, 3.4 * b.speedMul / (r.natSpeed('Run_F') || 4.9)); } else { y.kurtaran = b; b.kalT = (b.kalT || 0) + dt; r.play(r.clips.Revive_Kneel ? 'Revive_Kneel' : 'Crouch_Idle', 0.25); if (b.kalT > 5) { b.kalT = 0; y.kalk(); } } b.think -= dt; if (b.think > 0) return; } }
  const VK = vekiller(); let dCam = b.pos.distanceTo(player.pos); for (const v of VK) dCam = Math.min(dCam, b.pos.distanceTo(v.pos)); b.think -= dt; const thinkRate = dCam < 70 ? 0.12 : dCam < 200 ? 0.4 : 1.2;
  if (b.think <= 0) { b.think = thinkRate;
    // hedef seç (görüş hattı)
    const eye = b.pos.clone().add(new V3(0, 1.6, 0)); let best = null, bd = 1e9; const night = darkness() > 0.6, range = night ? 38 : 95;
    for (const u of [player, ...VK]) { if (!u || !u.alive || u.downed || (u === player && !sahada()) || (u.o && u.pos.y > b.pos.y + 60) || (u === player && (player.state === 'air' && player.pos.y > b.pos.y + 60))) continue; const d = u.pos.distanceTo(b.pos); if (d > range * (u.stance === 2 ? 0.55 : u.stance === 1 ? 0.8 : 1) || d > bd) continue;
      const toU = new V3().subVectors(u.pos, b.pos).normalize(); const facing = new V3(Math.sin(b.yaw), 0, Math.cos(b.yaw)); if (facing.dot(toU) < -0.2 && d > 12 && b.state !== 'catisma') continue;
      const ue = u.pos.clone().add(new V3(0, u === player && u.vehicle ? 1.6 : (u.stance === 2 ? 0.4 : 1.4), 0)); if (!los(eye, ue) || SISLER.kapali(eye, ue)) continue; best = u; bd = d; }
    if (best) { if (b.state !== 'catisma') { b.react = rand(0.7, 1.3) / [0.8, 1, 1.25][b.diff]; b.engT = 0; } b.target = best; b.state = 'catisma'; b.seenT = 5; }
    else if (b.state === 'catisma') { b.seenT -= thinkRate; if (b.seenT <= 0) { b.state = 'arama'; b.goal = b.target?.pos.clone(); } }
    if (b.state !== 'catisma') { for (const n of noises) if (performance.now() - n.t < 3000 && n.pos.distanceTo(b.pos) < n.r * 0.6) { b.state = 'arama'; b.goal = n.pos.clone(); } }
    if (b.state === 'devriye' && (!b.goal || b.goal.distanceTo(b.pos) < 2)) { if (buyukH) { let x, z, n = 0; do { x = clamp(b.pos.x + rand(-90, 90), -HALF + 20, HALF - 20); z = clamp(b.pos.z + rand(-90, 90), -HALFZ + 20, HALFZ - 20); } while (SEHIR.suda(x, z) && n++ < 12); b.goal = new V3(x, 0, z); } else if (b.guard) b.goal = b.guard.clone().add(new V3(rand(-9, 9), 0, rand(-9, 9))); else { const rx = roadsX[Math.random() * NR | 0]; b.goal = Math.random() < 0.5 ? new V3(rx + rand(-4, 4), 0, clamp(b.pos.z + rand(-260, 260), -HALFZ + 20, HALFZ - 20)) : new V3(rand(-HALF + 20, HALF - 20), 0, roadsZ.reduce((e, q) => Math.abs(q - b.pos.z) + rand(0, 150) < e[1] ? [q, Math.abs(q - b.pos.z)] : e, [0, 1e9])[0] + rand(-4, 4)); } }
    if (b.state === 'arama' && b.goal && b.goal.distanceTo(b.pos) < 3) { b.state = 'devriye'; b.goal = null; }
  }
  b.cool -= dt;
  let moving = 0, clip = 'Rifle_Hold'; r.T && (r.T.rl = b.reloadT > 0 ? 1 - b.reloadT / 2.4 : -1); r.nisanda = b.state === 'catisma';
  if (b.stagger > 0) { b.stagger -= dt; r.root.rotation.y = b.yaw; return; } // vurulunca kısa sendeleme
  if (b.state === 'catisma' && b.target?.alive) {
    const t = b.target, d = t.pos.distanceTo(b.pos); b.yaw = Math.atan2(t.pos.x - b.pos.x, t.pos.z - b.pos.z); b.engT += dt; b.react -= dt;
    const sk = [0.6, 1, 1.4][b.diff], fwd = new V3(Math.sin(b.yaw), 0, Math.cos(b.yaw));
    if (b.reloadT > 0) { b.reloadT -= dt; clip = 'Reload_Rifle'; if (b.reloadT <= 0) b.ammo = 30;
      if (d < 25) { b.pos.addScaledVector(fwd, -1.2 * dt); collide(b.pos, b.radius); } } // şarjör değiştirirken geri çekil
    else if (d > 70) { b.mspd = d > 105 ? 4 : 3.4; moveBot(b, t.pos, b.mspd, dt); b.mspd *= b.speedMul; moving = 2; } // uzaktaysa yaklaş (koşarken ateş etmez)
    else if (d > b.pref + 10) { const kos = (b.engT % 3.6) < 1.7; moveBot(b, t.pos, kos ? 3.4 : 1.6, dt); b.mspd = (kos ? 3.4 : 1.6) * b.speedMul; moving = kos ? 2 : 1; } // koşarak yaklaşır, durup ateş eder
    else { // tercih ettiği mesafede durur, yana adım atar; çok yakınsa geri çekilir (oyuncunun üstüne koşmaz)
      if (d < 9) { b.pos.addScaledVector(fwd, -1.6 * dt); collide(b.pos, b.radius); moving = 1; b.mdir = 'Walk_B'; b.mspd = 1.6; }
      b.strafe -= dt; if (b.strafe < -1.6) b.strafe = rand(0.5, 1.1) * (Math.random() < 0.5 ? 1 : -1) + 2;
      if (b.strafe > 0 && !moving) { const side = new V3(Math.cos(b.yaw), 0, -Math.sin(b.yaw)).multiplyScalar(Math.sign(b.strafe - 1) * 2.2 * dt); b.pos.add(side); collide(b.pos, b.radius); moving = 1; b.mdir = b.strafe > 1 ? 'Walk_L' : 'Walk_R'; b.mspd = 2.2; } }
    if (b.reloadT <= 0 && moving !== 2 && d < 75) { // ateş: dururken veya yürürken (yürürken daha isabetsiz)
      if (b.react <= 0 && b.cool <= 0 && b.ammo > 0) { if (b.burst <= 0) b.burst = 2 + (Math.random() * 3 | 0);
        b.burst--; b.ammo--; b.lastShot = performance.now(); b.atis = (b.atis || 0) + 1; GOS.iz('mermi', b.pos, b); b.cool = b.burst > 0 ? 0.13 : rand(0.9, 1.8) / sk; const o = b.pos.clone().add(new V3(0, 1.45, 0)); const aimP = t.pos.clone().add(new V3(0, t.stance === 2 ? 0.3 : t.stance === 1 ? 0.9 : 1.25, 0));
        const warm = b.engT < 2 ? 1.8 : 1, mv = (t === player && Math.hypot(aliYaya() ? CUB.x : joy.x, aliYaya() ? CUB.y : joy.y) > 0.3 ? 1.35 : 1) * (moving ? 1.5 : 1); // ilk saniyeler, hareketli hedef ve yürürken atış daha zor
        const dir = aimP.sub(o).normalize(); KV.atis(r); shoot(b, o, dir, 'AKM', (3.4 + d / 20) / sk * warm * mv * (darkness() > 0.6 ? 1.5 : 1)); muzzle(r.muzzleWorld(new V3()), dir, b.gun); atisSes(b.gun, o, false); if (!moving) clip = 'Fire_Rifle'; }
      else if (b.ammo <= 0) { b.reloadT = 2.4; sarjorSes(b.gun, b.pos, 0.7, 2.4); }
      if (!moving && clip === 'Rifle_Hold') clip = b.react > 0 ? 'Rifle_Hold' : 'Fire_Rifle'; }
  } else if (b.goal) { moveBot(b, b.goal, b.state === 'arama' ? 3.2 : 1.4, dt); moving = b.state === 'arama' ? 2 : 1; }
  if (moving === 2) clip = b.mspd > 3.7 ? 'Rifle_Sprint' : 'Run_F'; else if (moving === 1) clip = b.mdir && r.clips[b.mdir] ? b.mdir : 'Walk_F';
  // oynatma hızı gerçek hıza oranlı: ayaklar kaymaz (yan adım/geri çekilmede yön klipleri)
  let bsp = b.speedMul; if (moving) { const ns = r.natSpeed(clip), v = b.mspd || (moving === 2 ? 3.9 * b.speedMul : 1.5); if (ns > 0) bsp = clamp(v / ns, 0.6, 2.6); }
  const hizliY = moving === 1 && b.mspd > 2.4 && (clip === 'Walk_L' || clip === 'Walk_R') ? (clip === 'Walk_L' ? -1.45 : 1.45) : 0; if (hizliY) { clip = 'Run_F'; bsp = clamp(b.mspd / (r.natSpeed(clip) || 4.9), 0.6, 2.6); } // hızlı yan hareket: bacaklar gidilen yöne koşar, silah hedefte kalır
  const by = hizliY || (!b.mdir || clip !== b.mdir || clip === 'Walk_B' ? 0 : (clip === 'Walk_L' ? -1 : 1) * Math.PI / 2 - KLIP_YON[clip]); r.legYaw += ((r.sade ? 0 : by) - r.legYaw) * Math.min(1, dt * 9);
  b.mdir = null; b.mspd = 0; if (moving === 2) GOS.iz('adim', b.pos, b);
  r.play(clip, 0.25, bsp); r.root.rotation.y = b.yaw - r.legYaw;
}
function moveBot(b, goal, speed, dt) {
  const to = new V3().subVectors(goal, b.pos); to.y = 0; const L = to.length(); if (L < 0.5) return; to.divideScalar(L);
  const before = b.pos.clone(); b.pos.addScaledVector(to, speed * b.speedMul * dt); collide(b.pos, b.radius, b.pos.y); tepeli(b.pos);
  if (b.pos.distanceTo(before) < speed * dt * 0.3) { b.pos.add(new V3(-to.z, 0, to.x).multiplyScalar(speed * dt * (b.side ||= Math.random() < 0.5 ? 1 : -1))); collide(b.pos, b.radius, b.pos.y); tepeli(b.pos); if (Math.random() < 0.01) b.side = -b.side; }
  if (b.state !== 'catisma') b.yaw = Math.atan2(to.x, to.z);
}
function darkness() { const e = sunElev(); return clamp(1 - (e + 0.08) / 0.25, 0, 1); }
function sunElev() { return Math.sin((clockH - 6) / 24 * Math.PI * 2); }
function updateDog(dt) {
  if (!dog || !player) return; const r = dog.rig;
  if (player.state !== 'ground' || player.vehicle) { r.root.visible = false; dog.pos.set(player.pos.x + 2, buyukH ? groundAt(player.pos.x + 2, player.pos.z + 2, player.pos.y + 1) : 0, player.pos.z + 2); return; } r.root.visible = true;
  const want = player.vehicle ? player.vehicle.pos.clone().add(new V3(Math.cos(player.vehicle.yaw) * (player.vehicle.wid + 1), 0, -Math.sin(player.vehicle.yaw) * (player.vehicle.wid + 1)))
    : player.pos.clone().add(new V3(Math.cos(player.yaw) * 1.4 + Math.sin(player.yaw) * 1.2, 0, -Math.sin(player.yaw) * 1.4 + Math.cos(player.yaw) * 1.2));
  const to = new V3().subVectors(want, dog.pos); to.y = 0; const d = to.length();
  let clip = dog.sitT > 3 ? 'Dog_Sit' : 'Dog_Idle';
  if (d > 1.0) { const sp = d > 6 ? 8.5 : d > 2.5 ? 5 : 1.6; to.normalize(); dog.pos.addScaledVector(to, Math.min(sp * dt, d)); collide(dog.pos, 0.3, dog.pos.y); tepeli(dog.pos); kopekSu(); const ty = Math.atan2(to.x, to.z); r.root.rotation.y += Math.atan2(Math.sin(ty - r.root.rotation.y), Math.cos(ty - r.root.rotation.y)) * Math.min(1, dt * 8); clip = sp > 6 ? 'Dog_Run' : 'Dog_Walk'; dog.sitT = 0; }
  else dog.sitT = (dog.sitT || 0) + dt;
  if (d > 60) { dog.pos.copy(want); tepeli(dog.pos); kopekSu(); }
  dog.barkT -= dt; const enemy = units.bots.find(u => u.alive && u.pos.distanceTo(dog.pos) < 22);
  if (enemy && dog.barkT <= 0) { dog.barkT = rand(4, 8); play(Math.random() < 0.5 ? 'kopek_havla_1' : 'kopek_havla_2', dog.pos.clone().add(new V3(0, 0.6, 0)), 0.9, rand(0.95, 1.08), 80); r.play('Dog_Bark', 0.15, 1, true); dog.lock = 0.8; }
  if (dog.lock > 0) { dog.lock -= dt; return; } r.play(clip, 0.25, clip === 'Dog_Walk' ? 1.3 : 1);
}
const _yakL = [];
function updateLamps(dt) {
  const dark = darkness(); const on = dark > 0.4;
  if (lampLights.length && lampLights[0].visible !== on) for (const L of lampLights) L.visible = on;
  if (!on) { for (const L of lampLights) L.intensity = 0; SEHIR.lambaRenk(on); return; } // gündüz lambalar sıralanmaz
  const C = camera.position, near = _yakL; near.length = 0; for (const l of lamps) { if (l.broken && Math.random() >= 0.6) continue; const u = l.pos.distanceToSquared(C); let i = near.length; if (i === lampLights.length) { if (u >= near[i - 1][1]) continue; near.pop(); i--; } while (i > 0 && near[i - 1][1] > u) i--; near.splice(i, 0, [l, u]); }
  lampLights.forEach((L, i) => { const it = near[i]; if (!it || !on) { L.intensity = 0; return; } const l = it[0]; l.ph += dt; const flick = l.broken ? (Math.sin(l.ph * 23) > 0.2 && Math.random() > 0.08 ? 1 : 0.05) : 1; L.position.copy(l.pos); L.intensity = 18 * flick * dark; });
  SEHIR.lambaRenk(on);
}
// gökyüzü ve ışık
const C = (h) => new THREE.Color(h);
let hemi0 = null; function updateSky() { hemi0 ||= hemi.groundColor.clone();
  const e = sunElev(), ang = (clockH - 6) / 24 * Math.PI * 2; const dir = new V3(Math.cos(ang) * 0.8, Math.sin(ang), 0.45).normalize();
  const day = clamp((e + 0.05) / 0.35, 0, 1), dusk = clamp(1 - Math.abs(e - 0.05) / 0.22, 0, 1), night = darkness();
  skyU.top.value.copy(C(0x0a1020)).lerp(C(0x2d5fa8), day); skyU.mid.value.copy(C(0x141a28)).lerp(C(0x9fc0e0), day).lerp(C(0xff8a3c), dusk * 0.85);
  skyU.bot.value.copy(C(0x0d0f14)).lerp(C(0xa9b9c6), day); skyU.sunDir.value.copy(dir); skyU.sunCol.value.copy(C(0xffd9a0)).lerp(C(0xff6a20), dusk).multiplyScalar(clamp(e * 6 + 0.3, 0, 1)); skyU.stars.value = night;
  if (haritaBilgi().gunduz) { skyU.top.value.set(0x4c8fdc); skyU.mid.value.set(0xb4d6f2); skyU.bot.value.set(0xb9cddb); }
  const p = player ? player.pos : new V3(); sky.position.copy(camera.position); const FI = buyukH && SEHIR.isik && p.z < BEK_Z ? SEHIR.isik : null; /* büyük haritalar: fotoğraf gökyüzü ve ona uyan ışık */ if ((scene.background || null) !== (FI ? FI.gok : null)) { scene.background = FI ? FI.gok : null; scene.backgroundIntensity = FI ? FI.gokGuc : 1; sky.visible = !FI; } if (sky.visible !== !FI) sky.visible = !FI; /* Çanakkale'nin kubbesini harita çizer */ if (FI) dir.copy(FI.yon);
  if (e > -0.02) { sun.position.copy(p).addScaledVector(dir, 150); sun.color.copy(C(0xfff3e0)).lerp(C(0xff9a4a), dusk); sun.intensity = 2.6 * clamp(e * 5, 0, 1) + 0.0; }
  else { const md = new V3(-dir.x, -dir.y, dir.z); sun.position.copy(p).addScaledVector(md, 150); sun.color.set(0x8fa6d8); sun.intensity = 0.35; }
  sun.target.position.copy(p); if (FI) { sun.position.copy(p).addScaledVector(dir, 150); sun.color.copy(FI.gun); sun.intensity = FI.gunG; }
  hemi.intensity = 0.4 + 0.9 * day; hemi.color.copy(C(0x6c7fa8)).lerp(C(0xffe0c0), day); if (FI) { hemi.intensity = FI.hemiG; hemi.color.copy(FI.ust); hemi.groundColor.copy(FI.alt); const tk = SEHIR.tunelKoyu?.(camera.position) || 0; if (tk > 0) { hemi.intensity *= 1 - .72 * tk; sun.intensity *= 1 - tk; } /* tünelin içi loş */ } else if (hemi0) hemi.groundColor.copy(hemi0);
  const fogC = C(0x0c0f16).lerp(C(0xb4c2cc), day).lerp(C(0xc98a5a), dusk * 0.5); if (match?.rain) fogC.lerp(C(0x5a5f66), 0.5); if (FI) fogC.copy(FI.pus);
  scene.fog.color.copy(fogC); scene.fog.far = haritaBilgi().sis * (match?.rain ? 170 : 330) * (0.62 + 0.38 * day) * settings.viewDist * (1 + Math.min(.62, (BUYUT - 1) * .14)); if (player?.state === 'air' || player?.state === 'ucak') scene.fog.far += Math.max(0, player.pos.y - 60) * (FI || haritaBilgi().gunduz ? 4.4 + 7.6 * clamp((player.pos.y - 340) / 700, 0, 1) : 0.6); const yerde = player?.state !== 'air' && player?.state !== 'ucak'; const eU = haritaBilgi().gorus || 480; if (yerde && scene.fog.far > eU) scene.fog.far = eU; camera.far = yerde ? Math.min(eU + 20, scene.fog.far + 90) : scene.fog.far + 90; camera.near = yerde ? .1 : clamp((player.pos.y - 60) / 260, .1, 1.2); /* yüksekte derinlik hassasiyeti: kıyı titremesin */ camera.updateProjectionMatrix(); scene.fog.near = match?.rain ? 20 : Math.min(190, scene.fog.far * .34); if (yerde && BUYUT > 1.6) scene.fog.near += (scene.fog.far * .86 - scene.fog.near) * Math.min(1, (BUYUT - 1.6) / 1.4); /* dürbünle bakınca uzaktaki kişiyi pus örtmez */
  if (FI) scene.fog.near = yerde ? Math.min(120, scene.fog.far * .22) : Math.min(120, scene.fog.far * .22) + clamp((player.pos.y - 200) / 900, 0, 1) * 1500; /* uçaktan deniz ve kara puslanmadan seçilir */ if (FI?.sis) { const yk = yerde ? 0 : Math.max(0, player.pos.y - 40); scene.fog.near = FI.sis[0] + yk * 1.2; scene.fog.far = FI.sis[1] + yk * 14; /* havadan yer seçilir */ if (yerde && BUYUT > 1.6) scene.fog.far *= 1 + Math.min(1, (BUYUT - 1.6) / 1.4) * 1.2; }
  baseExposure = 1.0 + 0.3 * day;
}
// yağmur
// ortam: gündüz/gece kendiliğinden değişir, bina içinde boğuklaşır; yakındaki yangınlar, paraşüt rüzgârı
let ortT = 0; function ortamSes(dt) { if ((ortT -= dt) > 0 || !SESLER.AC || !player) return; ortT = 0.25; const L = (k, ad, v, hiz, pos) => { if (!amb[k]) { if (!(v > 0.005)) return; amb[k] = loop(ad, 0, { grup: 'ortam', duz: !pos, ref: 5 }); } amb[k]?.set(pos || null, v, hiz); }, g = darkness(), ic = SESLER.icte, hv = player.state === 'air' || player.state === 'ucak', bek = GIRIS.faz === 'bekle', p = player;
  if (dunyaAd !== 'canakkale') { /* (145) Çanakkale'de sürekli çalan ortam sesi yok */ L('ruzgar', 'ruzgar', hv ? 0.3 : p.vehicle && !p.vehicle.T.hava ? 0 /* (145) araçta rüzgâr sesi yok */ : ic ? 0.06 : 0.14); L('gunduz', 'gunduz_ortam', hv ? 0 : (1 - g) * 0.24 * (ic ? 0.4 : 1)); L('gece', 'gece_ortam', hv ? 0 : g * 0.3 * (ic ? 0.4 : 1)); L('savas', 'uzak_savas', hv || bek ? 0 : 0.12); } if (match.rain) L('yagmur', 'yagmur', ic ? 0.2 : 0.42); else amb.yagmur?.set(null, 0); for (const k of ['ruzgar', 'gunduz', 'gece', 'savas', 'yagmur']) amb[k]?.boguk(ic || DAL.altta);
  L('parasut', 'parasut_ruzgar', p.state === 'air' ? (p.chute ? 0.4 : 0.7) : 0, p.chute ? 0.9 : 1.15);
  let en = null, m = 34; if (!bek) for (const a of SEHIR.atesler()) { const d = Math.hypot(a[0] - p.pos.x, a[2] - p.pos.z); if (d < m) { m = d; en = a; } } if (en) L('ates', 'ates_yanma', 0.7, 1, { x: en[0], y: en[1] + 1, z: en[2] }); else amb.ates?.set(null, 0); if (match.rain && Math.random() < 0.01) play('gok_gurultu', null, 0.7); }
let rain = null;
function rainInit() { if (rain) { rain.visible = false; return; } const n = TOUCH ? 1500 : 3500, g = new THREE.BufferGeometry(), a = new Float32Array(n * 6);
  for (let i = 0; i < n; i++) { const x = rand(-40, 40), y = rand(0, 30), z = rand(-40, 40); a.set([x, y, z, x + 0.05, y - 0.7, z], i * 6); } g.setAttribute('position', new THREE.BufferAttribute(a, 3));
  rain = new THREE.LineSegments(g, new THREE.LineBasicMaterial({ color: 0xaab4c0, transparent: true, opacity: 0.35 })); rain.visible = false; rain.frustumCulled = false; scene.add(rain); }
function updateRain(dt) {
  match.rainT -= dt; if (match.rainT <= 0) { match.rain = !match.rain; match.rainT = match.rain ? rand(50, 90) : rand(90, 160); if (match.rain) msg('Yağmur başladı', 2); }
  rain.visible = match.rain; amb.war?.set(camera.position.clone().add(new V3(120, 20, -80)), 0.16);
  if (match.rain) { rain.position.set(camera.position.x, camera.position.y - 10 + ((match.t * 22) % 0.7 * 0), camera.position.z); const pos = rain.geometry.attributes.position; for (let i = 0; i < pos.count; i += 2) { let y = pos.getY(i) - 24 * dt; if (y < 0) y += 30; pos.setY(i, y); pos.setY(i + 1, y - 0.7); } pos.needsUpdate = true; }
}

// ------------------------------------------------------------------ arayüz
let hudT = 0, baseExposure = 1.1;
const DIRS = ['K', 'KD', 'D', 'GD', 'G', 'GB', 'B', 'KB'];
const YZ = {}, yaz = (id, v, alt) => { if (YZ[id] === v) return; YZ[id] = v; (alt ? $(id).querySelector(alt) : $(id)).textContent = v; }; // yalnız değişince yaz (gereksiz arayüz çizimi olmasın)
function updateHud(force) {
  hudT -= 1 / 60; if (!force && hudT > 0) return; hudT = 0.1; if (!player) return;
  const p = player; $('hp').style.width = p.hp + '%'; $('hp').style.background = p.hp < 30 ? '#e5483b' : ''; $('tHp').style.width = p.hp + '%'; { const c = canSinif(p.downed ? 0 : p.hp), e = $('tHp'); if (e.className !== c) e.className = c; } $('arm').style.width = zirhYuzde(p) + '%'; if (!p.alive || p.downed) { p.en = 0; p.heal = null; } if (!p.heal) ENERJI.halka(null); ENERJI.bar(p);
for (const [id, v, var_] of [['gK', Math.round(p.helmet.dur), p.helmet.lvl > 0 && p.helmet.dur > 0], ['gY', zirhYuzde(p), p.armor > 0]]) { yaz(id, var_ ? v : 0, 'b'); const c = 'gr' + (var_ ? v < 35 ? ' az' : '' : ' yok'), e = $(id); if (e.className !== c) e.className = c; }
  yaz('tState', !p.alive ? 'Öldü' : p.downed ? 'YARALI' : ''); { const e = $('tNo').parentNode, d = !p.alive ? 'o' : p.downed ? 'y' : ''; if ((e.dataset.d || '') !== d) e.dataset.d = d; } yaz('bCamT', p.fpp ? '1. Şahıs' : '3. Şahıs');
  p.slots.forEach((g, i) => { yaz('a' + (i + 1), g ? `${IKZ.bekleyen(p, i)?.mag ?? p.ammo[g][0]} / ${p.ammo[g][1]}` : '—'); $('s' + (i + 1)).classList.toggle('sel', !!g && IKZ.elYuva(p) === i); }); { const m = p.meds + p.esya.bandaj + (p.esya.enerji || 0); yaz('aMed', IYIS.yenile()); yaz('aNade', p.nades); $('sNade').classList.toggle('sel', !!p.nd); { const t = p.bombaTur, b = $('sNade'); b.classList.toggle('sis', t === 'sis'); BMBS.yenile(); } $('sMed').classList.toggle('bos', !m); $('sNade').classList.toggle('bos', !p.nades); }
  const alive = MC.acik ? MC.sayi.s : units.bots.filter(b => b.alive).length + (p.alive ? 1 : 0); yaz('alive', alive); yaz('kills', state === 'spec' && GOS.izlenen ? GOS.izlenen.m.g.k | 0 : p.kills);

  scopeUi(); CANTA.guncelle(0.1);
  $('bUse').classList.toggle('ctxoff', !!p.vehicle || p.state !== 'ground' || p.downed || !KAPI.dugme(ARAC.yakin(p)));
  izGoz(() => drawMap($('mm'), AR.acik ? HALF > 40 ? 36 : 24 : ROTA.menzil(), settings.rotMap));
  HARITA.ciz();
}
let lastGap = -1;
// (121) izlerken mini harita ve pusula izlenen oyuncuyu ortalar; oyuncunun kendi yeri çizimden hemen sonra geri konur
const izP0 = new THREE.Vector3(); function izGoz(f) { const o = state === 'spec' && player && GOS.izlenen, r = o && o.rig?.root.position; if (!r) return f(); const y = player.yaw; izP0.copy(player.pos); player.pos.copy(r); player.yaw = o.m.g.r; try { f(); } finally { player.pos.copy(izP0); player.yaw = y; } }
const iliski = g => g === NET.gid || g === prof.id ? 'ben' : FR.list[g] ? 'dost' : FR.out[g] ? 'gitti' : '';
function scopeUi() { const p = player; $('xh').style.display = !p || !p.alive || ARAC.kilitli(p) || p.state === 'air' || OPTIK.s.ads ? 'none' : 'block'; }
// ateş ederken ortadaki beyaz çizgiler açılır, bırakınca 0,25 sn içinde toplanır (yalnız görüntü: isabeti değiştirmez)
let xhA = 0, xhT = 0; const xhAc = g => { xhA = Math.min(30, xhA + 11 + (GUNS[g]?.kick || 1) * 4); };
function xhGap(sp) { if (!adsOn() && player && !player.fpp) sp *= .85; /* (102) nişangâh 1. ve 3. şahısta aynı açılır */ const n = performance.now(); xhA *= Math.exp(-Math.min(.1, (n - xhT) / 1000) * 9); xhT = n; const g = Math.round(8 + clamp(sp * (EK.H / 2) / Math.tan((adsOn() ? camera.fov : 58) * Math.PI / 360), 3, 56) + xhA); if (g !== lastGap) { lastGap = g; $('xh').style.setProperty('--g', g + 'px'); } scopeUi(); }
TUS.dinle('YakinArti', () => state === 'game' && OPTIK.adim(1)); TUS.dinle('YakinEksi', () => state === 'game' && OPTIK.adim(-1));
const AKICI = CIHAZ.d === 0 ? 0 : 1, GFX_L = [AKICI, 2, 3, 4, 5]; // listedeki beş düzey: zayıf telefonda Akıcı en hafif düzeydir
function hzArt(h) { ekrHz = h; store.set('ekranHz', h); applyQuality(); if (SAYFA?.acik === 'set' && setTab === 'grafik') SAYFA.ac('set'); }
const HARITA = haritaKur({ $, nok, kutu, get NET() { return NET; }, get HALF() { return HALF; }, get HALFZ() { return HALFZ; }, player: () => player, taban: () => mapCv || (buildMapCanvas(), mapCv), ince: inceBuyuk, icerik: haritaIc, degisti: () => play('ui_tik', null, .5), dokun: (x, z) => GEMI15.haritaHedef(x, z), hat: store, toast: t => toast(t), takimIsr: () => GOS.isaretler().filter(([n]) => n !== (TAK.no(NET.gid) || 1)),
  lejant: () => AR.acik ? [['ben', 'Sen ve takımın'], ['isr', 'İşaret']] : [['ucak', 'Uçak yolu'], ['alan', 'Güvenli alan'], ['krm', 'Kırmızı bölge'], ['drp', 'Yardım sandığı'], ['tst', 'Araç'], ['isr', 'İşaret']] });
// iki haritanın ortak içeriği; aci: çizimin dönüşü (yazı ve numaralar dik kalır), b: ölçek, yazi: yer adı boyu
function haritaIc(g, tx, tz, aci, b, yazi, mm) { const mmS = Math.abs(tx(1) - tx(0)), p = player.pos, dik = (x, z, f) => { g.save(); g.translate(tx(x), tz(z)); g.rotate(-aci); f(); g.restore(); };
  g.font = `800 ${Math.round(yazi)}px "Barlow Condensed",system-ui,sans-serif`; g.textAlign = 'center'; g.textBaseline = 'middle'; g.lineWidth = yazi / 5; g.lineJoin = 'round'; if (mm || HARITA.ikon) for (const [ad, x, z, yk] of SEHIR.ETIKET) { if (yk && !mm && mmS * 200 < yazi * 5) continue; /* yk: yalnız yakınlaşınca */ if (mm && (13 * mmS < 9 || Math.hypot(x - p.x, z - p.z) > 150)) continue; dik(x, z, () => { g.strokeStyle = 'rgba(0,0,0,.75)'; g.strokeText(ad, 0, 0); g.fillStyle = '#fff6d8'; g.fillText(ad, 0, 0); }); }
  const k = mm ? 1 : b * .8, v3 = 3.5 * k; g.fillStyle = '#2f8bff'; g.strokeStyle = '#fff'; g.lineWidth = k; if (mm ? mmS > .25 : HARITA.ikon) for (const v of vehicles) { g.fillRect(tx(v.pos.x) - v3, tz(v.pos.z) - v3, v3 * 2, v3 * 2); g.strokeRect(tx(v.pos.x) - v3, tz(v.pos.z) - v3, v3 * 2, v3 * 2); }
  BLG.harita(g, tx, tz, b, mm); K56.harita(g, tx, tz, aci, b, mm); KIRMIZI.harita(g, tx, tz, b, mm); HUCUM.harita(g, tx, tz, b, mm); HAVAN.harita(g, tx, tz, b, mm); OBUS.harita(g, tx, tz, b, mm); GEMI15.harita(g, tx, tz, b, mm, aci); ROKET15.harita(g, tx, tz, b, mm); ROTA.harita(g, tx, tz, b, mm); DROPS.harita(dik, g, b, mm); GOS.haritaCiz(g, tx, tz, aci, b, mm);
  if (dog) { g.fillStyle = '#e8b23a'; g.beginPath(); g.arc(tx(dog.pos.x), tz(dog.pos.z), 3 * k, 0, 7); g.fill(); }
  if (mm || p.z < BEK_Z) dik(p.x, p.z, () => { const yon = player.yaw - aci; GOS.numara(g, TAK.acik && GOS.haritaNo || 1, GOS.izlenen ? !!GOS.izlenen.m.g.dn : player.downed, mm ? 27 : 12 * b, yon); }); DUS.harita(g, tx, tz, aci, b, mm); }
const ROTA = rotaKur({ GIRIS, player: () => player, get X() { return HALF; }, get Z() { return HALFZ; }, arena: () => AR.acik });
function drawMap(cv, range, rotate) { // mini harita: oyuncu ortada; bekleme alanında ve uçakta haritanın tamamı
  const genel = !(range > 0), g = cv.getContext('2d'), W = cv.width, s = W / 2 / (genel ? Math.max(HALF, HALFZ) * 1.16 /* yuvarlak çerçevede kenarlar da görünsün */ : range), p = genel ? { x: 0, z: 0 } : player.pos, aci = rotate && !genel ? player.yaw : 0; if (genel) range = Math.max(HALF, HALFZ); if (!mapCv) buildMapCanvas();
  g.save(); g.fillStyle = haritaBilgi().zemin || (buyukH ? '#705f4a' : haritaBilgi().gunduz ? 'rgb(52,118,150)' : '#20241f'); g.fillRect(0, 0, W, W); g.translate(W / 2, W / 2); g.rotate(aci); const tx = x => (x - p.x) * s, tz = z => (z - p.z) * s;
  g.imageSmoothingEnabled = true; if (buyukH && p.z < BEK_Z && range * 1.45 < 270) inceCiz(g, p.x, p.z, range * 1.45, s); else mapParca(g, p.x, p.z, range * 1.45, s); /* yalnız görünen parça kopyalanır */ haritaIc(g, tx, tz, aci, 1, Math.min(26, 13 * s), 1); g.restore(); if (!genel) GOS.haritaUst(g, W, rotate); }
function buildMapCanvas() { // statik harita katmanı: bir kez çizilir
  const N = buyukH && !Bellek.duzey ? 1536 : TOUCH ? 1024 : 1536, k = N / WORLD, NY = Math.round(2 * HALFZ * k), c = document.createElement('canvas'); c.width = N; c.height = NY; const g = c.getContext('2d'), X = x => (x + HALF) * k, Z = z => (z + HALFZ) * k;
  SEHIR.haritaCiz(g, X, k, N, Z, NY); if (buyukH) return void (mapCv = c);
  g.fillStyle = '#5a2a12'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a) - 1.5, Z(b) - 1.5, (c - a) * k + 3, (d - b) * k + 3); g.fillStyle = '#f0a05a'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a), Z(b), (c - a) * k, (d - b) * k);
  const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal' && !b.ray && !b.hz && !b.nm), met = boxes.filter(b => b.mat === 'metal' && !b.nm), low = boxes.filter(b => b.h <= 3 && b.mat !== 'metal' && !b.nm && !b.y0);
  g.fillStyle = '#5a2a12'; for (const b of big) g.fillRect(X(b.x0) - 1.5, Z(b.z0) - 1.5, (b.x1 - b.x0) * k + 3, (b.z1 - b.z0) * k + 3);
  g.fillStyle = '#e0874a'; for (const b of big) g.fillRect(X(b.x0), Z(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = 'rgba(255,220,170,.35)'; for (const b of big) g.fillRect(X(b.x0), Z(b.z0), (b.x1 - b.x0) * k, Math.min(2, (b.z1 - b.z0) * k));
  g.fillStyle = '#2b3036'; for (const b of met) g.fillRect(X(b.x0) - 1, Z(b.z0) - 1, (b.x1 - b.x0) * k + 2, (b.z1 - b.z0) * k + 2); g.fillStyle = '#9fb0bf'; for (const b of met) g.fillRect(X(b.x0), Z(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = '#cfc8b6'; for (const b of low) g.fillRect(X(b.x0), Z(b.z0), Math.max(1, (b.x1 - b.x0) * k), Math.max(1, (b.z1 - b.z0) * k));
  mapCv = c; }
// büyük haritada mini haritanın ve yakınlaştırılmış haritanın ayrıntısı: çevre parçası bir kez çizilip saklanır, uzaklaşınca yenilenir
let inceB = null, inceM = null;
function inceTuval(o, x, z, k, W, H) { const c = o?.c || document.createElement('canvas'); if (c.width !== W || c.height !== H) { c.width = W; c.height = H; } const g = c.getContext('2d'); g.setTransform(1, 0, 0, 1, 0, 0); SEHIR.haritaCiz(g, v => (v - x) * k + W / 2, k, W, v => (v - z) * k + H / 2, H); return { c, x, z, k, W, H, ad: dunyaAd }; }
// (137) çevre parçası tek karede değil, 16 göz hâlinde arka arkaya karelerde çizilir; bitene dek eski parça görünür (mini harita yenilenirken oyun 30–40 ms duruyordu)
let inceY = null; const IG = 4;
function inceAdim(x, z, U, K) { const N = U * 2 * K, w = N / IG; let y = inceY; if (!y || y.ad !== dunyaAd || Math.max(Math.abs(y.x - x), Math.abs(y.z - z)) > U * .6) { const c = y?.c || document.createElement('canvas'); if (c.width !== N) c.width = c.height = N; y = inceY = { c, x: Math.round(x / 20) * 20, z: Math.round(z / 20) * 20, k: K, W: N, H: N, ad: dunyaAd, n: 0 }; }
  const S_ = [5, 6, 9, 10, 1, 2, 4, 7, 8, 11, 13, 14, 0, 3, 12, 15], q = S_[y.n], a = (q % IG) * w, b = (q / IG | 0) * w, g = y.c.getContext('2d'); g.setTransform(1, 0, 0, 1, a, b); g.save(); g.beginPath(); g.rect(0, 0, w, w); g.clip(); SEHIR.haritaCiz(g, v => (v - y.x) * K + N / 2 - a, K, w, v => (v - y.z) * K + N / 2 - b, w); g.restore(); if (++y.n < IG * IG) return; const e = inceB; inceB = y; inceY = e?.c ? { c: e.c } : null; }
function inceCiz(g, x, z, r, s) { const U = 300, K = 1.5, o = inceB?.ad === dunyaAd ? inceB : null, u = o ? Math.max(Math.abs(o.x - x), Math.abs(o.z - z)) : 1e9; if (u > Math.max(20, U - r - 90)) inceAdim(x, z, U, K); const q = inceB?.ad === dunyaAd ? inceB : null; if (!q || u + r > U) mapParca(g, x, z, r, s); /* henüz çizilmeyen yer kaba haritadan */ if (!q || u - r > U) return; const b = q.W / q.k * s; g.drawImage(q.c, (q.x - x) * s - b / 2, (q.z - z) * s - b / 2, b, b); }
function mapParca(g, x, z, r, s) { const k = mapCv.width / WORLD, x0 = Math.max(-HALF, x - r), x1 = Math.min(HALF, x + r), z0 = Math.max(-HALFZ, z - r), z1 = Math.min(HALFZ, z + r); if (x1 > x0 && z1 > z0) g.drawImage(mapCv, (x0 + HALF) * k, (z0 + HALFZ) * k, (x1 - x0) * k, (z1 - z0) * k, (x0 - x) * s, (z0 - z) * s, (x1 - x0) * s, (z1 - z0) * s); }
function inceBuyuk(g, cx, cz, k, W, H) { if (!buyukH || k < mapCv.width / WORLD * 1.6) return; const q = 1.25; if (!inceM || inceM.ad !== dunyaAd || inceM.cx !== cx || inceM.cz !== cz || inceM.kk !== k || inceM.W !== Math.round(W / q)) { inceM = inceTuval(inceM, cx, cz, k / q, Math.round(W / q), Math.round(H / q)); inceM.cx = cx; inceM.cz = cz; inceM.kk = k; } g.drawImage(inceM.c, -W / 2, -H / 2, W, H); }
function toggleMap() { if (state !== 'game' && !HARITA.acik) return; HARITA.ac(); if (HARITA.acik) TUS.birak(); updateHud(true); }
const PUS = pusulaKur({ el: $('compass'), isaret() { const L = GOS.isaretler().map(([n, m]) => [m[0], m[1], GOS.RENK[n], 0]); for (const o of NET.mates.values()) if (o.m?.g?.al && !o.m.g.kop && Number.isFinite(o.m.g.x)) L.push([o.m.g.x, o.m.g.z, GOS.RENK[TAK.no(o.m.gid)] || '#fff', 1]); return L; } });
function showScr(id) { RIMK.value = id === 'hud' ? 1 : 0; if (id !== 'hud') ELD.ayar(false); for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id); document.body.classList.toggle('inLobby', id === 'lobby'); msGoster(); if (id === 'load' && JST?.acik) JST.ac(false); /* lobide açık kalan hareket çarkı maça taşınmaz */ }

// ------------------------------------------------------------------ paneller
function panel(html, cls = '') { $('pbox').dataset.k = ''; $('pbox').className = 'box ' + cls; $('pbox').innerHTML = html; $('panel').classList.add('on'); $('pbox').querySelector('.x')?.addEventListener('click', closePanel); }
function closePanel() { $('panel').classList.remove('on'); }
$('panel').addEventListener('click', e => { if (e.target === $('panel')) closePanel(); });
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
function openPause() { if (state !== 'game' && state !== 'spec') return; document.exitPointerLock?.(); openSettings(); }
// ------------------------------------------------------------------ ayarlar ekranı (sekmeli, tasarımdaki düzen)
let setTab = 'genel', gAlt = 'grafik' /* Grafikler | Ses */, installEvt = null;
addEventListener('beforeinstallprompt', e => { e.preventDefault(); installEvt = e; });
const SLD = (k, label, min, max, step, fmt = v => (+v).toFixed(2)) => `<label>${label}: <b data-o="${k}">${fmt(settings[k])}</b></label><input type="range" data-k="${k}" min="${min}" max="${max}" step="${step}" value="${settings[k]}">`;
const TGL = (k, label, note = '') => `<div class="q"><div><b>${label}</b>${note ? `<small style="display:block;opacity:.7">${note}</small>` : ''}</div><button data-b="${k}" class="${settings[k] ? 'gold' : ''}">${settings[k] ? 'AÇIK' : 'KAPALI'}</button></div>`;
const SEG = (k, label, opts) => `<label>${label}</label><div class="row seg">${opts.map(([v, n, dis]) => `<button data-s="${k}" data-v="${v}" class="${String(settings[k]) === String(v) ? 'gold' : ''}" ${dis ? 'disabled' : ''}>${n}</button>`).join('')}</div>`;
const pct = v => Math.round(v * 100) + '%';
const getP = path => path.split('.').reduce((o, k) => o[k], settings);
function setP(path, v) { const ks = path.split('.'), last = ks.pop(); ks.reduce((o, k) => o[k], settings)[last] = v; }
// tasarımdaki satır: ad, değer, − kaydırıcı +
const SROW = (path, label, max = 300) => { const v = getP(path); return `<div class="srow"><div class="sl"><span>${label}</span><b data-o2="${path}">${v}%</b></div><div class="sc"><button class="pm" data-pm="${path}" data-d="-1" aria-label="azalt">−</button><input type="range" min="1" max="${max}" step="1" value="${v}" data-p="${path}" data-max="${max}"><button class="pm" data-pm="${path}" data-d="1" aria-label="artır">+</button></div></div>`; };
const TABS = [['genel', 'Genel'], ['grafik', 'Grafikler'], ['kontrol', 'Kontroller'], ['hassasiyet', 'Hassasiyet'], ['hesap', 'Hesap']];
const SC_KEYS = ['demir', 'kirmizi', 'yan', 'x3', 'x4', 'x6', 'x8'];
function settingsHtml() {
  const ctx = settings.gtab;
  const standalone = navigator.standalone || matchMedia('(display-mode: standalone)').matches || matchMedia('(display-mode: fullscreen)').matches;
  let framed = false; try { framed = window.top !== window; } catch { framed = true; }
  const SAT = (ad, L, ek, on) => `<div class="aySt"><span>${ad}</span><div class="y2s">${L.map(([v, n]) => `<button data-${ek}="${v}" class="${on === v ? 'on' : ''}">${n}</button>`).join('')}</div></div>`;
  const app = window.SC_APP ? PENCERE.cikisHtml() : standalone ? `<p><b>Oyun şu an ana ekrandan, uygulama olarak açık.</b> Tam ekran çalışıyor.</p>`
      : `${framed ? `<div class="q" style="display:block"><b>Şu an oyun Claude sayfasının içinde açık.</b><small style="display:block;opacity:.8;margin-top:4px">Bu bağlantıyı ana ekrana eklersen Claude sayfası açılır, tam ekran oyun değil. Tam ekran uygulama için ZIP'teki <b>Web</b> klasörünü bir web adresinde (ör. ücretsiz GitHub Pages) yayınla, o adresi Safari'de aç ve aşağıdaki adımları uygula.</small></div>` : ''}
      <div class="shead">iPhone / iPad (Safari)</div><ol class="steps"><li>Oyunu <b>Safari</b>'de aç.</li><li>Alttaki <b>Paylaş</b> düğmesine dokun (kare ve yukarı ok).</li><li><b>Ana Ekrana Ekle</b> → <b>Ekle</b>.</li><li>Ana ekrandaki <b>Son Cephe</b> simgesiyle aç: adres çubuğu olmadan tam ekran açılır.</li></ol>
      <div class="shead">Android (Chrome)</div><ol class="steps"><li>Sağ üstteki <b>⋮</b> menü → <b>Ana ekrana ekle</b> / <b>Uygulamayı yükle</b>.</li></ol>
      ${installEvt ? '<div class="row"><button class="gold" id="instBtn">UYGULAMA OLARAK YÜKLE</button></div>' : ''}`;
  const body = {
    hesap: hesapHtml(),
    hassasiyet: ayPano(`<h4>Kamera Hassasiyeti</h4><div class="scol">${SROW('sx.tpp', '3. Şahıs Kamera · genel')}${SROW('sx.fpp', '1. Şahıs Kamera · genel')}${SROW('sx.tppOmuz', '3. Şahıs Omuz · ateş ederken')}${SROW('sx.fppOmuz', '1. Şahıs Omuz · ateş ederken')}</div>`) + ayPano(`
      <h4>Nişangâh ve Dürbün Hassasiyeti</h4>
      ${SC_KEYS.map(k => `<div class="scol ayr">${SROW(`sx.${k}.0`, SCOPES[k][0])}${SROW(`sx.${k}.1`, SCOPES[k][0] + ' · ateş')}</div>`).join('')}`) + ayPano(`
      <h4>Diğer</h4><div class="ayDk"><span>Dikey hassasiyet çarpanı</span><input type="range" data-k="vertMul" min="0.5" max="1.5" step="0.05" value="${settings.vertMul}" aria-label="Dikey hassasiyet çarpanı"><b data-o="vertMul">${(+settings.vertMul).toFixed(2)}</b></div>
      <div class="row"><button data-def="sx">VARSAYILANA DÖN</button>${settings.hasYedek ? '<button id="hasGeri">ÖNCEKİ HASSASİYETİME DÖN</button>' : ''}</div>`) + ayPano(`
      <h4>Jiroskop</h4><p>Telefonu oynatarak nişan alma. Her zaman açık: ayakta, çömelikken ve yürürken telefonu sağa sola çevirince kamera ve karakter birlikte döner.</p><div class="y2s">${[['kapali', 'Kapalı'], ['nisan', 'Yalnız Nişan Alırken'], ['her', 'Her Zaman Açık']].map(([v, n]) => `<button data-s="gyroMode" data-v="${v}" class="${settings.gyroMode === v ? 'on' : ''}">${n}</button>`).join('')}</div><p id="gyroInfo">${gyroInfo}</p>${performance.now() - gyroLast < 1500 ? '<p style="color:#6fdc7a">Sensör çalışıyor</p>' : settings.gyroMode === 'kapali' ? '' : '<p style="color:#ffb347">Sensörden veri gelmiyor: maçta telefonu oynat; gelmezse Safari ayarlarında Hareket ve Yön erişimini aç.</p>'}`) + ayPano(`
      <h4>Jiroskop Hassasiyeti</h4><div class="scol">${SROW('gx.tpp', '3. Şahıs · dürbünsüz', 400)}${SROW('gx.fpp', '1. Şahıs · dürbünsüz', 400)}${SC_KEYS.map(k => SROW('gx.' + k, SCOPES[k][0], 400)).join('')}</div>
      <div class="row"><button data-def="gx">VARSAYILANA DÖN</button></div>`) + ayPano(kodKutu()),
    grafik: ustSekme(gAlt) + (gAlt === 'ses' ? sesHtml(settings) : (PENCERE.html() ? ayPano(PENCERE.html(), 'esk') : '') + ayPano(SAT('Nerede', [['savas', 'Savaş'], ['lobi', 'Lobi']], 'gtab', ctx) + SAT('Kare Hızı', FPS.filter(f => f <= enFps()).map(f => [f, f + ' FPS']), 'fr', fpsSec(ctx)) + SAT('Grafik', GFX_L.filter(i => i <= duzeySinir(fpsSec(ctx))).map(i => [i, DUZEY[i].ad]), 'gl', gfxDuzey(ctx) < 2 ? AKICI : gfxDuzey(ctx)) +
      `<p>${enFps() > 60 ? '90 FPS\'te HD\'ye, 120 FPS\'te Dengeli\'ye kadar grafik seçilir; daha yükseği için FPS\'i düşür. ' : ''}Seçtiğin FPS ve grafik kendiliğinden değişmez; telefon çok zorlanırsa yalnız çözünürlük kısa süre azalır. Doku boyu bir sonraki maçta değişir.</p>`) +
      ayPano(`<div class="ayDk"><span>Parlaklık</span><button class="pm" data-par="-1" aria-label="parlaklığı azalt">−</button><input type="range" data-k="bright" min="${PARLAK * .6}" max="${PARLAK * 1.8}" step="${PARLAK * .05}" value="${settings.bright}" aria-label="Parlaklık"><button class="pm" data-par="1" aria-label="parlaklığı artır">+</button><b data-o="bright">%${Math.round(settings.bright / PARLAK * 100)}</b></div><p>Savaş ekranı karanlık geliyorsa yükselt. Lobi ve maç birlikte değişir; %100 oyunun kendi görünümüdür.</p>`) +
      ayPano(`<div class="stils">${Object.entries(STIL).map(([k, [n, f]]) => `<button data-stil="${k}" class="stil ${settings.stil === k ? 'sel' : ''}"><img src="img/stil.jpg" alt="" style="filter:${f}"><span>${n}</span></button>`).join('')}</div>${bellekHtml(settings)}`)),
    yonetim: ayPano(YON.html(), 'esk'),
    genel: genelHtml(settings) + ayPano(app, 'esk'),
  }[setTab];
  return body;
}

function hesapHtml() {
  if (!window.SC_VPS) return ayPano(`<h4>Hesap</h4><p>${window.claude ? 'Claude hesabınla oynuyorsun: oyuncu ID\'n, arkadaş listen ve bütün ayarların Claude hesabına bağlı; başka cihazda da geri gelir.' : 'Çevrimdışı mod.'}</p><p>Rütbe, istatistik ve görev ilerlemen bu tarayıcıda saklanır. Kullanıcı adı ve şifreyle kayıt, oyun kendi sunucundan (uygulama veya site) açıldığında çalışır.</p>`);
  const A = window.SC_ACCT || {}, ok = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M9 5l7 7-7 7" fill="none" stroke="currentColor" stroke-width="2.4"/></svg>'; return ayPano(`<h4>Hesap</h4><div class="hsK"><div><small>Kullanıcı adı</small><b>${esc(A.ad || '')}</b></div><div data-kopya="${prof.id}" role="button" aria-label="ID'yi kopyala"><small>Oyuncu ID</small><b>${prof.id}${KOPYA}</b></div><button class="kir" id="hsCikis">ÇIKIŞ YAP</button></div>
    <p>Rütben, UC bakiyen, istatistiklerin, envanterin, arkadaşların ve ayarların sunucuda saklanır. Uygulamayı silsen ya da telefon değiştirsen de kullanıcı adın veya ID'nle giriş yapınca geri gelir.</p>`) +
    ayPano(`<details class="hsD"><summary>Şifreyi değiştir${ok}</summary><div class="srch"><input id="hsEski" type="password" placeholder="Şu anki şifre" autocomplete="current-password" maxlength="72"><input id="hsYeni" type="password" placeholder="Yeni şifre (en az 6)" autocomplete="new-password" maxlength="72"><button class="gold" id="hsSifreB">DEĞİŞTİR</button></div><p id="hsMsg">Değiştirince diğer cihazlardaki oturumların kapanır.</p></details>`) +
    ayPano(`<details class="hsD"><summary>Kurtarma kodu${A.kurtarma ? ' · oluşturuldu' : ''}${ok}</summary><p>Şifreni unutursan hesabına yalnız bu kodla girebilirsin. Kod bir kez gösterilir; yenisini oluşturunca eskisi geçersiz olur.</p><div class="srch"><input id="hsKs" type="password" placeholder="Şifren" autocomplete="current-password" maxlength="72"><button class="gold" id="hsKodB">KOD OLUŞTUR</button></div><p id="hsKod"></p></details>`) +
    ayPano('<h4>Oyun Dili</h4><div class="ayDl"><div class="y2s"><button class="on">Türkçe</button></div><p>Oyun şu an yalnız Türkçe. Başka dil eklenmedi.</p></div>');
}
const KOPYA = '<svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"><rect x="8.5" y="8.5" width="11" height="11" rx="2"/><path d="M15.5 5.5v-1a1 1 0 0 0-1-1h-10a1 1 0 0 0-1 1v10a1 1 0 0 0 1 1h1"/></svg>';
function kopyala(t, yz = 'ID kopyalandı') { const yedek = () => { const a = document.createElement('textarea'); a.value = t; a.style.cssText = 'position:fixed;opacity:0'; document.body.append(a); a.select(); let ok = false; try { ok = document.execCommand('copy'); } catch {} a.remove(); toast(ok ? yz : 'Kopyalanamadı: ' + t); }; if (navigator.clipboard?.writeText) navigator.clipboard.writeText(t).then(() => toast(yz), yedek); else yedek(); }
document.addEventListener('click', e => { const b = e.target.closest?.('[data-kopya]'); if (b) { e.stopPropagation(); kopyala(b.dataset.kopya); } });
function onayla(baslik, evet, is) { const d = document.createElement('div'); d.className = 'onay'; d.innerHTML = '<div role="dialog" aria-modal="true"><p></p><span class="mut"></span><div class="row"><button class="o0">İptal</button><button class="gold o1"></button></div></div>'; d.querySelector('p').textContent = baslik; d.querySelector('.o1').textContent = evet; const kapat = () => d.remove(), y = t => { d.querySelector('span').textContent = t; }; d.querySelector('.o0').onclick = kapat; d.onclick = e => { if (e.target === d) kapat(); }; d.querySelector('.o1').onclick = async () => { for (const b of d.querySelectorAll('button')) b.disabled = true; try { await is(y); kapat(); } catch (e) { y(e?.msj || 'İşlem yapılamadı'); for (const b of d.querySelectorAll('button')) b.disabled = false; } }; document.body.append(d); }
// çıkış: maçtan ve ses kanalından ayrıl → sunucudaki oturumu kapat → cihazdaki anahtarı ve hesap kopyasını sil → giriş ekranı
async function cikisYap(y) { y('Çıkış yapılıyor…'); clearTimeout(psT); await window.SC_NET.psave(hesapVeri()).catch(() => {}); try { await window.SC_HS.cikis(); } catch { throw { msj: 'Sunucuya ulaşılamadı. Oturumunu güvenle kapatmak için internet bağlantısı gerekiyor.' }; } SES.kapa(); location.replace(location.pathname + location.search); await new Promise(() => {}); }
function bindHesap(rerender) { const H = window.SC_HS; if (!H) return; const yaz = (id, t) => { const e = $(id); if (e) e.textContent = t; };
  if ($('hsCikis')) $('hsCikis').onclick = () => onayla('Hesabınızdan çıkış yapmak istediğinize emin misiniz?', 'Çıkış Yap', cikisYap);
  if ($('hsSifreB')) $('hsSifreB').onclick = () => { const a = $('hsEski').value, b = $('hsYeni').value; if (!a) return yaz('hsMsg', 'Şu anki şifreni yaz'); if (b.length < 6) return yaz('hsMsg', 'Yeni şifre en az 6 karakter olmalı'); yaz('hsMsg', 'Değiştiriliyor…'); H.sifre(a, b).then(() => { yaz('hsMsg', 'Şifren değişti. Diğer cihazlardaki oturumlar kapandı.'); $('hsEski').value = $('hsYeni').value = ''; }, e => yaz('hsMsg', e.msj || 'Bağlantı hatası')); };
  if ($('hsKodB')) $('hsKodB').onclick = () => { const a = $('hsKs').value; if (!a) return yaz('hsKod', 'Şifreni yaz'); H.kod(a).then(r => { $('hsKs').value = ''; if (window.SC_ACCT) window.SC_ACCT.kurtarma = true; $('hsKod').innerHTML = `Kodun: <b class="kod">${esc(r.kod)}</b><br>Ekran görüntüsü al ya da bir yere yaz.`; }, e => yaz('hsKod', e.msj || 'Bağlantı hatası')); };
}
function bindSettings(b, rerender) {
  for (const t of b.querySelectorAll('[data-alt]')) t.onclick = () => { gAlt = t.dataset.alt; rerender(); const g = $('ayGov'); if (g) g.scrollTop = 0; };
  if (setTab === 'grafik' && gAlt === 'ses') sesBagla(b, settings, () => { saveSet(); applySettings(); });
  if (setTab === 'hesap') bindHesap(rerender); if (setTab === 'yonetim') YON.bagla(b); PENCERE.bagla(b, rerender);
  for (const i of b.querySelectorAll('[data-k]')) i.oninput = () => { const k = i.dataset.k; settings[k] = +i.value; rerenderLabel(k); saveSet(); applySettings(); };
  const setPct = (path, v, max) => { v = clamp(Math.round(v), 1, max); setP(path, v); const o = b.querySelector(`[data-o2="${path}"]`); if (o) o.textContent = v + '%'; const r = b.querySelector(`[data-p="${path}"]`); if (r) r.value = v; saveSet(); };
  for (const i of b.querySelectorAll('[data-p]')) i.oninput = () => setPct(i.dataset.p, +i.value, +i.dataset.max);
  for (const t of b.querySelectorAll('[data-pm]')) t.onclick = () => { const path = t.dataset.pm, r = b.querySelector(`[data-p="${path}"]`); setPct(path, getP(path) + +t.dataset.d, +r.dataset.max); };
  for (const t of b.querySelectorAll('[data-def]')) t.onclick = () => { const k = t.dataset.def; hasYedekle(); settings[k] = JSON.parse(JSON.stringify(k === 'sx' ? SENS_DEF : GYRO_DEF)); if (k === 'sx') settings.joyTur = 'serbest'; /* (118) türün seçimi kalktı */ saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-b]')) t.onclick = () => { const k = t.dataset.b; settings[k] = !settings[k]; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-s]')) t.onclick = async () => { const k = t.dataset.s; const v = t.dataset.v; settings[k] = isNaN(+v) ? v : +v; if (k === 'gyroMode' && v !== 'kapali') await enableGyro(true); saveSet(); applySettings(); if (k === 'sesKal') SESLER.kalite(); rerender(); };
  const ctxK = (a, b2) => settings.gtab === 'lobi' ? a : b2;
  for (const t of b.querySelectorAll('[data-gtab]')) t.onclick = () => { settings.gtab = t.dataset.gtab; saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-gl]')) t.onclick = () => { settings[ctxK('gfxL', 'gfxS')] = +t.dataset.gl; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-par]')) t.onclick = () => { settings.bright = parlakTemiz(settings.bright + t.dataset.par * PARLAK * .05); saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-stil]')) t.onclick = () => { settings.stil = t.dataset.stil; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-fr]')) t.onclick = () => { const f = +t.dataset.fr; settings[ctxK('fpsL', 'fpsS')] = f; settings[ctxK('fpsLO', 'fpsSO')] = f === enFps(); if (settings.gtab !== 'lobi') settings.fpsElle = true; saveSet(); applySettings(); rerender(); };
  genelBagla(b);
  $('hasGeri')?.addEventListener('click', () => { const y = hassasOku(settings.hasYedek); hasYedekle(); if (y) Object.assign(settings, y); saveSet(); applySettings(); toast('Önceki hassasiyetin geri geldi'); rerender(); });
  kodBagla(b, { kopyala, toast, oku: () => hassasKodu(settings), yukle: kod => { const y = hassasOku(kod); if (!y) return toast(/SCB1\./i.test(kod) ? 'Bu bir buton kodu: buton düzenleme panelinden yükle' : 'Kod geçersiz ya da eksik kopyalanmış'); onayla('Hassasiyetin bu kodla değişsin mi?', 'Yükle', async () => { hasYedekle(); Object.assign(settings, y); applySettings(); saveSet(); toast('Kod yüklendi. Eski ayarın yedekte'); rerender(); }); } });
  $('instBtn')?.addEventListener('click', async () => { try { installEvt.prompt(); await installEvt.userChoice; } catch {} installEvt = null; rerender(); });
}
function rerenderLabel(k) { const o = $('ayGov')?.querySelector(`[data-o="${k}"]`); if (!o) return; const v = settings[k];
  o.textContent = k === 'bright' ? '%' + Math.round(v / PARLAK * 100) : ['viewDist', 'vol', 'sfxVol', 'ambVol', 'adimVol', 'aracVol', 'muzikVol', 'uiVol', 'mikDuzey', 'sesDuzey', 'btnScale', 'btnAlpha', 'joySize', 'joyOlu', 'fareHiz'].includes(k) ? pct(v) : k === 'kosHas' ? '%' + Math.round(v) : k === 'fovT' || k === 'fovF' ? Math.round(v) + '°' : (+v).toFixed(2); }
function openSettings() { SAYFA.ac('set'); }
$('indirBtn').onclick = () => { play('ui_tik', null, .5); DEPO.ac(); }; surukle($('indirBtn'), { kap: $('lobby'), oku: () => store.get('indirYer', null), yaz: y => store.set('indirYer', y) });
const DEPO = depoKur({ BOYUT, DIGER, toast: t => toast(t), onayla, store, kucuk: h => panel(h, 'pkK'), kapat: () => closePanel(), ilerle(D) { const b = $('indirBtn'); if (!D.var_ && !D.uyg) return; b.style.display = ''; const t = D.hepsi(), in_ = D.iniyor(); b.classList.toggle('eks', !t && D.durum.t > 0); b.classList.toggle('iniyor', in_); if (in_) { const o = D.yuzde(); b.style.setProperty('--o', o.toFixed(3)); b.children[1].textContent = '%' + Math.floor(o * 100); } else b.children[1].textContent = 'İNDİR'; },
  degisti(D) { if (VEK.size) { const n = VEK.size, k = benimKar(prof.char), kv = VEK.has(k); vekilSil(); if (n !== VEK.size && state === 'lobby') { if (kv && !VEK.has(k)) setLobbyChar(); if (prof.eq?.kopek && !ASSETS.Kopek && !DEPO.yok('Kopek')) loadSet(['Kopek'], '', () => {}).then(lobiKopek, () => {}); if (MC.yuklu) onYukle(settings.harita).catch(() => {}); } } const v = D.desenVar(); if (v === DS.paketVar()) return; DS.paketVar(v); if (lobby?.rig) DS.rigUygula(lobby.rig); if (player?.rig) DS.rigUygula(player.rig); } });
const SURUM = surumKur({ lobide: () => state === 'lobby', macta: () => state === 'game' || state === 'spec', kaydet: () => window.SC_NET?.psave(hesapVeri()) }); // yeni sürüm yalnız lobide sorulur (surum.js)
const PENCERE = pencereKur({ uygula: () => applyQuality(), macta: () => state === 'game' || state === 'spec', onayla });
function applySettings() { document.body.classList.toggle('gozsuz', settings.gozB === false); document.body.classList.toggle('dikizsiz', settings.dikiz === false); if (settings.dikiz === false && player?.lean) { leanTo(player.lean); egKapa(); }
  applyQuality(); TUS.yenile();
  SESLER.duzey(); SOH.duzey();
  renderer.toneMappingExposure = pozlama(baseExposure * settings.bright);
  document.documentElement.style.setProperty('--bs', settings.btnScale); document.documentElement.style.setProperty('--ba', settings.btnAlpha); document.documentElement.style.setProperty('--js', settings.joySize);
  for (const r of [player?.rig, lobby?.rig]) if (r?.helmetMesh) r.helmetMesh.visible = r.kaskVar && !settings.hideHelmet;
}
// ------------------------------------------------------------------ HUD düzenleyici (tek düzen; her buton ayrı taşınır, boyutlanır, saydamlaşır, gizlenir)
const ED_N = { joy: 'Joystick', bFire: 'Ateş', bFire2: 'Sol ateş', bAim: 'Nişan', bDur: 'Dürbün (Ambar)', zmK: 'Yakınlaştırma', bReload: 'Şarjör', bJump: 'Zıpla', bCrouch: 'Eğil', bProne: 'Yat', bLeanL: 'Sola eğil', bLeanR: 'Sağa eğil', bKnife: 'Bıçak', bKos: 'Hızlı koş', bJest: 'Hareketler', bUse: 'Bin / İn', bCam: 'Kamera', bGoz: 'Göz (etrafa bak)', bElD: 'El dürbünü', bBag: 'Çanta', bSpk: 'Hoparlör', bMic: 'Mikrofon', sMed: 'İlk yardım', sNade: 'Bomba', s1: '1. silah', s2: '2. silah', s3: 'Tabanca', yazB: 'Mesaj', mm: 'Mini harita', pauseBtn: 'Ayarlar', bBil: 'Bildir', aGor: 'Araç görünümü', pick: 'Yerdeki eşyalar', bAct: 'Kaldır (arkadaş)', bChute: 'Atla / Paraşüt', compass: 'Pusula' };
/* araç düğmeleri sabittir: düzenleyicide yer almaz, kayıtlı eski yerleri yok sayılır */ const ED_GOR = new Set(['pick', 'bAct', 'bChute']), /* görünürlüğünü oyun belirler */ ED_IDS = Object.keys(ED_N), ED_KAL = new Set(['joy', 'mm', 's1', 's2', 's3', 'pauseBtn', 'bBil', 'pick', 'bAct', 'bChute']); // bunlar gizlenemez
for (const id of ED_IDS) { const el = $(id); el.dataset.ed = id; el.dataset.def = el.getAttribute('style') || ''; }
// yer, en yakın kenardan piksel olarak saklanır: başka ekranda da parmağa aynı uzaklıkta kalır
const kenar = (v, L) => v < L * 0.36 ? ['b', v] : v > L * 0.64 ? ['s', L - v] : ['o', v - L / 2], kenarAc = ([k, d], L) => clamp(k === 'b' ? d : k === 's' ? L - d : L / 2 + d, 14, L - 14);
function applyHud(L) {
  for (const id of ED_IDS) { const el = $(id), c = L?.[id], gr = ED_GOR.has(id) ? el.style.display : ''; el.setAttribute('style', el.dataset.def); if (gr) el.style.display = gr; el.classList.toggle('gizli', !!c?.g); if (!c) continue;
  Object.assign(el.style, { left: kenarAc(c.x, EK.W) + 'px', top: kenarAc(c.y, EK.H) + 'px', right: 'auto', bottom: 'auto', transform: `translate(-50%,-50%) scale(${c.s})`, opacity: c.a }); } BLG.yer(); dispatchEvent(new Event('sc-hud')); /* Bildir butonu Ayarlar'ın yanına oturur (bildir.js) */ }
if (settings.hudEski) { const o = {}; for (const id of ED_IDS) { const c = settings.hudEski[id]; if (c) o[id] = { x: kenar(c.x * EK.W, EK.W), y: kenar(c.y * EK.H, EK.H), s: c.s, a: c.a }; } settings.hudP = Object.keys(o).length ? o : null; delete settings.hudEski; store.set('ayarlar', settings); } // eski düzeni taşı
if (settings.hudP?.pick && settings.yakY !== 49) { delete settings.hudP.pick; if (!Object.keys(settings.hudP).length) settings.hudP = null; } if (settings.yakY !== 49) { settings.yakY = 49; store.set('ayarlar', settings); } // "Yakında" listesinin şekli değişti: eski yeri bir kez sıfırlanır
// (118) buton yedeği. hudSon: en son kaydedilen düzen · hudOnc: ondan önceki · hudSf: oyuncu bilerek sıfırladı. Düzen bilerek sıfırlanmadan kaybolursa (güncelleme, hesap eşlemesi) yedekten kendiliğinden yüklenir
const kopyaL = L => JSON.parse(JSON.stringify(L)), doluL = L => !!L && typeof L === 'object' && Object.keys(L).length > 0, ayniL = (a, b) => JSON.stringify(a || null) === JSON.stringify(b || null);
function hudYaz(L) { if (doluL(settings.hudP) && !ayniL(settings.hudP, L)) settings.hudOnc = kopyaL(settings.hudP); settings.hudP = doluL(L) ? kopyaL(L) : null; if (settings.hudP) settings.hudSon = kopyaL(settings.hudP); settings.hudSf = !settings.hudP; }
const yedekAl = () => [settings.hudP, settings.hudSon, settings.hudOnc, settings.hudYedek && Object.fromEntries(Object.entries(settings.hudYedek).filter(([k]) => ED_IDS.includes(k)))].find(L => doluL(L) && !ayniL(L, edWork)) || null; // paneldeki düzenden farklı en yeni kayıt
function hudKurtar() { if (doluL(settings.hudP)) { if (!doluL(settings.hudSon)) settings.hudSon = kopyaL(settings.hudP); } else if (!settings.hudSf && doluL(settings.hudSon)) { settings.hudP = kopyaL(settings.hudSon); return true; } return false; }
const hasYedekle = () => { settings.hasYedek = hassasKodu(settings); };
if (hudKurtar()) store.set('ayarlar', settings);
let edWork = null, edSel = null, edDrag = null, edGeri = null;
const edKayit = id => { if (edWork[id]) return edWork[id]; const r = kutu($(id)); return edWork[id] = { x: kenar(r.left + r.width / 2, EK.W), y: kenar(r.top + r.height / 2, EK.H), s: 1, a: settings.btnAlpha }; };
function edTasi(id, x, y) { const c = edKayit(id); c.x = kenar(clamp(x, 16, EK.W - 16), EK.W); c.y = kenar(clamp(y, 16, EK.H - 16), EK.H); }
function edCiz() { if (doluL(edWork) && edOnce) { edOnce = null; edSfYaz(); } applyHud(edWork); for (const x of ED_IDS) $(x).classList.toggle('sel', x === edSel); const c = edSel && edWork[edSel]; $('edAlt').classList.toggle('on', !!edSel); $('edName').textContent = edSel ? ED_N[edSel] : 'Bir butona dokun';
  if (edSel) { const s = c?.s ?? 1, a = c?.a ?? settings.btnAlpha; $('edSize').value = s; $('edAlpha').value = a; $('edSizeV').textContent = pct(s); $('edAlphaV').textContent = pct(a); $('edGiz').textContent = c?.g ? 'GÖSTER' : 'GİZLE'; $('edGiz').disabled = ED_KAL.has(edSel); $('edYed').disabled = !yedekAl(); } else $('edKodG').hidden = true; }
function openEditor() { edGeri = SAYFA.acik; SAYFA.kapat(); closePanel(); editing = true; document.body.classList.add('editing'); if (!TOUCH) document.body.classList.add('touch'); document.exitPointerLock?.(); edSel = null; $('hudEd').style.cssText = ''; edWork = JSON.parse(JSON.stringify(settings.hudP || {})); edOnce = null; edCiz(); edSfYaz(); }
function closeEditor() { editing = false; edDrag = null; document.body.classList.remove('editing', 'edArac'); $('edArac').textContent = 'ARAÇ DÜZENİ'; if (!TOUCH) document.body.classList.remove('touch'); for (const x of ED_IDS) $(x).classList.remove('sel'); applyHud(settings.hudP); if (edGeri) SAYFA.ac(edGeri); }
$('edSave').onclick = () => { const bitir = () => { hudYaz(edWork); saveSet(); closeEditor(); toast(settings.hudP ? 'Buton düzeni kaydedildi ve yedeklendi' : 'Butonlar sıfırlandı. Eski düzenin yedekte'); }; if (doluL(edWork) || !doluL(settings.hudP)) return bitir(); const v = settings.hudP; onayla('Butonların yeri sıfırlansın mı? İptal edersen eski düzenin geri gelir.', 'Sıfırla', async () => bitir()); document.querySelector('.onay:last-of-type .o0')?.addEventListener('click', () => { if (editing) { edWork = kopyaL(v); edCiz(); edSfYaz(); } }); };
let edOnce = null; const edSfYaz = () => { $('edReset').textContent = edOnce && !doluL(edWork) ? 'GERİ AL' : 'SIFIRLA'; }; // sıfırladıktan sonra aynı düğme eski düzeni geri getirir
$('edArac').onclick = () => { const a = document.body.classList.toggle('edArac'); edSel = null; $('edArac').textContent = a ? 'YAYA DÜZENİ' : 'ARAÇ DÜZENİ'; edCiz(); };
$('edReset').onclick = () => { if (edOnce && !doluL(edWork)) { edWork = edOnce; edOnce = null; edSel = null; edCiz(); edSfYaz(); return toast('Eski düzenin geri geldi'); } edOnce = doluL(edWork) ? edWork : doluL(settings.hudSon) ? kopyaL(settings.hudSon) : null; edWork = {}; edSel = null; edCiz(); edSfYaz(); $('edName').textContent = 'Varsayılan düzen'; };
// (118) yedek ve paylaşım kodu panelin içinde; KAYDET'e basılana kadar hiçbiri kalıcı değildir
const edKoy = (L, y) => { edWork = kopyaL(L); edOnce = null; edCiz(); edSfYaz(); toast(y); };
$('edYed').onclick = () => { const L = yedekAl(); if (L) edKoy(L, 'Yedekteki düzen geldi. Kalması için KAYDET'); };
$('edKop').onclick = () => kopyala(butonKodu(edWork), 'Kod kopyalandı');
$('edKodB').onclick = () => { const g = $('edKodG'); g.hidden = !g.hidden; $('edKodI').value = ''; };
$('edKodT').onclick = () => { const v = $('edKodI').value.trim(), y = v && butonOku(v, ED_KAL); if (!y) return toast(!v ? 'Önce kodu yapıştır' : /SCH1\./i.test(v) ? 'Bu bir hassasiyet kodu: Hassasiyet bölümüne yapıştır' : 'Kod geçersiz ya da eksik kopyalanmış'); $('edKodI').blur(); $('edKodG').hidden = true; edKoy(y, 'Kod yüklendi. Kalması için KAYDET'); };
const edDeger = (k, v) => { if (!edSel) return; const c = edKayit(edSel); c[k] = Math.round(clamp(v, k === 's' ? 0.5 : 0.15, k === 's' ? 2 : 1) * 100) / 100; edCiz(); };
$('edSize').oninput = e => edDeger('s', +e.target.value); $('edAlpha').oninput = e => edDeger('a', +e.target.value);
$('edGiz').onclick = () => { if (!edSel || ED_KAL.has(edSel)) return; const c = edKayit(edSel); c.g = c.g ? 0 : 1; edCiz(); };
for (const b of document.querySelectorAll('[data-kd]')) b.onclick = e => { e.preventDefault(); const [k, d] = b.dataset.kd.split(','); edDeger(k, (edWork[edSel]?.[k] ?? (k === 's' ? 1 : settings.btnAlpha)) + d * 0.05); };
{ let d = null; const P = $('hudEd'); $('edTut').addEventListener('pointerdown', e => { const n = nok(e), r = kutu(P); d = { id: e.pointerId, x: n.x - r.left, y: n.y - r.top }; }); addEventListener('pointermove', e => { if (!d || e.pointerId !== d.id) return; const n = nok(e), r = kutu(P); P.style.cssText = `left:${clamp(n.x - d.x, 0, EK.W - r.width)}px;top:${clamp(n.y - d.y, 0, EK.H - r.height)}px;transform:none`; }); for (const ev of ['pointerup', 'pointercancel']) addEventListener(ev, () => d = null); }
const edIn = e => editing && !e.target.closest?.('#hudEd,.onay');
addEventListener('pointerdown', e => { if (!edIn(e)) return; e.preventDefault(); e.stopPropagation(); const el = e.target.closest('[data-ed]'); edSel = el ? el.dataset.ed : null; if (el) { const c = edKayit(edSel), n = nok(e); edDrag = { id: edSel, pid: e.pointerId, x0: n.x, y0: n.y, dx: n.x - kenarAc(c.x, EK.W), dy: n.y - kenarAc(c.y, EK.H) }; } edCiz(); }, { capture: true });
addEventListener('pointermove', e => { if (!editing || !edDrag || e.pointerId !== edDrag.pid) return; const n = nok(e); if (!edDrag.git && Math.hypot(n.x - edDrag.x0, n.y - edDrag.y0) < 5) return; edDrag.git = 1; edTasi(edDrag.id, n.x - edDrag.dx, n.y - edDrag.dy); edCiz(); e.preventDefault(); }, { capture: true });
for (const ev of ['pointerup', 'pointercancel']) addEventListener(ev, e => { if (edDrag && e.pointerId === edDrag.pid) edDrag = null; }, { capture: true });
for (const ev of ['touchstart', 'touchend', 'click', 'mousedown']) addEventListener(ev, e => { if (edIn(e)) { e.stopPropagation(); if (ev !== 'touchend') e.preventDefault(); } }, { capture: true, passive: false });
addEventListener('resize', () => setTimeout(() => editing ? edCiz() : applyHud(settings.hudP), 60));
// ------------------------------------------------------------------ MS göstergesi: oyun sunucusuna gidip gelme süresi (net-vps.js saniyede bir ölçer). Ölçüm yoksa sayı uydurulmaz.
function msGoster() { const P = window.SC_PING, e = $('msG'), d = P && P.bagli && P.ms != null && performance.now() - P.t < 4500 ? Math.max(1, Math.round(P.ms)) : null;
  e.classList.toggle('on', state !== 'load' && state !== 'loading'); yaz('msT', d == null ? 'bağlantı yok' : d + ' ms'); const c = 'ms p ' + (d == null ? 'yok' : d <= 40 ? 'm1' : d <= 80 ? 'm2' : d <= 120 ? 'm3' : d <= 180 ? 'm4' : 'm5'); if (YZ.msC !== c) { YZ.msC = c; e.classList.remove('yok', 'm1', 'm2', 'm3', 'm4', 'm5'); e.classList.add(c.slice(5)); } }
setInterval(msGoster, 1000); msGoster();
// ------------------------------------------------------------------ jiroskop (eksen hesabı: jiroskop.js). iOS'ta izin bir dokunuşla istenir.
let gyroRet = false, gyroOk = false, gyroInfo = 'Jiroskop kapalı.', gyroLast = 0, gyroAcik = false; const JIRO = new Jiroskop();
async function enableGyro(elle) {
  try {
    if (typeof DeviceMotionEvent !== 'undefined' && typeof DeviceMotionEvent.requestPermission === 'function') { if (!elle && (gyroRet || izinAcik())) return; const r = await izinIste('hareket', () => DeviceMotionEvent.requestPermission()); if (r !== 'granted') throw new Error('izin verilmedi'); }
    if (typeof DeviceMotionEvent === 'undefined') throw new Error('desteklenmiyor');
    if (!gyroOk) addEventListener('devicemotion', onMotion); gyroOk = true;
    gyroInfo = 'Jiroskop hazır. Telefonu yukarı kaldırınca bakış yukarı, sağa çevirince sağa gider.';
  } catch (e) { if (e.vaz) gyroRet = true; gyroInfo = e.vaz ? 'Jiroskop izni verilmedi. Açmak için jiroskop ayarını yeniden seç.' : 'Jiroskop açılamadı (' + e.message + '). ' + (window.SC_VPS ? 'Telefonunun ayarlarından hareket sensörü iznini açıp oyunu yeniden başlat.' : 'Claude görüntüleyicisi hareket sensörüne izin vermez; oyunu kendi adresinden açınca çalışır.'); }
}
for (const ev of ['touchend', 'click']) addEventListener(ev, () => { if (settings.gyroMode !== 'kapali' && !gyroOk && (state === 'lobby' || state === 'game' || state === 'loading') && !izinAcik()) enableGyro(); }, { passive: true, capture: true });
function ekranAci() { if (EK.don) return 90; let a = typeof screen.orientation?.angle === 'number' ? screen.orientation.angle : (+window.orientation || 0); return (a % 360 + 360) % 360; }
function onMotion(e) {
  const rr = e.rotationRate; if (!rr || rr.alpha == null && rr.beta == null) return; gyroLast = performance.now(); const p = player;
  const on = state === 'game' && p && !p.vehicle && !editing && !SAYFA.acik && (settings.gyroMode === 'her' || (settings.gyroMode === 'nisan' && (adsOn() || ELD.acik || p.state === 'air' /* (130) havada dalış ve süzülme de jiroskopla */)));
  if (on && !gyroAcik) JIRO.sifirla(); gyroAcik = on; const dt = JIRO.sure(e.timeStamp || gyroLast, e.interval);
  const gr = e.accelerationIncludingGravity, o = JIRO.adim(rr, gr, EK.don ? 90 : Jiroskop.ekran(ekranAci(), gr, innerWidth > innerHeight, TOUCH && /iPhone|iPod|Android.*Mobile/.test(navigator.userAgent), /iPhone|iPod/.test(navigator.userAgent)), dt); if (!on) return;
  const nis = OPTIK.s.ads, k = (settings.gx[ELD.acik ? 'x8' : nis ? p.scope : p.fpp ? 'fpp' : 'tpp'] || 100) / 100 * Math.PI / 180 * dt * (nis && DEGISKEN[p.scope] ? Math.sqrt(SCOPES[p.scope][1] / OPTIK.zoom()) : 1); // 6x/8x kısılınca jiroskop da orantılı hızlanır
  p.yaw += o.yaw * k * (settings.gyroInvX ? -1 : 1); p.pitch = clamp(p.pitch + o.pitch * k * (settings.gyroInvY ? -1 : 1), -1.2, 1.0);
}
// ekran yenileme hızını ölç (FPS seçenekleri yalnız desteklenenler)
// en az 60 Hz kabul edilir; gerçek değer oyun döngüsünde sürekli ölçülür (duzey.js HzOlcer)

// ------------------------------------------------------------------ tam ekran sayfalar (sayfalar.js)
const RUTBE = rutbeKur({ prof, esc: t => esc(t), foto: () => foto(), toast: t => toast(t), gid: () => NET.gid, net: () => window.SC_VPS && window.SC_NET, az: () => gfxDuzey('lobi') < 2, ses: () => ({ ctx: SESLER.AC, cikis: SESLER.ana }), lobide: () => state === 'lobby', bak: () => macBak(), profil: g => SAYFA.baska(g), degisti() { store.set('profil', prof); refreshProfile(); benDs(); sqPres(); } }); window.SC_RK = m => RUTBE.mesaj(m); // rütbe, sezon, sıralama, çerçeve (rutbe.js)
// maç yükleme ekranında takım: çerçeveli resim, rütbe
const AJANS = ajansKur({ degisti: () => LBA?.ciz(), esc: t => esc(t), toast: t => toast(t), onayla, net: () => window.SC_VPS && window.SC_NET, gid: () => NET.gid, yuz: (g, n, c) => RUTBE.yuz(g, n, g === NET.gid ? KD.cerGor(prof) : c), profil: g => SAYFA.baska(g), kapat: () => SAYFA.kapat(), lobide: () => state === 'lobby', rozet: n => { const e = document.querySelector('#ajBtn .ajRz'); if (e) e.textContent = n ? Math.min(99, n) : ''; },
  async takimHazir() { if (!NET.sq) { await joinSquad(makeCode(), NET.gid); await new Promise(r => setTimeout(r, 250)); } if (sqMembers().length >= 4) throw { message: 'Takım dolu (4 kişi)' }; } }); window.SC_AJ = m => AJANS.mesaj(m); // ajanslar (ajans.js)
const SANS = sansKur({ lobi: $('lobby'), prof, esc: t => esc(t), toast: t => toast(t), net: () => window.SC_VPS && window.SC_NET, esya: () => YON.esya(), ozel: () => ozelMi(), geldi: () => esyaGeldi(), ses: (k, v) => play(k, null, v), lobide: () => state === 'lobby', az: () => gfxDuzey('lobi') < 2, ucAc: () => SAYFA.ac('uc'), sahne: () => RPS.SA }); // şans sandığı (sans.js)
const UCS = ucKur({ lobi: $('lobby'), prof, esc: t => esc(t), toast: t => toast(t), net: () => window.SC_VPS && window.SC_NET, ac: () => SAYFA.ac('uc'), lobide: () => state === 'lobby', esya: () => YON.esya(), geldi: () => esyaGeldi(), SANS, rp: () => { if (!RPS.acilir()) return false; SAYFA.ac('rp'); return true; }, etk: () => { SAYFA.ac('etk'); return true; }, magaza: () => { SAYFA.ac('sans'); return true; } }); // sağ üst köşe ve UC paketleri (uc.js)
const RPS = rpKur({ lobi: $('lobby'), prof, esc: t => esc(t), toast: t => toast(t), net: () => window.SC_VPS && window.SC_NET, geldi: () => { esyaGeldi(); JST.lobi(); }, SANS, ses: (k, v) => play(k, null, v), foto: () => foto(), az: () => gfxDuzey('lobi') < 2, jest: () => JST.ac(), jestTazele: () => JST.lobi(), git: (k, f) => { SAYFA.kapat(); if (k === 'inv') { f?.(SAYFA.S); SAYFA.ac('inv'); } else if (k) SAYFA.ac(k); else f?.(); },
  sahne: { EK, renderer, prof, Rig, ASSETS, loadSet, normalized, CLIPS: () => CLIPS, karModel: (ch, f) => karModel(ch, f, false), kokSil, kutuYap, tut: (r, dt) => holdWeapon(r, 0, dt), ortam: () => scene.environment, zaman: dt => { DS.ZAMAN.value = (DS.ZAMAN.value + dt) % 3600; }, az: () => gfxDuzey('lobi') < 2, arac: ad => ARAC.model(ad), kar: () => benimKar(prof.char) ? prof.char : 'Can', dans: r => { r.play('Idle', 0); r.play(DANS_AD, 0); } } }); // Royale Pass sayfası (rpui.js, rpsahne.js)
const ETKS = etkKur({ prof, toast: t => toast(t), net: () => window.SC_VPS && window.SC_NET, geldi: () => esyaGeldi(), SANS, ses: (k, v) => play(k, null, v), az: () => gfxDuzey('lobi') < 2, git: (k, e) => { SAYFA.kapat(); if (k === 'inv') Object.assign(SAYFA.S, { sekme: 'arac', kat: 'arac', gs: 'sedan', gr: e.slice(2), sec: null, des: null, bit: false, ara: '', filtre: 'hepsi' }); SAYFA.ac(k); } }); // etkinlik: Kızıl GT yarış yolu (etkinlik.js)
const SALON = salonKur({ scene, camera, renderer, EK, canvas, ASSETS, loadSet, normalized, get ARAC() { return ARAC; }, lobby: () => lobby, lobbyCam: () => lobbyCam(), yok: n => DEPO.yok(n), birak: L => { const k = lobiKor(), M = L.filter(n => !k.has(n)); if (M.length) birakModel(M); }, az: () => gfxDuzey('lobi') < 2 }); // profil salonu (profilsalon.js)
const SAYFA = sayfalarKur({ salon: () => SALON, depo: DEPO, store, settings, saveSet: () => saveSet(), sesler: SESLER, haritalar: HARITALAR, xpGer: l => xpFor(l), onayla: (...a) => onayla(...a), ulke: () => ulkem(), async bayrakSec(k) { const h = window.SC_VPS && window.SC_NET; if (!h?.bayrak) throw { msj: 'Bayrak değiştirmek için sunucuya bağlı olmalısın' }; const r = await h.bayrak(k); if (window.SC_ACCT) SC_ACCT.ul = r?.ul || k; kendiAd(); pubNow(); sqPres(); LBA?.ciz(); }, klan: () => AJANS.D.d?.a, esyaL: () => YON.esya(), istek: () => incoming().length, okunmamis: () => Object.entries(SOS?.dm || {}).reduce((t, [g, d]) => t + (FR.list[g] ? d.yeni || 0 : 0), 0), mesajAc: () => SOS.ac('msj', Object.keys(SOS.dm || {}).find(g => FR.list[g] && SOS.dm[g].yeni)), engelle: g => SOS.engelle(g), arkadaslar: () => Object.entries(FR.list).map(([g, f]) => { const v = known(g); return { g, n: v?.n || f.n || 'Oyuncu', cr: v?.cr || '', ul: v?.ul || '', on: NET.pres.has(g) }; }).sort((a, b) => b.on - a.on || a.n.localeCompare(b.n, 'tr')), RUTBE, AJANS, SANS, UCS, RPS, ETKS, sosyal: t => SOS.ac(t), SILAH, prof, esc, canvas, foto: () => foto(),
  gorunum(v) { if (!lobby) return; lobiIsik(v && SAYFA?.acik === 'prof'); lobby.hv = { ...VLOBI, ...(v ? { cx: v.cx, ust: v.ust, alt: v.alt, z: v.z, odak: v.odak } : {}) }; { const pr = !!v && SAYFA?.acik === 'prof'; if (pr || lobby.profdu) lobby.v = { ...lobby.v, ...Object.fromEntries(Object.entries(lobby.hv).filter(e => Number.isFinite(e[1]))) }; lobby.profdu = pr; /* profile girip çıkarken görüntü yakınlaşıp uzaklaşmaz */ if (!v) { lobby.v = { ...VLOBI }; lobbyCam(); } /* sayfa kapanınca kamera o an yerine oturur; kaymaz */ } lobby.rotH = v?.rot ?? 0; lobby.kopekG = SAYFA?.S.kat === 'aksesuar' && SAYFA?.acik === 'inv'; if (!v) { lobby.eqO = null; lobby.idle = 0; } },
  giy(eq) { if (!lobby) return; lobby.eqO = eq || null; lobby.rig?.giy(eq || prof.eq); if (!eq) { try { sqPres(); } catch {} } },
  silahTak(id) { lobiSilah(lobby?.rig, id, true); }, ozel: () => ozelMi(), desenGoster(ad, id) { const r = lobby?.rig; if (!r) return; let d = DS.kodla(prof, ozelMi()).split(''); const i = ad === 'Bicak' ? 11 : ad === 'eldiven' ? 12 : DS.dsYer(ad); if (lobby.bTur) d[10] = DS.BICAK[lobby.bTur].k; if (id !== undefined && i >= 0) d[i] = (i === 12 ? DS.ELDIVEN : DS.DESEN)[id]?.k || '-'; r.ds = d.join(''); DS.rigUygula(r); }, kaydet() { saveProf(); refreshProfile(); try { sqPres(); } catch {} },
  bicakGoster(t) { const r = lobby?.rig; if (!r) return; const on = t !== null; lobby.bTur = t || null; if (!on && !r.bicakLobi) return; r.bicakLobi = on; r.holstered = on; r.bicakT = on ? 1e9 : 0; if (on && !ASSETS.Bicak) loadSet(['Bicak'], 'oyun', () => {}).catch(() => {}), oneAl('Bicak'); this.desenGoster(); },
  // envanter önizlemesi: seçilen desenin ölüm kutusu (kendi hareketiyle) ve bomba sekmelerinde bombanın büyütülmüş modeli
  async kutuGoster(id, bmb) { const l = lobby; if (!l) return; const no = l.kutNo = (l.kutNo || 0) + 1; l.kutu?.g.removeFromParent(); l.kutu?.birak?.(); l.kutu = null; l.bmbM?.removeFromParent(); l.bmbM = null; if (id) { const k = l.kutu = kutuYap(id); k.g.scale.setScalar(.6); k.g.position.set(.74, 0, .3); k.g.rotation.y = -.25; l.stage.add(k.g); } if (bmb?.length) { const sis = bmb[0] === 'Sis', bc = bmb[0] === 'Bicak', gm = bc ? 'Bicak' : 'ElBombasi'; if (!sis && !ASSETS[gm]) try { const y = loadSet([gm], 'oyun', () => {}); oneAl(gm); await y; } catch { return; } if (l !== lobby || l.kutNo !== no) return; const m = bc ? DS.bicakUygula(bicakModel(bmb[2] || 'komando', normalized), bmb[2] || 'komando', bmb[1] || '') : sis ? sisModel() : normalized('ElBombasi'), w = l.bmbM = new THREE.Group(); if (bc) m.rotation.x = -Math.PI / 2; else DS.bombaUygula(m, '-'.repeat(sis ? 22 : 21) + (DS.DESEN[bmb[1]]?.k || '-'), sis); const b = new THREE.Box3().setFromObject(m); m.position.sub(b.getCenter(new V3())); w.add(m); w.scale.setScalar(bc ? 2.7 : 3.9); w.position.set(-.55, 1.25, .3); l.stage.add(w); } },
  aracGoster(ad) { ARAC.vitrin(lobby, ad); if (ad) oneAl(...ARAC_YUK(ad)); }, karakterDegis() { setLobbyChar(); if (DEPO.yok(prof.char)) toast('Bu karakter telefonunda yok. Lobideki indirme simgesinden Karakterler paketini indir.'); }, cevir(d) { if (lobby) { lobby.rotH = null; lobby.rot += d; } },
  yakin(d) { if (lobby) { if (!d) { lobby.hv.z = 1; lobby.hv.odak = 0.5; lobby.rotH = 0; } else this.yakinK(d > 0 ? 1.3 : 1 / 1.3); } }, yakinK(f) { if (lobby) lobby.hv.z = clamp(lobby.hv.z * f, 0.8, 3.6); },
  adKaydet(v, sessiz) { v = String(v ?? '').trim() ? cleanName(v) : ''; if (v.length < 2) { if (!sessiz) toast('Ad en az 2 karakter olmalı'); return false; } if (v !== prof.name || !prof.adT) { prof.name = v; prof.adT = Date.now(); saveProf(); refreshProfile(); kendiAd(); try { pubNow(); sqPres(); } catch {} } if (!sessiz) toast('Ad kaydedildi: ' + v); return true; },
  get kopyaIkon() { return KOPYA; },
  kayitYeri: () => window.SC_ACCT ? 'Bütün değerler oynadığın maçlardan gelir ve sunucudaki hesabında saklanır.' : 'Bütün değerler oynadığın maçlardan gelir. Hesap açmadığın için şu an yalnız bu cihazda saklanıyor (Ayarlar › Hesap).',
  silahGuc: id => { const g = GUNS[id]; if (!g) return ''; return `<div class="guc">${[['Hasar', g.dmg, 80], ['Atış hızı', g.rate ? 1 / g.rate : 0, 13], ['Menzil', g.range, 700], ['Şarjör', g.mag, 60]].map(([a, v, c]) => `<span>${a}<i><u style="width:${Math.max(4, Math.min(100, v / c * 100)).toFixed(0)}%"></u></i></span>`).join('')}</div>`; },
  silahBilgi: id => GUNS[id] ? `Hasar ${GUNS[id].dmg}${GUNS[id].sacma ? ' × ' + GUNS[id].sacma : ''} · Şarjör ${GUNS[id].mag} · Menzil ${GUNS[id].range} m` : id === 'Bicak' ? 'Yakın dövüş · her maçta yanında' : 'Her maçta 2 adet',
  ayar: { get TABS() { return YON.bakar() ? [...TABS, ['yonetim', 'Yönetim']] : TABS; }, sekme: () => setTab, sec: k => { if (k === 'kontrol') return openEditor(), true; /* (118) Kontroller doğrudan buton düzenleme ekranıdır */ setTab = k; }, html: settingsHtml, bagla: bindSettings },
  macta: () => state === 'game' || state === 'spec', birak() { onayla('Maçtan ayrılmak istediğine emin misin?', 'MAÇTAN AYRIL', () => { if (state === 'spec') toLobby(); else if (state === 'game' && EGT.acik) toLobby(); else if (state === 'game') { SONUC.secti = true; player.alive = false; endMatch(false); } }); },
  kapandi(k) { if (k === 'inv' || k === 'char') { lobiSilah(lobby?.rig, prof.weapon); } benDs(); if (SOS.acik) SOS.gorunumYenile(); },
  async profilAl(g) { const N = window.SC_VPS && window.SC_NET; if (!N) throw { message: 'Oyuncu profili sunucuya bağlıyken açılır' }; const p = await N.rk({ is: 'profil', gid: g }); return { ...p, name: cleanName(p.name), id: GID_RE.test(p.id) ? p.id : '', foto: /^img\/[\w\/.-]+$/.test(p.foto || '') ? fotoTemiz(p.foto) : 'img/avatar.jpg', char: karTemiz(p.char), weapon: UZUN.includes(p.weapon) ? p.weapon : 'M416', weapon2: UZUN.includes(p.weapon2) ? p.weapon2 : '', eq: coz(kodla(p.eq)), cr: KD.cerCoz(p.cr) ? p.cr : '', history: Array.isArray(p.history) ? p.history : [] }; },
  baskaGoster(p) { if (lobby && (lobby.kim || null) !== (p || null)) { lobby.kim = p || null; setLobbyChar(); } }, lobide: () => state === 'lobby', toast: t => toast(t),
  iliski: g => FR.list[g] ? 'ark' : FR.out[g] ? 'gid' : incoming().some(v => v.gid === g) ? 'gel' : '', arkadasIste: g => SOS.iste(g), davet: g => SOS.davet(g), takimda: g => NET.sqPeers.some(m => m.gid === g), mesaj: g => SOS.ac('msj', g) });
window.SC_SL = m => SAYFA.slMesaj(m); for (const b of document.querySelectorAll('.menu button[data-p]')) b.onclick = () => SAYFA.ac(b.dataset.p);
$('sirBtn').onclick = () => SAYFA.ac('kad', 'sira'); $('profBtn').onclick = () => SAYFA.ac('prof'); $('gearBtn').onclick = openSettings;
$('frKart').onclick = e => { openFriends(); if (e.target.closest('#addFr') && incoming().length) SOS?.ac('ist'); }; // kutunun her yeri arkadaş sayfasını, çan bekleyen istekleri açar
let liderHr = ''; const gosterHr = () => { let L = null; try { L = !isLeader() && NET.sqPeers.find(m => m.gid === NET.sq.leader); } catch {} /* ilk çağrıda ağ bölümü henüz kurulmamıştır */ return L ? L.hr : secHarita(); }; // takımda liderin seçimi geçerlidir; üyenin kartında da o görünür ve modelleri önceden iner
const haritaUi = () => { const h = gosterHr(), B = HARITALAR[h]; if (h !== liderHr) { if (h !== secHarita() && MC.yuklu) onYukle(h).catch(() => {}); liderHr = h; } $('mapName').textContent = B.ad; const i = $('mapCard').querySelector('img'); if (i.getAttribute('src') !== B.img) i.src = B.img; }; haritaUi();
const HRS = haritaSayfasi({ toast: t => toast(t), HARITALAR, MODLAR: () => MODLAR, prof, cevrim: () => MC.cevrim, sec: () => gosterHr(), lider: () => !NET.sq || isLeader(), mod: () => macModu(), bak: () => macBak(), rk: m => RUTBE.modu(m), rkCek: () => RUTBE.tazele(), bakSec(v) { if (NET.sq && !isLeader()) return toast('Bakışı takım lideri seçer.'); settings.fp = v ? 1 : 0; saveSet(); slotsUi(); try { sqPres(); } catch {} play('ui_tik', null, .5); }, kisi: () => NET.sq ? sqMembers().length : 1, oto: () => otoAcik(), play, sira: () => SAYFA.ac('kad', 'sira'),
  harita(k) { settings.harita = k; saveSet(); haritaUi(); slotsUi(); try { sqPres(); } catch {} play('ui_tik', null, .5); onYukle(settings.harita).catch(() => {}); }, modSec: k => modSec(k),
  doldur() { if (!isLeader()) return toast('Otomatik takımı takım lideri seçer.'); settings.doldur = !settings.doldur; saveSet(); slotsUi(); try { sqPres(); } catch {} play('ui_tik', null, .5); } });
$('mapCard').onclick = () => { closePanel(); SOS?.kapat(); HRS.ac(); };
// maç türü: Tekli / İkili / Manga ve "eksikleri tamamla"
const MODLAR = { tekli: ['Tekli', 1, 'Tek başına 51 rakibe karşı'], ikili: ['İkili', 2, 'İki kişilik 26 takım'], manga: ['4’lü', 4, 'Dört kişilik 13 takım'] };
// takımda liderin seçtiği tür ve otomatik takım geçerlidir; üyenin kartında da o görünür
const lidUye = () => { try { return isLeader() ? null : NET.sqPeers.find(m => m.gid === NET.sq.leader); } catch { return null; } }, otoAcik = () => { const L = lidUye(); return L?.md ? !!L.ot : !!settings.doldur; };
const macModu = () => { const n = NET.sq ? sqMembers().length : 1, s = (lidUye()?.md || settings.mod).replace(/1$/, ''); return n > (MODLAR[s]?.[1] || 4) ? (n > 2 ? 'manga' : 'ikili') : MODLAR[s] ? s : 'manga'; };
const macBak = () => { const L = lidUye(); return L?.md ? /1$/.test(L.md) : !!settings.fp; }; // 1. şahıs mı: takımda liderin seçimi geçerlidir
const modSec = k => { const ld = !NET.sq || isLeader(), n = NET.sq ? sqMembers().length : 1; if (!ld) return toast('Maç türünü takım lideri seçer.'); if (MODLAR[k][1] < n) return toast(`Takımın ${n} kişi: ${MODLAR[k][0]} seçilemez.`); settings.mod = k; saveSet(); slotsUi(); try { sqPres(); } catch {} play('ui_tik', null, .5); };
let pakTm = null; // paketi denetlenmiş harita
$('odaBtn').onclick = () => ODA.ac();
$('startBtn').onclick = (auto) => { initAudio(); if (state !== 'lobby') return; if (auto !== true && ODA?.var_) return ODA.ac(); /* odadayken maç oda ekranından başlar */
  if (HARITALAR[gosterHr()].yerel && NET.sq && sqMembers().length > 1) return toast('Eğitim alanı tek kişilik · girmek için takımdan ayrıl ya da başka harita seç');
  if (NET.sq && !isLeader() && auto !== true) { NET.hazir = !NET.hazir; sqPres(); slotsUi(); LBA?.ciz(); play(NET.hazir ? 'ui_onay' : 'ui_tik', null, .6); toast(NET.hazir ? 'Hazırsın · maçı takım lideri başlatır' : 'Hazır değilsin'); return; }
  if (NET.sq && auto !== true) { const bek = NET.sqPeers.filter(m => !m.hd); if (bek.length && performance.now() - (NET.hazirT || -1e9) > 5000) { NET.hazirT = performance.now(); toast(`${bek.map(m => m.n).join(', ')} hazır değil · yine de başlatmak için tekrar dokun`); return; } NET.hazirT = null; MC.zorla = bek.length > 0 || performance.now() - (MC.zorT || -1e9) < 8000; /* lider onayladı: sunucu aynı soruyu yeniden sormasın */ }
  if (DEPO.var_ && auto !== true && pakTm !== secHarita()) { const h = secHarita(), git = () => { pakTm = h; NET.hazirT = performance.now(); /* hazır uyarısı zaten geçildi, yeniden sorma */ $('startBtn').onclick(); }; DEPO.haritaHazir(h, git).then(ok => { if (ok) git(); }); return; }
  if (NET.sq && auto !== true && !MC.cevrim) { const uy = sqMembers(); haritaSec(settings.harita); NET.goBekle = { hr: secHarita(), t: Date.now(), ...(worldBuilt || SEHIR.INIS ? inisYeri() : KENAR[Math.random() * KENAR.length | 0]), s: Math.random() * 1e9 | 0, nb: 24 - uy.length * 2, k: [NET.gid, ...uy.map(m => m.gid).filter(g => g !== NET.gid).sort()] }; NET.spawn = NET.goBekle; NET.seenGo = NET.spawn.t; sqPres({ go: NET.spawn }); }
  macaGir(); };
function macaGir(gec) { const h = MC.sey?.hr || (MC.donT ? MC.don()?.hr : MC.B?.hr || gosterHr()); if (h && gec !== 1 && !DEPO.hazir(haritaTemiz(h))) { DEPO.haritaHazir(haritaTemiz(h), macaGir).then(ok => { if (ok) macaGir(1); }); return; } /* haritası telefonda olmayan oyuncu maça girmez: önce indirir */ startMatch().catch(e => { console.error(e); yukHata(e, macaGir, () => location.reload()); }); }
function benDs() { if (state === 'lobby' && lobby?.rig && !lobby.kim) { lobby.rig.ds = DS.kodla(prof, ozelMi()); DS.benimKur(lobby.rig.ds); DS.rigUygula(lobby.rig); } }
function refreshProfile() { try { LBA?.ciz(); LB2?.ciz(); } catch { /* kurulurken */ } document.body.classList.toggle('rkAz', gfxDuzey('lobi') < 2); /* düşük grafikte çerçeve hareketleri kapalı */ $('pName').textContent = prof.name; $('pLv').textContent = prof.level || 1; $('pId').textContent = 'ID ' + prof.id; $('pXp').style.width = KD.ilerleme(prof.kp || 0, KD.kno(prof))[0] * 100 + '%'; /* rütbe içindeki ilerleme */ { const k = $('pImg').parentNode, c = KD.cerGor(prof), a = c + KD.sezonNo() + foto(); if (k.dataset.a !== a) { k.dataset.a = a; if (k.id === 'profBtn') { const s = document.createElement('span'); s.className = 'avK'; s.id = 'pAv'; $('pImg').replaceWith(s); s.append(Object.assign(new Image(), { id: 'pImg', alt: '' })); s.dataset.a = a; } const s = $('pAv'); s.className = 'avK ' + KD.avSinif(c); s.querySelectorAll('.cerK').forEach(e => e.remove()); s.insertAdjacentHTML('beforeend', KD.cerceve(c, true)); $('pImg').src = foto(); } let r = $('pKd'); if (!r) { r = document.createElement('i'); r.id = 'pKd'; $('profBtn').append(r); } const n = KD.kno(prof); if (r.dataset.k !== String(n)) { r.dataset.k = n; r.title = KD.kademeAd(n); r.innerHTML = KD.rozet(n, 32) + `<small>${KD.kademeAd(n)}</small>`; } } }
// harita henüz kurulmadıysa kullanılan, önceden seçilmiş boş iniş noktaları
const KENAR = [[-420,630,2.9],[191,-910,0.13],[353,384,-2.11],[425,-537,-0.35],[-425,259,2.32],[-424,-346,1.25],[424,46,-1.71],[-262,-907,0.29],[-422,-742,0.16],[-408,789,2.78],[-414,-596,0.43],[415,546,-2.49],[65,910,-3.36],[421,-160,-1.2],[-419,-140,0.9],[-423,480,2.52],[419,-689,-0.73],[-422,46,1.64]].map(([x, z, y]) => ({ x: clamp(x, 14 - HALF, HALF - 14), z: clamp(z, 14 - HALFZ, HALFZ - 14), y })); // sınırın içinde: takım arkadaşına giden nokta kırpılınca şehirler farklılaşıyordu
const foto = () => /^img\/[\w\/.-]+$/.test(prof.foto || '') ? prof.foto : 'img/avatar.jpg';

// ------------------------------------------------------------------ lobi sahnesi
// Lobi.PNG arka planı (karakter ve arayüz çıkarılmış) + üstünde gerçek zamanlı 3B asker ve köpek
// görünüm: cx = karakterin yatay yeri, ust/alt = baş ve ayakların ekran yüksekliğindeki yeri, z = yakınlık, odak = yakınlaşınca ortaya gelen yükseklik (boy oranı)
// takım dizilişi (kullanıcının görselindeki gibi): kendin önde solda, 2. ve 4. kişi arkada, 3. kişi ortada. [yatay yer (ekran yüksekliği oranı), kameraya uzaklık katı]
const DIZILIS = [[[0, 1]], [[-.17, 1], [.17, 1.29]], [[-.26, 1], [0, 1.6], [.26, 1.29]], [[-.37, 1], [-.12, 1.6], [.125, 1.29], [.365, 1.6]]];
const dizN = () => clamp(sahneL().length + 1, 1, 4), dizX = i => { const n = dizN(), o = olcu(); if (n === 1) return (o.sol + 679 * o.k) / o.W; const a = o.rpSag / o.W, b = o.kartSol / o.W; return (a + b) / 2 + DIZILIS[n - 1][i][0] * Math.max(.6, Math.min(1.08, EK.W / EK.H / 2, ((b - a) / 2 - .064) * EK.W / EK.H / .37)) * EK.H / EK.W; }; // (152) kişiler soldaki kartlar ile harita kartı arasına dizilir
const VDIZ = { get ust() { return EK.H < 340 ? .215 : EK.H < 400 ? .2 : .185; } /* başın üstünde çevrim içi yazısına yer; karakter geride durur */, get alt() { return EK.H < 340 ? .775 : EK.H < 400 ? .795 : .805; } }; // kişilerin birbirine göre yeri bu ölçüyle kurulur
// lobinin kamera açısı yalnız sahnedeki kişi sayısına bağlıdır: tek kişi ortada ve büyük; 2–4 kişide herkes geride durup ekrana sığar. Sayfa açıp kapatmak karakterleri kaydırmaz.
const VLOBI = { get cx() { return dizX(0); }, get ust() { if (dizN() > 1) return VDIZ.ust; const o = olcu(), t = .89 - Math.min(.767, 786 * o.k / o.H); return KD.unvanVar(KD.kno(prof)) ? Math.max(t, o.unvanBas / o.H + .035) : t; } /* ünvan kartı başın üstüne sığar */, get alt() { return dizN() === 1 ? .89 : VDIZ.alt; }, z: 1, odak: .5 };
// i. kişinin (0: kendin) sahnedeki yeri: [x, z, yön]; ekrandaki yeri DIZILIS'ten, uzaklığı kameradan hesaplanır
function dizYer(i) { const n = dizN(), k = Math.min(i, n - 1), t = Math.tan(Math.PI / 12), D = (lobby?.h || 1.8) / (2 * t * (VDIZ.alt - VDIZ.ust)), en = 2 * t * EK.W / EK.H, r = DIZILIS[n - 1][k][1], kx = -(dizX(0) - .5) * en * D, x = kx + (dizX(k) - .5) * en * D * r, z = D * (1 - r); return [x, z, Math.atan2(kx - x, D - z) * .55, r > 1.45]; }
function dizil() { if (!lobby) return; const [, , y] = dizYer(0); lobby.on = dizN() > 1 ? y : 0; for (const o of lobby.mates?.values() || []) if (!FG?.S.E.has(o.gid)) { const [x, z, ry, ar] = dizYer(o.yer + 1); o.arka = ar; o.root.position.set(x, 0, z); o.root.rotation.y = ry; } if (lobby.dog) { const c = dizN() > 1; lobby.dog.root.position.set(c ? -.85 : .92, 0, c ? -1.3 : -.35); lobby.dog.root.rotation.y = c ? .5 : -.45; } }
function lobbyCam() { if (SALON.kam()) return; const v = lobby?.v || VLOBI, W = EK.W, H = EK.H, h = lobby?.h || 1.8, t = Math.tan(Math.PI / 12), oran = (v.alt - v.ust) * v.z, D = h / (2 * t * oran), yf = v.odak * h;
  const pf = (v.alt - (v.alt - v.ust) * v.odak) * (1 - clamp(v.z - 1, 0, 1)) + 0.5 * clamp(v.z - 1, 0, 1); camera.fov = 30; camera.aspect = W / H; camera.updateProjectionMatrix();
  camera.position.set(-(v.cx - 0.5) * 2 * D * t * camera.aspect, yf - (0.5 - pf) * 2 * D * t, D); camera.rotation.set(0, 0, 0); camera.updateMatrixWorld(); }
function lobiIsik(salon) { const L = lobby?.isik; if (!L || lobby.salon === !!salon) return; lobby.salon = !!salon; const s = lobby.salon; L.rim.color.set(s ? 0xfff6ea : 0xbcd6ff); L.rim.intensity = s ? 1.25 : 2.4; L.key.color.set(s ? 0xffe2b8 : 0xfff0dc); L.key.intensity = s ? 3.6 : 3.5; L.fill.color.set(0xd8e6ff); L.fill.intensity = s ? .8 : .9; hemi.color.set(s ? 0xdcebff : 0xc9dcf5); hemi.groundColor.set(s ? 0x7d756c : 0x5b5140); hemi.intensity = s ? .9 : 1.45; /* salon: ışıkların yerini profilsalon.js koyar */ }
function buildLobby() {
  gfxCtx = 'lobi'; const g = new THREE.Group(); scene.add(g); sky.visible = false; scene.background = null; scene.backgroundIntensity = 1; /* büyük haritanın gökyüzü maçtan kalırsa lobi resmini örter */ scene.fog.near = 500; scene.fog.far = 3000;
  const shadowG = new THREE.Mesh(new THREE.PlaneGeometry(30, 30), new THREE.ShadowMaterial({ opacity: 0.5 })); shadowG.rotation.x = -Math.PI / 2; shadowG.receiveShadow = true; g.add(shadowG);
  // ışık arka plan resmiyle aynı: güneş sağ arkadan (gölge sola geriye düşer), arkadan gökyüzünün soğuk kenar ışığı
  const key = new THREE.DirectionalLight(0xfff0dc, 3.5); key.position.set(5.6, 5.2, 6.9); key.castShadow = true; const lobGolge = TOUCH ? Math.min(1024, DUZEY[gfxDuzey('lobi')].golge) : 2048; key.shadow.mapSize.set(lobGolge, lobGolge); Object.assign(key.shadow.camera, { left: -4.6, right: 4.6, top: 4, bottom: -4, near: 1, far: 24 }); key.shadow.bias = -0.0005; key.shadow.normalBias = .012;
  const rim = new THREE.DirectionalLight(0xbcd6ff, 2.4); rim.position.set(-3.5, 4, -7); const fill = new THREE.DirectionalLight(0xd8e6ff, .9); fill.position.set(-6, 2.5, 6);
  g.add(rim, rim.target, key, key.target, fill, fill.target); key.target.position.set(1, 0.6, -1.2); rim.target.position.set(1, 0.9, -1); fill.target.position.set(1, .9, -1);
  lobby = { isik: { rim, key, fill }, group: g, t: 0, rot: 0, drag: null, idle: 0, stage: new THREE.Group(), smokeT: 0, h: 1.8 }; g.add(lobby.stage);
  lobiKopek(); lobby.v = { ...VLOBI }; lobby.hv = { ...VLOBI };
  setLobbyChar(); lobbyMates(); JST?.lobi?.();
  hemi.intensity = 1.45; hemi.color.set(0xc9dcf5); hemi.groundColor.set(0x5b5140); sun.intensity = 0; sun.castShadow = false;
  baseExposure = 1.15; renderer.toneMappingExposure = pozlama(baseExposure * settings.bright);
  applyQuality(); lobbyCam();
  const down = (x) => { lobby.drag = x; lobby.dragSum = 0; lobby.idle = 0; }, move = (x) => { if (lobby?.drag != null) { lobby.rot += (x - lobby.drag) * 0.012; lobby.dragSum += Math.abs(x - lobby.drag); lobby.drag = x; } }, up = () => { if (lobby && lobby.drag != null && lobby.dragSum < 6 && !(lobby.emoteT > 0) && !JST.firavun(lobby) && !JST.mumya(lobby, 1)) { const pool = lobby.rig.clips.Emote_Yes ? ['Reload_Rifle', 'Emote_Yes', 'Fire_Rifle', 'Lobby_FoldArms', 'Emote_Dance'] : ['Reload_Rifle', 'Idle', 'Fire_Rifle']; const e = pool[Math.random() * pool.length | 0];
    lobby.rig.play(e, 0.25, 1, !/Idle|FoldArms|Dance/.test(e)); lobby.emoteT = e === 'Fire_Rifle' ? 1.2 : e === 'Emote_Dance' ? 4 : e === 'Lobby_FoldArms' ? 3.5 : 2.6; } if (lobby) lobby.drag = null; };
  canvas.onpointerdown = e => { if (state === 'lobby' && !editing && !SAYFA.acik) down(nok(e).x); }; // false dönerse tarayıcı fare tıklamasını iptal eder
  if (!buildLobby.bound) { buildLobby.bound = true; addEventListener('pointermove', e => state === 'lobby' && !SAYFA.acik && move(nok(e).x)); addEventListener('pointerup', up); }
}
// lobideki silah: model henüz inmediyse önce M416 görünür, inince seçilen silah gelir
function lobiKopek() { if (!lobby || lobby.dog || !ASSETS.Kopek) return; const d = new Rig('Kopek', clipsFrom('Kopek')); lobby.group.add(d.root); d.play('Dog_Sit'); lobby.dog = d; kopekLod(d, 1); dizil(); }
// karakter modeli henüz inmediyse asker modeliyle başlar, inince değişir
function karModel(ch, inince, lobide = true) { ch = ch === 'Doktor' ? 'Elif' : karTemiz(ch); if (ASSETS[ch]) return ch; if (lobide && state === 'lobby') Bellek.secilen = ch; loadSet([ch], 'karakter', () => {}).then(() => { if (!lobide || state === 'lobby') inince?.(); }).catch(() => {}); return 'Can'; }
function lobiSilah(r, ad, anim) { if (!r) return; if (ASSETS[ad]) { r.attachWeapon(ad, anim); return; } if (!r.T?.ad) r.attachWeapon('M416'); loadSet([ad], 'silah', () => {}).then(() => { if (r.root.parent) r.attachWeapon(ad, false); }).catch(() => {}); }
function setLobbyChar() {
  if (!lobby) return; if (lobby.rig) lobby.stage.remove(lobby.rig.root);
  const b = lobby.kim, r = new Rig(karModel(b ? b.char : benimKar(prof.char), setLobbyChar), clipsFrom('Erkek')); r.ds = b ? DS.kodla(b, true) : DS.kodla(prof, ozelMi()); lobiSilah(r, b ? b.weapon : prof.weapon); r.attachHelmet(); r.carry = 'lobi'; r.giy(b ? b.eq : prof.eq); r.play('Idle'); lobby.stage.add(r.root); lobby.rig = r;
  lobby.h = r.root.userData.size?.y || 1.8; if (state === 'lobby') lobbyCam();
}
function updateLobby(dt) { EMJ.guncelle(dt); { const r = lobby?.rig; KEL.lobi(r && r.root.parent && r.root.visible && !r.holstered && !lobby.hid && kelebekMi(r.ds, r.T?.ad) ? r.root : null, dt); } if (lobby?.kutu) lobby.kutu.kare(performance.now() / 1000); if (lobby?.bmbM) lobby.bmbM.rotation.y += dt * .9;
  const l = lobby; if (!l || editing) return; l.t += dt; l.idle += dt; SALON.kare(dt);
  { const k = Math.min(1, dt * 7), v = l.v, h = l.hv; let f = 0; for (const a in h) { const d = h[a] - v[a]; f += Math.abs(d); v[a] += d * k; } if (f > 0.0005) lobbyCam(); }
  if (l.rotH != null) { const d = l.rotH - l.rot; l.rot += d * Math.min(1, dt * 5); if (Math.abs(d) < 0.01) l.rotH = null; }
  else if (l.drag == null && l.idle > 3 && !SAYFA.acik) l.rot += ((l.on || 0) - l.rot) * Math.min(1, dt * 1.5);
  if (l.dog) l.dog.root.visible = (l.eqO || prof.eq).kopek && (!SAYFA.acik || !!l.kopekG); if (l.mates) for (const o of l.mates.values()) o.root.visible = !SAYFA.acik;
  l.stage.rotation.y = l.rot; FG?.kare(dt); const still = r => { r.carry = 'lobi'; if (r._pn !== r.curName) { r._pn = r.curName; r._pt = 0; } if ((r._pt = (r._pt || 0) + dt) < 0.7 || r.curName !== 'Idle') r.mixer.update(dt); holdWeapon(r, 0, dt); }; still(l.rig); if (l.dog && ((l.dogT = (l.dogT || 0) + dt) < .7 || SAYFA.acik)) l.dog.mixer.update(dt); /* lobide köpek de sabit oturur */ if (l.mates) for (const o of l.mates.values()) { const r = o.rig; if (r.jeT > 0 && (r.jeT -= dt) <= 0) r.play('Idle', .35); still(r); }
  JST.mumya(l); if (l.emoteT > 0) { l.emoteT -= dt; if (l.emoteT <= 0) { l.rig.play('Idle', 0.4); l.t = 1.5; } }
  // bekleme çeşitliliği: arada bir etrafa bakma
  if (!(l.emoteT > 0) && l.rig.curName !== 'Idle') l.rig.play('Idle', 0.3);
  updateFx(dt); LBA?.yer(); LB2?.kare();
}
// ------------------------------------------------------------------ çevrim içi: arkadaşlar ve takım
// Gerçek bağlantı: Claude artifact altyapısı. room = oyunu şu an açık olan oyuncular (anlık), db = kalıcı oyuncu kayıtları.
// Sahte oyuncu yok: listede yalnızca bu oyunu gerçekten açmış kişiler görünür.
const GID_RE = /^\d{9}$/, SQ_RE = /^[a-z0-9]{8}$/;
function gidOf(uid) { let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
const FR = Object.assign({ list: {}, out: {}, red: {}, sil: {} }, store.get('arkadas', {})); // gid -> { n: ad }. sil (125): sildiklerim; karşı tarafın listesinden de düşerim ve onun eski kaydı bana istek gibi görünmez
const saveFr = () => store.set('arkadas', FR);
const NET = { st: 'bekle', conn: false, uid: null, gid: null, room: null, db: null, pres: new Map(), docs: new Map(), sq: null, sqRoom: null, sqPeers: [], inv: new Set(), ignInv: new Set(), atK: new Set(), dbOk: true, dbBusy: false, lastDb: '', mates: new Map(), seenGo: 0, spawn: null, goSent: null, shots: 0, tickT: 0, toastFor: '' };
const GOS = gostergeKur({ lobiyeGec: () => lobiyeGec(), kisi: i => MC.K[i], kart: g => RUTBE.kucuk(g), ekle: g => SOS.iste(g), iliski: g => iliski(g), bildir: g => BIL.ac(g), silahResim: g => kartAdi(g), sonucaGec: () => SONUC.iste(), izt: () => MC.izt, izDus: () => MC.izDus?.(), iztBit: () => MC.iztBit(), ayrildi: () => { SONUC.secti = true; }, rol: i => C55.rolAd(i), sey: () => MC.B?.sey, seyirlik: () => seyirlik(), seyret: g => seyret(g), onayla: (...a) => onayla(...a), tabanFov: () => tabanFov(), arena: () => AR, konusuyor: k => SES.konusuyor(k), THREE, camera, $, EK, NET, SILAH, GUN_ID, esc: t => esc(t), TAK: () => TAK, player: () => player, state: () => state, units, vehicles, groundAt, rayBoxes, endMatch, toLobby, GIRIS: () => GIRIS, get HALF() { return HALF; }, boxTopAt, nok });
const cleanName = v => String(v ?? '').replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, '').trim().slice(0, 16) || 'Oyuncu';
const gids = (a, n) => Array.isArray(a) ? a.filter(x => typeof x === 'string' && GID_RE.test(x)).slice(0, n) : [];
function cleanPub(o, uid) { // başkasından gelen veri: doğrula, sadeleştir (güvenilmez)
  if (!o || typeof o !== 'object' || !GID_RE.test(o.gid || '')) return null; if (uid && gidOf(uid) !== o.gid) return null; // ID kimliğe bağlı: taklit edilemez
  return { gid: o.gid, n: cleanName(o.n), lv: clamp(Math.floor(+o.lv) || 1, 1, 999), fr: gids(o.fr, 60), rd: gids(o.rd, 60), sl: gids(o.sl, 40), is: gids(o.is, 40), inv: gids(o.inv, 8), sq: SQ_RE.test(o.sq || '') ? o.sq : null, st: o.st === 'mac' ? 'mac' : 'lobi', kd: KD.knDuz(o.kd), cr: KD.cerCoz(o.cr) ? o.cr : '', pc: o.pc ? 1 : 0, ok: !!uid, mc: Array.isArray(o.mc) && HARITALAR[o.mc[1]] ? [String(o.mc[0]), o.mc[1], +o.mc[2] || 0] : null, od: clamp(o.od | 0, 0, 4), es: o.es ? 1 : 0, iz: o.iz ? 1 : 0, ul: ulDuz(o.ul) }; }
function known(g) { return NET.pres.get(g) || NET.docs.get(g) || null; }
function allKnown() { const m = new Map(NET.docs); for (const [g, v] of NET.pres) m.set(g, v); return [...m.values()]; }
const ulkem = () => ulDuz(window.SC_ACCT?.ul); // kendi bayrağım: sunucunun bildirdiği ülke
const kendiAd = () => { const e = $('tName'); if (e) { e.textContent = prof.name; e.insertAdjacentHTML('afterbegin', bayrak(ulkem())); } };
function myPub() { return { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, fr: Object.keys(FR.list).concat(Object.keys(FR.out)).slice(0, 60), rd: Object.keys(FR.red).slice(-60), sl: Object.keys(FR.sil).slice(-40), is: Object.keys(FR.out).slice(-40), inv: [...NET.inv].slice(0, 8), sq: NET.sq?.code || null, st: state === 'game' ? 'mac' : 'lobi', kd: KD.kno(prof), cr: KD.cerGor(prof), pc: TOUCH ? 0 : 1, ul: ulkem() }; }
async function pubNow() {
  if (NET.st !== 'bagli') return; const p = myPub(); NET.room.presence({ sc: p }).catch(() => {});
  if (!NET.db || !NET.dbOk || NET.dbBusy || !NET.ilk) return; const { st, ...keep } = p; // önce kendi kaydımız okunur, sonra yazılır: yeni cihaz eski adı ezmesin
  const k = JSON.stringify(keep); if (k === NET.lastDb) return;
  NET.dbBusy = true; NET.lastDb = k;
  try { await NET.db.doc('oyuncular/' + NET.uid).set({ ...keep, nt: prof.adT || 0, t: Date.now(), ...(window.SC_VPS ? {} : { ay: JSON.stringify(hesapVeri().ay).slice(0, 9000) }) }); } catch (e) { if (e?.code === 'invalid_argument' || e?.code === 'not_granted' || e?.code === 'revoked') NET.dbOk = false; }
  NET.dbBusy = false; const { st: _s, ...k2 } = myPub(); if (JSON.stringify(k2) !== NET.lastDb) pubNow(); }
async function netInit() {
  if (!window.claude?.use) { NET.st = 'yok'; netUi(); return; }
  NET.st = 'baglaniyor'; netUi();
  const tm = setTimeout(() => { if (NET.st === 'baglaniyor') { NET.st = 'yavas'; netUi(); } }, 12000);
  const [user, room, db] = await Promise.all(['user', 'room', 'db'].map(n => window.claude.use(n).catch(() => null)));
  clearTimeout(tm); NET.room = room; NET.db = db;
  const uid = user ? await user.id().catch(() => null) : null;
  if (!uid || !room) { NET.st = 'yok'; netUi(); return; }
  NET.uid = uid; NET.gid = gidOf(uid); prof.id = NET.gid; saveProf(); refreshProfile(); NET.st = 'bagli'; setTimeout(() => takimaDon().catch(() => {}), 900); setTimeout(() => { if (state === 'lobby' && !MC.acik && !SAYFA.acik && !document.querySelector('.onay')) DEPO.sor(); }, 6000);
  room.onConnection(c => { if (c && NET.conn === false && player && (state === 'game' || state === 'spec')) TAK.baglandi(); NET.conn = c; netUi(); });
  room.onPeers(ch => readPeers(ch.peers), () => { NET.st = 'yok'; NET.pres.clear(); netUi(); });
  if (db) { let first = true; const lt = setTimeout(() => { if (first) { NET.ilk = true; pubNow(); netUi(); } }, 10000);
    try { db.collection('oyuncular').limit(500).onSnapshot(s => { clearTimeout(lt); NET.docs.clear(); for (const d of s.docs) { if (d.id === NET.uid && !NET.ilk) { const v = d.data(); if (adAl(v.n, v.nt)) { if (window.SC_ACCT) saveProf(); sqPres(); } } if (d.id === NET.uid && !NET.ayOk && !window.SC_VPS) { NET.ayOk = true; try { if (ayarAl(JSON.parse(d.data().ay || 'null'))) toast('Kayıtlı ayarların yüklendi'); } catch {} } const v = cleanPub(d.data(), d.id); if (v && v.gid !== NET.gid) NET.docs.set(v.gid, v); } if (first) { first = false; NET.ilk = true; pubNow(); } netChanged(); }, () => { clearTimeout(lt); }); } catch {} }
  pubNow(); netUi();
}
function readPeers(peers) { NET.pres = new Map(); NET.online = 0;
  setTimeout(() => { try { slotsUi(); } catch {} }, 0);
  for (const p of peers) { if (p.kind !== 'viewer') continue; NET.online++; if (p.isMe) continue; const v = cleanPub(p.presence?.sc, p.by); if (v && v.gid !== NET.gid) NET.pres.set(v.gid, { ...v, online: true }); }
  netChanged(); }
function netChanged() {
  let dirty = false; const me = NET.gid;
  for (const v of allKnown()) { const g = v.gid;
    if (FR.out[g] && v.fr.includes(me)) { FR.list[g] = { n: v.n }; delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini kabul etti`); }
    else if (FR.out[g] && v.rd.includes(me)) { delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini reddetti`); }
    // beni silen (ya da açıkça reddeden) kişi listemden sessizce düşer. Sildiğim kişi beni listesinden düşünce ya da sonradan yeni istek gönderince silindi işareti kalkar
    if (FR.list[g] && !v.fr.includes(me) && (v.sl.includes(me) || v.rd.includes(me))) { delete FR.list[g]; NET.inv.delete(g); dirty = true; }
    if (FR.sil[g] && (!v.fr.includes(me) || v.is.includes(me))) { delete FR.sil[g]; dirty = true; }
    if (FR.list[g] && FR.list[g].n !== v.n) { FR.list[g].n = v.n; dirty = true; } }
  if (dirty) { saveFr(); pubNow(); }
  checkInvite(); netUi(); }
function incoming() { const me = NET.gid; return allKnown().filter(v => v.fr.includes(me) && !FR.list[v.gid] && !FR.red[v.gid] && !FR.out[v.gid] && !FR.sil[v.gid]); }
function sendReq(g) { const v = known(g); if (!v || g === NET.gid) return; if (v.fr.includes(NET.gid)) { FR.list[g] = { n: v.n }; toast(`${v.n} artık arkadaşın`); } else { FR.out[g] = { n: v.n }; toast(`İstek gönderildi: ${v.n}`); } delete FR.red[g]; delete FR.sil[g]; saveFr(); pubNow(); netUi(); }
function acceptReq(g) { const v = known(g); FR.list[g] = { n: v ? v.n : 'Oyuncu' }; delete FR.red[g]; delete FR.sil[g]; saveFr(); pubNow(); toast(`${FR.list[g].n} arkadaş listene eklendi`); netUi(); }
function rejectReq(g) { FR.red[g] = { n: known(g)?.n || '' }; saveFr(); pubNow(); netUi(); }
function removeFr(g) { if (FR.list[g]) FR.sil[g] = { n: FR.list[g].n || '' }; delete FR.list[g]; delete FR.out[g]; NET.inv.delete(g); saveFr(); pubNow(); netUi(); }
// takım (kombi): davet, katılma, ortak maç başlatma
function makeCode() { const a = 'abcdefghijkmnpqrstuvwxyz23456789', r = crypto.getRandomValues(new Uint8Array(8)); let s = ''; for (const x of r) s += a[x % a.length]; return s; }
async function inviteFr(g) { if (NET.st !== 'bagli') return; const v = NET.pres.get(g); if (!v) { toast('Arkadaşın şu an çevrim içi değil'); return; }
  if (!NET.sq) await joinSquad(makeCode(), NET.gid); if (sqMembers().length >= 4) { toast('Takım dolu (4 kişi)'); return; }
  NET.inv.add(g); pubNow(); toast(`Davet gönderildi: ${v.n}`); netUi(); }
function checkInvite() { const me = NET.gid; let inv = null; for (const k of NET.atK) { const [g, sq] = k.split(':'), v = NET.pres.get(g); if (!v || v.sq !== sq || !v.inv.includes(me)) NET.atK.delete(k); } // atıldığın takımın eski daveti yeniden sorulmaz; yeni davet sorulur
  for (const v of NET.pres.values()) if (FR.list[v.gid] && v.inv.includes(me) && v.sq && v.sq !== NET.sq?.code && !NET.ignInv.has(v.gid + ':' + v.sq) && !NET.atK.has(v.gid + ':' + v.sq)) { inv = v; break; }
  const t = $('invToast'), key = inv ? inv.gid + ':' + inv.sq : '';
  if (key === NET.toastFor || (!inv && NET.toastFor && t.classList.contains('on') && !FR.list[NET.toastFor.split(':')[0]])) return; NET.toastFor = key;
  if (!inv) { t.classList.remove('on'); return; }
  t.querySelector('b').textContent = inv.n; t.classList.add('on'); play('esya_al', null, 0.6);
  $('invYes').onclick = () => { t.classList.remove('on'); NET.toastFor = ''; joinSquad(inv.sq, inv.gid); };
  $('invNo').onclick = () => { NET.ignInv.add(key); t.classList.remove('on'); NET.toastFor = ''; }; }
async function joinSquad(code, leader, sus) {
  if (NET.sq?.code === code) return; await leaveSquad(true);
  NET.sq = { code, leader }; NET.seenGo = Date.now();
  try { const r = await NET.room.join('takim-' + code); if (NET.sq?.code !== code) { r.leave(); return; } NET.sqRoom = r;
    r.onPeers(ch => sqRead(ch.peers), () => { leaveSquad(false, true); toast('Takım bağlantısı koptu'); }); sqPres(); if (leader !== NET.gid && !sus) toast('Takıma katıldın'); SOH.yenile(); }
  catch (e) { NET.sq = null; toast('Takıma katılınamadı'); }
  pubNow(); netUi(); lobbyMates(); }
// uygulama kapanıp açılınca lobideki takıma dönülür: takım hâlâ duruyorsa katılır, dağılmışsa sessizce vazgeçer
const TAKIM_SURE = 15 * 60000; let takimT = 0; const takimYaz = () => { if (NET.sq && (NET.sqPeers.length || NET.sq.leader === NET.gid) && Date.now() - takimT > 20000) { takimT = Date.now(); store.set('sonTakim', { c: NET.sq.code, l: NET.sq.leader, t: takimT }); } };
async function takimaDon() { const s = store.get('sonTakim', null); if (!s || NET.sq || !/^[a-z0-9]{4,12}$/.test(s.c || '') || Date.now() - s.t > TAKIM_SURE) return; for (let i = 0; i < 240 && state !== 'lobby'; i++) await new Promise(r => setTimeout(r, 500)); /* bağlantı lobi açılmadan kurulabilir */ if (NET.sq || state !== 'lobby') return; await joinSquad(s.c, s.l, true); if (NET.sq?.code !== s.c) return; for (let i = 0; i < 12 && NET.sq?.code === s.c && !NET.sqPeers.length; i++) await new Promise(r => setTimeout(r, 250)); if (NET.sq?.code !== s.c) return; if (NET.sqPeers.length) toast('Takımına geri döndün'); else if (!NET.kopuk.length) leaveSquad(); }
async function leaveSquad(silent, koptu) { if (!silent && !koptu) store.set('sonTakim', null); takimT = 0; NET.hazir = false; SES.kapa(); const r = NET.sqRoom; NET.sqRoom = null; NET.sq = null; if (r) SOH.yenile(); NET.inv.clear(); NET.sqPeers = []; NET.kopuk = []; clearMates(); if (r) { try { await r.leave(); } catch {} }
  if (!silent) { pubNow(); netUi(); lobbyMates(); } }
// seçilen karakter, kıyafet ve silah maç sunucusuna bildirilir: maçta herkes seni böyle görür
let kisiSon = ''; function kisiYolla() { const N = window.SC_NET; if (!N?.kisi) return; const k = { n: cleanName(prof.name), ch: benimKar(prof.char), w: UZUN.includes(prof.weapon) ? prof.weapon : 'M416', eq: kodla(prof.eq), ds: DS.kodla(prof, ozelMi()), pc: TOUCH ? 0 : 1 }, s = JSON.stringify(k); if (s !== kisiSon) { kisiSon = s; N.kisi(k); } }
function sqPres(extra = {}) { kisiYolla(); if (!NET.sqRoom) return; NET.sqRoom.presence({ ...(MC.cevrim ? { hz: MC.yuklu && state === 'lobby' ? 1 : null } : {}), u: { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, ch: benimKar(prof.char), w: UZUN.includes(prof.weapon) ? prof.weapon : 'M416', eq: kodla(prof.eq), ds: DS.kodla(prof, ozelMi()), kd: KD.kno(prof), pc: TOUCH ? 0 : 1, hr: secHarita(), md: settings.mod + (settings.fp ? '1' : ''), ot: settings.doldur ? 1 : 0, hd: NET.hazir ? 1 : 0 }, ...extra }).catch(() => {}); }
function sqRead(peers) { const out = [];
  for (const p of peers) { if (p.kind !== 'viewer' || p.isMe) continue; const u = p.presence?.u; if (!u || !GID_RE.test(u.gid || '') || (p.by && gidOf(p.by) !== u.gid) || u.gid === NET.gid) continue;
    const go = p.presence.go, g = p.presence.g;
    out.push({ peer: p.peer, gid: u.gid, n: cleanName(u.n), lv: clamp(Math.floor(+u.lv) || 1, 1, 999), ch: karTemiz(u.ch), w: UZUN.includes(u.w) ? u.w : 'M416', eq: coz(typeof u.eq === 'string' ? u.eq.slice(0, 200) : ''), ds: DS.kodDuz(u.ds), kd: KD.knDuz(u.kd), kl: klanDuz(u.kl), pc: u.pc ? 1 : 0, ul: ulDuz(u.ul), hr: haritaTemiz(u.hr), md: /^(tekli|ikili|manga)1?$/.test(u.md) ? u.md : '', ot: u.ot ? 1 : 0, hd: u.hd ? 1 : 0,
      je: Array.isArray(p.presence.je) && p.presence.je.length === 2 && p.presence.je.every(Number.isInteger) ? p.presence.je : null, go: go && Number.isFinite(go.t) && Number.isFinite(go.x) && Number.isFinite(go.z) && Number.isFinite(go.y) ? { t: go.t, hr: haritaTemiz(go.hr), x: clamp(go.x, -450, 450), z: clamp(go.z, -902, 902), y: go.y, s: go.s >>> 0, nb: clamp(go.nb | 0, 4, 40), k: Array.isArray(go.k) ? go.k.filter(g => GID_RE.test(g || '')).slice(0, 4) : null } : null,
      sz: p.presence.sz ? 1 : 0, mi: Number.isFinite(p.presence.mi) ? p.presence.mi : 0, bt: typeof p.presence.bt === 'string' ? p.presence.bt : null, ev: evTemiz(p.presence.ev), hz: +p.presence.hz || 0, bk: +p.presence.bk || 0, bs: Number.isFinite(p.presence.bs) ? p.presence.bs : -1,
      g: g && [g.x, g.y, g.z, g.r, g.p, g.h, g.s].every(Number.isFinite) ? { ...g, dn: g.dn ? 1 : 0, kl: g.kl ? 1 : 0, f: [0, 1, 2].includes(g.f) ? g.f : 2, wn: +g.wn || 0, mc: g.mc ? 1 : 0, mk: Array.isArray(g.mk) && g.mk.length === 2 && g.mk.every(Number.isFinite) ? g.mk : null, vh: Array.isArray(g.vh) && g.vh.length >= 5 && g.vh.slice(0, 6).every(Number.isFinite) ? [...g.vh.slice(0, 6), ARACLAR[g.vh[6]] ? g.vh[6] : ''] : null, u: g.u ? 1 : 0, rl: Number.isFinite(g.rl) ? clamp(g.rl, -1, 1) : -1, ni: g.ni ? 1 : 0, rv: GID_RE.test(g.rv || '') ? g.rv : null, rd: GID_RE.test(g.rd || '') ? g.rd : null, rt: Number.isFinite(g.rt) ? g.rt : 0 } : null }); }
  NET.sqPeers = out.slice(0, 3); takimYaz(); if (NET.kopuk) NET.kopuk = NET.kopuk.filter(k => !out.some(m => m.gid === k.gid)); if (NET.sqPeers.filter(m => NET.inv.delete(m.gid)).length) pubNow(); // katılan kişinin daveti biter
  // lider ayrıldıysa liderlik en küçük ID'ye geçer
  if (NET.sq && out.some(m => m.gid === NET.sq.leader)) NET.sq.seenL = true; // lider bir kez görüldükten sonra ayrılırsa liderlik devredilir
  if (!window.SC_VPS && NET.sq && NET.sq.seenL && NET.sq.leader !== NET.gid && !out.some(m => m.gid === NET.sq.leader)) { NET.sq.leader = [NET.gid, ...out.map(m => m.gid)].sort()[0]; NET.sq.seenL = false; }
  const L = out.find(m => m.gid === NET.sq?.leader);
  if (L?.go && L.go.t > NET.seenGo && state === 'lobby' && Date.now() - L.go.t < 30000) { NET.seenGo = L.go.t; NET.spawn = L.go; toast('Lider maçı başlattı'); $('startBtn').onclick(true); }
  netUi(); lobbyMates(); haritaUi(); }
function sqMembers() { return NET.sq ? [{ gid: NET.gid, n: cleanName(prof.name), lv: prof.level, kd: KD.kno(prof), cr: KD.cerGor(prof), me: true, hd: NET.hazir ? 1 : 0 }, ...NET.sqPeers] : []; }
const isLeader = () => !NET.sq || NET.sq.leader === NET.gid;
// maç içi: konum yayını ve takım arkadaşlarının çizimi
// hasar tepkisi: kurşunun geldiği yöne göre (modelde ileri +Z, sol +X)
function hitClip(pos, yaw, src) { if (!src) return 'Hit_Front'; const dx = src.x - pos.x, dz = src.z - pos.z, f = dx * Math.sin(yaw) + dz * Math.cos(yaw), l = dx * Math.cos(yaw) - dz * Math.sin(yaw);
  return Math.abs(f) >= Math.abs(l) ? (f >= 0 ? 'Hit_Front' : 'Hit_Back') : (l > 0 ? 'Hit_Left' : 'Hit_Right'); }
const MATE_ANIM = new Set(['Rifle_Hold', 'Fire_Rifle', 'Run_F', 'Walk_F', 'Rifle_Sprint', 'Crouch_Idle', 'Crouch_Walk_F', 'Prone_Idle', 'Prone_Crawl_F', 'Reload_Rifle', 'Freefall', 'Parachute', 'Jump_Air', 'Death_Forward', 'Knife_Attack', 'Grenade_Throw', 'Vehicle_Driver', 'Idle',
  // kütüphane klipleri (eski sürümlerin sıra numaraları bozulmasın diye sona eklendi)
  'Walk_B', 'Walk_L', 'Walk_R', 'Sprint_F', 'Crouch_Walk_B', 'Crouch_Walk_L', 'Crouch_Walk_R', 'Climb_1m', 'Roll', 'Jump_Land', 'Death_Back', 'Hit_Knockback',
  'Heal_Use', 'Revive_Kneel', 'Pickup', 'Downed_Crawl', 'Hit_Chest', 'Hit_Head', 'Hit_Front', 'Hit_Back', 'Hit_Left', 'Hit_Right', 'Pistol_Hold', 'Pistol_Fire', 'Pistol_Reload', 'Dive', 'Takla', 'Run_B', 'Knife_Slash_L', 'Knife_Stab', 'Pencere_Gec',
  'Icecek', 'El_Salla', 'Asker_Selami', 'Zafer', 'Emote_Yes', 'Emote_Dance', 'Dans_Tavuk', 'Dans_Salsa', 'Perende', 'Seat_Exit', 'Swim_F', 'Swim_Idle', 'Loot_Open', 'Firavun_Selami', ...AG51, 'Mumya_Selami', 'Dans_Kelebek']);
const ANIM_ID = [...MATE_ANIM];
function netTick(dt) { if ((!NET.sqRoom && !MC.acik) || !player) return; NET.tickT -= dt; const LU = MC.acik ? MC.uyeler : NET.sqPeers;
  if (!MC.acik && NET.tickT <= 0) { const p = player, r2 = v => Math.round(v * 100) / 100, iz = `${r2(p.pos.x)},${r2(p.pos.z)},${r2(p.yaw)},${p.rig.curName},${NET.shots},${p.hp | 0}`; if (iz !== NET.iz) { NET.iz = iz; NET.durT = 0; } else NET.durT = (NET.durT || 0) + 1; NET.tickT = NET.durT > 8 && !TAK.yetkili() ? 0.35 : 0.1; // hiçbir şey değişmiyorsa daha seyrek
    const vh = p.vehicle; NET.sqRoom.presence({ ...TAK.yayin(), hz: NET.hz || 0, bk: NET.bk || 0, bs: GIRIS.faz === 'bekle' && !GIRIS.tut ? r2(GIRIS.sure) : -1, g: { f: sahada() ? 2 : p.state === 'ucak' ? 1 : 0, kl: p.kaldirildi ? 1 : 0, wn: NET.wn || 0, mc: NET.mic ? 1 : 0, mk: NET.mk || null, vh: vh ? [vehicles.indexOf(vh), r2(vh.pos.x), r2(vh.pos.z), r2(vh.yaw), r2(vh.speed), p.koltuk || 0, vh.gor] : null, x: r2(p.pos.x), y: r2(p.pos.y), z: r2(p.pos.z), r: r2(p.yaw), p: r2(p.pitch), h: Math.round(p.hp), s: NET.shots, a: Math.max(0, ANIM_ID.indexOf(ESKI51[p.rig.curName] || p.rig.curName)), a5: AG51.includes(p.rig.curName) ? ANIM_ID.indexOf(p.rig.curName) : 0, bs: p.reload > 0 && p.rig.bosS ? 1 : 0, k: p.kills, gn: GUN_ID.indexOf(p.gun), al: p.alive ? 1 : 0, dn: p.downed ? 1 : 0, u: p.holstered ? 1 : 0, ly: r2(p.rig.legYaw || 0), rl: p.reload > 0 ? r2(1 - p.reload / (p.reloadT || 2.2)) : -1, ni: adsOn() || p.nisT > 0 ? 1 : 0, du: DB.kodu(), nv: nvgOn ? 1 : 0, q: Math.round(performance.now()), rv: NET.rv || null, rd: NET.rd || null, rt: NET.rt || 0 } }).catch(() => {}); }
  const seen = new Set();
  for (const m of LU) { if (!m.g) continue; seen.add(m.peer); let o = NET.mates.get(m.peer);
    if (!o) { const rig = new Rig(karModel(m.ch, () => { const x = NET.mates.get(m.peer); if (x?.rig === rig) { scene.remove(rig.root); NET.mates.delete(m.peer); } }, false), CLIPS); /* karakteri inince gövde yenilenir */ rig.ds = m.ds; rig.attachWeapon(m.w); rig.attachHelmet(); AR.acik ? AR.giydir(rig, m.eq, AR.tk) : rig.giy(m.eq); scene.add(rig.root); rig.root.position.set(m.g.x, m.g.y, m.g.z); o = { rig, s: m.g.s, dead: false, rtSeen: m.g.rt }; NET.mates.set(m.peer, o); }
    o.m = m; { const kv = MC.acik ? MC.KAMO?.[m.i] | 0 : 0; if ((o.rig.kamo | 0) !== kv) kamoGiy(o.rig, kv); } const rp = o.rig.root.position; { const nw = performance.now(), A = o.ara ||= new Ara(); if (Number.isFinite(m.g.q)) { o.rig.tek99 = true; if (o.sq !== m.g.q) { o.sq = m.g.q; A.ekle(m.g.q, m.g.x, m.g.y, m.g.z, m.g.r, nw); } const k = A.oku(nw, dt); rp.set(k.x, k.y, k.z); o.ry = k.r; } else { const hh = new V3(m.g.x, m.g.y, m.g.z); if (rp.distanceTo(hh) > 25) rp.copy(hh); else rp.lerp(hh, Math.min(1, dt * 10)); o.ry = m.g.r; } } o.vehicle = m.g.vh && m.g.al && !m.g.dn && vehicles[m.g.vh[0]] || null; o.koltuk = o.vehicle ? (MC.acik ? m.g.kol : m.g.vh[5]) || 0 : 0; if (!o.vehicle) o.sark = 0; o.rig.root.visible = m.g.f !== 1 && (!o.vehicle || ARAC.gorunur(o)) && (m.g.f === 0) === (player.pos.z > 1000); arkadasParasut(o, m, dt); if (m.g.vh && !MC.acik && !m.g.vh[5]) { const v = vehicles[m.g.vh[0]]; if (v && m.g.vh[6] && v.gor !== m.g.vh[6] && v.istG !== m.g.vh[6]) v.gorunum(m.g.vh[6]); if (v && (v !== player.vehicle || player.koltuk > 0)) { v.uzak = performance.now(); v.speed = m.g.vh[4]; const k = Math.min(1, dt * 10), hd = new V3(m.g.vh[1], v.pos.y, m.g.vh[2]); if (v.pos.distanceTo(hd) > 20) v.pos.copy(hd); else v.pos.lerp(hd, k); v.yaw += Math.atan2(Math.sin(m.g.vh[3] - v.yaw), Math.cos(m.g.vh[3] - v.yaw)) * k; ARAC.uzak(v, dt); ARAC.ses(v, dt); v.speed = 0; } } if (m.g.wn && m.g.wn === TAK.mi && sahada() && (state === 'game' || state === 'spec')) endMatch(true); { const ly = o.rig.sade && !/^Prone/.test(o.rig.curName || '') ? 0 : clamp(+m.g.ly || 0, -1.7, 1.7), son = o.sp || (o.sp = rp.clone()), v = Math.hypot(rp.x - son.x, rp.z - son.z) / Math.max(dt, 1e-3); son.copy(rp); o.hz = (o.hz || 0) + (Math.min(v, 12) - (o.hz || 0)) * Math.min(1, dt * 6); o.rig.legYaw += (ly - o.rig.legYaw) * Math.min(1, dt * 9); { const hk = m.g.al && !m.g.vh && /^(Freefall|Dive|Parachute)$/.test(an0(m.g.a)), h = hk ? havaUzak(o.rig, rp.x, rp.y, rp.z, o.ry + Math.PI, !!m.g.par || an0(m.g.a) === 'Parachute', dt) : null; if (!hk && o.rig.hv) havaBitti(o.rig); { const sd = o.rig.sade; o.rig.root.rotation.set(h && !sd ? h.x : 0, o.ry + Math.PI - (h ? 0 : o.rig.legYaw) + (h ? h.yw : 0), h && !sd ? h.z : 0, 'YXZ'); } if (!h && !o.rig.sade && m.g.al && !m.g.vh) { const R = o.rig.root.rotation, E = ivmeEgim(o.rig, o.hz, rp.x - (o.ox ?? rp.x), rp.z - (o.oz ?? rp.z), R.y, dt); R.x = E.x; R.z = E.z; } o.ox = rp.x; o.oz = rp.z; } }
    gozlukGuncelle(o.rig, m.g.nv && m.g.al, dt);
    const an = ANIM_ID[clamp(m.g.a5 | 0 || m.g.a | 0, 0, ANIM_ID.length - 1)];
    if (!!m.g.dn !== !!o.bay) { o.yrdT = 0; o.bay = !!m.g.dn; if (o.bay && m.g.al && player?.alive && state === 'game') { msg(`${m.n} bayıldı · İLK YARDIM yap`, 3); play('ilk_yardim', null, .95); } }
    if (!m.g.al) { if (!o.dead) { o.dead = true; silahDusur({ rig: o.rig, pos: o.rig.root.position }, false); o.w = null; ol(o.rig, rp, o.ry + Math.PI, null, '', o.hz || 0, /^Prone/.test(o.rig.curName || '')); feed(`${m.n} etkisiz hale getirildi`); } }
    else if (m.g.dn) { o.dead = false; o.rig.play(an === 'Downed_Crawl' ? an : 'Prone_Idle', 0.2); }
    else { o.dead = false; const ns = o.rig.natSpeed(an); o.rig.play(an, 0.2, HIZ51[an] || (ns > 0 ? clamp(o.hz / ns, 0.5, 3.9) : 1), TEK51.test(an)); }
    { o.rig.du = m.g.du | 0; o.rig.yok = m.g.gn < 0; const w = GUN_ID[m.g.gn | 0] || o.w || 'M416'; if (o.w !== w && ASSETS[w]) { o.rig.attachWeapon(w, !!o.w); o.w = w; } } // arkadaş silah değiştirince elindeki model de değişir
    o.rig.holstered = !!m.g.u; if (MC.acik) { BMB.uzak(o.rig, m.g.bm, m.g.ni); o.rig.egil = m.g.eg || 0; if (o.rig.sade) { o.rig.nisAg = !!m.g.ni; o.rig.bosS = !!m.g.bs; const T = o.rig.T; if (T) T.rl = m.g.rl < 0 ? -1 : T.rl < 0 || Math.abs(T.rl - m.g.rl) > .25 ? m.g.rl : Math.min(1, T.rl + dt / (GUNS[GUN_ID[m.g.gn | 0] || 'M416']?.reload || 2.2)); } } if (MC.acik && m.g.al && YM.uzak(o.rig, m.g.u, m.g.yb & 1, m.g.yb & 2)) play('yumruk_savur', rp, 0.6, rand(0.94, 1.08));
    if (m.g.rd === NET.gid && m.g.rt && m.g.rt !== o.rtSeen) { o.rtSeen = m.g.rt; if (player.downed && !player.kaldirildi) revivePlayer(m.n); }
    if (m.g.s !== o.s) { o.s = m.g.s; const mz = o.rig.muzzleWorld(new V3()); const d = new V3(-Math.sin(m.g.r) * Math.cos(m.g.p), Math.sin(m.g.p), -Math.cos(m.g.r) * Math.cos(m.g.p)).normalize(); uzakAtis(mz, d, GUN_ID[m.g.gn | 0], o.rig.ds); { const G = GUNS[GUN_ID[m.g.gn | 0] || 'M416']; play(atisKayit(G), mz, 0.8, rand(0.95, 1.05) * (G.hiz || 1), 260); } KV.atis(o.rig); }
    { const yt = !o.rig.sade && !o.dead && !o.vehicle && !m.g.par && (m.g.dn || yatar100(o.rig)); if (o.dead || o.vehicle) yatBirak(o.rig); else yereYat(o.rig, yt, dt, CESET_C.zemin); }
    if (GEMI15.acik && !o.dead && GEMI15.kisi(m.i, o.rig) === 1) o.rig.root.rotation.y = GEMI15.yonu(m.i); if (o.dead && !o.rig.sade) CESET.kare(o.rig, dt); else if (o.rig.ceset) CESET.sil(o.rig); { const bo = pikselBoy(o.rig.root.position), yuk = yukK(); lodSec(o.rig, lodBoy(bo, yuk), performance.now()); o._mt = (o._mt || 0) + dt; if (!(o.vehicle && bo > 12) /* (118) araçta oturuş her karede: yoksa ağdaki yer ile koltuk arasında titrer */ && o._mt < animAra(bo, ekranda(o.rig.root.position), 30, yuk)) { if (o.rig.su51) suAra(o.rig); continue; } } const dm = o._mt; o._mt = 0; if (o.rig.sade) { o.downed = !!m.g.dn; sadeKare(o, dm, false, !o.dead, m.g.r + Math.PI, m.g.p); continue; } boyOnce(o.rig); { const v = o.vehicle || null, rg = o.rig; if (rg.arG !== undefined && rg.arG !== v && !o.dead) pozGecis(rg, .3); rg.arG = v; dusOnce98(rg); pozGeri(rg); } if (SV.acik || o.rig.sv || o.rig.curName === MERDIVEN) SV.once(o.rig, dm); o.rig.mixer.update(dm); if (o.rig.hv && !o.rig.sade) havaPoz(o.rig, dt); if (buyukH) suOtur(o.rig, dm, suDerin); const oap = o.vehicle ? ARAC.poz(o, dt, m.g.r + Math.PI, m.g.p) : 0; if (!o.dead && !m.g.vh && o.rig.root.visible && camera.position.distanceTo(o.rig.root.position) < 48) adimSes(o.rig, o.rig.root.position, false, null); if (!o.dead && o.rig.T) { const T = o.rig.T; o.rig.nisanda = !!m.g.ni; if (m.g.rl < 0) T.rl = -1; else T.rl = T.rl < 0 || Math.abs(T.rl - m.g.rl) > 0.25 ? m.g.rl : T.rl + dt / (GUNS[GUN_ID[m.g.gn | 0] || 'M416'].reload || 2.2); o.rig.bosS = !!m.g.bs; DB.rig(o); holdWeapon(o.rig, o.vehicle ? oap : m.g.p, dt); if (o.vehicle) ARAC.eller(o, dt); else if (HAVAN.acik) { HAVAN.poz(o.rig, o.m?.i, dt, camera.position.distanceTo(o.rig.root.position)); OBUS.poz(o.rig, o.m?.i, dt, camera.position.distanceTo(o.rig.root.position)); ROKET15.poz(o.rig, o.m?.i, dt, camera.position.distanceTo(o.rig.root.position)); } } if (o.dead) DUS98(o.rig, dm); if (o.rig.gc?.on) pozUygula(o.rig, dm); boySon(o.rig, o.vehicle, dm); }
  for (const [k, o] of NET.mates) if (!seen.has(k)) { scene.remove(o.rig.root); NET.mates.delete(k); }
  mateRows(); }
const an0 = a => ANIM_ID[clamp(a | 0, 0, ANIM_ID.length - 1)];
function arkadasParasut(o, m, dt) { if (m.g.par && m.g.al) { if (!o.par) { o.par = new Parasut(dunyaAd === 'canakkale' ? 'askeri' : o.rig.eq?.parasut || 'haki'); o.rig.root.add(o.par.kok); o.par.acil(); } } else if (o.par && o.par.durum !== 'kapaniyor' && o.par.durum !== 'kapali') o.par.kapan(); if (o.par && !o.par.guncelle(dt)) { o.par.sil(); o.par = null; } }
function clearMates() { for (const o of NET.mates.values()) { scene.remove(o.rig.root); kokSil(o.rig.root); } NET.mates.clear(); mateRows(); }
function nameTag(text) { const c = document.createElement('canvas'); c.width = 256; c.height = 64; const g = c.getContext('2d'); g.font = '700 30px Oswald, sans-serif'; g.textAlign = 'center'; g.lineWidth = 6; g.strokeStyle = 'rgba(0,0,0,.75)'; g.strokeText(text, 128, 42); g.fillStyle = '#8fd0ff'; g.fillText(text, 128, 42);
  const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: new THREE.CanvasTexture(c), depthTest: false, transparent: true })); s.scale.set(1.6, 0.4, 1); s.position.y = 2.25; s.renderOrder = 10; return s; }
function canSinif(h) { return h < 30 ? 'kr' : h < 65 ? 'az' : ''; }
// sol üst takım listesi: sıra herkeste takım numarasına göredir (1 en üstte); kendi satırın da kendi numarasının yerine geçer
function mateRows() { const box = $('mates'); if (!box) return; const list = [...NET.mates.values()].map(o => o.m).filter(Boolean).sort((a, b) => (TAK.no(a.gid) || 9) - (TAK.no(b.gid) || 9)), numara = (r, n) => { if (r.dataset.no === String(n)) return; r.dataset.no = n; r.style.setProperty('--sira', n); const i = r.querySelector('.tn'); i.className = 'tn n' + n; i.textContent = n; };
  numara($('tNo').parentNode, TAK.no(NET.gid) || 1); while (box.childElementCount > list.length) box.lastChild.remove(); while (box.childElementCount < list.length) { const r = document.createElement('div'); r.className = 'trow'; r.innerHTML = '<i class="tn"></i><b></b><span></span><div class="thb"><i></i></div>'; box.append(r); }
  list.forEach((m, i) => { const r = box.children[i]; r.dataset.g = m.gid; numara(r, TAK.no(m.gid) || i + 2); { const e = r.querySelector('b'), a = m.n + (m.pc ? '|' : '') + (m.ul || ''); if (e.dataset.a !== a) { e.dataset.a = a; e.textContent = m.n; if (m.ul) e.insertAdjacentHTML('afterbegin', bayrak(m.ul)); if (m.pc) e.insertAdjacentHTML('beforeend', '<i class="pcR">PC</i>'); } } r.querySelector('span').textContent = m.g.al ? m.g.kop ? 'Koptu' : m.g.dn ? 'YARALI' : '' : C55.durum(m.i) || 'Öldü'; { const a = m.g.vh && m.g.al && !m.g.dn && !m.g.kop ? ((MC.acik ? m.g.kol : m.g.vh[5]) || 0) > 0 ? 'y' : 's' : ''; if ((r.dataset.ar || '') !== a) { r.dataset.ar = a; let e = r.querySelector('.tdr'); if (!a) e?.remove(); else { if (!e) { e = document.createElement('i'); e.className = 'tdr'; e.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"><circle cx="12" cy="12" r="9.3"/><circle cx="12" cy="12" r="2.6" fill="currentColor" stroke="none"/><path d="M3.2 10.6 9.6 11.600M20.800 10.600 14.400 11.600M12 14.500V21"/></svg>'; r.append(e); } e.title = a === 's' ? 'Araç kullanıyor' : 'Araçta'; e.setAttribute('role', 'img'); e.setAttribute('aria-label', e.title); } } } { const d = !m.g.al ? 'o' : m.g.kop ? 'k' : m.g.dn ? 'y' : ''; if ((r.dataset.d || '') !== d) r.dataset.d = d; } r.querySelector('.thb i').style.width = clamp(m.g.h, 0, 100) + '%'; r.querySelector('.thb i').className = canSinif(m.g.dn || !m.g.al ? 0 : m.g.h); }); }
// lobi: takım arkadaşları yuvalarda ve 3B olarak karakterin yanında
// sahnedekiler: bağlı üyeler + bağlantısı yeni kopanlar (çevrim dışı). Sıraları sabittir; kopanlar takım sayısına ve eşleştirmeye girmez
function sahneL() { const c = NET.sqPeers, k = NET.sq ? (NET.kopuk || []).filter(o => Date.now() - o.kopT < 200000 && !c.some(m => m.gid === o.gid)) : [], L = [...c, ...k].slice(0, 3), y = m => lobby?.mates?.get(m.gid)?.yer ?? 9; return k.length || lobby?.mates?.size ? L.sort((a, b) => y(a) - y(b)) : L; }
function kopUye(m) { NET.kopuk ||= []; if (m.k === 'kop') { const u = NET.sqPeers.find(p => p.gid === m.g); if (!NET.sq || !u) return; NET.kopuk = [...NET.kopuk.filter(o => o.gid !== m.g), { ...u, je: null, kop: 1, kopT: Date.now() }]; NET.sqPeers = NET.sqPeers.filter(p => p !== u); } else { const n = NET.kopuk.length; NET.kopuk = NET.kopuk.filter(o => o.gid !== m.g); if (n === NET.kopuk.length) return; } netUi(); if (state === 'lobby') lobbyMates(); }
function lobbyMates() { slotsUi(); LBA?.ciz(); if (!lobby) return; const SL = sahneL(); FG?.liste(SL); if (state === 'lobby' && lobby.hv && !SAYFA?.acik) lobby.hv = { ...VLOBI }; lobby.mates ||= new Map(); const want = new Map(SL.map(m => [m.gid, m]));
  for (const [k, o] of lobby.mates) if (!want.has(k) || want.get(k).ch !== o.ch) { lobby.group.remove(o.root); lobby.mates.delete(k); }
  let i = 0; for (const [k, m] of want) { let o = lobby.mates.get(k); if (!o) { const r = new Rig(karModel(m.ch, () => { lobby?.mates?.forEach(o => o.rig.root.parent?.remove(o.rig.root)); lobby?.mates?.clear(); lobbyMates(); }), clipsFrom('Erkek')); r.ds = m.ds; lobiSilah(r, m.w); r.attachHelmet(); r.carry = 'lobi'; r.giy(m.eq); r.play('Idle'); lobby.group.add(r.root); o = { root: r.root, rig: r, eq: '', gid: m.gid, ch: m.ch, w: m.w, yer: i }; lobby.mates.set(k, o); FG?.geldi(m); } if (o.w !== m.w) { o.w = m.w; lobiSilah(o.rig, m.w); } { const e = kodla(m.eq); if (o.eq !== e) { o.eq = e; o.rig.giy(m.eq); } if (o.rig.ds !== m.ds) { o.rig.ds = m.ds; DS.rigUygula(o.rig); } }
    JST?.uzak(m.gid, m.je, o.rig);
    o.yer = i++; } dizil(); }
// sol alt köşede, MS yazısının yanında: pil (telefon bildiriyorsa), grafik düzeyi ve saat; yalnız lobide görünür
var pil = null; navigator.getBattery?.().then(b => { pil = b; b.onlevelchange = b.onchargingchange = durumSatiri; durumSatiri(); }).catch(() => {});
// (123) lobide yalnız çekim çubukları ve pil simgesi: grafik adı, ms ve tarih/saat rakamları kaldırıldı (ms maçta görünür)
function durumSatiri() { const p = $('ldPil'); p.hidden = !pil; if (pil) { p.style.setProperty('--p', pil.level); p.classList.toggle('az', pil.level <= .2 && !pil.charging); p.classList.toggle('sarj', pil.charging); } }
setInterval(() => { if (state === 'lobby') durumSatiri(); }, 10000);
function slotsUi() { const s = document.querySelectorAll('.fslot'), mem = NET.sqPeers;
  const D = Object.keys(FR.list), onl = [...D.filter(g => NET.pres.has(g)).map(g => NET.pres.get(g)), ...D.filter(g => !NET.pres.has(g)).map(g => ({ gid: g, n: FR.list[g].n, kop: 1 }))].filter(v => !mem.some(m => m.gid === v.gid)); let k = 0; $('frSay').textContent = `${D.filter(g => NET.pres.has(g)).length}/${D.length}`;
  s.forEach((b, i) => { const m = mem[i], f = m ? null : onl[k++]; b.classList.toggle('full', !!m); b.classList.toggle('onf', !!f && !f.kop); b.classList.toggle('kop', !!f?.kop); b.dataset.g = f ? f.gid : ''; b.querySelector('.fn')?.remove();
    if (m || f) { const d = document.createElement('div'); const v = m || f; d.className = 'fn rk'; d.innerHTML = `<i></i>${RUTBE.yuz(v.gid, v.n, m ? DS.cerDesen(m.ds) : v.cr)}${KD.rozet(v.kd, 24)}<b></b><small></small>`; if (window.SC_VPS) d.title = KD.kademeAd(v.kd); d.querySelector('i').textContent = (v.n || '?').slice(0, 1).toUpperCase(); { const b = d.querySelector(':scope>b'); b.textContent = v.n; if (v.ul) b.insertAdjacentHTML('afterbegin', bayrak(v.ul)); }
      d.querySelector(':scope>small').textContent = m ? (m.gid === NET.sq?.leader ? '★ Lider' : 'Takımında') : (NET.inv.has(f.gid) ? 'Davet edildi' : '● ' + (SOS?.durum?.(f.gid)[0] || 'Çevrim içi')); if (v.pc) d.insertAdjacentHTML('beforeend', '<em class="pcR">PC</em>'); b.append(d); } });
  const n = incoming().length + (NET.toastFor ? 1 : 0); $('frBadge').textContent = n || ''; $('frBadge').style.display = n ? 'grid' : 'none';
  { const m = !HARITALAR[gosterHr()].arena && !HARITALAR[gosterHr()].yerel && MC.cevrim ? macModu() : 'tekli', n = NET.sq ? sqMembers().length : 1, e = $('otoT'), a = otoAcik(), g = MODLAR[m][1] > n; e.classList.toggle('yok', !g); e.classList.toggle('ac', a); if (g) e.innerHTML = `Oto<s>matik</s> takım: ${a ? 'Açık' : 'Kapalı'}`; } // harita kartında küçük yazı
  $('modEt').textContent = HARITALAR[gosterHr()].yerel ? 'Serbest Çalışma' : !MC.cevrim ? 'Botlarla' : HARITALAR[gosterHr()].arena ? 'Takım Savaşı' : `Klasik - ${macBak() ? 1 : 3}. Şahıs`; durumSatiri();
  if (HARITALAR[gosterHr()].yerel) { $('modeName').textContent = 'Tek Kişilik'; $('startBtn').firstChild.textContent = 'BAŞLAT '; } else if (HARITALAR[gosterHr()].arena) { $('modeName').textContent = (gosterHr() === 'ambar' ? 'Takım 4v4' : 'Arena 8v8') + (NET.sq ? ` (${sqMembers().length}/4)` : ''); $('startBtn').firstChild.textContent = !NET.sq || isLeader() ? 'BAŞLAT ' : NET.hazir ? 'HAZIR ✓ ' : 'HAZIR OL '; } else if (MC.cevrim) { $('modeName').textContent = MODLAR[macModu()][0] + (NET.sq ? ` (${sqMembers().length}/${MODLAR[macModu()][1]})` : ''); $('startBtn').firstChild.textContent = !NET.sq || isLeader() ? 'BAŞLAT ' : NET.hazir ? 'HAZIR ✓ ' : 'HAZIR OL '; } else if (NET.sq) { $('modeName').textContent = `Takım (${sqMembers().length}/4)`; $('startBtn').firstChild.textContent = isLeader() ? 'BAŞLAT ' : NET.hazir ? 'HAZIR ✓ ' : 'HAZIR OL '; } else { $('modeName').textContent = 'Tek Kişilik'; $('startBtn').firstChild.textContent = 'BAŞLAT '; } }
var toastT = 0; /* var: modüller kurulurken de bildirim gösterilebilsin */
function toast(t) { const e = $('toast'); e.textContent = t; e.classList.add('on'); clearTimeout(toastT); toastT = setTimeout(() => e.classList.remove('on'), 2800); }
// ARKADAŞLAR paneli
function frStatus(g) { const v = NET.pres.get(g); return v ? (v.mc || v.st === 'mac' && !v.iz ? ['Maçta', 'mac'] : ['Lobide', 'on']) : ['Çevrim dışı', 'off']; }
function netUi() { if (state === 'lobby' || state === 'load') slotsUi(); LB2?.ciz(); SOS?.ciz(); }
function openFriends() { closePanel(); SOS?.ac('ark'); } // soldan açılan yarım panel: sosyal.js
// lobi kıvılcımları (yangından yükselen közler)
function clearLobby() { SALON.kapat(); FG?.kapat(); if (lobby) { scene.remove(lobby.group); kokSil(lobby.group); { const y = lobby.group.children[0]; y.geometry.dispose(); y.material.dispose(); } /* yer gölgesi */ lobby = null; } sky.visible = true; for (const f of fx) HAVUZ.birak(f.o); fx.length = 0; gfxCtx = 'savas'; }

// ------------------------------------------------------------------ çevrim içi maç (mac.js)
function binSonuc(m) { ARAC.sonuc(m); }
// her silahın kendi kaydı; aynı kaydın üst üste binip makine gibi duyulmaması için atışlar arasında kayıt değişir
// sürgülü tüfekte sürgü, pompalıda pompa sesi: atıştan hemen sonra (yalnız yakından duyulur)
function surguSes(g, yer, u) { const G = GUNS[g]; if (!G?.tek || u && !(u.mag > 0)) return; setTimeout(() => { if (u ? u.gun === g && !u.dead : 1) play(G.sacma ? 'pompa' : 'surgu', yer, yer ? .5 : .42, rand(.97, 1.03), 26, { ref: 2.5 }); }, G.sacma ? 260 : 380); }
const atisKayit = G => G.cesit ? G.snd + ['', '_2', '_3'][Math.random() * G.cesit | 0] : G.snd;
function atisSes(g, mz, sus) { const G = GUNS[g] || GUNS.AKM; const d = mz.distanceTo(camera.position); if (d > 125 && !sus) return void play(G.ozSes ? atisKayit(G) : G.uzak || 'uzak_ates', mz, 1.1, rand(0.92, 1.08), 460, { ref: 26 }); play(atisKayit(G), mz, sus ? 0.25 : 0.9, (G.ozSes ? rand(.975, 1.025) : rand(0.93, 1.05)) * (G.hiz || 1) * (sus ? 1.35 : 1), sus ? 45 : 260, { ref: 6 }); if (G.tek && d < 24) surguSes(g, mz.clone()); }
function motor(v, o, dt = 0.016) { if (o < 0) { if (v.snd && !v.T.siper && !v.T.hava) { v.snd.stop(); v.snd = null; v.devir = 0; } else v.snd?.set(v.pos, 0, .6); return; } ARAC.ses(v, dt); }
const SISLER = sisKur({ scene, camera, tex: smokeTex, TEL: TOUCH, play, perde: $('sisPerde'), karanlik: () => darkness() });
const DROPS = dropKur({ scene, SANDIK, normalized, ASSETS, loop: loopC, play, msg, feed, bulut: sisBulut, player: () => player, T: macT, zemin: (x, z, y) => groundAt(x, z, y), acik: (x, z) => !boxesNear(x, z, 3.2).some(b => b.h > 0.3 && x > b.x0 - 3.2 && x < b.x1 + 3.2 && z > b.z0 - 3.2 && z < b.z1 + 3.2) && !(SEHIR.suda?.(x, z)), kutuEkle: pushBox, kutuSil(b) { const i = boxes.indexOf(b); if (i >= 0) boxes.splice(i, 1); for (const L of bgrid.values()) { const k = L.indexOf(b); if (k >= 0) L.splice(k, 1); } }, sinir: () => [HALF, HALFZ], ozel: () => !!haritaBilgi().hucum, son: () => haritaBilgi().dropSon, bolge: () => BLG.D?.hr && BLG.D.var_ ? { x: BLG.D.hx, z: BLG.D.hz, r: BLG.D.hr } : null, cevrimici: () => MC.acik || AR?.acik, tohum: () => match?.toh || 1, gecer: k => esyaGecer(yerelAd(k)) });
function esyaGeldi() { store.set('profil', prof); refreshProfile(); benDs(); kisiYolla(); if (['inv', 'prof', 'kad'].includes(SAYFA.acik)) SAYFA.yenile(); } // hesaba yeni eşya yazıldı (sandık ya da yönetici)
const ozelMi = () => !!window.SC_ACCT?.ozel || (!window.SC_VPS && ['Ali', 'Esma'].includes(prof.name)); // özel araç/desenler: sunucudaki yetki listesi; tek başına sürümde ad
const YON = yonetimKur({ prof, esc: t => esc(t), toast: t => state === 'lobby' ? toast(t) : msg(t, 3), onayla, geldi: () => esyaGeldi(), lobide: () => state === 'lobby', profil: g => state === 'lobby' ? SAYFA.baska(g) : msg('Profil lobideyken açılır', 2), izle: (g, hr) => state === 'lobby' ? (SAYFA.kapat(), seyret(g, hr || 'canakkale')) : msg('İzlemek için önce maçından ayrıl', 2), yuz: (g, n, c) => RUTBE.yuz(g, n, c), harita: h => HARITALAR[h]?.ad || 'Harita' }); // ban, eşya gönderme, bildirimler, yetkili (yonetim.js)
// el, ayak ve namlu duvarın öbür yüzünden görünmesin (uzuv.js)
const UZUV = uzuvKur({ boxesNear, camera, liste: (() => { const L = [], koy = (n, rig, yaw, yatik, namlu, kapali) => { const o = L[n] ||= {}; o.rig = rig; o.yaw = yaw; o.yatik = yatik; o.namlu = namlu; o.kapali = kapali; }; return () => { let n = 0; const p = player;
  if (p?.rig && p.state === 'ground' && !p.fpp) koy(n++, p.rig, p.yaw + Math.PI, p.stance === 2 || p.downed || !p.alive, p.holstered || p.gun === 'YOK' || !p.alive ? 0 : .5, !!(p.vehicle || p.climb));
  for (const b of units.bots) if (b.rig?.root?.visible) koy(n++, b.rig, b.rig.root.rotation.y + (b.rig.legYaw || 0), b.stance === 2 || b.downed || !b.alive, b.alive && !b.downed ? .4 : 0, !!(b.vehicle || b.climb || b.havada || b.rig.aliT?.on));
  for (const o of NET.mates.values()) if (o.rig?.root?.visible) koy(n++, o.rig, o.rig.root.rotation.y + (o.rig.legYaw || 0), o.m?.g?.dn || o.m?.g?.st === 2, 0, !!(o.m?.g?.vh || o.rig.aliT?.on)); L.length = n; return L; }; })() });
var JST = jestKur({ $, msg, oyuncu: () => player, durum: () => state, lobi: () => lobby, yay: je => sqPres({ je }), emoji: (r, n) => emojiGoster(r, n), emojiYolla: n => MC.acik ? MC.m({ k: 'emj', n }) : emojiGoster(player.rig, n, true), hak: a => !!prof.hk?.includes(a) || !window.SC_VPS, birak: () => { mouseDown = false; }, kask: kaskDegis, inceledi: p => kelebekSac(p.rig, p.gun, 1.9) });
zeminKur((x, z, y) => Math.max(groundAt(x, z, y), boxTopAt(x, z, y)));
const KIRMIZI = kirmiziKur({ $, scene, camera, play: playC, msg, explosion, player: () => player, T: macT, zemin: (x, z, y) => groundAt(x, z, y), cevrimici: () => MC.acik || AR?.acik, acik: () => BLG.acik, sinir: () => [HALF, HALFZ], hedef: () => BLG.D?.hr ? { x: BLG.D.hx, z: BLG.D.hz, r: BLG.D.hr } : null, saha: () => state === 'game' && GIRIS.faz !== 'bekle' });
const KURULU = { $, scene, camera, play: playC, msg, explosion, TOUCH, player: () => player, MC: () => MC, HUCUM: () => HUCUM, state: () => state, groundAt: (x, z, y) => groundAt(x, z, y), rayBoxes: (o, d, u) => rayBoxes(o, d, u).t, setStance: s => setStance(s), holster: v => holster(v), nisanBirak: () => nisanBirak(), ates: () => mouseDown || !!btnHeld.fire, hudYenile: () => updateHud(true), duzen: () => editing, sars(a, t) { shake.a = Math.max(shake.a, a); shake.t = Math.max(shake.t, t); },
  sprite: (tur, v, b, t, op, ek) => ek ? sprite(tur === 'alev' ? flashTex : smokeTex, v, b, t, { add: tur === 'alev', op, ...ek }) : tur === 'alev' ? sprite(flashTex, v, b, t, { add: true, grow: 3 }) : sprite(smokeTex, v, b, t, { color: 0xa9a297, grow: 1.6, vy: .5, op }), kilit1: () => BAK.k, dost: i => MC.uyeler.some(m => m.i === i) || K56.dost(i), isaret: () => NET.mk, obusVeri: () => SEHIR.veriAl?.()?.A?.J, c1915: () => SEHIR.c1915?.(), suDerin: (x, z) => suDerin(x, z), suIz: (x, z, g) => SEHIR.suIz?.(x, z, g), isik: () => SEHIR.isik, buyut: v => { BUYUT = v; }, buyutme: () => BUYUT }, HAVAN = havanKur(KURULU), OBUS = obusKur(KURULU), GEMI15 = gemiKur(KURULU), ROKET15 = roketKur(KURULU); // siper havanı ve topçu mevzisi
const FUZE = fuzeKur({ scene, camera, $, play, loop, msg, vehicles, ASSETS, player: () => player, MC: () => MC, HUCUM: () => HUCUM, los: (a, b) => los(a, b), rayBoxes: (o, d, u) => rayBoxes(o, d, u), groundAt: (x, z, y) => groundAt(x, z, y), explosion, sahada: () => state === 'game' && sahada(), nisan: () => adsOn(), dolum: () => reloadGun(), hud: () => updateHud(true), dost: i => MC.uyeler.some(m => m.i === i) || K56.dost(i),
  yon: o => camera && ((OPTIK.s.ads && OPTIK.tppGec() >= .6) || player.fpp) ? camDir().clone().normalize() : crossPoint(400).sub(o).normalize(), tepme() { KV.atis(player.rig); if (VM.on) vmShot(); OPTIK.atis(2.4); }, sars(a, t) { shake.a = Math.max(shake.a, a); shake.t = Math.max(shake.t, t); }, arac: (o, d, L) => ARAC.isin(o, d, L, player?.vehicle), aracVur: (v, n) => ARAC.canYaz(v, v.can - n),
  sprite: (tur, v, b, t, op) => tur === 'alev' ? sprite(flashTex, v, b, t, { add: true, grow: 3 }) : sprite(smokeTex, v, b, t, { color: 0xb9ae9c, grow: 1.7, vy: .35, op }) });
const HUCUM = hucumKur({ bombaPatla: (...a) => bombaPatla(...a), iz: (q, b, t) => sprite(smokeTex, q, b, t, { color: 0xb9b2a6, grow: .9, vy: .2, op: .55 }), kapali: () => !!SEHIR.yeralti?.(camera.position.x, camera.position.z, camera.position.y), scene, camera, cift: () => SEHIR.ucak1915?.(), play: playC, loop: loopC, msg, explosion, normalized, ASSETS, mermi: (a, b) => tracer(a, b, 'M249'), toz: v => impact(v, 'toprak'), duman: (v, r) => sprite(smokeTex, v, r, 1.8, { color: 0x2a2623, grow: .5 }), player: () => player, T: macT, zemin: (x, z, y) => groundAt(x, z, y), cevrimici: () => MC.acik || AR?.acik, acik: () => !!haritaBilgi().hucum || (TEST && location.search.includes('hucum')), sinir: () => [HALF, HALFZ], hedef: () => BLG.D?.hr && BLG.D.var_ ? { x: BLG.D.hx, z: BLG.D.hz, r: BLG.D.hr } : null, suda: (x, z) => !!SEHIR.suda?.(x, z), saha: () => state === 'game' && GIRIS.faz !== 'bekle' });
const AGS = aracSecKur({ arkada: v => [...units.bots, ...NET.mates.values()].some(o => o.vehicle === v && (o.koltuk | 0) > 1), $, THREE, scene, camera, player: () => player, arac: ARAC, prof, MC: () => MC, play, msg, ozel: () => ozelMi(), kaydet: () => saveProf(), duzen: () => editing, dene: () => EGT.acik, az: () => gfxDuzey() < 2 }); // maçta araç görünümü (aracsec.js)
yerKur({ $, duzen: () => editing }); // araçta ve gemide düğmeler üst üste binmesin (yer60.js)
const BIL = bildirKur({ $, MC: () => MC, GOS, esc: t => esc(t), msg, state: () => state, player: () => player, duzenle: () => editing, kutu, EK, ozel: id => !!(editing ? edWork : settings.hudP)?.[id], birak: () => { mouseDown = btnHeld.fire = aimHeld = false; for (const k in keys) keys[k] = false; } }); // oyuncu bildirme (bildir.js)
const OYAZ = oyunYazKur({ dokunma: TOUCH, yuz: (g, n) => RUTBE.yuz(g, n), kart: g => RUTBE.kucuk(g), $, MC: () => MC, SOS: () => SOS, FR, NET, RENK: GOS.RENK, esc: t => esc(t), msg, play, state: () => state, ad: g => known(g)?.n || FR.list[g]?.n || 'Arkadaşın', duzenle: () => document.body.classList.contains('editing'), birak: () => { mouseDown = btnHeld.fire = aimHeld = false; for (const k in keys) keys[k] = false; } });
const TAKIP = takipKur({ $, V3, MC: () => MC, GIRIS: () => GIRIS, GOS, RENK: GOS.RENK, player: () => player, msg, esc: t => esc(t), paraAc: () => openChute() });
DS.desenKur({ normalized, renderer, SILAH, ASSETS, camera, scene, benim: () => 1 }); DS.benimKur(DS.kodla(prof, ozelMi())); // kendi desenlerin tam boy, ötekiler yarım boy doku if (Bellek.duzey > 1) DS.boyKur(.5);
const DUS = dusmanKur({ $, GOS, units, player: () => player, state: () => state, get MC() { return MC; }, takimli: () => !AR.acik && macModu() !== 'tekli', olay: (...a) => TAK.olay(...a), ben: () => NET.gid, menzil: () => GUNS[player.gun]?.range || 200, gorur: (o, u) => { const q = u.pos.clone(); q.y += u.stance === 2 ? 0.3 : 1.2; return los(o, q) && !(SISLER.L.length && SISLER.kapali(o, u.pos)); } });
// yaralı arkadaşın yardım çağrısı: yazı, ses, üstünde ve haritada yanıp sönen işaret
const SBOMBA = siperBombaKur({ scene, camera, play: playC, explosion, iz: (q, b, t) => sprite(smokeTex, q, b, t, { color: 0xc9c2b4, grow: .8, vy: .25, op: .5 }), HUCUM: () => HUCUM, tel: TOUCH }); // siperbomba126.js
function yardimGel(i) { for (const o of NET.mates.values()) if (o.m?.i === i && o.m.g?.dn && player) { o.yrdT = performance.now(); msg(`${o.m.n} yardım istiyor · ${Math.round(o.rig.root.position.distanceTo(player.pos))} m`, 3); play('yardim_et', null, .95); return; } }
const MC = macKur({ emoji: (r, n, ben) => emojiGoster(r, n, ben), get perde() { return !!yukPerde.t0; }, yukYazi: t => yukYazi(t), get SONUC() { return SONUC; }, get C55() { return C55; }, get K56() { return K56; }, get ATESKES() { return ATESKES; }, get KAPI() { return KAPI; }, get CAM() { return CAM; }, yardim: i => yardimGel(i), get DUS() { return DUS; }, ul: ulkem, get yaz() { return OYAZ; }, kokSil, oldurEfekt, get arena() { return AR; }, arac: ARAC, DS, SERIT, macaDon: () => macaDon(), karModel: (ch, f) => karModel(ch, f, false), THREE, scene, camera, Unit, Rig, Vehicle, $, NET, TAK, GIRIS, GOS, SANDIK, get DROPS() { return DROPS; }, get KIRMIZI() { return KIRMIZI; }, get HUCUM() { return HUCUM; }, get FUZE() { return FUZE; }, get HAVAN() { return HAVAN; }, get SBOMBA() { return SBOMBA; }, mateYer: i => { for (const o of NET.mates.values()) if (o.m?.i === i) return o.rig.root.position; }, get OBUS() { return OBUS; }, get GEMI15() { return GEMI15; }, get ROKET15() { return ROKET15; }, kamoGiy, get uniAcik() { return uni55.acik; }, uniDus: (r, d) => uniDus(r, d), uniBot: () => uni55.acik ? uniBot(Rig, CLIPS) : null, telAl: (L, tam) => SEHIR.telAl?.(L, tam), units, vehicles, loot, ANIM_ID, GUN_ID, GUNS, ASSETS, KV, IKZ, TOUCH, prof, clamp, rand, msg, feed, play, muzzle, tracer, uzakAtis, hitMarker, coz, esc: t => esc(t), player: () => player, state: () => state, CLIPS: () => CLIPS, gst, lamba: () => false, nisan: () => adsOn() || ELD.acik, nvg: () => nvgOn, gozluk: gozlukGuncelle, groundAt, zemin(x, z, y) { const h = groundAt(x, z, y + 0.4); return Math.abs(h - y) < 1 ? h : y; }, sahada, spawnLoot, lootSil, esyaGecer: k => esyaGecer(yerelAd(k)), pickUp, ekDegisti, durbun: DB, yuvaUi, updateHud, izle, seyret, endMatch, toLobby, toast, revivePlayer, silahAd, silahDusur: u => silahDusur(u, false), binSonuc, atisSes, motor,
  takip: TAKIP, sisAc(v) { const i = nades.findIndex(n => n.sis && n.m.position.distanceTo(v) < 12); if (i >= 0) { scene.remove(nades[i].m); nades.splice(i, 1); } SISLER.ekle(v); },
  bayilttim: () => HAYKIR.bayilt(), throwNade: (o, d, tur, ds) => throwNade(o, d, null, true, tur, ds), efektAt: (p, id) => EFEKT.at(p, id), vurEfekt, patla(v, r) { let k = -1, m = 9; nades.forEach((n, i) => { if (n.sis) return; const d = n.m.position.distanceTo(v); if (d < m) { m = d; k = i; } }); if (k >= 0) { scene.remove(nades[k].m); nades.splice(k, 1); } explosion(v, r, 0, null); }, actBitti(t) { if (act) { act = null; if (t) msg(t, 1.2); } }, liderBasladi() { toast('Lider maçı başlattı'); $('startBtn').onclick(true); }, vizilti(m) { play('mermi_vizilti', player.pos.clone().add(new V3(rand(-1.5, 1.5), 1.6, rand(-1.5, 1.5))), 0.6); },
  adim() {}, sarjorSes, kelebekSac });
const C55 = can55Kur({ lobi: () => onayla('Maçtan ayrılmak istediğine emin misin?', 'LOBİYE DÖN', () => lobiyeGec()), $, scene, silahVer: (g, mr, yd) => { const p = player; if (!p || !GUNS[g] || !ASSETS[g]) return ''; p.slots[0] = g; mermiEkle(p.ammo, g, mr, yd); silahSec(g); DB.sifirla(p); yuvaUi(); updateHud(true); return SILAH[g].ad; } /* (158) ikinci canda sunucunun verdiği silah */, camera, Rig, CLIPS: () => CLIPS, karModel: (ch, f) => karModel(ch, f, false), coz, kokSil, NET, GIRIS, GOS, CESET, ASSETS, normalized, THREE, zemin: groundAt, MC: () => MC, player: () => player, state: () => state, setState: s => { state = s; }, msg, feed, play }); // Çanakkale: doğma hakkı, revir, kişisel uçak, roller
const K56 = kale56Kur({ $, scene, camera, MC: () => MC, GOS, DUS: () => DUS, player: () => player, state: () => state, veri: () => { const A = SEHIR.veriAl?.()?.A; return A?.KALE?.k || A?.J?.KALE15 || null; } /* 1915 haritasında ortadaki büyük kale */, units, arena: () => AR, msg, play, esc: t => esc(t), TUS, TOUCH }); // karargâh: kalkan, duyuru, ortaklık
const ZAFER = zaferKur({ scene, camera, Rig, CLIPS: () => CLIPS, karModel: (ch, f) => karModel(ch, f, false), coz, kokSil, kamoGiy, ASSETS, play, SESLER, zemin: groundAt, suda: (x, z) => !!SEHIR.suda?.(x, z), uygun: () => !!player, forma: () => AR.acik ? (r, eq) => AR.giydir(r, eq, AR.tk) : null, isin: (o, d, m) => rayBoxes(o, d, m).t, cali: (x, z, r) => !!SEHIR.caliVar?.(x, z, r), kapali: () => AR.acik, disarda: (x, z) => buyukH && z < BEK_Z && SEHIR.sinir(x, z) > 0 || Math.abs(x) > HALF - 1.5 || Math.abs(z) > HALFZ - 1.5,
  engel: (x, z, y) => boxesNear(x, z, 1).some(b => b.h > y + .3 && x > b.x0 - .5 && x < b.x1 + .5 && z > b.z0 - .5 && z < b.z1 + .5), duman: (v, r) => { for (let i = 0; i < 7; i++) sprite(smokeTex, v.clone().add(new V3(rand(-.35, .35), rand(-.05, .15), rand(-.35, .35))), r * rand(.6, 1.3), rand(.7, 1.5), { color: 0x9a8263 }); },
  bos: () => { mouseDown = false; for (const k in keys) keys[k] = false; }, gizle: () => [player?.rig.root, dog?.rig?.root, ...[...NET.mates.values()].map(o => o.rig.root), ...(AR.acik ? units.bots.map(b => b.rig?.root) : [])],
  takim: () => { const L = [{ no: TAK.no(NET.gid) || 1, al: player.alive, ch: benimKar(prof.char), eq: prof.eq, kamo: player.kamo | 0, ad: prof.name, yer: player.pos, yaw: player.yaw }]; if (AR.acik) return [L[0], ...MC.K.filter(k => k && k.tk === AR.tk && k.gid !== NET.gid).sort((a, b) => (a.b ? 1 : 0) - (b.b ? 1 : 0)).slice(0, 3).map(k => ({ ch: k.ch || benimKar(prof.char), eq: k.b ? {} : k.eq, ad: k.n, yer: player.pos }))]; /* arenada takımın ilk dördü */ if (MC.acik) for (const u of MC.uyeler) { const o = [...NET.mates.values()].find(o => o.m?.gid === u.gid), q = o?.rig.root.position || u.g; L.push({ no: u.no || 9, al: !!(u.g?.al && q), ch: u.ch, eq: u.eq, kamo: MC.KAMO?.[u.i] | 0, ad: u.n, yer: q, yaw: o?.rig.root.rotation.y ?? u.g?.r }); } return L.filter(k => k.yer).sort((a, b) => b.al - a.al || a.no - b.no); } }); // zafer töreni: bayrak, selam, türkü
// maç sonu: LOBİYE DÖN düğmesi ve tam ekran sonuç sayfası (sonuc57.js)
const SONUC = sonucKur({ rp: L => RPS.macHtml(L), $, KD, EK, NET, GUNS, GUN_ID, prof, renderer, Rig, karModel: (ch, f) => karModel(ch, f, false), lobiSilah, kokSil, RENK: GOS.RENK, CLIPS: () => CLIPS, esc: t => esc(t), foto: () => foto(), TAK: () => TAK, MC: () => MC, arena: () => AR, player: () => player, state: () => state, ortam: () => scene.environment, kamoGiy: (r, k) => kamoGiy(r, k), tut: (r, dt) => holdWeapon(r, 0, dt), benDs: () => DS.kodla(prof, ozelMi()), zaman: dt => { DS.ZAMAN.value = (DS.ZAMAN.value + dt) % 3600; }, kutla: S => RUTBE.kutla(S), lobiye: () => toLobby(),
  bos() { CUB.sifirla(); mouseDown = false; for (const k in keys) keys[k] = false; joy.x = joy.y = 0; joy.auto = false; }, bitir() { MC.iztYok = true; if (ZAFER.acik) return ZAFER.gec(); ZAFER.yapildi = true; endMatch(!!MC.sonuc?.won); }, // tören sürerken basıldı: tören biter, sayfa açılır
  cizim() { ZAFER.perde(); gfxCtx = 'lobi'; applyQuality(); baseExposure = 1.15; renderer.toneMappingExposure = pozlama(baseExposure * settings.bright); }, sessiz() { document.exitPointerLock?.(); const t = SESLER.AC?.currentTime; for (const g of ['silah', 'adim', 'arac', 'ortam']) SESLER.cikis(g)?.gain.setTargetAtTime(0, t, .25); SESLER.muzik(true); }, sesGeri() { for (const g of ['silah', 'adim', 'arac', 'ortam']) SESLER.cikis(g)?.gain.cancelScheduledValues(0); SESLER.duzey(); } });
const masaKoy = (kind, x, y, z, aci, id) => { if (kind[0] === 'w' && !ASSETS[kind.slice(2)]) return; lootEkle({ m: yerTut(x, y, z), kind, n: kind === 'm_Fuzeatar' ? 2 : kind.startsWith('m_') ? 130 : 1, id, tembel: 1, masa: 1, aci, yer: [x, y, z] }); };
const EGT = egitimKur({ scene, $, player: () => player, units, vehicles, get Vehicle() { return Vehicle; }, loot, masaKoy, spawnBotAt, GUNS, msg: (...a) => msg(...a), play, updateHud, feed }); // Eğitim Alanı (egitimui.js)
const AR = arenaKur({ loot, pickUp: l => pickUp(l), masaKoy(kind, x, y, z, aci, id) { if (kind[0] === 'w' && !ASSETS[kind.slice(2)]) return; lootEkle({ m: yerTut(x, y, z), kind, n: kind.startsWith('m_') ? 130 : 1, id, tembel: 1, masa: 1, aci, yer: [x, y, z] }); }, kolYenile() { VM.armsCh = null; }, yerTemizle() { for (const l of loot) lootSil(l); loot.length = 0; YERDE.gizle(); }, kokSil, THREE, $, TOUCH, TUS, GUNS, SILAH, prof, GOS, NET, MC: () => MC, player: () => player, state: () => state, setState: s => { state = s; }, kartAdi, durbun: DB, yuvaUi, updateHud, msg, toast: t => toast(t), play, esc: t => esc(t), izle, endMatch }); // 8v8 arena (arenaui.js)
const SOH = sohbetKur({ $, settings, saveSet: () => saveSet(), ctx: () => initAudio(), de: t => state === 'lobby' ? toast(t) : msg(t, 2), takimVar: () => !!NET.sq || (MC.acik && MC.uyeler.length > 0), macVar: () => MC.acik && !!player, /* ölünce de ses sürer */ mesafe: g => MC.mesafe(g), NET, uyeler: () => MC.acik ? MC.uyeler : NET.sqPeers, ad: g => (MC.acik && MC.K.find(k => k?.gid === g)?.n) || NET.sqPeers.find(m => m.gid === g)?.n || 'Oyuncu ' + g, esc: t => esc(t), acikMi: a => { NET.mic = a; }, duzenle: () => editing, kutu, ucakta: () => player?.state === 'ucak' }), SES = { get acik() { return SOH.acik; }, kapa: () => SOH.kapat(), konusuyor: g => SOH.konusuyor(g) };
var ODA = odaKur({ $, NET, HARITALAR, esc: t => esc(t), toast: t => toast(t), play, kopyala: (t, y) => kopyala(t, y), state: () => state, cevrim: () => MC.cevrim, arkadaslar: () => [...new Set([...Object.keys(FR.list), ...NET.sqPeers.map(m => m.gid)])].filter(g => NET.pres.has(g)).map(g => { const v = NET.pres.get(g); return { gid: g, n: v.n, mac: v.st === 'mac' }; }), onYukle: h => onYukle(h).catch(() => {}), profil: g => SAYFA.baska(g) }); // özel odalar (odaui.js)
// arkadaşlar, son oynananlar, istekler ve yazışma
var SOS = sosyalKur({ onayla: (a, b, f) => onayla(a, b, f), yuz: (g, n) => RUTBE.yuz(g, n, known(g)?.cr), izle: g => seyret(g), ajans: () => AJANS.D.d?.a, ajansCek: () => AJANS.cek().then(() => SOS.ciz()), ajansAc: () => SAYFA.ac('aj'), oyuncuKarti: g => SAYFA.baska(g), NET, FR, prof, settings, saveSet: () => saveSet(), esc: t => esc(t), toast, play, known, incoming, sendReq, acceptReq, rejectReq, removeFr, inviteFr, joinSquad, leaveSquad, makeCode, sqMembers, isLeader, netUi, lobbyMates, frStatus, kopyala, yayinla: () => pubNow(), state: () => state, kop: m => kopUye(m),
  kart(r) { if (!known(r.gid)) NET.docs.set(r.gid, { gid: r.gid, n: cleanName(r.n), lv: r.lv || 1, fr: [], rd: [], inv: [], sq: null, st: 'lobi', ok: true }); return known(r.gid); },
  davetSor(m) { const t = $('invToast'), k = m.g + ':' + m.sq; if (NET.sq?.code === m.sq || NET.ignInv.has(k) || !/^[a-z0-9]{8}$/.test(m.sq)) return; NET.toastFor = k; t.querySelector('b').textContent = cleanName(m.n); t.classList.add('on'); play('esya_al', null, 0.6); $('invYes').onclick = () => { t.classList.remove('on'); NET.toastFor = ''; joinSquad(m.sq, m.g); }; $('invNo').onclick = () => { NET.ignInv.add(k); t.classList.remove('on'); NET.toastFor = ''; }; } });
// lobide ayak hizasındaki adlar, isim menüsü, mikrofon/hoparlör butonları (lobiad.js)
var LB2 = lobi152Kur({ $, prof, esc: t => esc(t), toast: t => toast(t), store, NET, THREE, ASSETS, loadSet, lobby: () => lobby, ARAC: () => ARAC, foto: () => foto(), ulke: () => ulkem(), klan: () => AJANS.D.d?.a, kopuk: () => NET.sq ? (NET.kopuk || []).filter(o => Date.now() - o.kopT < 200000 && !NET.sqPeers.some(m => m.gid === o.gid)) : [], yuz: (g, n) => RUTBE.yuz(g, n, ''), rp: () => ({ sv: RPS.D.H?.sv || 0, hak: RPS.D.H?.d === 'acik' && RPS.D.H.b > 0 }), rpAc: () => RPS.acilir() ? SAYFA.ac('rp') : toast('RP yakında açılacak'), ozel: () => ozelMi(), bagli: () => window.SC_PING ? !!SC_PING.bagli : NET.st === 'bagli', ac: (k, t) => SAYFA.ac(k, t), arkadas: ist => { openFriends(); if (ist) SOS?.ac('ist'); }, otoDegis: () => HRS.doldurDegis(), kisi: () => dizN(), vlobi: () => lobby?.hv || VLOBI }); // lobinin yeni görünüşü (lobi152.js)
SOS.ozelGeldi = (g, q) => OYAZ.ozel(g, q); SOS.dmDegisti = () => OYAZ.yenile();
const lbV = new V3();
var FG = fatihGirKur({ NET, lobi: () => lobby, durum: () => state, yer: o => dizYer((o.yer || 0) + 1), lider: () => isLeader(), kn: () => KD.kno(prof), ad: () => cleanName(prof.name), esc: t => esc(t), az: () => gfxDuzey('lobi') < 2 || matchMedia('(prefers-reduced-motion:reduce)').matches, acik: () => !!SAYFA?.acik, rozet: () => KD.rozet(100, 62), fanfar: () => RUTBE.fanfar(), tuval: canvasTex, bos: () => { const e = document.elementFromPoint(EK.W * .5, EK.H * .45); return !e || e === canvas || !!e.closest('#lobby'); } }); // Fatih'in lobiye girişi (fatihgir.js)
var LBA = lobiAdKur({ ul: ulkem, kn: () => KD.kno(prof), klan: () => { const a = AJANS.D.d?.a; return a ? klanDuz({ a: a.ad, r: a.ben, l: [a.lg?.s, a.lg?.r, a.lg?.z] }) : null; }, NET, esc: t => esc(t), toast, SOH: () => SOH, hopKapali: () => !!settings.hopKapali, lider: () => isLeader(), yz: o => window.SC_NET.yz(o), profil: g => g === NET.gid ? SAYFA.ac('prof') : SAYFA.baska(g),
  uyeler: () => { const L = NET.sq ? [sqMembers()[0], ...sahneL()] : []; return L.length ? L : [{ gid: NET.gid || prof.id, n: cleanName(prof.name), me: true }]; },
  ayril: () => leaveSquad().then(() => { SOS.ciz(); toast('Odadan ayrıldın'); }), konusuyor: g => g !== (NET.gid || prof.id) ? SOH.konusuyor(g) : SOH.acik && (SOH.tur === 'livekit' ? SOH.konusuyor(g) : SOH.konusabilir), cevrim: () => window.SC_PING ? !!SC_PING.bagli : NET.st === 'bagli',
  yansit(g, bas) { /* bas: 1 baş, 0 diz altı (isim kutusunun üst kenarı) */ if (state !== 'lobby' || !lobby || SAYFA.acik) return null; let r = null, arka = false; if (g === (NET.gid || prof.id)) r = lobby.stage; else for (const o of lobby.mates?.values() || []) if (o.gid === g) { r = o.root; arka = o.arka; } if (!r) return null; /* arkadakilerin kutusu bel, öndekilerinki diz hizasında: üst üste binmez */ lbV.set(r.position.x, (lobby.h || 1.8) * (bas ? 1.017 : arka ? .57 : .285), r.position.z).project(camera); return [(lbV.x + 1) / 2 * EK.W, (1 - lbV.y) / 2 * EK.H]; } }); setInterval(() => { if (state === 'game' || state === 'spec') takimMik(NET.gid, LBA.konusuyor); }, 200);
// uygulama kapanıp açıldıysa süren maça dönülebilir
// arkadaşının süren maçını izle: lobideyken ya da başka bir maçı izlerken
function seyret(g, hr) { const v = hr ? { mc: [0, hr] } /* yönetici ve yetkili: bildirilen oyuncunun maçı */ : NET.pres.get(g); if (!v?.mc) return toast('Arkadaşın şu an maçta değil'); if (state === 'spec' && MC.B?.sey) toLobby(); if (state !== 'lobby') return; closePanel(); SOS.kapat(); MC.sey = { g, hr: v.mc[1] }; macaGir(); }
// maçı süren arkadaşlar (izlenen hariç): izleme şeridindeki geçiş butonları
const seyirlik = () => Object.keys(FR.list).filter(g => g !== MC.B?.sey && NET.pres.get(g)?.mc).slice(0, 5).map(g => ({ g, n: known(g)?.n || FR.list[g].n }));
function macaDon() { const m = MC.cevrim && MC.don(); if (!m || state !== 'lobby') return; if (BEKCI.geriDon()) { MC.donT = true; toast('Maçına geri dönülüyor…'); return macaGir(); } /* (133) telefon oyunu maç ortasında kapattıysa sormadan geri döner */ if (MC.donSor === m.mi && $('panel').classList.contains('on')) return; MC.donSor = m.mi;
  panel(`<h2>MAÇIN DEVAM EDİYOR</h2><p>${MODLAR[String(m.mod).replace(/1$/, '')]?.[0] || ''} maçından çıktın ama maç hâlâ sürüyor. Kaldığın yerden devam edebilirsin. Lobiyi seçersen maçtan ayrılırsın.</p><div class="row"><button id="mdA">LOBİ</button><button class="gold" id="mdD">MAÇA TEKRAR GİR</button></div>`);
  $('mdA').onclick = () => { MC.birak(); closePanel(); }; $('mdD').onclick = () => { closePanel(); MC.donT = true; macaGir(); }; }
// ------------------------------------------------------------------ başlangıç
const bellekDuzeyi = () => bellekKur(settings.bellek || DUZEY[gfxDuzey('savas')].doku > 1 || (navigator.deviceMemory || 8) <= 3 ? 2 : TOUCH || TEST && location.search.includes('telefon') ? 1 : 0, gfxDuzey('savas') === ULTRA);
async function boot() {
  if (BEKCI.coktu && !settings.bellek) { settings.bellek = true; store.set('ayarlar', settings); }
  Bellek.ben = () => benimKar(prof.char);
  bellekDuzeyi(); dokuKur(renderer, TOUCH || TEST && location.search.includes('telefon'));
  resize(); bindTouch(); refreshProfile(); applySettings(); netInit().catch(() => { NET.st = 'yok'; netUi(); });
  if (settings.gyroMode !== 'kapali' && typeof DeviceMotionEvent?.requestPermission !== 'function') enableGyro(); // iPhone izni yalnız dokunuşla verir: ilk dokunuşta sorulur
  if (DEPO.var_ || DEPO.uyg) $('indirBtn').style.display = '';
  if (window.SC_KABUK?.paket) await enCok(DEPO.say().catch(e => console.warn('[paket]', e)), 5000);
  const gerek = [...LOBBY_SET, ...(benimKar(prof.char) !== 'Can' ? [benimKar(prof.char)] : []), ...(prof.eq?.kopek ? ['Kopek'] : [])];
  lodYukle(); heykelHazirla(); for (;;) { try { await loadSet(gerek, 'lobi', yukGoster(0, 92)); break; } catch (e) { await new Promise(r => yukHata(e, r)); } }
  YUK.bitti(); state = 'lobby'; buildLobby(); showScr('lobby'); applyHud(settings.hudP);
  frame(); window.SC_KABUK?.bildir?.('hazir'); // uygulama: yeni sürüm sorunsuz açıldı, eskisi silinebilir
  if (BEKCI.coktu) toast('Son maçta telefonun belleği doldu; bellek tasarrufu açıldı');
  // oyun dosyalarını arka planda önceden indir
  onYukle(settings.harita).then(() => { MC.yuklu = true; if (MC.cevrim) sqPres(); }).catch(() => {}); macaDon(); PEND.Kopek?.then(lobiKopek, () => {});
}
try { if ('serviceWorker' in navigator && window.top === window && (!window.claude || window.SC_VPS) && !window.Capacitor && location.protocol === 'https:') navigator.serviceWorker.register('sw.js', { updateViaCache: 'none' }).catch(() => {}); } catch {}
if (TEST) window.__dok = { get kat() { return [...new Set([...fgrid.values()].flat())]; }, get ganimet() { return HLOOT; }, get X() { return HALF; }, get Z() { return HALFZ; }, haritaSec, dunyaKur }; // sunucu çarpışma verisi (sehir.json.gz, vadi.json.gz) buradan dökülür
document.addEventListener('click', e => { if (e.target.closest?.('button,.tile,.chip,.lpan') && (state === 'lobby' || state === 'end')) play(e.target.closest('.gold,#startBtn') ? 'ui_onay' : 'ui_tik', null, 0.5); }, true);
if (TEST) window.__scL = { rutbe152: () => RUTBE, RPS, EMJ, KEL, saveProf, rpm: () => import('./rpmodel.js'), BEKCI, kalite137: kalite, patlat133: explosion, sehir126: () => SEHIR, haykir126: () => HAYKIR, sbomba: () => SBOMBA, lobiyeGec, DSEC, look, CIHAZ115: CIHAZ, sprite115: (t, ...a) => sprite(t === "duman" ? smokeTex : flashTex, ...a), mateRows115: () => mateRows(), NET115: NET, zemin100: CESET_C.zemin, DAL, ONH, setStance, al98, kalkar98, collide, pushBox98: b => pushBox(b), pushFloor110: f => pushFloor(f), boxTopAt110: (x, z, y) => boxTopAt(x, z, y), CESET, KSINIR, get MRD() { return MRD; }, spawnLoot, reloadGun: () => reloadGun(), get ALI103() { return ALI103; }, CUB, KAM, GBK105: GBK, gozBas, gozBirak, get kamAli() { return kamAli; }, get fgrid105() { return fgrid; }, boxesNear, tabanFov: () => tabanFov(), Rig, clips: () => CLIPS, pozAra: { geri: pozGeri, uygula: pozUygula }, kalite, sivilDurum, openSettings, pushBox, setLobbyChar, uniYukle, SONUC, ELD, spawnBotAt, SALON, HAVAN, OBUS, GEMI15, ROKET15, TELSIZ, TEMPO, ISI, get K56() { return K56; }, KL56, get C55() { return C55; }, uni55, uniDurum, kask55, ZAFER, ISK, GOLGE, kamoGiy, HUCUM, FUZE, KAPI, CAM, GBK, THREE, get AGS() { return AGS; }, DUS, zipla: () => jump(), KOVAN, YERDE, atesBas: v => { mouseDown = v; }, get FG() { return FG; }, get LBA() { return LBA; }, KOS_K, refreshProfile: () => refreshProfile(), lobbyMates: () => lobbyMates(), UZUV, collide, merdivenAlti, get fgrid() { return fgrid; }, get KIRMIZI() { return KIRMIZI; }, get OYAZ() { return OYAZ; }, get BIL() { return BIL; }, seyret: g => seyret(g), pubNow: () => pubNow(), get AR() { return AR; }, get loot() { return loot; }, pickUp: l => pickUp(l), ATES, VMA, IKZ, yuvaSec, silahAl, silahOto, muzzle, tracer, get JST() { return JST; }, BMBC, BMB, nades, heykelAsker, uzakAtis, impact, YM, yumruk, elHal, holster, switchGun, elUi, DOK, lookTs, kullan, updateCamera, TIRMAN, jump, updatePlayer, playerGround, rayBoxes, boxesNear, boxes, groundAt, DB, DR, OPTIK, vmCam, vmScene, adsOn, spawnLoot, loot, camera, scene, SCOPES, saveSet, EFEKT, SERIT, SANDIK, bicakAl, bicakBak, knife, joy, ARAC, ARACLAR, vehicles, collide, get keys() { return keys; }, get btnHeld() { return btnHeld; }, get aim() { return aimHeld; }, set aim(v) { aimHeld = v; }, set ates(v) { mouseDown = v; }, feed, SERIT, DS, KD, vmGun, VM, lootModel, SISLER, TAKIP, SOS, SESLER, SOH, zeminAd, basisAn, ortamSes, MC, joinSquad, macaGir, pickUp, throwNade, shoot, SEHIR, useVehicle, get mapCv() { mapCv || buildMapCanvas(); return mapCv; }, saveSet, SANDIK, updateBot, startAct, updateVehicle, evAkis, evHucre, get evSay() { return evSay; }, HARITA, SES, TAK, GIRIS, GOS, BLG, haritaSec, dunyaKur, vekiller, sahada, inisYeri, endMatch, toLobby, get state() { return state; }, get player() { return player; }, units, openChute, camera, useVehicle, ekModel, yelekModel, CANTA, spawnLoot, loot, NET, FR, slotsUi, get SAYFA() { return SAYFA; }, get lobby() { return lobby; }, prof, settings, EK, openEditor, giyim: { KATALOG }, SAATT, gozlukGuncelle, toggleNvg, set saat(v) { clockH = v; }, get saat() { return clockH; }, get nvg() { return [nvgOn, nvgK]; }, Parasut, Rig, normalized, ASSETS, clipsFrom, KV, holdWeapon, loadSet, GAME_SET, LOBBY_SET, GUNS, THREE, scene, renderer, knife, setStance };
window.claude?.hot?.ready ? window.claude.hot.ready(() => boot()) : boot();

// SON CEPHE – uygulama açılışı (Windows, Android, iPhone). Bu sayfa güncellemeyle değişmez: hep uygulamanın içinden gelir.
// Yerel dosyalar ve sürüm denetlenir; yeni sürüm yoksa hiçbir güncelleme yazısı çıkmadan oyuna geçilir. Yeni sürüm varsa "Oyunu güncelle" ekranı çıkar.
// Maç sırasında bu sayfa hiç açılmaz; oyunu maçtayken kapatıp açan oyuncu da güncellemeyi hemen görür.
import { surumYaz } from './guncelle.js';
const $ = s => document.querySelector(s), yazi = $('#kpYazi'), cubuk = $('.kpCub i'), mb = b => (b / 1048576).toLocaleString('tr', { minimumFractionDigits: 1, maximumFractionDigits: 1 });
const yaz = (t, o, alt = '') => { yazi.textContent = t; if (alt) { const s = document.createElement('small'); s.textContent = alt; yazi.append(s); } if (o !== undefined) cubuk.style.transform = `scaleX(${o})`; };
const el = (ad, sinif, t) => { const e = document.createElement(ad); if (sinif) e.className = sinif; if (t !== undefined) e.textContent = t; return e; };
function sec(parca, D) { return new Promise(r => { yazi.textContent = ''; yazi.append(...parca); const k = el('span', 'dgm'); for (const [ad, v, bos] of D) { const b = el('button', 'btn ince' + (bos ? ' bos' : ''), ad); b.type = 'button'; b.onclick = () => { k.querySelectorAll('button').forEach(x => { x.disabled = true; }); r(v); }; k.append(b); } yazi.append(k); if (matchMedia('(pointer:fine)').matches) k.firstChild.focus({ preventScroll: true }); }); }
const sor = (t, D) => { cubuk.style.transform = 'scaleX(0)'; return sec([el('span', 'hata', t)], D); };
// "Yeni sürüm 31.1 (sende 31.0)"
function yeniEkran(yeni, eski, alt, D = []) { cubuk.style.transform = 'scaleX(0)'; const y = surumYaz(yeni), e = surumYaz(eski), b = el('b', 'surum', y && y !== e ? 'Yeni sürüm ' + y : 'Yeni güncelleme hazır'); if (e) b.append(el('i', '', ` (sende ${e})`)); return sec([b, el('small', '', alt)], [['Oyunu güncelle', 1], ...D]); }
const depo = { al: k => { try { return localStorage.getItem(k); } catch { return null; } }, bir: k => { try { const v = sessionStorage.getItem(k); sessionStorage.removeItem(k); return v; } catch { return null; } }, koy: (k, v) => { try { sessionStorage.setItem(k, v); } catch {} } };
const P = new URLSearchParams(location.search), onar = P.has('onar'); let onayli = !!depo.bir('sc_onay') || onar; // lobide "Oyunu güncelle"ye basıldıysa bir daha sorulmaz
const macta = false; // (78) maç yarıda kapatılmış olsa da güncelleme hemen gösterilir; maç sunucuda sürer, güncellemeden sonra dönülür
function ilerle({ inen, toplam, asama }) { const o = toplam ? Math.min(1, inen / toplam) : 0; if (asama === 'kur') return yaz('Kuruluyor…', 1, 'Dosyalar doğrulandı'); if (asama === 'dogrula') return yaz('Doğrulanıyor…', 1, 'İnen dosya denetleniyor'); yaz(onar ? 'Dosyalar onarılıyor…' : 'Güncelleme iniyor…', o, `${mb(inen)} / ${mb(toplam)} MB · %${Math.floor(o * 100)}`); }
async function onay({ yeni, eski, boy, kalan }) { if (!onayli) { await yeniEkran(yeni, eski, kalan < boy ? `${mb(kalan)} MB kaldı · inen kısım saklandı` : `${mb(boy)} MB inecek · yalnız değişen dosyalar`); onayli = true; } yaz('Güncelleme başlıyor…', 0); return true; }
const ayar = async () => { try { const a = await (await fetch('/acilis/ayar.json')).json(); return a.sunucu || depo.al('sc_sunucu') || ''; } catch { return ''; } };
async function uc() { const W = window.SC_KABUK; if (W?.tur === 'windows') return { ac: tam => W.acilis(tam, ilerle, onay, macta), adres: id => `/o/${id}/index.html` }; const { kur, yolVar } = await import('./capacitor.js'); if (!await yolVar()) return null; const g = await kur(await ayar()); return { ac: tam => g.ac({ tam, ilerle, onay, atla: macta }), adres: id => `/o/${id}/index.html` }; }
// Android: uygulamanın kendisi (APK) yenilendiyse. Son adımda Android'in kurulum ekranı açılır; sistem sessiz kuruluma izin vermez.
async function uygulama() {
  let M; try { M = await import('./apk.js'); } catch { return; } if (macta || !M.apkVar()) return; const a = await M.apkBak(await ayar()); if (!a) return;
  const devam = [['Bu Sürümle Devam Et', 0, 1]]; if (!onayli && !await yeniEkran(a.ad, a.eski, `Uygulama yenileniyor · ${mb(a.boy)} MB · hesabın ve ilerlemen kalır`, devam)) return; onayli = false;
  for (;;) try { yaz('Güncelleme başlıyor…', 0); await M.apkIndir(a, ilerle); break; } catch (e) {
    if (e?.tur === 'imza') { const s = await sor('Bu telefondaki uygulama eski imzayla kurulmuş; üstüne kurulamıyor. Yeni uygulamayı indir, eskisini silip yenisini kur. Bu yalnız bir kez gerekir. Silmeden önce kullanıcı adını ve şifreni bildiğinden emin ol.', [['İndirme Sayfasını Aç', 1], ...devam]); if (s) location.href = a.sayfa; else return; await new Promise(r => setTimeout(r, 1500)); continue; }
    const t = e?.tur === 'disk' ? 'Telefonda yeterli yer yok. Biraz yer açıp tekrar dene.' : e?.tur === 'dosya' || e?.tur === 'surum' ? 'Yeni uygulama doğrulanamadı, kurulmadı.' : 'Güncelleme tamamlanamadı. İnen kısım saklandı, kaldığı yerden sürer.'; if (!await sor(t, [['Tekrar Dene', 1], ...devam])) return; }
  for (;;) {
    if (!await M.izinVar()) { const s = await sec([el('b', 'surum', 'Kurulum izni'), el('small', '', 'Android bunu bir kez ister: açılan ekranda "Bu kaynaktan izin ver"i aç, sonra geri dön.')], [['İzin Ekranını Aç', 1], ...devam]); if (!s) return; try { await M.izinAc(); } catch {} for (let i = 0; i < 600 && !await M.izinVar(); i++) { await new Promise(r => setTimeout(r, 500)); if (i > 6 && !document.hidden) break; } continue; }
    try { await M.kur(); } catch {}
    cubuk.style.transform = 'scaleX(1)'; if (!await sec([el('b', 'surum', 'Kurulum hazır'), el('small', '', 'Açılan Android ekranında "Güncelle" ya da "Kur"a bas. Bitince "Aç" de; hesabın açık kalır.')], [['Kurulum Ekranını Aç', 1], ...devam])) return; }
}
async function basla() {
  let u; try { if (!onar) await uygulama(); } catch (e) { console.error(e); } try { u = await uc(); } catch (e) { console.error(e); } if (!u) return location.replace('/oyun/index.html'); // güncelleme köprüsü yok: uygulamanın içindeki sürüm açılır
  yaz(onar ? 'Dosyalar denetleniyor…' : 'Başlatılıyor…', .15);
  for (;;) { let s; try { s = await u.ac(onar); } catch (e) { console.error(e); if (await sor('Oyun dosyaları eksik ya da bozuk. İnternete bağlanıp tekrar dene.', [['Tekrar Dene', 1], ['Yine de Aç', 0, 1]])) { yaz('Başlatılıyor…', .1); continue; } return location.replace('/oyun/index.html'); }
    if (s.kabuk && !macta) { await sor(/iPhone|iPad|Macintosh/.test(navigator.userAgent) && window.Capacitor ? 'SON CEPHE’nin yeni iPhone uygulaması (IPA) çıktı. iPhone uygulamanın kendini yenilemesine izin vermez; yeni IPA’yı kurman gerekir. Hesabın aynen kalır.' : 'SON CEPHE’nin yeni uygulaması çıktı. Yeni uygulamayı kur; hesabın ve ilerlemen aynen kalır.', [['Bu Sürümle Devam Et', 0]]); }
    else if (s.durum === 'kaldi') { const disk = s.hata?.tur === 'disk'; if (await sor(disk ? 'Güncelleme için yer yok ya da dosya yazılamadı. Biraz yer açıp tekrar dene.' : 'Güncelleme tamamlanamadı. İnen kısım saklandı, kaldığı yerden sürer.', [['Tekrar Dene', 1], ['Eski Sürümle Aç', 0, 1]])) { yaz('Başlatılıyor…', .1); continue; } }
    if (s.ad) depo.koy('sc_ad', s.ad); if (s.sunucu && s.sunucu !== s.id && !macta) depo.koy('sc_sor', s.sunucu); /* açılamayan ya da inemeyen sürüm bu oturumda lobide yeniden sorulmaz */ yaz('Başlatılıyor…', .2); return location.replace(u.adres(s.id)); }
}
basla();

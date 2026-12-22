// SON CEPHE – uygulama açılışı (Windows, Android, iPhone). Bu sayfa güncellemeyle değişmez: hep uygulamanın içinden gelir.
// Yerel dosyalar ve sürüm denetlenir; değişiklik yoksa hiçbir indirme yazısı çıkmadan oyuna geçilir. Maç sırasında bu sayfa hiç açılmaz.
const $ = s => document.querySelector(s), yazi = $('#kpYazi'), cubuk = $('.kpCub i'), mb = b => (b / 1048576).toLocaleString('tr', { minimumFractionDigits: 1, maximumFractionDigits: 1 });
const yaz = (t, o, alt = '') => { yazi.textContent = t; if (alt) { const s = document.createElement('small'); s.textContent = alt; yazi.append(s); } if (o !== undefined) cubuk.style.transform = `scaleX(${o})`; };
const sor = (t, D) => new Promise(r => { yazi.textContent = ''; const h = document.createElement('span'); h.className = 'hata'; h.textContent = t; yazi.append(h, document.createElement('br')); for (const [ad, v, bos] of D) { const b = document.createElement('button'); b.className = 'btn ince' + (bos ? ' bos' : ''); b.textContent = ad; b.onclick = () => r(v); yazi.append(b); } });
const onar = new URLSearchParams(location.search).has('onar');
function ilerle({ inen, toplam }) { yaz(onar ? 'Dosyalar onarılıyor…' : 'Güncelleniyor…', toplam ? inen / toplam : 0, `${mb(inen)} / ${mb(toplam)} MB · yalnız değişen dosyalar iniyor`); }
async function uc() { const W = window.SC_KABUK; if (W?.tur === 'windows') return { ac: tam => W.acilis(tam, ilerle), adres: id => `/o/${id}/index.html` }; const { kur, yolVar } = await import('./capacitor.js'); if (!await yolVar()) return null; const g = await kur(); return { ac: tam => g.ac({ tam, ilerle }), adres: id => `/o/${id}/index.html` }; }
async function basla() {
  let u; try { u = await uc(); } catch (e) { console.error(e); } if (!u) return location.replace('/oyun/index.html'); // güncelleme köprüsü yok: uygulamanın içindeki sürüm açılır
  if (onar) yaz('Dosyalar denetleniyor…', .15);
  for (;;) { let s; try { s = await u.ac(onar); } catch (e) { console.error(e); if (await sor('Oyun dosyaları eksik ya da bozuk. İnternete bağlanıp tekrar dene.', [['Tekrar Dene', 1], ['Yine de Aç', 0, 1]])) { yaz('Başlatılıyor…', .1); continue; } return location.replace('/oyun/index.html'); }
    if (s.kabuk) { await sor('SON CEPHE’nin yeni uygulaması çıktı. Yeni uygulamayı kur; hesabın ve ilerlemen aynen kalır.', [['Bu Sürümle Devam Et', 0]]); }
    else if (s.durum === 'kaldi') { const disk = s.hata?.tur === 'disk'; if (await sor(disk ? 'Güncelleme için yer yok ya da dosya yazılamadı. Biraz yer açıp tekrar dene.' : 'Güncelleme tamamlanamadı. İnen kısım saklandı, kaldığı yerden sürer.', [['Tekrar Dene', 1], ['Eski Sürümle Aç', 0, 1]])) { yaz('Başlatılıyor…', .1); continue; } }
    yaz('Başlatılıyor…', .2); return location.replace(u.adres(s.id)); }
}
basla();

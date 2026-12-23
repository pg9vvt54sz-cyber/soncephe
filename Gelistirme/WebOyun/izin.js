// SON CEPHE – mikrofon ve hareket sensörü izinleri.
// Tarayıcının kendi izin penceresinde site adresi yazar; bunu sayfa değiştiremez. Bu yüzden önce oyunun kendi penceresi neyin neden istendiğini söyler.
// Uygulamada (APK/IPA) izin penceresini telefon "Son Cephe" adıyla açar; burada ek pencere gösterilmez.
const METIN = {
  mik: ['Mikrofon', 'Son Cephe, takım arkadaşlarınla sesli konuşman için mikrofonunu kullanmak istiyor.', 'Mikrofon yalnız sen açınca çalışır; ses kaydedilmez.', 'M12 15a4 4 0 0 0 4-4V6a4 4 0 0 0-8 0v5a4 4 0 0 0 4 4zM5 11a7 7 0 0 0 14 0M12 18v4M8 22h8'],
  hareket: ['Jiroskop', 'Son Cephe, telefonu çevirerek nişan alman için hareket sensörünü kullanmak istiyor.', 'İstediğin zaman Ayarlar’dan kapatabilirsin.', 'M8 3h8a1 1 0 0 1 1 1v16a1 1 0 0 1-1 1H8a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1zM3 8c-1.300 2.500-1.300 5.500 0 8M21 8c1.300 2.500 1.300 5.500 0 8'] };
const oku = k => { try { return localStorage.getItem('sc_izin_' + k); } catch { return null; } }, yaz = k => { try { localStorage.setItem('sc_izin_' + k, '1'); } catch {} };
let acik = null;
export const izinAcik = () => !!acik;
// is(): DEVAM düğmesine dokunulan anda çalışır (iPhone hareket iznini yalnız dokunuş sırasında verir). Sonuç: is() dönüşü ya da reddetme hatası.
export function izinIste(tur, is) {
  if (window.SC_APP || oku(tur)) return is();
  if (acik) return Promise.reject(Object.assign(new Error('izin penceresi zaten açık'), { name: 'AbortError' }));
  const [ad, m1, m2, yol] = METIN[tur];
  return new Promise((res, rej) => { const d = acik = document.createElement('div'); d.className = 'izin'; d.setAttribute('role', 'dialog'); d.setAttribute('aria-modal', 'true'); d.setAttribute('aria-label', 'Son Cephe · ' + ad + ' izni');
    d.innerHTML = `<div><header><img src="img/ikon192.png" alt=""><b>SON CEPHE</b></header><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="${yol}"/></svg><p>${m1}</p><small>${m2} Sıradaki pencerede “İzin Ver”e dokun.</small><footer><button data-h>ŞİMDİ DEĞİL</button><button data-e class="gold">DEVAM</button></footer></div>`;
    const bit = () => { d.remove(); acik = null; }; for (const e of ['touchstart', 'touchend', 'pointerdown', 'mousedown']) d.addEventListener(e, q => q.stopPropagation());
    d.querySelector('[data-h]').onclick = () => { bit(); rej(Object.assign(new Error('izin verilmedi'), { name: 'NotAllowedError', vaz: true })); };
    d.querySelector('[data-e]').onclick = () => { bit(); yaz(tur); let r; try { r = is(); } catch (e) { return rej(e); } Promise.resolve(r).then(res, rej); }; document.body.append(d); });
}
// iPhone: oyunun sesi telefonun sessiz anahtarından etkilenmesin; mikrofon açıkken konuşma düzenine geçilir (yoksa mikrofon susar)
export function sesOturum(mik) { try { if (navigator.audioSession) navigator.audioSession.type = mik ? 'play-and-record' : 'playback'; } catch { /* eski iOS */ } }
// mikrofon akışı; izin daha önce verildiyse pencere açılmaz
export async function mikAl(ses) { let var_ = false; try { var_ = (await navigator.permissions.query({ name: 'microphone' })).state === 'granted'; } catch {} const al = async () => { sesOturum(true); try { return await navigator.mediaDevices.getUserMedia({ audio: ses }); } catch (e) { sesOturum(false); throw e; } }; return var_ ? al() : izinIste('mik', al); }

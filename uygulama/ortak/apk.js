// SON CEPHE – Android uygulamasının kendisini (APK) yenileme. Yalnız kabuk değişince gerekir; oyun dosyaları zaten parça parça güncellenir (guncelle.js).
// Sunucudaki /indir/surum.json: { bicim, kod, ad, boy, sha, dosya, paket }. İndirme, doğrulama ve kurulum ekranı: yerel/android/ApkKur.java
import { tabanAl } from './guncelle.js';
const N = (m, o = {}) => window.Capacitor.nativePromise('ApkKur', m, o), bekle = ms => new Promise(r => setTimeout(r, ms));
export const apkVar = () => { const C = window.Capacitor; return !!C?.nativePromise && (C.getPlatform ? C.getPlatform() === 'android' : /Android/.test(navigator.userAgent)) && (C.PluginHeaders || []).some(p => p.name === 'ApkKur'); };
export function bilgiUygun(o) { return !!o && o.bicim === 1 && Number.isInteger(o.kod) && o.kod > 0 && Number.isInteger(o.boy) && o.boy > 0 && o.boy < 6e8 && /^[0-9a-f]{64}$/.test(o.sha || '') && /^[A-Za-z0-9_][A-Za-z0-9_.-]{0,80}\.apk$/.test(o.dosya || '') && o.paket === 'com.soncephe.oyun'; }
// Kurulu olandan yeni bir uygulama varsa { ad, eski, boy, ... }; yoksa ya da öğrenilemezse null
export async function apkBak(sunucu, sure = 4000) {
  const taban = tabanAl(sunucu); if (!taban || !apkVar()) return null; let B; try { B = await N('bilgi'); } catch { return null; }
  const ac = new AbortController(), z = setTimeout(() => ac.abort(), sure);
  try { const r = await fetch(taban + 'indir/surum.json', { cache: 'no-store', credentials: 'omit', redirect: 'error', signal: ac.signal }); if (!r.ok) return null; const o = JSON.parse((await r.text()).slice(0, 4000)); if (!bilgiUygun(o)) return null; if (!(o.kod > B.kod)) { N('temizle').catch(() => {}); return null; } return { ...o, eski: B.ad, url: taban + 'indir/' + o.dosya, sayfa: taban + 'indir/index.html' }; }
  catch { return null; } finally { clearTimeout(z); }
}
// İndirir ve doğrular; bitince kurulum ekranı açılabilir. Hata: { tur: ag | disk | dosya | imza | surum, msj }
export async function apkIndir(a, ilerle) {
  await N('indir', { url: a.url, sha: a.sha, boy: a.boy });
  for (;;) { const d = await N('durum'); if (d.asama === 'hazir') return; if (d.asama === 'hata') throw { tur: d.tur, msj: d.yazi }; ilerle({ asama: d.asama, inen: d.inen, toplam: d.toplam || a.boy }); await bekle(250); }
}
export const izinVar = async () => (await N('durum')).izin === true, izinAc = () => N('izinAc'), kur = () => N('kur');

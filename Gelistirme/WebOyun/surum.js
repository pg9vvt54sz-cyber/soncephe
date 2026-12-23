// SON CEPHE – yeni sürüm bildirimi. Oyun açıkken yeni sürüm yayınlanırsa yalnız LOBİDE "Oyunu güncelle" ekranı çıkar; maçta, eşleşirken ve yüklenirken hiç sorulmaz, sunucuya bile bakılmaz.
// Uygulama ilk açılışta aynı ekranı kendisi gösterir (uygulama/ortak/acilis.js); indirme, doğrulama ve kurma orada olur. Tarayıcıda sayfa yenilenince yeni sürüm gelir.
export const surumYaz = ad => { const m = /^(\d+(?:\.\d+)*)(?:-(\d+))?$/.exec(String(ad || '').trim()); return m ? m[1] + (+m[2] > 1 ? '.' + m[2] : '') : String(ad || '').slice(0, 24); };
const O = { al: k => { try { return sessionStorage.getItem(k); } catch { return null; } }, koy: (k, v) => { try { sessionStorage.setItem(k, v); } catch {} } }, L = { al: k => { try { return localStorage.getItem(k); } catch { return null; } }, koy: (k, v) => { try { v === null ? localStorage.removeItem(k) : localStorage.setItem(k, v); } catch {} } };
export function surumKur(C) { // C: lobide(), macta(), kaydet() → söz
  const HS = window.SC_HS, KB = window.SC_KABUK, uyg = !!window.SC_APP; if (!HS?.api) return { bak() {} };
  let ben = /^\/o\/([0-9a-f]{16})\//.exec(location.pathname)?.[1] || null, benAd = O.al('sc_ad') || '', son = 0, sure = 0, d = null, mesgul = false;
  if (uyg && !ben) return { bak() {} }; // güncellemesiz açılmış uygulama: içindeki sürüm kullanılır
  const kapat = () => { d?.remove(); d = null; };
  function goster(b, alt, dugme, is) { kapat(); d = document.createElement('div'); d.id = 'surumE'; d.innerHTML = '<div role="dialog" aria-modal="true" aria-labelledby="surumB"><img src="img/amblem.png" alt=""><h2 id="surumB"></h2><p></p><div class="surumD"><button type="button" class="s0">Sonra</button><button type="button" class="s1 gold"></button></div></div>'; d.querySelector('h2').textContent = b; d.querySelector('p').textContent = alt; const y = d.querySelector('.s1'); y.textContent = dugme; d.querySelector('.s0').onclick = kapat; y.onclick = () => { y.disabled = true; is(); }; document.body.append(d); y.focus({ preventScroll: true }); }
  async function guncelle() { d.querySelector('p').textContent = 'Oyun yeniden açılıyor…'; await Promise.race([Promise.resolve(C.kaydet?.()).catch(() => {}), new Promise(r => setTimeout(r, 2500))]); window.__sorma = 1; O.koy('sc_onay', '1'); // açılış ekranı ikinci kez sormadan indirmeye başlar
    if (KB?.yenidenAc) return KB.yenidenAc(); try { await Promise.race([navigator.serviceWorker?.getRegistration().then(r => r?.update()), new Promise(r => setTimeout(r, 1500))]); } catch {} location.reload(); }
  async function bak(zorla) {
    if (mesgul || d || !C.lobide() || document.hidden || (!zorla && Date.now() - son < 60000)) return; mesgul = true; son = Date.now();
    try { const s = await HS.durum(), p = s?.pk; if (!p || !/^[0-9a-f]{16}$/.test(p.id)) return; if (!ben) { ben = p.id; benAd = p.ad; return; } // tarayıcı: sayfa az önce sunucudan geldi
      if (p.id === ben || O.al('sc_sor') === p.id || !C.lobide()) return; O.koy('sc_sor', p.id); // aynı sürüm bir açılışta bir kez sorulur
      const y = surumYaz(p.ad), e = surumYaz(benAd); goster(y && y !== e ? 'Yeni sürüm ' + y + (e ? ` (sende ${e})` : '') : 'Yeni güncelleme hazır', uyg ? 'Yalnız değişen dosyalar iner. Hesabın açık kalır.' : 'Sayfa yenilenir. Hesabın açık kalır.', 'Oyunu güncelle', guncelle); }
    catch {} finally { mesgul = false; } }
  // Eski Android uygulaması (APK) kendini yenileyemez: yeni uygulama bir kez elle kurulur, sonrakiler uygulamanın içinden iner.
  async function eskiApk() {
    const P = window.Capacitor; if (!P?.nativePromise || P.getPlatform?.() !== 'android' || (P.PluginHeaders || []).some(p => p.name === 'ApkKur') || Date.now() - (+L.al('sc_apk_sor') || 0) < 864e5 || !C.lobide() || d) return;
    try { const kok = HS.api.replace(/api\/$/, ''); if (!/^https:|^http:\/\/127\.0\.0\.1:/.test(kok)) return; const r = await fetch(kok + 'indir/surum.json', { cache: 'no-store', credentials: 'omit' }); if (!r.ok) return; const o = await r.json(); if (o?.bicim !== 1 || !(o.boy > 0) || !C.lobide() || d) return; L.koy('sc_apk_sor', String(Date.now()));
      goster('Yeni Android uygulaması', `Yeni uygulama güncellemeleri kendi içinden indirip kurar (${Math.round(o.boy / 1048576)} MB). Bir kez elle kurman gerekir: indir, telefonundaki eski SON CEPHE’yi sil, yenisini kur, giriş yap. Silmeden önce kullanıcı adını ve şifreni bildiğinden emin ol; ilerlemen sunucuda durur.`, 'İndirme sayfasını aç', () => { kapat(); location.href = kok + 'indir/index.html'; }); } catch {} }
  setInterval(() => { const l = C.lobide(); if (d && !l) kapat(); sure++; if (C.macta()) { if (sure % 5 === 0) L.koy('sc_mac_t', String(Date.now())); } else if (sure % 5 === 0 && L.al('sc_mac_t')) L.koy('sc_mac_t', null); if (l && sure % 150 === 0) bak(); }, 2000); // sc_mac_t: maç yarıda kapanırsa açılış ekranı güncelleme sormadan maça döndürür
  document.addEventListener('visibilitychange', () => { if (!document.hidden) setTimeout(bak, 1200); });
  addEventListener('sc-acct', () => { setTimeout(() => bak(true), 1500 + Math.random() * 3500); }); /* lobi açıldığında ilk bağlantı çoktan kurulmuştur */ // sunucu yeniden başladıysa (güncelleme) bağlantı geri gelince
  if (!ben) HS.durum().then(s => { if (!ben && /^[0-9a-f]{16}$/.test(s?.pk?.id)) { ben = s.pk.id; benAd = s.pk.ad; } }).catch(() => {}); // tarayıcı: açık sayfanın sürümü daha lobi açılmadan öğrenilir
  setTimeout(() => bak(true), 6000); setTimeout(eskiApk, 9000);
  return { bak };
}

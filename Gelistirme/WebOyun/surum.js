// SON CEPHE – yeni sürüm bildirimi. Oyun açıkken yeni sürüm yayınlanırsa ne maçta ne lobide bir şey sorulur (v45); oyuncu oyunu kapatıp açınca ya da arka plandan dönünce görür.
// Uygulama ilk açılışta aynı ekranı kendisi gösterir (uygulama/ortak/acilis.js); indirme, doğrulama ve kurma orada olur. Tarayıcıda sayfa yenilenince yeni sürüm gelir.
export const surumYaz = ad => { const m = /^(\d+(?:\.\d+)*)(?:-(\d+))?$/.exec(String(ad || '').trim()); return m ? m[1] + (+m[2] > 1 ? '.' + m[2] : '') : String(ad || '').slice(0, 24); };
const O = { al: k => { try { return sessionStorage.getItem(k); } catch { return null; } }, koy: (k, v) => { try { sessionStorage.setItem(k, v); } catch {} } }, L = { al: k => { try { return localStorage.getItem(k); } catch { return null; } }, koy: (k, v) => { try { v === null ? localStorage.removeItem(k) : localStorage.setItem(k, v); } catch {} } };
export function surumKur(C) { // C: lobide(), macta(), kaydet() → söz
  const HS = window.SC_HS, KB = window.SC_KABUK, uyg = !!window.SC_APP; if (!HS?.api) return { bak() {} };
  let ben = /^\/o\/([0-9a-f]{16})\//.exec(location.pathname)?.[1] || null, sure = 0, d = null;
  L.koy('sc_mac_t', null); // (78) maç yarıda kapatılsa bile açılış ekranı güncellemeyi atlamaz (eski uygulamalar bu işarete bakar, artık yazılmaz)
  if (uyg && !ben) return { bak() {} }; // güncellemesiz açılmış uygulama: içindeki sürüm kullanılır
  const kapat = () => { d?.remove(); d = null; };
  function goster(b, alt, dugme, is) { kapat(); d = document.createElement('div'); d.id = 'surumE'; d.innerHTML = '<div role="dialog" aria-modal="true" aria-labelledby="surumB"><img src="img/amblem.png" alt=""><h2 id="surumB"></h2><p></p><div class="surumD"><button type="button" class="s0">Sonra</button><button type="button" class="s1 gold"></button></div></div>'; d.querySelector('h2').textContent = b; d.querySelector('p').textContent = alt; const y = d.querySelector('.s1'); y.textContent = dugme; d.querySelector('.s0').onclick = kapat; y.onclick = () => { y.disabled = true; is(); }; document.body.append(d); y.focus({ preventScroll: true }); }
  // Eski Android uygulaması (APK) kendini yenileyemez: yeni uygulama bir kez elle kurulur, sonrakiler uygulamanın içinden iner.
  async function eskiApk() {
    const P = window.Capacitor; if (!P?.nativePromise || P.getPlatform?.() !== 'android' || (P.PluginHeaders || []).some(p => p.name === 'ApkKur') || Date.now() - (+L.al('sc_apk_sor') || 0) < 864e5 || !C.lobide() || d) return;
    try { const kok = HS.api.replace(/api\/$/, ''); if (!/^https:|^http:\/\/127\.0\.0\.1:/.test(kok)) return; const r = await fetch(kok + 'indir/surum.json', { cache: 'no-store', credentials: 'omit' }); if (!r.ok) return; const o = await r.json(); if (o?.bicim !== 1 || !(o.boy > 0) || !C.lobide() || d) return; L.koy('sc_apk_sor', String(Date.now()));
      goster('Yeni Android uygulaması', `Yeni uygulama güncellemeleri kendi içinden indirip kurar (${Math.round(o.boy / 1048576)} MB). Bir kez elle kurman gerekir: indir, telefonundaki eski SON CEPHE’yi sil, yenisini kur, giriş yap. Silmeden önce kullanıcı adını ve şifreni bildiğinden emin ol; ilerlemen sunucuda durur.`, 'İndirme sayfasını aç', () => { kapat(); location.href = kok + 'indir/index.html'; }); } catch {} }
  setInterval(() => { const l = C.lobide(); if (d && !l) kapat(); if (l && bekler) gec(); }, 2000);
  // (78) Oyun arka plandan geri açılınca sürüm hemen denetlenir. Yeni sürüm varsa lobide hemen, maçtaysa maç bitip lobiye dönünce açılış ekranına geçilir (orada iner). Aynı sürüm bu oturumda bir kez denenir: inemezse döngüye girmez.
  let bekler = null, sonBak = 0, bakiyor = false;
  async function gec() { const s = bekler; bekler = null; if (!s || O.al('sc_don') === s) return; O.koy('sc_don', s); try { await Promise.race([C.kaydet(), new Promise(r => setTimeout(r, 1500))]); } catch {} if (uyg && KB?.yenidenAc) KB.yenidenAc(); else location.reload(); }
  async function denetle() { if (bakiyor || Date.now() - sonBak < 5000) return; bakiyor = true; sonBak = Date.now();
    try { let y; if (uyg) { const r = await fetch(HS.api.replace(/api\/$/, '') + 'paket.json', { cache: 'no-store', credentials: 'omit' }); if (r.ok) { y = (await r.json()).surum; if (y === ben || y === O.al('sc_sor')) y = null; } }
      else { const m = document.querySelector('meta[name=sc-surum]')?.content, r = await fetch(location.pathname, { cache: 'no-store' }); if (m && r.ok) { y = /name="sc-surum" content="([0-9a-f]+)"/.exec(await r.text())?.[1]; if (y === m) y = null; } }
      if (y) { bekler = y; if (C.lobide()) gec(); } } catch {} finally { bakiyor = false; } }
  document.addEventListener('visibilitychange', () => { if (!document.hidden) denetle(); });
  setTimeout(eskiApk, 9000);
  return { bak() {} };
}

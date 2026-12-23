// SON CEPHE – Windows uygulaması (Electron ana süreci).
// Oyunun bütün dosyaları bu bilgisayardan okunur (soncephe://oyun); sunucuya yalnız hesap, maç, ses ve değişen dosyalar için bağlanılır.
import { app, BrowserWindow, Menu, dialog, ipcMain, net, powerSaveBlocker, protocol, safeStorage, screen, session, shell } from 'electron';
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
import { Guncelleyici } from './ortak/guncelle.js'; import { nodeDepo, ozetle } from './ortak/node-depo.js'; import { yolCoz, aralik, tur, BOYLAR } from './yardimci.js';

const B = path.dirname(fileURLToPath(import.meta.url)), DENE = !app.isPackaged, KOKEN = 'soncephe://oyun', WWW = app.isPackaged ? path.join(process.resourcesPath, 'www') : process.env.SC_WWW || path.join(B, 'www');
app.setName('SON CEPHE'); if (process.platform === 'win32') app.setAppUserModelId('com.soncephe.oyun');
app.setPath('userData', (DENE && process.env.SC_VERI) || path.join(app.getPath('appData'), 'SON CEPHE'));
if (!app.requestSingleInstanceLock()) app.exit(0); // ikinci kez açılırsa açık olan pencere öne gelir
Menu.setApplicationMenu(null); // menü yok: Ctrl+W, Ctrl+R, F5, F12, Ctrl +/- gibi tarayıcı kısayolları da yok; Ctrl ve W oyunda çalışır

const S = (...a) => app.commandLine.appendSwitch(...a);
S('force_high_performance_gpu'); // iki ekran kartlı dizüstünde güçlü olan
S('disable-renderer-backgrounding'); S('disable-backgrounding-occluded-windows'); // öne başka pencere gelince maç bağlantısı kısılmasın (lobide kısma sürer, bkz. macta)
S('disable-features', 'CalculateNativeWinOcclusion,HardwareMediaKeyHandling'); S('autoplay-policy', 'no-user-gesture-required');

protocol.registerSchemesAsPrivileged([{ scheme: 'soncephe', privileges: { standard: true, secure: true, supportFetchAPI: true, corsEnabled: true, stream: true, codeCache: true } }]);

const VERI = app.getPath('userData'), GK = path.join(VERI, 'gunluk.txt'); fs.mkdirSync(VERI, { recursive: true });
function gunluk(m) { const s = `${new Date().toISOString()} ${m}\n`; if (DENE) process.stdout.write('[kabuk] ' + s); try { if (fs.existsSync(GK) && fs.statSync(GK).size > 512e3) fs.renameSync(GK, GK + '.eski'); fs.appendFileSync(GK, s); } catch {} }
process.on('uncaughtException', e => gunluk('yakalanmamış hata ' + (e?.stack || e))); process.on('unhandledRejection', e => gunluk('yakalanmamış söz ' + (e?.stack || e)));

// ---------------------------------------------------------------- yerel dosyalar ve güncelleme
let AYAR = { sunucu: '', surum: '' }; try { AYAR = JSON.parse(fs.readFileSync(path.join(WWW, 'acilis', 'ayar.json'), 'utf8')); } catch {}
const PAKET = path.join(WWW, 'oyun'), D = nodeDepo(path.join(VERI, 'oyun'), PAKET), G = new Guncelleyici({ D, ozetle, sunucu: AYAR.sunucu, gunluk, getir: (u, o) => net.fetch(u, o) });
let macta = false; const saglam = new Map(), onariyor = new Map(), bekleyen = new Map(); // saglam: bu oturumda özeti doğrulanan dosyalar; bekleyen: maç bitince onarılacaklar
// Etkin sürümün dosyası: ilk okunuşta özeti denetlenir. Bozuksa yalnız o dosya sunucudan yeniden alınır; maç sürerken hiçbir şey indirilmez, onarım maç sonuna kalır.
async function surumDosyasi(y) {
  const v = G.etkin?.dosyalar[y]; if (!v) return fs.promises.readFile(path.join(PAKET, y)); const [, sha] = v, depo = D.yol('depo/' + sha);
  const oku = async f => { let b; try { b = await fs.promises.readFile(f); } catch { return null; } if (saglam.get(f) === sha) return b; if (await ozetle(b) === sha) { saglam.set(f, sha); return b; } gunluk('bozuk dosya: ' + y); return null; };
  let b = (G.rota[y] ? null : await oku(path.join(PAKET, y))) || await oku(depo); if (b) return b;
  if (macta) { bekleyen.set(y, v); throw new Error('bozuk; maç bitince onarılacak'); }
  await (onariyor.get(sha) || onar(y, v)); b = await oku(depo); if (!b) throw new Error('onarılamadı'); return b;
}
function onar(y, [boy, sha]) { const s = (async () => { await D.sil('depo/' + sha); await G.dosyaIndir({ y, boy, sha }); if (!G.rota[y]) { G.rota[y] = sha; if (!G.S.onar.includes(y)) G.S.onar.push(y); await G.durumYaz(); } gunluk('onarıldı: ' + y); })().finally(() => onariyor.delete(sha)); onariyor.set(sha, s); return s; }
const CSP = "default-src 'self' blob: data:; script-src 'self' 'unsafe-inline' 'wasm-unsafe-eval' blob:; style-src 'self' 'unsafe-inline'; connect-src 'self' blob: data: https: wss: http: ws:; img-src 'self' blob: data:; media-src 'self' blob: data: mediastream:; worker-src 'self' blob:; object-src 'none'; base-uri 'none'; form-action 'none'; frame-src 'none'";
async function sun(istek) {
  const c = yolCoz(istek.url); if (!c || !/^(GET|HEAD)$/.test(istek.method)) return new Response('Bulunamadı', { status: 404 }); let b;
  try { b = c.ana === 'surum' ? await surumDosyasi(c.yol) : await fs.promises.readFile(path.join(c.ana === 'paket' ? PAKET : WWW, c.yol)); } catch (e) { gunluk(`dosya verilemedi: ${c.ana} ${c.yol} ${e.message}`); return new Response('Bulunamadı', { status: 404 }); }
  const h = { 'Content-Type': tur(c.yol), 'X-Content-Type-Options': 'nosniff', 'Cache-Control': 'no-cache', 'Accept-Ranges': 'bytes' }; if (c.yol.endsWith('.html')) h['Content-Security-Policy'] = CSP;
  const a = aralik(istek.headers.get('range'), b.length); if (a === 'yok') return new Response(null, { status: 416, headers: { ...h, 'Content-Range': `bytes */${b.length}` } }); if (a) return new Response(b.subarray(a[0], a[1] + 1), { status: 206, headers: { ...h, 'Content-Range': `bytes ${a[0]}-${a[1]}/${b.length}`, 'Content-Length': String(a[1] - a[0] + 1) } });
  return new Response(b, { headers: { ...h, 'Content-Length': String(b.length) } });
}

// ---------------------------------------------------------------- pencere
// Üç görünüm: tam ekran, kenarlıksız pencere (ekranı kaplar, Alt+Tab'da küçülmez), pencere. tam: şu an tam ekran mı; kenarsiz: tam ekrandan çıkınca kenarlıksız mı.
// Kenarlık pencere açılırken belirlenir: pencere ↔ kenarlıksız geçişinde pencere (ve sayfa) yeniden açılır, bu yüzden maçta yapılamaz.
const PF = path.join(VERI, 'pencere.json'); let P = { tam: true, coz: 0, w: 1280, h: 720, kenarsiz: false, vsync: true }; try { P = { ...P, ...JSON.parse(fs.readFileSync(PF, 'utf8')) }; } catch {}
const VSYNC = P.vsync !== false; if (!VSYNC) { S('disable-gpu-vsync'); S('disable-frame-rate-limit'); } // yalnız açılışta verilebilir; kare hızını oyunun FPS sınırı tutar
const pYaz = () => { try { fs.writeFileSync(PF, JSON.stringify(P)); } catch {} }; let W = null, uyanik = null, bekci = null, cokme = [], cikiyor = false;
const ekran = () => { const d = W ? screen.getDisplayMatching(W.getBounds()) : screen.getPrimaryDisplay(); return { d, w: Math.round(d.size.width * d.scaleFactor), h: Math.round(d.size.height * d.scaleFactor) }; };
const boylar = () => { const { workAreaSize: a } = ekran().d; return BOYLAR.filter(([w, h]) => w <= a.width && h <= a.height); };
const pDurum = () => { const e = ekran(); return { tam: P.tam, kenarsiz: P.kenarsiz, vsync: P.vsync !== false, vsyncSimdi: VSYNC, coz: P.coz, w: P.w, h: P.h, ekran: { w: e.w, h: e.h }, boylar: boylar() }; };
const boyVer = () => { if (W.kenarsiz) return W.setBounds(ekran().d.bounds); if (W.isMaximized()) W.unmaximize(); W.setContentSize(P.w, P.h); W.center(); };
function tamEkran(v) { P.tam = v; pYaz(); if (W.isFullScreen() === v) return Promise.resolve(); return new Promise(r => { const bit = () => { clearTimeout(z); if (!v) boyVer(); r(); }, z = setTimeout(bit, 1500); W.once(v ? 'enter-full-screen' : 'leave-full-screen', bit); W.setFullScreen(v); }); }
const mactaYap = v => { macta = v; W.webContents.setBackgroundThrottling(!v); if (v && uyanik === null) uyanik = powerSaveBlocker.start('prevent-display-sleep'); else if (!v && uyanik !== null) { powerSaveBlocker.stop(uyanik); uyanik = null; } if (!v) { for (const [y, q] of bekleyen) if (!onariyor.has(q[1])) onar(y, q).catch(e => gunluk('onarım kaldı: ' + e.message)); bekleyen.clear(); } };
const ac = onarim => { clearTimeout(bekci); mactaYap(false); W.loadURL(KOKEN + '/index.html' + (onarim ? '?onar=1' : '')).catch(e => gunluk('açılış sayfası: ' + e.message)); };
// Sayfa çöktü ya da yeni sürüm açılmadı (15 sn'de sayfası çalışmadı, 40 sn'de giriş ekranı gelmedi): açılış ekranına dönülür. Yeni sürüm iki kez açılamazsa çekirdek önceki sürüme döner.
async function acilamadi(neden) { gunluk('açılamadı: ' + neden); const t = Date.now(); cokme = cokme.filter(x => t - x < 180000); cokme.push(t); if (cokme.length > 4) { const c = await dialog.showMessageBox(W, { type: 'error', title: 'SON CEPHE', message: 'Oyun üst üste kapandı.', detail: 'Ekran kartı sürücünü güncelle ya da Ayarlar › Grafik bölümünden daha düşük grafik seç.', buttons: ['Yeniden Dene', 'Çık'], noLink: true }); if (c.response) return app.quit(); cokme = []; } if (W && !W.isDestroyed()) ac(); }

// Kenarlık değişince pencere aynı ekranda yeniden açılır; oturum ve ayarlar diskte olduğu için oyuncu yeniden giriş yapmaz.
function yenidenKur() { if (macta || !W || W.kenarsiz === P.kenarsiz) return; const e = W, b = ekran().d.bounds; e.removeAllListeners('closed'); pencereAc(b); e.destroy(); gunluk('pencere yeniden açıldı: ' + (P.kenarsiz ? 'kenarlıksız' : 'kenarlıklı')); }
function pencereAc(yer) {
  const b = yer || screen.getPrimaryDisplay().bounds, K = !!P.kenarsiz;
  W = new BrowserWindow({ title: 'SON CEPHE', show: false, fullscreen: P.tam, ...(K ? { frame: false, thickFrame: false, resizable: false, movable: false, fullscreenable: true, x: b.x, y: b.y, width: b.width, height: b.height } : { useContentSize: true, width: P.w, height: P.h, minWidth: 800, minHeight: 480, ...(yer ? { x: b.x + Math.max(0, b.width - P.w >> 1), y: b.y + Math.max(0, b.height - P.h >> 1) } : {}) }), backgroundColor: '#0c0e10', autoHideMenuBar: true, icon: path.join(B, 'simge', 'icon.png'),
    webPreferences: { preload: path.join(B, 'onyuk.cjs'), additionalArguments: ['--sc-surum=' + app.getVersion()], contextIsolation: true, sandbox: true, nodeIntegration: false, webSecurity: true, webviewTag: false, navigateOnDragDrop: false, spellcheck: false, devTools: DENE } });
  const w = W.webContents, ben = W; W.kenarsiz = K; W.setMenu(null); W.once('ready-to-show', () => { if (K && !P.tam) W.setBounds(b); W.show(); W.focus(); }); W.on('page-title-updated', e => e.preventDefault());
  W.on('resized', () => { if (!K && !P.tam && !W.isFullScreen() && !W.isMaximized() && !W.isMinimized()) { [P.w, P.h] = W.getContentSize(); pYaz(); } }); W.on('closed', () => app.quit());
  w.setWindowOpenHandler(({ url }) => { if (/^https:\/\//.test(url)) shell.openExternal(url); return { action: 'deny' }; }); // dış bağlantı yalnız sistem tarayıcısında açılır
  const gez = (e, u) => { if (!u.startsWith(KOKEN + '/')) { e.preventDefault(); if (/^https:\/\//.test(u)) shell.openExternal(u); } }; w.on('will-navigate', e => gez(e, e.url)); w.on('will-redirect', e => gez(e, e.url)); w.on('will-attach-webview', e => e.preventDefault());
  w.on('did-navigate', () => { w.navigationHistory.clear(); w.setZoomFactor(1); w.setVisualZoomLevelLimits(1, 1).catch(() => {}); }); // farenin geri tuşu eski sayfaya götürmesin, yakınlaştırma olmasın
  w.on('before-input-event', (e, k) => { if (k.type === 'keyDown' && !k.isAutoRepeat && (k.key === 'F11' || (k.key === 'Enter' && k.alt))) { e.preventDefault(); tamEkran(!W.isFullScreen()); } });
  // Maçta pencere kapatılırsa (Alt+F4) onay istenir; yanlışlıkla çıkılmaz
  w.on('will-prevent-unload', e => { if (cikiyor || dialog.showMessageBoxSync(W, { type: 'question', title: 'SON CEPHE', message: 'Maç sürüyor. Oyundan çıkılsın mı?', detail: 'Maç bitmeden dönersen kaldığın yerden sürdürebilirsin.', buttons: ['Oyuna Dön', 'Çık'], defaultId: 0, cancelId: 0, noLink: true }) === 1) e.preventDefault(); });
  w.on('render-process-gone', (_, d) => { if (ben !== W) return; if (d.reason !== 'clean-exit' && !cikiyor) acilamadi('sayfa kapandı: ' + d.reason); }); w.on('did-fail-load', (_, k, a, u, ana) => { if (ben === W && ana && k !== -3) acilamadi(`sayfa açılamadı ${k} ${a} ${u}`); });
  if (DENE) w.on('console-message', e => { if (e.level === 'error' || e.level === 'warning') process.stdout.write(`[sayfa ${e.level}] ${e.message}\n`); }); ac();
}

// ---------------------------------------------------------------- sayfanın isteyebildikleri
const dinle = (ad, f) => ipcMain.handle(ad, (e, ...a) => { if (!W || e.sender !== W.webContents || e.senderFrame !== e.sender.mainFrame || !e.senderFrame.url.startsWith(KOKEN + '/')) throw new Error('izin yok'); return f(...a); });
let suren = null, onayBek = null, soru = null; const onayla = o => new Promise(r => { onayBek = r; W.webContents.send('onay', soru = o); }); dinle('onay', v => { onayBek?.(!!v); onayBek = null; }); // "Oyunu güncelle" düğmesine basılınca iner
dinle('acilis', (tam, atla) => { if (macta) throw new Error('maç sürüyor'); if (suren && onayBek) setTimeout(() => { if (onayBek) W.webContents.send('onay', soru); }, 300); /* açılış sayfası yenilendi: soru yeniden gösterilir */ return suren ||= G.ac({ tam: !!tam, atla: !!atla, onay: onayla, ilerle: o => { if (W && !W.isDestroyed()) W.webContents.send('ilerle', { inen: o.inen, toplam: o.toplam, asama: o.asama }); } }).then(s => { saglam.clear(); gunluk(`açılış: ${s.id} ${s.durum}, inen ${s.inen} bayt`); clearTimeout(bekci); if (G.S.deneme !== null) bekci = setTimeout(() => acilamadi('yeni sürümün sayfası çalışmadı'), 15000); return s; }).finally(() => { suren = null; }); });
dinle('bildir', async ne => { if (ne === 'basladi') { clearTimeout(bekci); if (G.S?.deneme !== null) bekci = setTimeout(() => acilamadi('yeni sürümün giriş ekranı gelmedi'), 40000); return false; } if (!['canli', 'aciliyor', 'hazir', 'bozuk'].includes(ne) || suren) return false; clearTimeout(bekci); try { const geri = await G.bildir(ne); if (geri) setImmediate(ac, false); return geri; } catch (e) { gunluk('bildir ' + e.message); return false; } });
dinle('yeniden', onarim => { setImmediate(ac, !!onarim); }); dinle('cik', () => { cikiyor = true; setImmediate(() => app.quit()); });
dinle('pencere', async o => { if (o && typeof o === 'object') { if (Number.isInteger(o.coz) && o.coz >= 0 && o.coz <= 4320) { P.coz = o.coz; pYaz(); } if (boylar().some(([w, h]) => w === o.w && h === o.h)) { P.w = o.w; P.h = o.h; pYaz(); if (!P.tam && !W.kenarsiz) boyVer(); }
    if (typeof o.vsync === 'boolean') { P.vsync = o.vsync; pYaz(); }
    const k = typeof o.kenarsiz === 'boolean' && o.tam !== true ? o.kenarsiz : W.kenarsiz; if (k !== W.kenarsiz) { if (macta) throw new Error('maç sürüyor'); P.kenarsiz = k; P.tam = false; pYaz(); setTimeout(yenidenKur, 60); return pDurum(); }
    if (typeof o.tam === 'boolean') await tamEkran(o.tam); } return pDurum(); });
dinle('baslat', () => { if (macta) throw new Error('maç sürüyor'); cikiyor = true; app.relaunch(); setImmediate(() => app.quit()); }); // VSync değişikliği için
dinle('macta', v => mactaYap(!!v)); // maçta arka plan kısması ve ekran kararması kapalı; lobide küçültülünce bilgisayar yorulmaz
// Oturum anahtarı: Windows'un kullanıcıya özel şifrelemesiyle (DPAPI) saklanır. Şifreleme yoksa diske hiç yazılmaz.
const KF = path.join(VERI, 'oturum.bin'); let bellekte = null;
dinle('kasa', async (is, v) => {
  const sifreli = await safeStorage.isAsyncEncryptionAvailable().catch(() => false); if (is === 'al') { if (bellekte) return bellekte; for (let i = 0; sifreli && i < 4; i++) try { return bellekte = (await safeStorage.decryptStringAsync(await fs.promises.readFile(KF))).result; } catch (e) { if (e?.code === 'ENOENT') return null; await new Promise(r => setTimeout(r, 200 * (i + 1))); } return null; } // dosya bir an okunamazsa oturum düşmüş sayılmaz
  if (is === 'koy' && typeof v === 'string' && v.length < 4096) { if (sifreli) { const b = await safeStorage.encryptStringAsync(v); fs.writeFileSync(KF + '.yeni', b); fs.renameSync(KF + '.yeni', KF); } bellekte = v; } else if (is === 'sil') { bellekte = null; fs.rmSync(KF, { force: true }); } });

app.on('second-instance', () => { if (W) { if (W.isMinimized()) W.restore(); W.show(); W.focus(); } }); app.on('window-all-closed', () => app.quit());
app.whenReady().then(() => {
  if (DENE && process.platform === 'linux') safeStorage.setUsePlainTextEncryption?.(true); // yalnız Linux'taki denemede: Windows DPAPI kullanır
  protocol.handle('soncephe', sun); screen.on('display-metrics-changed', () => { if (W && !W.isDestroyed() && W.kenarsiz && !W.isFullScreen()) W.setBounds(ekran().d.bounds); }); // kenarlıksız pencere ekran çözünürlüğü değişince de ekranı kaplar
  const O = session.defaultSession, bizim = u => u === KOKEN || String(u || '').startsWith(KOKEN + '/');
  const IZIN = new Set(['media', 'pointerLock', 'fullscreen', 'keyboardLock', 'clipboard-sanitized-write', 'speaker-selection']); // mikrofon yalnız oyunun kendi sayfasına; kamera, konum, bildirim yok
  O.setPermissionRequestHandler((w, izin, cevap, d) => cevap(!!W && w === W.webContents && bizim(d.requestingUrl) && IZIN.has(izin) && !(izin === 'media' && (d.mediaTypes || []).includes('video'))));
  O.setPermissionCheckHandler((w, izin, koken, d) => bizim(koken) && IZIN.has(izin) && d.mediaType !== 'video'); O.setDevicePermissionHandler(() => false);
  O.setSpellCheckerEnabled(false); O.on('will-download', e => e.preventDefault()); gunluk(`başladı ${app.getVersion()} (kaynak ${AYAR.surum}) electron ${process.versions.electron}`); pencereAc();
});

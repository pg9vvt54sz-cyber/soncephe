// v26: mikrofon/hoparlör seçimi (Tümü / Takım) + uçakta ortak ses: gerçek livekit-server, gerçek oyun sunucusu, üç tarayıcı
const S0 = '/tmp/claude-0/s/063057783081/scratchpad/', V = '/home/user/SonCephe_VPS/sunucu/', G = S0 + 'v26/g/', PORT = 8461;
const { spawn } = require('child_process'), crypto = require('crypto'), fs = require('fs'), { chromium } = require('playwright');
const key = 'SCdeneme', sec = crypto.randomBytes(24).toString('hex'), D = fs.mkdtempSync(S0 + 'v26/veri_ses_');
Object.assign(process.env, { PORT, HOST: '127.0.0.1', DATA_DIR: D, KAYIT_SAAT: 999, SILAHLI: '1', BEKLE_SN: 200, WEB_DIR: S0 + 'v26/w_ses', LIVEKIT_KEY: key, LIVEKIT_SECRET: sec, LIVEKIT_URL: 'ws://127.0.0.1:7880' });
const { Mac } = require(V + 'mac.js'); let M = null; const ad0 = Mac.prototype.adim; Mac.prototype.adim = function (n) { M = this; return ad0.call(this, n); };
const O = require(S0 + 'v25/t/r/ortak.cjs');
const t0 = Date.now(), W = ms => new Promise(r => setTimeout(r, ms)); let ok = 0, kt = 0;
const K = (a, v, ek = '') => { v ? ok++ : kt++; console.log(((Date.now() - t0) / 1000).toFixed(1), v ? 'GEÇTİ' : '**KALDI', a, ek); };
const bekle = async (f, ms = 9000) => { const t = Date.now(); while (Date.now() - t < ms) { try { if (await f()) return true; } catch { /* */ } await W(200); } return false; };
(async () => {
  const L = spawn(S0 + 'v22/lk_is/srv/livekit-server', ['--config', S0 + 'v22/livekit/test/livekit-test.yaml'], { env: { PATH: process.env.PATH, LIVEKIT_KEYS: `${key}: ${sec}` }, stdio: 'ignore' });
  const son = k => { L.kill(); process.exit(k); }; setTimeout(() => { console.log('SÜRE DOLDU', ok, kt); son(3); }, 270000);
  await W(2000); require(V + 'server.js'); await W(1500);
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--use-fake-ui-for-media-stream', '--use-fake-device-for-media-stream', '--use-file-for-fake-audio-capture=' + S0 + 'v22/lk_is/konusma.wav', '--autoplay-policy=no-user-gesture-required'] });
  try {
    const [A, B, C] = await Promise.all(['Ali_Bir', 'Veli_Iki', 'Can_Uc'].map(a => O.oyuncu(b, PORT, a)));
    for (const p of [A, B, C]) await p.evaluate(() => { Object.assign(__scL.settings, { fpsL: 4, fpsS: 10, mod: 'ikili', muzikVol: 0 }); const R = __scL.renderer, r = R.render; let ac = 0; R.render = function () { if (ac) { ac--; return r.apply(this, arguments); } }; window.__ciz = n => { ac = n; }; });
    const id = {}; for (const p of [A, B, C]) id[p.ad] = await p.evaluate(() => __scL.NET.gid);
    for (const p of [A, B]) await p.evaluate(l => __scL.joinSquad('abcd2345', l), id.Ali_Bir);
    for (const p of [A, B, C]) await p.mouse.click(320, 5);
    const oda = (p, t) => p.evaluate(q => __scL.SOH.ag.durumu(q), t);
    const duyuyor = (p, kim) => p.evaluate(k => __scL.SOH.konusuyor(k), id[kim]);
    const dokun = (p, i) => p.evaluate(q => { const b = document.getElementById(q), e = t => new PointerEvent(t, { bubbles: true, cancelable: true }); b.dispatchEvent(e('pointerdown')); b.dispatchEvent(e('pointerup')); if (q === 'bSpk') b.click(); }, i);
    const sec_ = (p, k) => p.evaluate(q => document.querySelector(`#sesSec button[data-sk="${q}"]`).dispatchEvent(new PointerEvent('pointerdown', { bubbles: true, cancelable: true })), k);
    const sec2 = async (p, i, k) => { await dokun(p, i); await W(250); await sec_(p, k); };
    K('lobide takım odası', await bekle(async () => (await oda(A, 'takim')) === 'bagli' && (await oda(B, 'takim')) === 'bagli', 20000));
    K('mikrofon kendiliğinden açılmadı', !(await A.evaluate(() => __scL.SOH.acik)));
    await bekle(() => A.evaluate(() => !!__scL.NET.sqPeers[0]?.hz), 120000); await C.evaluate(() => { __scL.settings.doldur = false; }); await O.bas(A); await O.bas(C);
    const gir = await Promise.all([A, B, C].map(p => O.oyunda(p, 120000).then(() => 1, () => 0))); K('üçü maçta', gir.every(Boolean), gir.join());
    K('maç odası: herkes duymaya hazır', await bekle(async () => (await Promise.all([A, B, C].map(p => oda(p, 'mac')))).every(s => s === 'bagli'), 25000));
    // seçim penceresi
    await dokun(A, 'bMic'); await W(500);
    const s1 = await A.evaluate(() => { const e = document.getElementById('sesSec'), r = e.getBoundingClientRect(), m = document.getElementById('bMic').getBoundingClientRect(); return [e.classList.contains('on'), [...e.querySelectorAll('button')].map(b => b.innerText.trim()).join(), Math.round(m.left - r.right), !!e.querySelector('svg')]; });
    K('mikrofon: solda yalnız Tümü ve Takım', s1[0] && s1[1] === 'Tümü,Takım' && s1[2] >= 0 && s1[2] < 20 && s1[3], JSON.stringify(s1)); K('dokunmak mikrofonu açmadı', !(await A.evaluate(() => __scL.SOH.acik)));
    await sec_(A, 'takim'); await A.waitForSelector('.izin', { timeout: 10000 }).catch(() => {}); await A.evaluate(() => document.querySelector('.izin [data-e]')?.click());
    K('Takım seçince mikrofon açıldı', await bekle(() => A.evaluate(() => __scL.SOH.acik), 15000)); K('B (takım) duyuyor', await bekle(() => duyuyor(B, 'Ali_Bir'), 15000)); K('C (rakip) duymuyor', !(await duyuyor(C, 'Ali_Bir')));
    // uçak
    { const d = Math.max(0, M.kalan - 5) * 1000; M.t0 -= d; for (const p of [A, B, C]) await p.evaluate(x => { __scL.GIRIS.t0 -= x; }, d); } await C.evaluate(() => { __scL.settings.dinle = 'takim'; __scL.SOH.duzey(); });
    K('uçakta', await bekle(async () => (await A.evaluate(() => __scL.player.state)) === 'ucak' && (await C.evaluate(() => __scL.player.state)) === 'ucak', 60000), M.faz);
    await W(700); K('uçakta takım konuşması rakibe gitmiyor', !(await duyuyor(C, 'Ali_Bir'))); await sec2(A, 'bMic', 'tumu');
    K('uçakta Tümü: rakip C duyuyor', await bekle(() => duyuyor(C, 'Ali_Bir'), 12000), await C.evaluate(() => [__scL.player.state, __scL.SOH.ag.dinlenen].join())); K('uçakta takım arkadaşı da duyuyor', await bekle(() => duyuyor(B, 'Ali_Bir'), 6000));
    await A.evaluate(() => __ciz(6)); await A.screenshot({ path: G + 'ses_ucak.png' });
    for (const p of [A, C]) await p.evaluate(() => { if (__scL.player.state === 'ucak') __scL.openChute(); }); K('atladılar', await bekle(async () => (await A.evaluate(() => __scL.player.state)) !== 'ucak' && (await C.evaluate(() => __scL.player.state)) !== 'ucak', 30000));
    K('atlayınca mikrofon takıma döndü', await bekle(() => A.evaluate(() => __scL.SOH.ag.secili === 'takim' && __scL.SOH.acik), 6000)); K('atladıktan sonra rakip duymuyor', await bekle(async () => !(await duyuyor(C, 'Ali_Bir')), 8000)); K('takım hâlâ duyuyor', await bekle(() => duyuyor(B, 'Ali_Bir'), 12000));
    // yerde Tümü
    await sec2(A, 'bMic', 'tumu'); await W(1500); K('hoparlörü Takım olan rakip duymuyor', !(await duyuyor(C, 'Ali_Bir'))); await sec2(C, 'bSpk', 'tumu'); K('hoparlör Tümü: duyuyor', await bekle(() => duyuyor(C, 'Ali_Bir'), 15000));
    await sec2(B, 'bSpk', 'takim'); await W(1200); K('hoparlörü Takım olan takım arkadaşı duyuyor', await bekle(() => duyuyor(B, 'Ali_Bir'), 8000), await B.evaluate(() => __scL.SOH.ag.dinlenen));
    await C.evaluate(g => __scL.SOH.sessizlestir(g), id.Ali_Bir); K('C, A’yı susturdu', await bekle(async () => !(await duyuyor(C, 'Ali_Bir')), 6000)); await C.evaluate(g => __scL.SOH.sessizlestir(g), id.Ali_Bir);
    await sec2(C, 'bSpk', 'tumu'); K('hoparlör: seçiliye dokununca kapandı', await bekle(async () => (await C.evaluate(() => __scL.settings.hopKapali)) && !(await duyuyor(C, 'Ali_Bir')), 6000)); await sec2(C, 'bSpk', 'tumu'); K('yeniden açıldı', !(await C.evaluate(() => __scL.settings.hopKapali)));
    await sec2(A, 'bMic', 'tumu'); K('mikrofon: seçiliye dokununca kapandı', await bekle(() => A.evaluate(() => !__scL.SOH.acik), 5000));
    // bas-konuş
    await A.evaluate(() => __scL.SOH.mod('bas')); await A.evaluate(() => document.getElementById('bMic').dispatchEvent(new PointerEvent('pointerdown', { bubbles: true, cancelable: true }))); K('bas-konuş: basılıyken açık', await bekle(() => A.evaluate(() => __scL.SOH.konusabilir), 15000));
    await A.evaluate(() => document.getElementById('bMic').dispatchEvent(new PointerEvent('pointerup', { bubbles: true, cancelable: true }))); await W(300); K('bırakınca sustu', !(await A.evaluate(() => __scL.SOH.konusabilir))); await dokun(A, 'bMic'); await W(300); K('bas-konuşta kısa dokunuş seçimi açar', await A.evaluate(() => document.getElementById('sesSec').classList.contains('on')));
    await A.evaluate(() => __scL.toLobby()); K('maçtan çıkınca maç odası kapandı', await bekle(async () => (await oda(A, 'mac')) === 'kapali', 20000));
    console.log(`SONUÇ ${ok}/${ok + kt}`, [A, B, C].map(p => p.hata).flat().slice(0, 5)); await b.close(); son(kt ? 1 : 0);
  } catch (e) { console.log('DURDU', e.stack.slice(0, 600)); son(2); }
})();

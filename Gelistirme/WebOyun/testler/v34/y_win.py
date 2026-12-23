import re
p='/home/user/SonCephe_VPS/uygulama/windows/ana.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:80]); s=s.replace(a,b)
d("""const PF = path.join(VERI, 'pencere.json'); let P = { tam: true, coz: 0, w: 1280, h: 720 }; try { P = { ...P, ...JSON.parse(fs.readFileSync(PF, 'utf8')) }; } catch {}
""","""// Üç görünüm: tam ekran, kenarlıksız pencere (ekranı kaplar, Alt+Tab'da küçülmez), pencere. tam: şu an tam ekran mı; kenarsiz: tam ekrandan çıkınca kenarlıksız mı.
// Kenarlık pencere açılırken belirlenir: pencere ↔ kenarlıksız geçişinde pencere (ve sayfa) yeniden açılır, bu yüzden maçta yapılamaz.
const PF = path.join(VERI, 'pencere.json'); let P = { tam: true, coz: 0, w: 1280, h: 720, kenarsiz: false, vsync: true }; try { P = { ...P, ...JSON.parse(fs.readFileSync(PF, 'utf8')) }; } catch {}
const VSYNC = P.vsync !== false; if (!VSYNC) { S('disable-gpu-vsync'); S('disable-frame-rate-limit'); } // yalnız açılışta verilebilir; kare hızını oyunun FPS sınırı tutar
""")
d("return { tam: P.tam, coz: P.coz, w: P.w, h: P.h, ekran","return { tam: P.tam, kenarsiz: P.kenarsiz, vsync: P.vsync !== false, vsyncSimdi: VSYNC, coz: P.coz, w: P.w, h: P.h, ekran")
d("const boyVer = () => { if (W.isMaximized())","const boyVer = () => { if (W.kenarsiz) return W.setBounds(ekran().d.bounds); if (W.isMaximized())")
d("function pencereAc() {\n  W = new BrowserWindow({ title: 'SON CEPHE', show: false, fullscreen: P.tam, useContentSize: true, width: P.w, height: P.h, minWidth: 800, minHeight: 480,",
"""// Kenarlık değişince pencere aynı ekranda yeniden açılır; oturum ve ayarlar diskte olduğu için oyuncu yeniden giriş yapmaz.
function yenidenKur() { if (macta || !W || W.kenarsiz === P.kenarsiz) return; const e = W, b = ekran().d.bounds; e.removeAllListeners('closed'); pencereAc(b); e.destroy(); gunluk('pencere yeniden açıldı: ' + (P.kenarsiz ? 'kenarlıksız' : 'kenarlıklı')); }
function pencereAc(yer) {
  const b = yer || screen.getPrimaryDisplay().bounds, K = !!P.kenarsiz;
  W = new BrowserWindow({ title: 'SON CEPHE', show: false, fullscreen: P.tam, ...(K ? { frame: false, thickFrame: false, resizable: false, movable: false, fullscreenable: true, x: b.x, y: b.y, width: b.width, height: b.height } : { useContentSize: true, width: P.w, height: P.h, minWidth: 800, minHeight: 480, ...(yer ? { x: b.x + Math.max(0, b.width - P.w >> 1), y: b.y + Math.max(0, b.height - P.h >> 1) } : {}) }),""")
d("  const w = W.webContents; W.setMenu(null); W.once('ready-to-show', () => { W.show(); W.focus(); });","  const w = W.webContents, ben = W; W.kenarsiz = K; W.setMenu(null); W.once('ready-to-show', () => { if (K && !P.tam) W.setBounds(b); W.show(); W.focus(); });")
d("W.on('resized', () => { if (!P.tam &&","W.on('resized', () => { if (!K && !P.tam &&")
d("w.on('render-process-gone', (_, d) => { if (d.reason","w.on('render-process-gone', (_, d) => { if (ben !== W) return; if (d.reason")
d("w.on('did-fail-load', (_, k, a, u, ana) => { if (ana","w.on('did-fail-load', (_, k, a, u, ana) => { if (ben === W && ana")
d("P.w = o.w; P.h = o.h; pYaz(); if (!P.tam) boyVer(); } if (typeof o.tam === 'boolean') await tamEkran(o.tam); } return pDurum(); });",
"""P.w = o.w; P.h = o.h; pYaz(); if (!P.tam && !W.kenarsiz) boyVer(); }
    if (typeof o.vsync === 'boolean') { P.vsync = o.vsync; pYaz(); }
    const k = typeof o.kenarsiz === 'boolean' && o.tam !== true ? o.kenarsiz : W.kenarsiz; if (k !== W.kenarsiz) { if (macta) throw new Error('maç sürüyor'); P.kenarsiz = k; P.tam = false; pYaz(); setTimeout(yenidenKur, 60); return pDurum(); }
    if (typeof o.tam === 'boolean') await tamEkran(o.tam); } return pDurum(); });
dinle('baslat', () => { if (macta) throw new Error('maç sürüyor'); cikiyor = true; app.relaunch(); setImmediate(() => app.quit()); }); // VSync değişikliği için
""".rstrip('\n'))
d("protocol.handle('soncephe', sun);","protocol.handle('soncephe', sun); screen.on('display-metrics-changed', () => { if (W && !W.isDestroyed() && W.kenarsiz && !W.isFullScreen()) W.setBounds(ekran().d.bounds); }); // kenarlıksız pencere ekran çözünürlüğü değişince de ekranı kaplar\n ")
open(p,'w').write(s)
p='/home/user/SonCephe_VPS/uygulama/windows/onyuk.cjs'; s=open(p).read()
d("I.invoke('pencere', { tam: o.tam, coz: o.coz, w: o.w, h: o.h }),","I.invoke('pencere', { tam: o.tam, kenarsiz: o.kenarsiz, vsync: o.vsync, coz: o.coz, w: o.w, h: o.h }), yenidenBaslat: () => I.invoke('baslat'),")
open(p,'w').write(s)
p='/tmp/claude-0/s/063057783081/scratchpad/web/site/pencere.js'; s=open(p).read()
d("let S = { tam: true,","/* kenarsiz ve vsync yalnız yeni kabukta vardır (durum yanıtında yoksa seçenek gösterilmez: eski kurulum yeni oyun dosyalarıyla da çalışır) */ let S = { tam: true,")
d("o = S.tam && S.coz && k","o = dolu() && S.coz && k"); d("  const hesap = () =>","  const dolu = () => S.tam || !!S.kenarsiz, yeniK = () => typeof S.kenarsiz === 'boolean', hesap = () =>")
d("""<button data-ptam="0" class="${S.tam ? '' : 'gold'}">Pencere</button></div>""","""${yeniK() ? `<button data-pken="1" class="${!S.tam && S.kenarsiz ? 'gold' : ''}" ${C.macta() && !S.kenarsiz ? 'disabled' : ''}>Kenarlıksız pencere</button>` : ''}<button data-ptam="0" class="${dolu() ? '' : 'gold'}" ${C.macta() && S.kenarsiz ? 'disabled' : ''}>Pencere</button></div>""")
d("${S.tam ? COZ()","${dolu() ? COZ()")
d("""      <small style="opacity:.7">F11 ya da Alt + Enter tam ekranla pencere arasında geçer. Düşük çözünürlük ekran kartını rahatlatır.</small>`,""",
"""      <small style="opacity:.7">F11 ya da Alt + Enter tam ekranı açar, kapatır. Düşük çözünürlük ekran kartını rahatlatır.${yeniK() ? ' Kenarlıksız pencere ekranı kaplar, başka pencereye geçince küçülmez; kenarlık yalnız lobide değiştirilir.' : ''}</small>
      ${typeof S.vsync === 'boolean' ? `<div class="q"><div><b>Dikey eşitleme (VSync)</b><small style="display:block;opacity:.7">Açık: görüntü yırtılmaz. Kapalı: tepki süresi kısalır, kare hızı ekranın üstüne çıkabilir; sınırı FPS sekmesinden seçersin.${S.vsync !== S.vsyncSimdi ? ' <b>Oyun yeniden açılınca uygulanır.</b>' : ''}</small></div><button data-pvs="1" class="${S.vsync ? 'gold' : ''}">${S.vsync ? 'AÇIK' : 'KAPALI'}</button></div>${S.vsync !== S.vsyncSimdi && !C.macta() ? '<div class="row"><button data-pbas="1">OYUNU YENİDEN BAŞLAT</button></div>' : ''}` : ''}`,""")
d("is('data-ptam', v => degis({ tam: v === '1' }));","""is('data-ptam', v => v === '1' ? degis({ tam: true }) : S.kenarsiz ? gecis(false) : degis({ tam: false })); is('data-pken', () => S.kenarsiz ? degis({ tam: false }) : gecis(true)); is('data-pvs', () => degis({ vsync: !S.vsync })); is('data-pbas', () => { window.__sorma = 1; return P.yenidenBaslat(); });""")
d("    bagla(b, rerender) {\n","    bagla(b, rerender) { const gecis = k => new Promise(r => { C.onayla(`${k ? 'Kenarlıksız pencereye' : 'Pencereye'} geçince oyun birkaç saniyede yeniden açılır. Geçilsin mi?`, 'Geç', async () => { window.__sorma = 1; await degis({ kenarsiz: k, tam: false }); }); r(); });\n")
open(p,'w').write(s)

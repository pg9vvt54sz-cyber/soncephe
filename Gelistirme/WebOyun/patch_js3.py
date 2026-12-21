p='game.js'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:90]); s=s.replace(a,b)
rep("let gfxCtx = 'lobi';","var editing = false, lobby = null;\nlet gfxCtx = 'lobi';")
rep("let lobby = null;\nfunction buildLobby() {","function buildLobby() {")
rep("function showScr(id) { for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id); }",
    "function showScr(id) { for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id); document.body.classList.toggle('inLobby', id === 'lobby'); }")
# ---------------- ayarlar ekranı
a=s.index("// ------------------------------------------------------------------ ayarlar ekranı (sekmeli)"); b=s.index("// jiroskop (devicemotion).")
s=s[:a]+r'''// ------------------------------------------------------------------ ayarlar ekranı (sekmeli, tasarımdaki düzen)
let setTab = 'hassasiyet', displayHz = 60, installEvt = null;
addEventListener('beforeinstallprompt', e => { e.preventDefault(); installEvt = e; });
const SLD = (k, label, min, max, step, fmt = v => (+v).toFixed(2)) => `<label>${label}: <b data-o="${k}">${fmt(settings[k])}</b></label><input type="range" data-k="${k}" min="${min}" max="${max}" step="${step}" value="${settings[k]}">`;
const TGL = (k, label, note = '') => `<div class="q"><div><b>${label}</b>${note ? `<small style="display:block;opacity:.7">${note}</small>` : ''}</div><button data-b="${k}" class="${settings[k] ? 'gold' : ''}">${settings[k] ? 'AÇIK' : 'KAPALI'}</button></div>`;
const SEG = (k, label, opts) => `<label>${label}</label><div class="row seg">${opts.map(([v, n, dis]) => `<button data-s="${k}" data-v="${v}" class="${String(settings[k]) === String(v) ? 'gold' : ''}" ${dis ? 'disabled' : ''}>${n}</button>`).join('')}</div>`;
const pct = v => Math.round(v * 100) + '%';
const getP = path => path.split('.').reduce((o, k) => o[k], settings);
function setP(path, v) { const ks = path.split('.'), last = ks.pop(); ks.reduce((o, k) => o[k], settings)[last] = v; }
// tasarımdaki satır: ad, değer, − kaydırıcı +
const SROW = (path, label, max = 300) => { const v = getP(path); return `<div class="srow"><div class="sl"><span>${label}</span><b data-o2="${path}">${v}%</b></div><div class="sc"><button class="pm" data-pm="${path}" data-d="-1" aria-label="azalt">−</button><input type="range" min="1" max="${max}" step="1" value="${v}" data-p="${path}" data-max="${max}"><button class="pm" data-pm="${path}" data-d="1" aria-label="artır">+</button></div></div>`; };
const TABS = [['hassasiyet', 'HASSASİYET'], ['jiroskop', 'JİROSKOP'], ['grafik', 'GRAFİK'], ['oynanis', 'OYNANIŞ'], ['kontrol', 'KONTROLLER'], ['ses', 'SES'], ['app', 'ANA EKRAN']];
const SC_KEYS = ['demir', 'kirmizi', 'x2', 'x3', 'x4', 'x6', 'x8'];
function settingsHtml() {
  const tabs = `<div class="row tabs">${TABS.map(([k, n]) => `<button data-tab="${k}" class="${setTab === k ? 'gold' : ''}">${n}</button>`).join('')}</div>`;
  const ctx = settings.gtab, lvK = ctx === 'lobi' ? 'gfxL' : 'gfxS', fpK = ctx === 'lobi' ? 'fpsL' : 'fpsS';
  const standalone = navigator.standalone || matchMedia('(display-mode: standalone)').matches || matchMedia('(display-mode: fullscreen)').matches;
  let framed = false; try { framed = window.top !== window; } catch { framed = true; }
  const body = {
    hassasiyet: `<div class="shead">KAMERA HASSASİYETİ</div><div class="scol">${SROW('sx.tpp', 'TPP Kamera · GENEL')}${SROW('sx.fpp', 'FPP Kamera · GENEL')}${SROW('sx.tppOmuz', 'TPP Omuz Kamerası · ateş ederken')}${SROW('sx.fppOmuz', 'FPP Omuz Kamerası · ateş ederken')}</div>
      <div class="shead">NİŞANGÂH VE DÜRBÜN HASSASİYETİ<span class="cols"><i>DÜRBÜN MODU</i><i>ATEŞ</i></span></div>
      ${SC_KEYS.map(k => `<div class="sname">${SCOPES[k][0]}</div><div class="scol">${SROW(`sx.${k}.0`, 'Dürbün modu')}${SROW(`sx.${k}.1`, 'ATEŞ')}</div>`).join('')}
      <div class="shead">DİĞER</div>${SLD('vertMul', 'Dikey hassasiyet çarpanı', 0.5, 1.5, 0.05)}${TGL('invert', 'Dikey ekseni ters çevir')}
      <div class="row"><button data-def="sx">VARSAYILANA DÖN</button></div>`,
    jiroskop: `${SEG('gyroMode', 'Jiroskop', [['kapali', 'KAPALI'], ['nisan', 'NİŞAN ALIRKEN AÇIK'], ['her', 'HER ZAMAN AÇIK']])}
      <div class="shead">JİROSKOP HASSASİYETİ</div><div class="scol">${SROW('gx.tpp', 'TPP · dürbünsüz', 400)}${SROW('gx.fpp', 'FPP · dürbünsüz', 400)}${SC_KEYS.map(k => SROW('gx.' + k, SCOPES[k][0], 400)).join('')}</div>
      ${TGL('gyroInvX', 'Yatay jiroskobu ters çevir')}${TGL('gyroInvY', 'Dikey jiroskobu ters çevir')}<div class="row"><button data-def="gx">VARSAYILANA DÖN</button></div>
      <p id="gyroInfo" style="font-size:14px;opacity:.8">${gyroInfo}</p>`,
    grafik: `<div class="row gsub">${[['savas', 'Savaş'], ['lobi', 'Lobi']].map(([k, n]) => `<button data-gtab="${k}" class="${ctx === k ? 'gold' : ''}">${n}</button>`).join('')}</div>
      <div class="shead">Grafik Tercihleri</div><div class="gcards">${Object.entries(GPREF).map(([k, v]) => `<button data-gp="${k}" class="gcard ${settings.gpref === k ? 'sel' : ''}"><b>${v[0]}</b>${v[1] != null ? `<small>${GFX_N[v[1]]} · ${v[2]} FPS</small>` : '<small>kendin seç</small>'}</button>`).join('')}</div>
      <div class="shead">Grafikler</div><div class="opts">${GFX_N.map((n, i) => `<button data-gl="${i}" class="${settings[lvK] === i ? 'gold' : ''}">${n}${i === 0 ? ' <sup>BETA</sup>' : ''}</button>`).join('')}</div>
      <div class="shead">Kare Hızı <small style="opacity:.7;font-weight:500">(yalnız ekranın desteklediği seçenekler açık · ekran ~${displayHz} Hz)</small></div><div class="opts">${FPS_O.map(([f, n]) => `<button data-fr="${f}" class="${settings[fpK] === f ? 'gold' : ''}" ${f > displayHz + 5 ? 'disabled' : ''}>${n}</button>`).join('')}</div>
      <div class="shead">Kare Hızı Ayarlama</div><div class="opts">${[['manuel', 'Manuel Ayarla'], ['akilli', 'Akıllı Ayarla']].map(([v, n]) => `<button data-s="fpsMode" data-v="${v}" class="${settings.fpsMode === v ? 'gold' : ''}">${n}</button>`).join('')}</div>
      <small style="opacity:.7">Akıllı: kare hızı düşerse grafik seviyesi kendiliğinden düşürülür.</small>
      <div class="shead">Stil</div><div class="stils">${Object.entries(STIL).map(([k, [n, f]]) => `<button data-stil="${k}" class="stil ${settings.stil === k ? 'sel' : ''}"><img src="img/stil.jpg" alt="" style="filter:${f}"><span>${n}</span></button>`).join('')}</div>
      <div class="shead">Özelleştir</div>${SLD('bright', 'Parlaklık', 0.6, 1.8, 0.05, pct)}${SLD('fov', 'Görüş açısı (FOV)', 60, 95, 1, v => Math.round(v) + '°')}${SLD('viewDist', 'Görüş mesafesi', 0.5, 1.5, 0.05, pct)}
      ${TGL('shadows', 'Gölgeler')}${TGL('aa', 'Kenar yumuşatma', 'Değişiklik sayfa yeniden açılınca uygulanır')}
      <div class="row" style="justify-content:center"><button data-greset="1">GRAFİKLERİ SIFIRLA</button></div>`,
    oynanis: `${TGL('hideHelmet', 'Kaskı gizle', 'Kask kafada görünmez, koruması devam eder')}${TGL('autoPick', 'Otomatik eşya toplama')}${TGL('autoHelmet', 'Daha iyi kaskı otomatik tak')}
      ${TGL('vibrate', 'Titreşim', 'Hasar alınca (destekleyen cihazlarda; iPhone Safari titreşimi desteklemez)')}${SEG('aimMode', 'Nişan alma', [['dokun', 'DOKUN (aç/kapa)'], ['tut', 'BASILI TUT']])}${SEG('startCam', 'Başlangıç kamerası', [['tpp', '3. ŞAHIS'], ['fpp', '1. ŞAHIS']])}
      ${TGL('rotMap', 'Mini harita oyuncuyla dönsün')}`,
    kontrol: `<div class="row"><button class="gold" id="openEd" style="flex:1;min-height:52px">HUD DÜZENLE (butonları taşı, boyut, şeffaflık)</button></div>
      <label>Kullanılan düzen</label><div class="row seg">${[0, 1, 2].map(i => `<button data-hl="${i}" class="${settings.hud.cur === i ? 'gold' : ''}">Düzen ${i + 1}${settings.hud.L[i] ? '' : ' (varsayılan)'}</button>`).join('')}</div>
      ${SLD('btnScale', 'Buton boyutu (varsayılan düzen)', 0.7, 1.4, 0.05, pct)}${SLD('btnAlpha', 'Buton şeffaflığı (varsayılan düzen)', 0.3, 1, 0.05, pct)}${SLD('joySize', 'Joystick boyutu', 0.7, 1.4, 0.05, pct)}
      <p style="font-size:14px;opacity:.8">Klavye: WASD hareket · Fare bakış · Sol tık ateş · Sağ tık nişan · B dürbün · X atış modu · R şarjör · C eğil · Z yat · Space zıpla/paraşüt · G bomba · H sağlık · E araca bin · V kamera · L fener · M harita · 1/2 silah</p>`,
    ses: `${SLD('vol', 'Genel ses', 0, 1, 0.05, pct)}${SLD('sfxVol', 'Efektler (silah, patlama, araç)', 0, 1, 0.05, pct)}${SLD('ambVol', 'Ortam (rüzgâr, yağmur, uzak çatışma)', 0, 1, 0.05, pct)}
      <div class="q"><div><b>Mikrofon / sesli sohbet</b><small style="display:block;opacity:.7">Çevrim içi sunucu gerekir; bu sürümde yok. Mikrofon hiçbir zaman izinsiz açılmaz.</small></div><button disabled>YOK</button></div>`,
    app: standalone ? `<p><b>Oyun şu an ana ekrandan, uygulama olarak açık.</b> Tam ekran çalışıyor.</p>`
      : `${framed ? `<div class="q" style="display:block"><b>Şu an oyun Claude sayfasının içinde açık.</b><small style="display:block;opacity:.8;margin-top:4px">Bu bağlantıyı ana ekrana eklersen Claude sayfası açılır, tam ekran oyun değil. Tam ekran uygulama için ZIP'teki <b>Web</b> klasörünü bir web adresinde (ör. ücretsiz GitHub Pages) yayınla, o adresi Safari'de aç ve aşağıdaki adımları uygula.</small></div>` : ''}
      <div class="shead">iPhone / iPad (Safari)</div><ol class="steps"><li>Oyunu <b>Safari</b>'de aç.</li><li>Alttaki <b>Paylaş</b> düğmesine dokun (kare ve yukarı ok).</li><li><b>Ana Ekrana Ekle</b> → <b>Ekle</b>.</li><li>Ana ekrandaki <b>Son Cephe</b> simgesiyle aç: adres çubuğu olmadan tam ekran açılır.</li></ol>
      <div class="shead">Android (Chrome)</div><ol class="steps"><li>Sağ üstteki <b>⋮</b> menü → <b>Ana ekrana ekle</b> / <b>Uygulamayı yükle</b>.</li></ol>
      ${installEvt ? '<div class="row"><button class="gold" id="instBtn">UYGULAMA OLARAK YÜKLE</button></div>' : ''}`,
  }[setTab];
  return tabs + `<div class="setbody">${body}</div><p><small>Ayarlar bu cihazda saklanır.</small></p>`;
}
function bindSettings(rerender) {
  const b = $('pbox');
  for (const t of b.querySelectorAll('[data-tab]')) t.onclick = () => { setTab = t.dataset.tab; rerender(); };
  for (const i of b.querySelectorAll('[data-k]')) i.oninput = () => { const k = i.dataset.k; settings[k] = +i.value; rerenderLabel(k); saveSet(); applySettings(); };
  const setPct = (path, v, max) => { v = clamp(Math.round(v), 1, max); setP(path, v); const o = b.querySelector(`[data-o2="${path}"]`); if (o) o.textContent = v + '%'; const r = b.querySelector(`[data-p="${path}"]`); if (r) r.value = v; saveSet(); };
  for (const i of b.querySelectorAll('[data-p]')) i.oninput = () => setPct(i.dataset.p, +i.value, +i.dataset.max);
  for (const t of b.querySelectorAll('[data-pm]')) t.onclick = () => { const path = t.dataset.pm, r = b.querySelector(`[data-p="${path}"]`); setPct(path, getP(path) + +t.dataset.d, +r.dataset.max); };
  for (const t of b.querySelectorAll('[data-def]')) t.onclick = () => { const k = t.dataset.def; settings[k] = JSON.parse(JSON.stringify(k === 'sx' ? SENS_DEF : GYRO_DEF)); saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-b]')) t.onclick = () => { const k = t.dataset.b; settings[k] = !settings[k]; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-s]')) t.onclick = async () => { const k = t.dataset.s; const v = t.dataset.v; settings[k] = isNaN(+v) ? v : +v; if (k === 'gyroMode' && v !== 'kapali') await enableGyro(); saveSet(); applySettings(); rerender(); };
  const ctxK = (a, b2) => settings.gtab === 'lobi' ? a : b2;
  for (const t of b.querySelectorAll('[data-gtab]')) t.onclick = () => { settings.gtab = t.dataset.gtab; saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-gp]')) t.onclick = () => { const k = t.dataset.gp, v = GPREF[k]; settings.gpref = k; if (v[1] != null) { settings[ctxK('gfxL', 'gfxS')] = v[1]; settings[ctxK('fpsL', 'fpsS')] = Math.min(v[2], FPS_O.filter(f => f[0] <= displayHz + 5).pop()[0]); } saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-gl]')) t.onclick = () => { settings[ctxK('gfxL', 'gfxS')] = +t.dataset.gl; settings.gpref = 'ozel'; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-fr]')) t.onclick = () => { settings[ctxK('fpsL', 'fpsS')] = +t.dataset.fr; settings.gpref = 'ozel'; saveSet(); rerender(); };
  for (const t of b.querySelectorAll('[data-stil]')) t.onclick = () => { settings.stil = t.dataset.stil; saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-greset]')) t.onclick = () => { Object.assign(settings, GFX_DEF); saveSet(); applySettings(); rerender(); };
  for (const t of b.querySelectorAll('[data-hl]')) t.onclick = () => { settings.hud.cur = +t.dataset.hl; saveSet(); applyHud(settings.hud.L[settings.hud.cur]); rerender(); };
  $('openEd')?.addEventListener('click', openEditor);
  $('instBtn')?.addEventListener('click', async () => { try { installEvt.prompt(); await installEvt.userChoice; } catch {} installEvt = null; rerender(); });
}
function rerenderLabel(k) { const o = $('pbox').querySelector(`[data-o="${k}"]`); if (!o) return; const v = settings[k];
  o.textContent = ['bright', 'viewDist', 'vol', 'sfxVol', 'ambVol', 'btnScale', 'btnAlpha', 'joySize'].includes(k) ? pct(v) : k === 'fov' ? Math.round(v) + '°' : (+v).toFixed(2); }
function openSettings() { const r = () => { const sc = $('pbox').scrollTop; panel(`<h2>AYARLAR <button class="x">KAPAT</button></h2>${settingsHtml()}${state === 'game' || state === 'spec' ? '<div class="row" style="margin-top:14px"><button id="giveUp">MAÇTAN ÇIK (LOBİ)</button></div>' : ''}`, 'wide'); $('pbox').scrollTop = sc; bindSettings(r);
  $('giveUp')?.addEventListener('click', () => { closePanel(); if (state === 'spec') toLobby(); else { player.alive = false; endMatch(false); } }); }; r(); }
function applySettings() {
  applyQuality();
  if (master) master.gain.value = settings.vol;
  renderer.toneMappingExposure = baseExposure * settings.bright;
  document.documentElement.style.setProperty('--bs', settings.btnScale); document.documentElement.style.setProperty('--ba', settings.btnAlpha); document.documentElement.style.setProperty('--js', settings.joySize);
  if (player?.helmetMesh) player.helmetMesh.visible = !settings.hideHelmet;
  if (lobby?.rig?.helmetMesh) lobby.rig.helmetMesh.visible = !settings.hideHelmet;
}
// ------------------------------------------------------------------ HUD düzenleyici (sürükle, boyut, şeffaflık; 3 düzen)
const ED_IDS = ['joy', 'bAuto', 'bFire2', 'bFire', 'bAim', 'bJump', 'bCrouch', 'bProne', 'bReload', 'bNade', 'bUse', 'bCam', 'bLight', 'bScope', 'bMode'];
const ED_N = { joy: 'Joystick', bAuto: 'Otomatik koşu', bFire2: 'Sol ateş', bFire: 'Ateş', bAim: 'Nişan', bJump: 'Zıpla', bCrouch: 'Eğil', bProne: 'Yat', bReload: 'Şarjör', bNade: 'Bomba', bUse: 'Bin / İn', bCam: 'Kamera', bLight: 'Fener', bScope: 'Dürbün', bMode: 'Atış modu' };
for (const id of ED_IDS) { const el = $(id); el.dataset.ed = id; el.dataset.def = el.getAttribute('style') || ''; }
function applyHud(L) { for (const id of ED_IDS) { const el = $(id), c = L?.[id]; el.setAttribute('style', el.dataset.def); if (!c) continue;
  Object.assign(el.style, { left: c.x * 100 + '%', top: c.y * 100 + '%', right: 'auto', bottom: 'auto', transform: `translate(-50%,-50%) scale(${c.s})`, opacity: c.a }); } }
let edWork = null, edSel = null, edDrag = null, edPrevScr = 'lobby';
function edCapture() { const o = {}; for (const id of ED_IDS) { const r = $(id).getBoundingClientRect(); o[id] = { x: (r.left + r.width / 2) / innerWidth, y: (r.top + r.height / 2) / innerHeight, s: 1, a: settings.btnAlpha }; } return o; }
function edLoad(i) { settings.hud.cur = i; applyHud(null); edWork = settings.hud.L[i] ? JSON.parse(JSON.stringify(settings.hud.L[i])) : edCapture(); applyHud(edWork); edSelect(null);
  for (const b of document.querySelectorAll('[data-lay]')) b.classList.toggle('gold', +b.dataset.lay === i); }
function edSelect(id) { edSel = id; for (const x of ED_IDS) $(x).classList.toggle('sel', x === id); const c = id && edWork[id];
  $('edName').textContent = id ? ED_N[id] : 'Bir butona dokun, sürükleyerek taşı.'; $('edSize').disabled = $('edAlpha').disabled = !id;
  if (c) { $('edSize').value = c.s; $('edAlpha').value = c.a; $('edSizeV').textContent = pct(c.s); $('edAlphaV').textContent = pct(c.a); } }
function openEditor() { closePanel(); edPrevScr = state === 'lobby' ? 'lobby' : 'hud'; editing = true; document.body.classList.add('editing'); if (!TOUCH) document.body.classList.add('touch'); document.exitPointerLock?.(); edLoad(settings.hud.cur); }
function closeEditor() { editing = false; edDrag = null; document.body.classList.remove('editing'); if (!TOUCH) document.body.classList.remove('touch'); for (const x of ED_IDS) $(x).classList.remove('sel');
  applyHud(settings.hud.L[settings.hud.cur]); openSettings(); }
for (const b of document.querySelectorAll('[data-lay]')) b.onclick = () => edLoad(+b.dataset.lay);
$('edReset').onclick = () => { applyHud(null); edWork = edCapture(); applyHud(edWork); edSelect(null); $('edName').textContent = 'Varsayılan konumlar yüklendi (kaydetmek için KAYDET).'; };
$('edSave').onclick = () => { settings.hud.L[settings.hud.cur] = JSON.parse(JSON.stringify(edWork)); saveSet(); $('edName').textContent = `Düzen ${settings.hud.cur + 1} kaydedildi.`; };
$('edExit').onclick = closeEditor;
$('edSize').oninput = e => { if (!edSel) return; edWork[edSel].s = +e.target.value; $('edSizeV').textContent = pct(+e.target.value); applyHud(edWork); };
$('edAlpha').oninput = e => { if (!edSel) return; edWork[edSel].a = +e.target.value; $('edAlphaV').textContent = pct(+e.target.value); applyHud(edWork); };
const edIn = e => editing && !e.target.closest?.('#hudEd');
addEventListener('pointerdown', e => { if (!edIn(e)) return; e.preventDefault(); e.stopPropagation(); const el = e.target.closest('[data-ed]'); if (!el) return edSelect(null);
  const id = el.dataset.ed, c = edWork[id]; edSelect(id); edDrag = { id, pid: e.pointerId, dx: e.clientX - c.x * innerWidth, dy: e.clientY - c.y * innerHeight }; }, { capture: true });
addEventListener('pointermove', e => { if (!editing || !edDrag || e.pointerId !== edDrag.pid) return; const c = edWork[edDrag.id];
  c.x = clamp((e.clientX - edDrag.dx) / innerWidth, 0.02, 0.98); c.y = clamp((e.clientY - edDrag.dy) / innerHeight, 0.08, 0.98); applyHud(edWork); e.preventDefault(); }, { capture: true });
addEventListener('pointerup', e => { if (edDrag && e.pointerId === edDrag.pid) edDrag = null; }, { capture: true });
for (const ev of ['touchstart', 'touchend', 'click', 'mousedown']) addEventListener(ev, e => { if (edIn(e)) { e.stopPropagation(); if (ev !== 'touchend') e.preventDefault(); } }, { capture: true, passive: false });
'''+s[b:]
rep("function panel(html) { $('pbox').innerHTML = html;","function panel(html, cls = '') { $('pbox').className = 'box ' + cls; $('pbox').innerHTML = html;")
# --------------- lobi
a=s.index("function buildLobby() {"); b=s.index("// ------------------------------------------------------------------ başlangıç")
s=s[:a]+r'''// Lobi.PNG arka planı (karakter ve arayüz çıkarılmış) + üstünde gerçek zamanlı 3B asker ve köpek
const LB = { w: 1846, h: 852, cx: 0.478, head: 0.012, feet: 0.893 };
function imgPx(u, v) { const W = innerWidth, H = innerHeight, s = Math.max(W / LB.w, H / LB.h); return [(W - LB.w * s) / 2 + u * LB.w * s, (H - LB.h * s) / 2 + v * LB.h * s]; }
function lobbyCam() { // karakteri resimdeki askerin yerine ve boyuna oturt
  const W = innerWidth, H = innerHeight, [px, pyH] = imgPx(LB.cx, LB.head), pyF = imgPx(LB.cx, LB.feet)[1];
  const nx = px / W * 2 - 1, nh = 1 - pyH / H * 2, nf = 1 - pyF / H * 2; camera.fov = 30; camera.aspect = W / H; camera.updateProjectionMatrix();
  const t = Math.tan(Math.PI / 12), D = (lobby?.h || 1.8) / (t * (nh - nf)); camera.position.set(-nx * D * t * camera.aspect, -nf * D * t, D); camera.rotation.set(0, 0, 0); camera.updateMatrixWorld(); }
function imgToWorld(u, v, z) { const [px, py] = imgPx(u, v); const p = new V3(px / innerWidth * 2 - 1, 1 - py / innerHeight * 2, 0.5).unproject(camera), d = p.sub(camera.position).normalize(); return camera.position.clone().addScaledVector(d, (z - camera.position.z) / d.z); }
function buildLobby() {
  gfxCtx = 'lobi'; const g = new THREE.Group(); scene.add(g); sky.visible = false; scene.fog.near = 500; scene.fog.far = 3000;
  const shadowG = new THREE.Mesh(new THREE.PlaneGeometry(30, 30), new THREE.ShadowMaterial({ opacity: 0.55 })); shadowG.rotation.x = -Math.PI / 2; shadowG.receiveShadow = true; g.add(shadowG);
  // ışık: arkada gün batımı (gölgeyi öne düşürür), önden sıcak ana ışık, yerden yansıma
  const rim = new THREE.DirectionalLight(0xff9a48, 4.2); rim.position.set(1.4, 4.5, -8); rim.castShadow = true; rim.shadow.mapSize.set(1024, 1024); Object.assign(rim.shadow.camera, { left: -3, right: 3, top: 3, bottom: -3, near: 1, far: 22 }); rim.shadow.bias = -0.0005;
  const key = new THREE.DirectionalLight(0xffe0bc, 2.6); key.position.set(-3, 4.5, 7); const fill = new THREE.PointLight(0xffb070, 5, 8, 1.5); fill.position.set(1.2, 0.5, 2.4);
  g.add(rim, rim.target, key, key.target, fill); key.target.position.set(0, 0.9, 0); rim.target.position.set(0, 0.5, 0);
  lobby = { group: g, t: 0, rot: 0, drag: null, idle: 0, stage: new THREE.Group(), smokeT: 0, h: 1.8 }; g.add(lobby.stage);
  const d = new Rig('Kopek', clipsFrom('Kopek')); d.root.position.set(0.82, 0, 0.42); d.root.rotation.y = -0.45; g.add(d.root); d.play('Dog_Sit'); lobby.dog = d;
  setLobbyChar();
  hemi.intensity = 1.25; hemi.color.set(0xffd2a8); hemi.groundColor.set(0x4a3a2c); sun.intensity = 0; sun.castShadow = false;
  baseExposure = 1.15; renderer.toneMappingExposure = baseExposure * settings.bright;
  applyQuality(); lobbyCam();
  const down = (x) => { lobby.drag = x; lobby.idle = 0; }, move = (x) => { if (lobby?.drag != null) { lobby.rot += (x - lobby.drag) * 0.012; lobby.drag = x; } }, up = () => { if (lobby) lobby.drag = null; };
  canvas.onpointerdown = e => state === 'lobby' && !editing && down(e.clientX);
  if (!buildLobby.bound) { buildLobby.bound = true; addEventListener('pointermove', e => state === 'lobby' && move(e.clientX)); addEventListener('pointerup', up); }
}
function setLobbyChar() {
  if (!lobby) return; if (lobby.rig) lobby.stage.remove(lobby.rig.root);
  const r = new Rig(prof.char === 'Askim' ? 'Askim' : 'Erkek', clipsFrom('Erkek')); r.attachWeapon(prof.weapon); r.attachHelmet(); r.play('Rifle_Hold'); lobby.stage.add(r.root); lobby.rig = r;
  lobby.h = r.root.userData.size?.y || 1.8; if (state === 'lobby') lobbyCam();
}
function updateLobby(dt) {
  const l = lobby; if (!l || editing) return; l.t += dt; l.idle += dt;
  if (l.drag == null && l.idle > 3) l.rot += (0 - l.rot) * Math.min(1, dt * 1.5);
  l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); l.dog.mixer.update(dt);
  // bekleme çeşitliliği: arada bir etrafa bakma
  if (Math.floor(l.t) % 9 === 0 && l.rig.curName !== 'Idle') l.rig.play('Idle', 0.6); else if (Math.floor(l.t) % 9 === 5 && l.rig.curName !== 'Rifle_Hold') l.rig.play('Rifle_Hold', 0.6);
  // arka plandaki yangınlardan yükselen hareketli duman
  l.smokeT -= dt; if (l.smokeT <= 0) { l.smokeT = 0.45; for (const [u, v, s] of [[0.578, 0.42, 5], [0.735, 0.3, 8], [0.205, 0.55, 4]]) sprite(smokeTex, imgToWorld(u + rand(-0.006, 0.006), v, -70), rand(s, s * 1.6), 8, { color: 0x2e2a27, grow: 0.35, vy: 2.2 }); }
  updateFx(dt);
}
function clearLobby() { if (lobby) { scene.remove(lobby.group); lobby = null; } sky.visible = true; for (const f of fx) scene.remove(f.o); fx.length = 0; gfxCtx = 'savas'; }

'''+s[b:]
rep("function clearLobby() { if (lobby) { scene.remove(lobby.group); lobby = null; } }\n","")
rep("function refreshProfile() { $('pName').textContent = prof.name; $('pAv').textContent = prof.name[0]?.toUpperCase() || 'A'; $('pId').textContent = 'ID ' + prof.id; $('pLv').textContent = `Sv. ${prof.level} · ${prof.xp}/${xpFor(prof.level)} XP`;",
    "function refreshProfile() { $('pName').textContent = prof.name; $('pId').textContent = 'ID ' + prof.id; $('pLv').textContent = `Sv. ${prof.level}`; $('profBtn').title = `${prof.xp}/${xpFor(prof.level)} XP`;")
rep("$('mapCard').onclick = () => msg('Bu web sürümünde tek harita var: Yıkık Şehir', 2);",
    "$('mapCard').onclick = () => panel(`<h2>HARİTA SEÇİMİ <button class=\"x\">KAPAT</button></h2><div class=\"grid\"><div class=\"tile sel\"><img src=\"img/harita.jpg\" alt=\"\" style=\"width:100%;border-radius:6px\"><b>Yıkık Şehir</b>520 m · gün batımı, gece zombileri</div></div><p><small>Bu web sürümünde tek harita var. Unity sürümündeki 2 km harita mobil derlemede.</small></p>`);")
rep("$('addFr').onclick = () =>","for (const b of document.querySelectorAll('.fslot')) b.onclick = () => $('addFr').click();\n$('addFr').onclick = () =>")
rep("const total = 26e6;","const total = 17.7e6;")
rep("buildLobby(); state = 'lobby'; showScr('lobby');","state = 'lobby'; buildLobby(); showScr('lobby'); applyHud(settings.hud.L[settings.hud.cur]);")
rep("  buildLobby(); showScr('lobby'); refreshProfile();","  buildLobby(); showScr('lobby'); refreshProfile(); applyQuality();")
rep("  clearLobby(); applyQuality();","  clearLobby(); applyQuality(); sky.visible = true;")
# PWA servis çalışanı (yalnız kendi adresinde; Claude görüntüleyicisinde değil)
rep("window.claude?.hot?.ready ? window.claude.hot.ready(() => boot()) : boot();","""try { if ('serviceWorker' in navigator && window.top === window && !window.claude && location.protocol === 'https:') navigator.serviceWorker.register('sw.js').catch(() => {}); } catch {}
window.claude?.hot?.ready ? window.claude.hot.ready(() => boot()) : boot();""")
open(p,'w',encoding='utf-8').write(s); print('ok3')

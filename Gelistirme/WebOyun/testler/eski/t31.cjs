// v18: aynı şehir denetimi (iki ayrı açılışta iz eşit mi), döküm dosyası, çarpışma/yerleşim denetimleri
const { chromium } = require('playwright'); const fs = require('fs');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const ac = async (mobil) => { const ctx = await b.newContext(mobil ? { viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 } : { viewport: { width: 1024, height: 560 } }); const p = await ctx.newPage(); const logs = [];
    p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if ((m.type() === 'error' || m.type() === 'warning') && !/GPU stall|UNSAFE_PORT/.test(m.text())) logs.push('CON ' + m.text().slice(0, 240)); });
    await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
    await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 }); await p.waitForTimeout(500); return { p, logs, ctx }; };
  const A = await ac(false), ozA = await A.p.evaluate(() => window.__sehir);
  const dok = await A.p.evaluate(() => __sc.SEHIR.dok()); fs.writeFileSync('sehir_duzeni.json', JSON.stringify(dok));
  console.log('A özet', JSON.stringify(ozA)); console.log('döküm', (fs.statSync('sehir_duzeni.json').size / 1e6).toFixed(2), 'MB · model', Object.keys(dok.ornek).length, '· ev', dok.evler.length, '· yol', dok.yollar.length, '· duvar', dok.duvar.length);
  // yerleşim denetimleri
  console.log(await A.p.evaluate(() => { const d = __sc.SEHIR.dok(), out = []; let yolda = 0, disari = 0, n = 0; const ana = d.yollar.filter(y => y[4] !== 'ara' && y[4] !== 'otopark');
    for (const [ad, a] of Object.entries(d.ornek)) { if (!/Harabe|Tugla|Depo|Su_Kulesi|Agac|Sokak_Lambasi|Elektrik_Diregi|Kaya_Dev|Kaya_Blok/.test(ad)) continue; for (const it of a) { n++; if (Math.abs(it[0]) > 455 || Math.abs(it[2]) > 455) disari++; if (/Harabe|Tugla|Depo|Su_Kulesi|Agac/.test(ad) && ana.some(y => it[0] > y[0] + 0.5 && it[0] < y[1] - 0.5 && it[2] > y[2] + 0.5 && it[2] < y[3] - 0.5)) { yolda++; if (out.length < 5) out.push(ad + '@' + it[0] + ',' + it[2]); } } }
    let evYol = 0; for (const e of d.evler) { const hx = (Math.abs(Math.sin(e.yaw)) > 0.5 ? e.d : e.w) / 2, hz = (Math.abs(Math.sin(e.yaw)) > 0.5 ? e.w : e.d) / 2; if (d.yollar.some(y => e.x + hx > y[0] && e.x - hx < y[1] && e.z + hz > y[2] && e.z - hz < y[3])) evYol++; }
    let evCak = 0; const E = d.evler.map(e => { const hx = (Math.abs(Math.sin(e.yaw)) > 0.5 ? e.d : e.w) / 2, hz = (Math.abs(Math.sin(e.yaw)) > 0.5 ? e.w : e.d) / 2; return [e.x - hx, e.x + hx, e.z - hz, e.z + hz]; }); for (let i = 0; i < E.length; i++) for (let j = i + 1; j < E.length; j++) if (E[i][0] < E[j][1] && E[i][1] > E[j][0] && E[i][2] < E[j][3] && E[i][3] > E[j][2]) evCak++;
    // yollar yürünebilir mi: ana yolların ekseninde engelsiz oran
    let ac = 0, top = 0; for (const x of d.anaX) for (let z = -395; z <= 395; z += 5) { top++; if (!__sc.blocked(x, z, 0.4)) ac++; } for (const z of d.anaZ) for (let x = -395; x <= 395; x += 5) { top++; if (!__sc.blocked(x, z, 0.4)) ac++; }
    return `denetlenen büyük nesne ${n} · ana yol üstünde bina/ağaç ${yolda} ${out.join(' ')} · dünya dışı ${disari} · yola taşan ev ${evYol} · çakışan ev çifti ${evCak} · ana yol ekseni açık ${ac}/${top}`; }));
  // kapı önleri açık mı (evlere girilebilirlik): kapının 1,3 m önünde engel var mı
  console.log(await A.p.evaluate(() => { const H = __sc.houseObjs; let kapali = 0; const ornek = []; for (const h of H) { if (__sc.blocked(h.nav.out[0], h.nav.out[1], 0.35)) { kapali++; if (ornek.length < 6) ornek.push(h.style + '@' + h.x.toFixed(0) + ',' + h.z.toFixed(0)); } } return `ev ${H.length} · kapı önü kapalı ${kapali} ${ornek.join(' ')}`; }));
  console.log(A.logs.join('\n') || 'A: konsol hatası yok');
  const B = await ac(true), ozB = await B.p.evaluate(() => window.__sehir); console.log('B özet', JSON.stringify(ozB)); console.log('AYNI ŞEHİR:', ozA.iz === ozB.iz && ozA.ornek === ozB.ornek && ozA.ev === ozB.ev ? 'EVET' : 'HAYIR');
  console.log(B.logs.join('\n') || 'B: konsol hatası yok');
  await b.close();
})();

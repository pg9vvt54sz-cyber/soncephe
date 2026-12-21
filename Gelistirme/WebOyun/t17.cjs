const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message));
  const openHesap = async () => { await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 }); await p.waitForTimeout(2500); await p.click('#gearBtn'); await p.waitForTimeout(400); await p.click('[data-tab="hesap"]'); await p.waitForTimeout(400); return (await p.evaluate(() => document.querySelector('.setbody').innerText)).replace(/\n+/g, ' | ').slice(0, 150); };
  await p.goto('http://localhost:8112/');
  logs.push('1: ' + await openHesap());
  await p.fill('#hsAd', 'Deneme_Asker'); await p.fill('#hsPw', 'sifre123'); await p.click('#hsKayit'); await p.waitForTimeout(1500);
  logs.push('2: ' + (await p.evaluate(() => document.querySelector('.setbody').innerText)).replace(/\n+/g, ' | ').slice(0, 150));
  await p.screenshot({ path: 'v17_kayit.png' });
  // uygulama silindi gibi: yerel veriyi temizle, yeniden aç, giriş yap
  await p.evaluate(() => { localStorage.clear(); }); await p.goto('http://localhost:8112/'); 
  logs.push('3: ' + await openHesap());
  await p.fill('#hsAd', 'deneme_asker'); await p.fill('#hsPw', 'sifre123'); await p.click('#hsGiris');
  await p.waitForTimeout(2500); logs.push('4: ' + await openHesap());
  console.log(logs.join('\n')); await b.close();
})();

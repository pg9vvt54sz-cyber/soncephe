// (115) kişisel karakter yalnız sahibinde: node sahip115.cjs [Ali|Askim|Ahu|Aysun|Kumru]
const S = '/tmp/claude-0/s/063057783081/scratchpad/', V = '/home/user/SonCephe_VPS/sunucu/', fs = require('fs'), KR = process.argv[2] || 'Ahu', P = +process.env.PRT || 9881, O = require(S + 'v53/t/mac_ortak53.cjs')('SH' + P, P, { WB: process.env.WB }, 100), { W, bk, K } = O;
(async () => { const [A, B] = await O.gir(['Deneme_A', 'Deneme_B'], { mod: 'ikili', hr: 'canakkale', v: { width: 896, height: 414 } }); const D = S + 'v53/log/veri_SH' + P;
  const kars = p => p.evaluate(() => { __scL.SAYFA.ac('char'); return [...document.querySelectorAll('.karL [data-c]')].map(b => b.dataset.c).join(); }), gid = p => p.evaluate(() => String(SC_ACCT.id));
  K('sahip listesi yokken kişisel karakter yok', await kars(A) === 'Can,Elif', await kars(A));
  const o = { Ali: '900000001', Askim: '900000002', Ahu: '900000003', Aysun: '900000004', Kumru: '900000005' }; o[KR] = await gid(A); fs.writeFileSync(D + '/karakter-sahipleri.json', JSON.stringify(o));
  const y = require.resolve(V + 'kar55.js'), eski = require(y), d0 = process.env.DATA_DIR; process.env.DATA_DIR = D; delete require.cache[y]; Object.assign(eski, require(y)); if (d0) process.env.DATA_DIR = d0;
  K('sunucu sahibi tanıdı', eski.ozelKar(o[KR]) === KR);
  await B.evaluate(k => { const p = __scL.prof || __sc.prof; p.char = k; window.SC_NET.kisi({ n: 'Deneme_B', ch: k, w: 'M416', eq: '' }); }, KR);
  await A.reload(); await bk(() => A.evaluate(() => !!window.SC_ACCT && !!window.__scL?.SAYFA && __scL.state?.() !== 'yukle'), 30000); await W(2500);
  K('sahibi yalnız kendi karakterini fazladan görür', (await kars(A)).split(',').sort().join() === ['Can', 'Elif', KR].sort().join(), await kars(A)); K('öteki görmez', await kars(B) === 'Can,Elif', await kars(B));
  await A.evaluate(k => document.querySelector(`.karL [data-c=${k}]`).click(), KR); await W(2500); await A.screenshot({ path: S + `v60/g/sahip_${KR}.jpg`, type: 'jpeg', quality: 85 });
  for (const p of [A, B]) await p.evaluate(() => __scL.joinSquad('kbcd2357')); await bk(() => A.evaluate(() => __scL.NET.sqPeers.length > 0), 15000);
  K('arkadaşı sahibini o karakterle görür', await bk(() => B.evaluate(k => JSON.stringify([...__scL.NET.sqPeers]).includes(`"ch":"${k}"`), KR), 9000));
  K('sahte seçim askere çevrildi', await A.evaluate(k => { const s = JSON.stringify([...__scL.NET.sqPeers]); return s.includes('"ch":"Can"') && !s.includes(`"ch":"${k}"`); }, KR));
  await A.reload(); await bk(() => A.evaluate(() => !!window.SC_ACCT), 25000); await W(1500); K('sahibin seçimi yeniden girişte duruyor', await A.evaluate(() => (__scL.prof || __sc.prof).char) === KR);
  await O.bit([A, B]); })().catch(e => { console.log('ÇÖKTÜ', e.stack.slice(0, 600)); process.exit(1); });

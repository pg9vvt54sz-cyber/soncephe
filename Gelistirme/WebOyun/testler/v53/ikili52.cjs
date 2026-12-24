// İkili takım, Çanakkale (varsayılan harita): takım kur, birlikte başla, silah seç, aynı takım, takım arkadaşında kamuflaj
const O = require('./mac_ortak53.cjs')('ikili52', +process.env.PRT || 9885, { BEKLE_SN: '8', SECIM_HR: 'canakkale' }, 230), { K, bk, W } = O;
(async () => { const [A, B] = await O.gir(['Ali_A', 'Esma_B'], { mod: 'ikili', hr: 'canakkale' }); const ga = A.gid;
  for (const p of [A, B]) { p.on('console', m => /koptu|hata|indir|paket/i.test(m.text()) && console.log('  konsol', m.text().slice(0, 160))); await p.evaluate(l => { __scL.sqPres?.(); __scL.joinSquad('abcd2345', l); }, ga); }
  K('takım hazır', await bk(() => A.evaluate(() => !!__scL.NET.sqPeers[0]?.hz), 40000)); await W(1500);
  await O.bas(A); await W(1500); console.log('  A durum', JSON.stringify(await A.evaluate(() => [__scL.state, __scL.settings.harita, __scL.settings.mod, document.getElementById('startBtn')?.innerText, [...document.querySelectorAll('.toast,#toast,#lbMsg,.msg')].map(e => e.innerText).filter(Boolean).slice(0, 4), __scL.NET.sq?.leader === __scL.NET.gid]))); await A.screenshot({ path: O.G + 'ik_bas.png' });
  const g = await Promise.all([A, B].map(p => O.oyunda(p, 80000).then(() => 1, () => 0))); K('ikisi maçta', g.every(Boolean), g); if (!g.every(Boolean)) { await A.screenshot({ path: O.G + 'ik_a.png' }); await B.screenshot({ path: O.G + 'ik_b.png' }); return O.bit([A, B]); }
  const a = O.u(A), b = O.u(B); K('aynı takım, Çanakkale, ikili', a && b && a.tk === b.tk && O.M.harita === 'canakkale' || (a?.tk === b?.tk && (O.M.hr || O.M.harAd) === 'canakkale'), [a?.tk, b?.tk, O.M.harita, O.M.hr, O.M.mod]);
  K('silah seçimi iki ekranda', await bk(() => Promise.all([A, B].map(p => p.evaluate(() => !!document.querySelector('#ssK')))).then(r => r.every(Boolean)), 9000));
  K('takım arkadaşı ekranda', await bk(() => A.evaluate(() => __scL.NET.mates.size === 1), 40000));
  await bk(() => O.M.faz === 'savas', 60000); a.can = b.can = 1; b.kamo = 2; O.M.herkes({ k: 'kamo', i: b.i, v: 2 });
  K('takım arkadaşının kamuflajı görünür', await bk(() => A.evaluate(() => [...__scL.NET.mates.values()].some(o => o.rig.kamo === 2 && o.rig.kamoM)), 20000), await A.evaluate(() => [...__scL.NET.mates.values()].map(o => [o.rig.kamo, o.m?.i])));
  await O.bit([A, B]); })().catch(e => { console.log('ÇÖKTÜ', e.stack.slice(0, 600)); process.exit(1); });

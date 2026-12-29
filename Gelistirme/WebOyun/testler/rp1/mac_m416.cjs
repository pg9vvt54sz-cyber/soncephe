// RP Sezon 01: M416 Kelebek Kraliçesi'nin efektleri gerçek maçta: pembe namlu alevi, inceleme ve şarjör kelebekleri, dürbünler; sıradan M416 ile aynı süre ve geri tepme.
// node mac_m416.cjs PORT ÇIKTI_KLASÖRÜ
(async () => { const O = await require('./rp_ortak.cjs')({ tekA: 1 }), { A, B, u, D, W, bk, cek } = O;
  const ver = p => p.evaluate(() => { const L = __scL, P = L.player; P.gun = 'M416'; P.slots[0] = 'M416'; P.rig.attachWeapon('M416', true); P.holstered = P.rig.holstered = false; P.ammo.M416 = [30, 120]; P.fpp = false; }); for (const p of [A, B]) { Object.assign(u(p), { silahli: 1, uzun: 'M416' }); await ver(p); } await W(1500);
  const say = p => p.evaluate(() => __scL.KEL?.say ?? -1);
  // ateş: karşıdan ve yandan
  const yon = p => p.evaluate(() => { const P = __scL.player; P.yaw = 0; P.pitch = -.03; }); await yon(A); await yon(B); const at = async (p, ms) => { await p.evaluate(() => { __scL.btnHeld.fire = true; }); await W(ms); }; const birak = p => p.evaluate(() => { __scL.btnHeld.fire = false; });
  const bakB = () => B.evaluate(i => { const L = __scL, o = [...L.units.bots, ...L.NET.mates.values()].find(o => (o.i ?? o.d?.i ?? o.m?.i) === i), P = L.player, r = o?.rig.root.position; if (r) { P.yaw = Math.atan2(P.pos.x - r.x, P.pos.z - r.z); P.pitch = -.03; } }, u(A).i); await bakB();
  await at(A, 500); for (let i = 0; i < 3; i++) await cek(A, 'a' + i); await cek(B, 'a3'); await birak(A); await W(400);
  await A.evaluate(() => { __scL.player.fpp = true; }); await W(1200); await at(A, 500); await cek(A, 'b0'); await cek(A, 'b1'); await birak(A); await W(700);
  await A.evaluate(() => { __scL.player.yaw = 0; });
  // inceleme
  await A.evaluate(() => { __scL.player.fpp = false; }); await bk(() => A.evaluate(() => !(__scL.player.shotT > 0) && !(__scL.player.curSpeed > .1)), 9000); const inc = await A.evaluate(() => { const P = __scL.player, i = __scL.JST.liste.findIndex(j => j[0] === 'Silah_Incele'); __scL.JST.yap(i); return P.jest?.k || [P.reload, P.shotT, P.holstered]; }); let en = 0; const t0 = Date.now(); let k = 0; while (Date.now() - t0 < 5000) { const n = await say(A); en = Math.max(en, n); if (n > 3 && k < 2) { await cek(A, 'c' + k++); } await W(120); } D('incelemede kelebek uçuşur', en > 0, { en, inc: String(inc) });
  // şarjör: kelebek var, süre sıradan silahla aynı
  await A.evaluate(() => { __scL.player.ammo.M416 = [5, 120]; }); await A.keyboard.press('KeyR'); en = 0; k = 0; let T = 0; await bk(async () => { const o = await A.evaluate(() => [__scL.player.reload, __scL.player.reloadT, __scL.KEL?.say ?? -1]); T = Math.max(T, o[1] || 0); en = Math.max(en, o[2]); if (o[2] > 3 && !k++) await cek(A, 'd0'); return o[0] <= 0 && T > 0 && en > 0; }, 15000); D('şarjörde kelebek uçuşur', en > 0, en);
  await B.evaluate(() => { __scL.player.ammo.M416 = [5, 120]; }); await bk(async () => await say(B) === 0, 12000); /* A'nın şarjör kelebekleri B'nin ekranından da kalksın */ await B.keyboard.press('KeyR'); await W(250); const Tb = await B.evaluate(() => __scL.player.reloadT); D('şarjör süresi sıradan M416 ile aynı', T > 0 && T === Tb, [T, Tb]); D('sıradan M416’da kelebek yok', await say(B) === 0);
  O.son(); })();

// v39: katılma isteği, son oynananlar (10 kişi, gün), ajans sohbeti günü, sıralama canlı
const { bak, son, sunucu, hesap, baglan, W, K, fs, path } = require('../rg/sunucu_ortak.cjs');
(async () => {
  const s = await sunucu(9871); const H = []; for (let i = 0; i < 6; i++) H.push(await hesap(s)); await W(200);
  const P = []; for (const h of H) P.push(await baglan(s, h)); await W(300); const [a, b, c, d, e, f] = P, g = P.map(p => p.gid || p.h.gid || p.h.kisi?.gid || p.h.profil?.id);
  console.log('gid', g[0] ? 'var' : JSON.stringify(Object.keys(H[0])));
  await s.kapat(false); const sf = path.join(s.veri, 'sosyal.json'); let v = {}; try { v = JSON.parse(fs.readFileSync(sf)); } catch {} v.no ||= 1; v.gm ||= []; v.dm ||= {}; v.k ||= {}; const n = Date.now(), dun = n - 86400000;
  v.k[g[0]] = { eng: [], ok: {}, son: [{ g: g[1], t: n, k: 1, m: 'manga' }, { g: g[2], t: n, k: 0, m: 'manga' }, { g: g[3], t: dun, k: 0, m: 'manga' }] }; fs.writeFileSync(sf, JSON.stringify(v));
  const s2 = await sunucu(9872, {}, { veri: s.veri }); const Q = []; for (const h of H) Q.push(await baglan(s2, h)); await W(300); const [A, B, C, D] = Q;
  const yz = (o, m) => new Promise(r => { const i = 'q' + Math.random(); const z = setTimeout(() => r(null), 3000), q = x => { if (x.t === 'ack' && x.id === i || x.id === i || x.i === i) { clearTimeout(z); o.dinle.delete(q); r(x); } }; o.dinle.add(q); o.m({ t: 'yz', id: i, ...m }); });
  const L = await yz(A, { is: 'liste' }); const sn = (L?.d || L?.veri || L?.data || L)?.son; bak('dünkü oyuncu listede yok', sn && sn.length === 2 && !sn.some(x => x.g === g[3]), JSON.stringify(sn?.map(x => [x.k, x.on, x.od]) || L));
  B.m({ t: 'join', room: 'takim-abcdefgh' }); C.m({ t: 'join', room: 'takim-abcdefgh' }); await W(400);
  const L2 = await yz(A, { is: 'liste' }); bak('takımdaki kişi sayısı', (L2?.data || L2)?.son?.[0]?.od === 2);
  let r = await yz(D, { is: 'istek', gid: g[1] }); bak('tanımadığı kişiye istek gitmez', r && !r.ok, r?.m || r?.msg || '');
  r = await yz(A, { is: 'istek', gid: g[2] }); bak('istek kabul edildi', r?.ok, JSON.stringify(r)); const i1 = await B.bek(m => m.t === 'yz' && m.k === 'istek', 2000); bak('istek lidere gitti', i1?.g === g[0]); bak('lider olmayana gitmedi', !C.L.some(m => m.k === 'istek'));
  r = await yz(C, { is: 'istekY', gid: g[0], ok: 1 }); bak('lider olmayan kabul edemez', r && !r.ok);
  r = await yz(B, { is: 'istekY', gid: g[0], ok: 0 }); const rd = await A.bek(m => m.k === 'istekRed', 2000); bak('ret iletildi', !!rd && !rd.sq); bak('kod sızmadı', !A.L.some(m => m.k === 'istekOk'));
  r = await yz(A, { is: 'istek', gid: g[1] }); r = await yz(B, { is: 'istekY', gid: g[0], ok: 1 }); const ok = await A.bek(m => m.k === 'istekOk', 2000); bak('kabulde takım kodu gitti', ok?.sq === 'abcdefgh', JSON.stringify(ok));
  r = await yz(B, { is: 'istekY', gid: g[0], ok: 1 }); bak('aynı istek ikinci kez kullanılamaz', r && !r.ok);
  for (const p of Q) p.w.close?.(); await s2.kapat(true); fs.rmSync(s.veri, { recursive: true, force: true });
  // birim: gece sıfırlama + ajans + sıralama
  const { Sosyal } = require(K + '/sosyal.js'), { Ajans } = require(K + '/ajans.js'), os = require('os'), tm = fs.mkdtempSync(os.tmpdir() + '/s39');
  const CC = { H: { gid: new Map(), dolu: () => false, art() {} }, acik: new Map(), send() {}, arkadas: () => false, oda: () => null, engelli: () => false }, S = new Sosyal(tm, CC);
  const M = []; for (let i = 0; i < 16; i++) M.push([String(100000000 + i), 1]); S.oynadi(M, 'manga'); bak('en çok 10 kişi saklanır', S.k.get('100000000').son.length === 10);
  const gercek = Date.now; const gece = Math.floor((gercek() + 10800000) / 86400000) * 86400000 + 86400000 - 10800000; Date.now = () => gece - 1000; S.oynadi(M, 'manga'); bak('23.59’da duruyor', S.gunSil() === 0 && S.k.get('100000000').son.length === 10); Date.now = () => gece + 1000; bak('00.00 TSİ’de sıfırlanıyor', S.gunSil() > 0 && S.k.get('100000000').son.length === 0);
  const J = new Ajans(tm, CC), aj = { msj: [{ i: 1, t: gece - 5000 }, { i: 2, t: gece + 500 }], uye: {} }; J.A.set('x', aj); J.gece(); bak('ajans sohbeti yalnız bugünü tutar', aj.msj.length === 1 && aj.msj[0].i === 2); Date.now = gercek; console.log(new Date(gece).toISOString());
  process.exit(son());
})().catch(e => { console.log('KALDI', e.stack); process.exit(1); });

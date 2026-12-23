// Bulunan sunucu hatalarının yeniden üretimi (gerçek sunucu süreci). K=<klasör> node sunucu_hata.cjs [port]
const O = require('./sunucu_ortak.cjs'), { W, bak, fs, path, http } = O, port = +process.argv[2] || 9701, net = require('net');
const ham = (yol, ms = 3000) => new Promise(r => { const q = http.get({ host: '127.0.0.1', port, path: yol }, y => { y.resume(); r(y.statusCode); }); q.on('error', () => r('hata')); q.setTimeout(ms, () => { q.destroy(); r('yanıt yok'); }); });
(async () => {
  let s = await O.sunucu(port, { BEKLE_SN: '6', KAYIT_SAAT: '8' });
  bak('H1 bozuk yol (%00) yanıtsız asılı kalmaz', await ham('/%00') === 400, String(await ham('/a%00b')));
  { const L = await Promise.all([...Array(24)].map((_, i) => s.api('kayit', { ad: 'yaris_' + i, sifre: 'sifre123', kosul: 1 }))); const n = L.filter(r => r.kod === 200).length; bak('H2 aynı anda gelen kayıtlar saatlik sınırı (8) aşamaz', n <= 8, `açılan hesap ${n}/24`); }
  { const L = await Promise.all([...Array(80)].map((_, i) => s.api('giris', { ad: 'yaris_0', sifre: 'yanlis' + i }))); const n = L.filter(r => r.kod === 401).length; bak('H3 aynı anda gelen şifre denemeleri sınırı (6) aşamaz', n <= 6, `denenen şifre ${n}/80`); }
  await s.kapat();
  s = await O.sunucu(port, { BEKLE_SN: '6' }); const a = await O.hesap(s);
  { // eşleştirme sürerken kopan oyuncu maçta "bağlı" görünüp kalmamalı
    let kalan = 0; for (let i = 0; i < 6; i++) { const h = await O.hesap(s), c = await O.baglan(s, h); c.m({ t: 'mac', is: 'ara', mod: 'tekli', hr: i % 2 ? 'vadi' : 'sehir', id: 1 }); await W(i); c.w.terminate(); } await W(2500); const o = (await s.saglik()).mac; kalan = o.oyuncu; bak('H4 maç kurulurken kopan oyuncu hayalet kalmaz', kalan === 0, `bağlı görünen ${kalan}`); }
  { // uzun / denetimsiz görünen ad
    const c = await O.baglan(s, a); await c.sor({ t: 'psave', prof: { name: 'A\u202e' + 'X'.repeat(20000), char: 'Erkek' } }); const r = await c.sor({ t: 'rk', is: 'kart', gid: a.gid }); bak('H5 profil adı sunucuda da 16 karakterle sınırlı', r?.data?.n?.length <= 16, `uzunluk ${r?.data?.n?.length}`); await c.sor({ t: 'psave', prof: { name: { x: 1 } } }); const r2 = await c.sor({ t: 'rk', is: 'kart', gid: a.gid }); bak('H5b ad metin değilse başkalarına nesne gitmez', typeof r2?.data?.n === 'string', JSON.stringify(r2?.data?.n)); c.w.terminate(); }
  { // okumayan istemci: yanıtlar sunucu belleğinde birikmemeli
    const c = await O.baglan(s, a), r0 = (await s.saglik()).bellekMB; await c.sor({ t: 'psave', prof: { name: 'A', yuk: 'x'.repeat(30000) } }); c.w._socket.pause(); let n = 0; const t0 = Date.now(); const z = setInterval(() => { for (let i = 0; i < 12; i++) { c.m({ t: 'ping', c: 1, id: n++ }); c.m({ t: 'yok', id: 1 }); c.m({ t: 'set', path: 'x', id: 'y'.repeat(200000) }); } }, 200); let kop = 0; while (Date.now() - t0 < 25000) { await W(1000); if ((await s.saglik()).cevrimici === 0) { kop = 1; break; } } clearInterval(z); const r1 = (await s.saglik()).bellekMB; c.w.terminate(); bak('H6 yanıt okumayan bağlantı belleği şişiremez', r1 - r0 < 80, `bellek ${r0} → ${r1} MB${kop ? ', bağlantı kesildi' : ''}`); }
  { const c = await O.baglan(s, a); const L = await Promise.all([...Array(60)].map(() => c.sor({ t: 'yz', is: 'al' }, 4000))); bak('H7 yazışma listesi isteği hız sınırlı', L.filter(r => r?.ok).length < 60, `yanıtlanan ${L.filter(r => r?.ok).length}/60`); c.w.terminate(); }
  await s.kapat(false);
  { // bozulan oyuncular.json (arkadaş listeleri) sessizce boş dosyayla ezilmemeli
    const f = path.join(s.veri, 'oyuncular.json'); fs.writeFileSync(f, '{"abc":{"gid":"123456789","fr":["1"'); await s.ac(); const c = await O.baglan(s, a); await c.sor({ t: 'set', path: 'oyuncular/' + (await c.bek(m => m.t === 'welcome')).id, data: { n: 'A', fr: [] } }); await s.kapat(false); const L = fs.readdirSync(s.veri).filter(q => q.startsWith('oyuncular.json')); bak('H8 okunamayan oyuncular.json saklanır', L.some(q => /bozuk/.test(q)), L.join(' ')); }
  fs.rmSync(s.veri, { recursive: true, force: true }); process.exit(O.son()); })().catch(e => { console.error(e); process.exit(2); });

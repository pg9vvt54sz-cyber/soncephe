// On rütbe çerçevesi: node sunucu/testler/cerceve.cjs. Sunucunun yolladığı kodların hem Unity'de hem web'de doğru okunduğunu denetler; canlı sunucuya bağlanmaz.
const path = require('path'), fs = require('fs'), os = require('os'), S = path.join(__dirname, '..'), K = require(S + '/kademe.js'), { Rank } = require(S + '/rank.js');
let ok = 0, kal = 0; const D = (ad, v, ek) => { if (v) ok++; else { kal++; console.log('KALDI', ad, JSON.stringify(ek) ?? ''); } };
(async () => {
  const f = path.join(os.tmpdir(), 'kademe_' + process.pid + '.mjs'); fs.writeFileSync(f, fs.readFileSync(path.join(S, '../web/kademe.js'), 'utf8')); let W; try { W = await import('file://' + f); } catch (e) { console.log('web/kademe.js açılamadı:', e.message); } fs.rmSync(f);
  const AD = K.CER_GRUP, kp = g => [0, 400, 900, 1500, 2250, 3150, 4150, 4750, 5450, 5450][g], P = (g, ek = {}) => ({ kp: kp(g), kpEn: kp(g), kn: g === 9 ? K.FATIH : K.kademe(kp(g)), enk: g === 9 ? K.FATIH : K.kademe(kp(g)), ...ek });
  for (let g = 0; g < 10; g++) {
    const p = P(g), c = K.cerGor(p), bek = g === 6 ? 'tac.0' : g === 7 ? 'tac.00' : AD[g]; D('otomatik ' + AD[g], c === bek, [c, K.grup(K.rutbe(p))]);
    for (let h = 0; h < 10; h++) D(`${AD[g]} rütbesinde ${AD[h]} seçimi`, K.cerGecer(AD[h], p) === (h <= g)); D('çerçevesiz', K.cerGor({ ...p, cr: 'yok' }) === 'oto' + g);
    if (W) { const z = W.cerCoz(c), o = W.cerCoz('oto' + g); D('web doğru çerçeveyi görür ' + AD[g], z && z.g === g && !z.s, [c, z]); D('web’de çerçevesiz yok', o && o.g === g && W.cerceve('oto' + g) !== '', [g, o]); }
    D('kısa kod', K.kodTemiz('-'.repeat(13), p)[9] === { 6: 't', 7: 't' }[g] || K.kodTemiz('-'.repeat(13), p)[9] === K.CERCEVE[AD[g]][0], K.kodTemiz('-'.repeat(13), p));
  }
  D('harfler tek', new Set(Object.values(K.CERCEVE).map(x => x[0])).size === Object.keys(K.CERCEVE).length); { const p = P(7, { cr: 'as' }); K.temizle(p); D('seçim silinmez', p.cr === 'as'); const q = P(2, { cr: 'fatih' }); K.temizle(q); D('kilitli seçim silinir', q.cr === ''); }
  D('sezon damgası', K.cerGecer('bronz.1', { ...P(3), cv: ['bronz.1'] }) && !K.cerGecer('bronz.2', { ...P(3), cv: ['bronz.1'] }) && K.cvGor(['bronz.1', 'as.2', 'as.2', 'olmaz.1']).join() === 'bronz.1,as.2');
  { const css = fs.readFileSync(path.join(S, '../web/stil152s.css'), 'utf8'); D('pano sınıfı (pn) ekranı kaplamaz: maç geçmişinde geri, ayarlarda sayfa görünür', !/#sayfa \.pn[.{][^}]*inset:0/.test(css)); }
  console.log(`${ok} geçti, ${kal} kaldı`); process.exit(kal ? 1 : 0);
})();

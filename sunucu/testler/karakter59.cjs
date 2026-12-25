// Çalıştırma komutu: node sunucu/testler/karakter59.cjs
// Geçici veri klasörü ve yapay hesaplar kullanılır.
'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), os = require('node:os');
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'sc-kar-'));
process.env.DATA_DIR = tmp;
const yer = require.resolve('../kar55.js');
let h;
try {
  const isimler = ['Ali', 'Askim', 'Ahu', 'Aysun', 'Kumru'];
  const izin = Object.fromEntries(isimler.map((k,i) => [k,String(100000001+i)]));
  const kapali = require(yer);
  for (const k of isimler) assert.equal(kapali.karTemiz(k, izin[k]), 'Can');
  delete require.cache[yer];
  const dosya = path.join(tmp, 'karakter-sahipleri.json');
  const { Kumru, ...onceki } = izin;
  fs.writeFileSync(dosya, JSON.stringify(onceki));
  assert.equal(require(yer).karTemiz('Kumru', Kumru), 'Can');
  assert.equal(require(yer).ozelKar(izin.Ahu), 'Ahu');
  delete require.cache[yer];
  for (const hatali of ['', izin.Ali, null]) {
    fs.writeFileSync(dosya, JSON.stringify({...izin, Kumru: hatali}));
    assert.throws(() => require(yer), /Kumru/);
  }
  fs.writeFileSync(dosya, JSON.stringify(izin));
  const {karTemiz, ozelKar} = require(yer);
  const {Hesaplar} = require('../hesap.js');
  h = new Hesaplar(tmp);
  for (const [k,gid] of [...Object.entries(izin), ['', '100000006']]) {
    assert.equal(ozelKar(gid), k);
    const a = {uid:'test'+gid, gid, ad:'test'+gid, prof:{char:'Erkek'}};
    h.dizin(a);
    assert.equal(a.prof.char, k === 'Ali' ? 'Ali' : 'Can');
    for (const ad of [...isimler,'Erkek','Esma','Can','Elif','constructor',null]) {
      const karakter = ad === 'Erkek' ? 'Ali' : ad === 'Esma' ? 'Askim' : ad;
      const beklenen = karakter === k || karakter === 'Elif' ? karakter : 'Can';
      assert.equal(karTemiz(ad, gid), beklenen);
      assert(h.profYaz(a, {char:ad, id:izin.Ali, gid:izin.Ali, name:'Ali', ozelKar:ad}));
      const o = h.ozet(a);
      assert.equal(o.ozelKar,k);
      assert.equal(o.prof.char,beklenen);
    }
  }
  console.log('Karakter sahipliği ve profil testleri geçti.');
} finally {
  clearInterval(h?.zar);
  fs.rmSync(tmp,{recursive:true, force:true});
}

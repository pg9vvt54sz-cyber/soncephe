// node testler/mobil-koruma.mjs
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

for (const yol of ['web', 'Gelistirme/WebOyun']) {
  const kod = readFileSync(new URL('../' + yol + '/kalite.js', import.meta.url));
  const { Kalite, Tempo, BASAMAK } = await import('data:text/javascript;base64,' + kod.toString('base64'));
  const tempo = new Tempo();
  const kalite = new Kalite(() => {}, () => {});
  function oyna(fps, sn, is, isi, hedef = 60) {
    for (let i = 0; i < Math.round(fps * sn); i++) {
      const hal = tempo.hal;
      tempo.kare(1 / fps, hedef, is, isi, kalite.sonda);
      if (tempo.hal !== hal) kalite.yari();
      else kalite.kare(1 / fps, hedef / tempo.b, is, tempo.b > 1, isi);
    }
  }
  oyna(29, 40, 20, 0);
  assert.equal(tempo.b, 2);
  assert.equal(kalite.koruma, false);
  for (const [fps, is] of [[8.3, 52.8], [14.7, 33.4], [23.2, 19]]) {
    oyna(fps, 40, is, 2);
    assert.equal(kalite.koruma, true);
    assert.equal(kalite.i, BASAMAK.length - 1);
    assert.equal(kalite.yuk, 2);
  }
  oyna(30, 8, 8, 0);
  assert.equal(kalite.koruma, true);
  oyna(30, 14, 8, 0);
  assert.equal(kalite.koruma, false);
  assert.equal(tempo.b, 1);
  oyna(60, 90, 7, 0);
  assert.equal(kalite.i, 0);
  assert.equal(kalite.yuk, 0);
  // Elle 30 seçildiğinde hız ikinci kez yarıya inmemeli.
  oyna(24, 5, 24, 0, 30);
  assert.equal(tempo.b, 1);
  assert.equal(kalite.koruma, true);
  kalite.sifirla();
  assert.equal(kalite.koruma, false);
  console.log(yol, 'mobil koruma testi geçti');
}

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

for (const yol of ['web', 'Gelistirme/WebOyun']) {
  const kod = readFileSync(new URL('../' + yol + '/kalite.js', import.meta.url));
  const { Kalite, InisOlcum } = await import('data:text/javascript;base64,' + kod.toString('base64'));
  const k = new Kalite(() => {}, () => {});
  const pc = new Kalite(() => {});
  pc.iniseHazir();
  assert.equal(pc.koruma, false);
  for (let i = 0; i < 1200; i++) {
    k.iniseHazir();
    k.kare(1 / 60, 60, 8);
  }
  assert.equal(k.koruma, true);
  assert.equal(k.yuk, 2);
  for (let i = 0; i < 300; i++) k.kare(1 / 60, 60, 8);
  assert.equal(k.koruma, true);
  for (let i = 0; i < 1200; i++) k.kare(1 / 60, 60, 8);
  assert.equal(k.koruma, false);
  const iz = new InisOlcum();
  iz.kare(100, 'ucak', false);
  iz.kare(125, 'air', false);
  iz.kare(160, 'air', true);
  iz.kare(210, 'air', true);
  iz.kare(2410, 'ground', false);
  iz.kare(2450, 'ground', false);
  iz.ara();
  iz.kare(25000, 'ground', false);
  assert.deepEqual(iz.ms, { ucMs: 25, atMs: 35, parMs: 50, inMs: 2200 });
  iz.sifirla();
  assert.deepEqual(iz.ms, {});
  console.log(yol, 'iniş ve donma ölçümü geçti');
}

// Kararlı yarı hızda iniş koruması çözünürlüğü en altta kilitlememeli.
for (const yol of ['web', 'Gelistirme/WebOyun']) {
  const { Kalite, BASAMAK } = await import('data:text/javascript;base64,' + readFileSync(new URL('../' + yol + '/kalite.js', import.meta.url)).toString('base64'));
  for (const [fps, yari] of [[30, true], [30, false], [60, false], [90, false]]) {
    const k = new Kalite(() => {}, () => {});
    const oyna = (sn, hiz, isi) => {
      for (let i = 0; i < sn * hiz; i++) k.kare(1 / hiz, fps, 5, yari, isi);
    };
    k.iniseHazir();
    oyna(6, fps, 0);
    assert.equal(k.i, BASAMAK.length - 1);
    oyna(54, fps, 0);
    assert.equal(BASAMAK[k.i].olcek, yari ? .8 : 1);
    oyna(6, 14, 2);
    oyna(20, fps, 2);
    assert.equal(k.koruma, true);
    assert.equal(k.i, BASAMAK.length - 1);
  }
  console.log(yol, 'iniş sonrası çözünürlük ve ısınma testi geçti');
}

// node Gelistirme/WebOyun/testler/v89/karayel93.mjs
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {araziAc} from '../../arazi.js';
import {camListe, keser} from '../../camveri89.js';
import {duzen93} from '../../harita_uretici/ada/duzen93.mjs';
import {evTarif} from '../../arazi.js';
const oku = f => readFileSync(new URL('../../../../' + f, import.meta.url));
const json = oku('web/harita/ada.json');
for (const p of ['sunucu/buyuk', 'Gelistirme/WebOyun/harita']) assert(json.equals(oku(p + '/ada.json')));
const J = JSON.parse(json), A = araziAc(J, oku('web/harita/ada.bin'));
assert.equal(J.CIT.length, 0);
assert.deepEqual(new Set(J.ARAC.map(a => a[0])), new Set(['Uaz','Toros','Taksi','Motosiklet']));
for (const k of A.KOP) {
  const L = J.PROP.filter(([,x,z]) => {
    const dx = x-k.ax, dz = z-k.az, t = dx*k.ux + dz*k.uz;
    return t >= 0 && t <= k.L && Math.abs(dz*k.ux - dx*k.uz) <= 5;
  });
  assert.equal(L.length, 2);
  for (const [id,x,z,,y] of L) {
    assert.equal(J.PROPAD[id], 'Bariyer');
    assert.equal(y, A.kopruY(x,z));
  }
}
let n = 0;
for (let i=0; i<A.DN; i++) for (let j=0; j<A.DN; j++)
  A.doga(i,j,(_,x,z) => { assert(A.kopruY(x,z) < -90); n++; });
const cam = camListe(J.EV.map(e => ({...evTarif(e), y:e[1]+.05})));
assert(cam.length > 0);
for (const c of cam) {
  const dx = c.eks ? 1 : 0, dz = 1-dx, y = (c.y0+c.y1)/2;
  assert(keser(c,c.x-dx,y,c.z-dz,c.x+dx,y,c.z+dz) >= 0);
}
duzen93(J,A);
assert.equal(JSON.stringify(J) === json.toString(), true);
console.log(A.KOP.length, 'köprü,', n, 'doğa nesnesi,', cam.length, 'cam kontrol edildi');

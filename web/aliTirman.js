// Ali için yüzeye göre zamanlanan çıkış, engel aşma ve temas IK.
import * as THREE from './lib/three.module.js';
import { SON, kolIK } from './kavrama.js';
import { pozGecis } from './anim51.js';
// Temas zamanı, göğüs hizası ve el açıklıkları. Saat 0..100 aralığında.
function temas(ust,bas,son){
 return {ust,el:[1,-1].map(y=>[y,bas,son,.235*y,.035,.06])};
}
const TABLO={Ali_Atla:temas(1,6,47),Ali_Cik:temas(1,4,51),Ali_Tirman:temas(2,18,58)};
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, clamp = (v, a, b) => v < a ? a : v > b ? b : v, ss = (a, b, x) => { x = clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
export const TIRAD = /^(Climb_1m|Kenar_Cik|Pencere_Gec)$/;
const G=14, ATLA=1.3, YUKSEK=1.7;
export const aliMi = r => r?.kar === 'Ali' && !r.kolRig && !!r.clips?.Ali_Cik;

// c: tirman.js'nin bulduğu yer. E: { bos(x,y,z,r), zemin(x,z,y) }. c.ali = örnek listesi [{ t, ad, f, z, y, u }] ve temaslar
export function aliTirKur(c, E, hiz = 0) { if (!c || c.mer || !c.P) return null;
  const nx = -Math.sin(c.yaw), nz = -Math.cos(c.yaw), [A, , M, S] = c.P, cift = c.uc != null, df = cift ? c.uc - c.d[1] : c.duv ? .08 : .1, F = { x: M.x - nx * df, z: M.z - nz * df }, en = cift ? 2 * (c.uc - c.d[1]) : 9;
  const z0 = (A.x - F.x) * nx + (A.z - F.z) * nz, u0 = (A.x - F.x) * nz - (A.z - F.z) * nx, zS = (S.x - F.x) * nx + (S.z - F.z) * nz, y0 = A.y, s = c.s, h = s - y0, hz = clamp(hiz / 6.5, 0, 1), L = [], R = .38;
  const ad = cift && h <= ATLA ? 'Ali_Atla' : h < YUKSEK ? 'Ali_Cik' : 'Ali_Tirman';
  const as=ad==='Ali_Atla', uzun=ad==='Ali_Tirman';
  const sure=(as ? .86:uzun?1.56:1.06)*(1-.14*hz)+Math.max(0,-z0-.65)/5;
  const dus=cift&&(c.dus||s-S.y>.55), tT=sure*.24;
  const son=as ? .66:.82, temasZ=Math.max(z0,-.45);
  const zUst=cift?Math.min(en*.5,.28):zS;
  const gecis=cift?Math.min(zS,Math.max(zUst,en+.25)):zS;
  // Engel yüzüne değmeden yüksel. Karşı kenar geçildikten sonra yerçekimi devrede.
  for(let i=0;i<=40;i++){
    const u=i/40, k=ss(0,.25,u), cik=ss(.04,as ? .45:.68,u);
    let z=z0+(temasZ-z0)*k+(zUst-temasZ)*ss(as ? .32:.55,son,u);
    let y=y0+h*cik;
    if(cift){
      z+=(gecis-zUst)*ss(son-.13,son+.07,u)+(zS-gecis)*ss(son+.07,1,u);
      const dt=Math.max(0,(u-son-.07)*sure);
      y+=as ? .12*Math.sin(Math.PI*ss(.27,son+.07,u)):0;
      y+=dus?-G*.5*dt*dt:(S.y-s)*ss(son+.07,1,u);
    }
    L.push({t:u*sure,ad,f:u*100,z,y});
  }
  const vy=dus?-G*(1-son-.07)*sure:0;
  c.dur = sure; c.bit = 1; c.dus = dus; c.vy = vy; c.ucus = clamp((vy + Math.sqrt(vy * vy + 2 * G * Math.max(0, L.at(-1).y - S.y))) / G, .1, 1); /* düşüş süresi: hava kaydı inişe yetişsin */ c.klip = ad === 'Ali_Atla' ? 'Pencere_Gec' : c.asil ? 'Kenar_Cik' : 'Climb_1m'; c.kenar = null;
  return c.ali = { ad, L, dus, F, nx, nz, u0, tT: Math.max(tT, Math.min(.3, sure * .4)), en, s, h, y0, g: S.y, cift, sure, t: 0, on: true, son: false, i: 0, klip: L[0].ad, f: L[0].f, yer: new V3(), goz: 1.6, dz: { Left: new V3(), Right: new V3(), e0: new V3(), e1: new V3() }, ik: 1 }; }
// t: 0..1 → kökün yeri, oynayan kayıt ve kare
export function aliTirYer(o, t) { const L = o.L, q = clamp(t, 0, 1) * o.sure; let i = o.i; if (i >= L.length - 1 || L[i].t > q) i = 0; while (i < L.length - 2 && L[i + 1].t <= q) i++; o.i = i; const a = L[i], b = L[Math.min(i + 1, L.length - 1)], k = clamp((q - a.t) / Math.max(1e-5, b.t - a.t), 0, 1), z = a.z + (b.z - a.z) * k, u = o.u0 * (1 - ss(0, 1, q / o.tT)); o.t = t; o.klip = a.ad; o.f = a.ad === b.ad ? a.f + (b.f - a.f) * k : a.f;
  o.yer.set(o.F.x + o.nx * z + o.nz * u, a.y + (b.y - a.y) * k, o.F.z + o.nz * z - o.nx * u); const g=1.55-.48*Math.sin(t*Math.PI); o.goz = g + (1.6 - g) * Math.max(ss(.82, 1, t), 1 - ss(0, .15, t)); return o; }
// kaydı çalar: hangi kayıt sec62'den (rig.aliT), saat buradan. Kayıt değişince poz yumuşak geçer
export function aliTirOyna(r, ad) { const o = r.aliT, e = r.cur?.getClip().name; r.play(ad, .1, 1, true); const a = r.cur; if (a?.getClip().name !== o.klip) return; if (/^Ali_(Atla|Cik|Tirman)$/.test(e) && e !== o.klip) pozGecis(r, .16); a.timeScale = 0; a.time = clamp(o.f*.01*a.getClip().duration, 0, a.getClip().duration - 1e-4); }

// ---- el ve ayak temasları: kavrama.js her karede, poz kaydedilmeden önce çağırır
const YAN = ['Left', 'Right'], _a = new V3(), _b = new V3(), _c = new V3(), _q = new Q4(), _q2 = new Q4(), _q3 = new Q4(), GEC = { Ali_Atla: [39, 35], Ali_Cik: [54, 48], Ali_Tirman: [62, 54] }; // o kareden sonra ayak engelin üstündedir
SON.push((rig, T, dt, lod, klip) => { const o = rig.aliT; if (!o?.on || !o.ik || lod > 1 || !TIRAD.test(klip) || !aliMi(rig)) return; const B = rig.bones; rig.root.updateMatrixWorld(true);
  const z = p => (p.x - o.F.x) * o.nx + (p.z - o.F.z) * o.nz;
  if (o.klip === o.ad) for (const [yan, f0, f1, u, y, d] of TABLO[o.ad].el) { const Y = yan > 0 ? 'Left' : 'Right'; if (o.ad === 'Ali_Atla' && d > .5 && o.en < d + .02) continue; const ilk = o.L.find(q => q.ad === o.ad).f, bas = Math.max(f0, o.ad === 'Ali_Atla' && d < .5 ? Math.min(f0 + Math.abs(o.h - TABLO.Ali_Atla.ust) * 14, f1 - 1) : ilk), w0 = ss(bas - 1, bas + 3.5, o.f) * (1 - ss(f1 - 1, f1 + 3.5, o.f)); if (w0 < .004) continue;
    const H = B[Y + '_Hand'], q = H.getWorldPosition(_a), k = clamp(d, -.12, o.en - .05); _b.set(o.F.x + o.nx * k + o.nz * u, o.s + y, o.F.z + o.nz * k - o.nx * u); const w = w0 * (1 - ss(.38, .62, q.distanceTo(_b))); if (w < .004) continue; H.getWorldQuaternion(_q); _b.lerp(q, 1 - w); kolIK(B[Y + '_UpperArm'], B[Y + '_LowerArm'], H, _b.clone()); H.parent.getWorldQuaternion(_q2).invert(); H.quaternion.copy(_q2.multiply(_q)); H.updateMatrixWorld(true); }
  // el kenarın altındayken duvarın içine girmez
  YAN.forEach((Y, i) => { const H = B[Y + '_Hand'], D = o.dz['e' + i]; H.getWorldPosition(_a); const d = z(_a), g = d + .09, hd = _c.set(0, 0, 0); if (g > 0 && _a.y < o.s - .09 && (o.klip !== o.ad || o.f < GEC[o.ad][i]) && d < .5) hd.set(-o.nx * g, 0, -o.nz * g); D.lerp(hd, 1 - Math.exp(-dt * 60)); if (D.lengthSq() < 1e-6) return; H.getWorldQuaternion(_q3); kolIK(B[Y + '_UpperArm'], B[Y + '_LowerArm'], H, _b.copy(_a).add(D).clone()); H.parent.getWorldQuaternion(_q2).invert(); H.quaternion.copy(_q2.multiply(_q3)); H.updateMatrixWorld(true); });
  // gövde yatayken sırttaki tüfek sırta yaklaşır
  { const C = B.UpperChest; C.getWorldQuaternion(_q).multiply(T.qC); rig.root.getWorldQuaternion(_q2).invert(); _q.premultiply(_q2); _b.set(0, 1, 0).applyQuaternion(_q); const e = ss(.15, .75, 1 - _b.y) * .075; if (e > .001) { _a.set(0, 0, e).applyQuaternion(_q); for (const k in T.sil) { const q = T.sil[k]; if (q.S.tur === 'tabanca' || !(q.ks > .5)) continue; const m = q.w.matrix.elements, w = ss(.5, 1, q.ks); m[12] += _a.x * w; m[13] += _a.y * w; m[14] += _a.z * w; q.w.matrixWorldNeedsUpdate = true; } } }
  // ayak: engelin içine ve yere girmez. Düzeltme yumuşatılır, titremez
  YAN.forEach((Y, i) => { const F = B[Y + '_Foot'], P = B[Y + '_Toes']; if (!F || !P) return; P.getWorldPosition(_a); F.getWorldPosition(_b); const d = z(_a), ust = o.klip === o.ad && o.f >= GEC[o.ad][i], hd = _c.set(0, 0, 0), taban = .035;
    if (!ust) { const g = d + .075; if (g > 0 && _a.y < o.s + .02) hd.set(-o.nx * g, 0, -o.nz * g); if (_a.y < o.y0 + taban) hd.y = o.y0 + taban - _a.y; }
    else { const zem = d > -.06 && d < o.en + .05 ? o.s : d >= o.en + .05 ? Math.min(o.g, o.s) : -99; if (_a.y < zem + taban && zem > -90) hd.y = Math.min(.45, zem + taban - _a.y); }
    const D = o.dz[Y]; D.lerp(hd, 1 - Math.exp(-dt * 26)); if (D.lengthSq() < 1e-6) return; F.getWorldQuaternion(_q3); kolIK(B[Y + '_UpperLeg'], B[Y + '_LowerLeg'], F, _b.clone().add(D)); F.parent.getWorldQuaternion(_q2).invert(); F.quaternion.copy(_q2.multiply(_q3)); F.updateMatrixWorld(true); }); });

// tırmanışın sonunda çömelmeden ayağa kalkarken en alttaki ayak yüzeyde tutulur (anim51.js pozUygula çağırır). k: geçişin kalan payı
export function aliTirKalk(r, k) { const B = r.bones, H = B.Hips; if (!H?.parent) return; r.root.updateMatrixWorld(true); const y0 = r.root.matrixWorld.elements[13], alt = Math.min(B.Left_Toes.matrixWorld.elements[13], B.Right_Toes.matrixWorld.elements[13]) - y0 - .035, e = H.parent.matrixWorld.elements[5]; if (Math.abs(e) < .1 || Math.abs(alt) > .4) return; H.position.y -= alt * ss(0, .25, k) / e; H.updateMatrixWorld(true); }

// ---- ağdan gelen Ali (rakip, takım arkadaşı): aynı engel burada da ölçülür, aynı hareket aynı yerde oynar. poz: ağdan gelen yer (değiştirilir), ky: kökün yönü
// dönen: true ise klip buradan sürülür (aliTirOyna). Engel bulunamazsa kayıt ağın yerinde, temassız oynar
export function aliTirUzak(r, ad, poz, ky, dt, E, bot) { let o = r.aliT; const is = TIRAD.test(ad) && aliMi(r);
  if (!is) { r._tk = null; if (o?.on) { o.w -= dt / .18; if (o.w <= 0 || o.w !== o.w) { o.on = false; return false; } if (!o.bitti) { o.bitti = true; pozGecis(r, .26); if (!o.dus && ad !== 'Jump_Air') r.gcSon = aliTirKalk; o.of = o.yer.clone().sub(poz); if (o.of.lengthSq() > .8) o.of.set(0, 0, 0); } poz.addScaledVector(o.of, ss(0, 1, o.w)); } return false; }
  if (r._tk !== ad) { r._tk = ad; pozGecis(r, .18); let c = null; try { c = E.T.basla({ pos: poz.clone(), yaw: ky - Math.PI, radius: .38, hiz: 5 }); } catch { c = null; } if (c && !c.mer) aliTirKur(c, E, 3); else c = null; o = c?.ali;
    if (!o) { const h = ad === 'Pencere_Gec' ? .95 : ad === 'Kenar_Cik' ? 1.9 : 1, n = [Math.sin(ky), Math.cos(ky)], P = (d, y) => ({ x: poz.x + n[0] * d, y: poz.y + y, z: poz.z + n[1] * d }); o = aliTirKur({ yaw: ky - Math.PI, s: poz.y + h, uc: ad === 'Pencere_Gec' ? .8 : undefined, d: [.2, .65, 1.4], P: [P(0, 0), P(.2, 0), P(ad === 'Pencere_Gec' ? .65 : .6, h), P(1.1, ad === 'Pencere_Gec' ? 0 : h)] }, { bos: () => false, zemin: () => -99 }, 3); o.ik = 0; }
    if (bot) o.sure2 = bot; o.w = 0; o.t = 0; r.aliT = o; }
  aliTirYer(o, Math.min(1, o.t + dt / (o.sure2 || o.sure))); if (o.ik) { if (o.yer.distanceTo(poz) > 1.6) o.ik = 0; o.w = Math.min(1, (o.w || 0) + dt / .14); poz.lerp(o.yer, ss(0, 1, o.w)); } else o.yer.copy(poz); return true; }

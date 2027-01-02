// SON CEPHE – RP ekranının 3B sahnesi: solda Pembe Kraliçe seti giyen karakter ve arkasında araba; ödüle dokununca o ödülün gerçek modeli (parmakla 360° döner, yakınlaşır).
// Kendi küçük sahnesinde çizilir (lobi sahnesi o sırada çizilmez). Aynı anda yalnız ekrandaki model bellektedir; sayfa kapanınca hepsi bırakılır.
import * as THREE from './lib/three.module.js';
import { KelebekSuru, halka } from './kelebek.js';
import { Parasut } from './parasut.js';
import { bicakModel } from './bicak.js';
import { ARAC_YUK } from './arac.js';
import * as DS from './desen.js';
const V3 = THREE.Vector3, FOV = 20, TG = Math.tan(FOV * Math.PI / 360), kis = (v, a, b) => v < a ? a : v > b ? b : v, W8 = ms => new Promise(r => setTimeout(r, ms));
const SET = { kostum: 'kralice', tac: 'kelebek', kask: '', maske: '', gozluk: '', canta: '', aksesuar: '', kanat: '' }, SILAH_DS = { sd: { M416: 'M416.6' }, hk: ['o.M416.6'] };
// giysi önizlemesinde kameranın baktığı yer: [orta yükseklik, görünen boy, yön]
const BAK = { tac: [1.66, .62, .35], kask: [1.62, .72, .4], maske: [1.60, .62, .2], gozluk: [1.62, .55, .2], canta: [1.22, 1.15, 2.75], kanat: [1.22, 1.62, 2.75], aksesuar: [.95, .8, .6], eldiven: [1.15, 1.0, -.35], tum: [.94, 1.98, .25] };
// modeli olmayan ödüller (avatar, çerçeve, arka plan, ünvan, emoji) sayfada kendi kullanıldığı biçimle gösterilir
export const ucBoyutlu = o => !!o && !/^([vgumc]|uc)\./.test(o.k[0]);

export function rpSahneKur(C) {
  const { EK } = C; let s = null, no = 0; const A = { get acik() { return !!s; }, get S() { return s; } };
  const isik = (x, r, g, a, b, c) => { const l = new THREE.DirectionalLight(r, g); l.position.set(a, b, c); x.add(l, l.target); return l; };
  A.ac = sade => { if (s) return; const S = new THREE.Scene(); S.environment = C.ortam(); s = { S, k: new THREE.PerspectiveCamera(FOV, 1, .05, 90), t: 0, son: 0, n: null, y: 0, p: .06, z: 1, zh: 1, bos: 0, kutu: null, sade, L: [] };
    const a = isik(S, 0xfff1ea, 3.1, 3.2, 5, 6); s.L.push(a, isik(S, sade ? 0x8fd0ff : 0xff9fd6, 2.2, -5, 3.4, -4), isik(S, sade ? 0xbfe0ff : 0xc9b6ff, 1.9, 5, 3, -4.5), isik(S, sade ? 0xe6f2ff : 0xffe3f2, .8, -5, 1.5, 5)); S.add(new THREE.HemisphereLight(sade ? 0xf4f9ff : 0xfff0fa, sade ? 0x4a5a70 : 0x6a4a78, .95)); // sade: mağaza (beyaz-mavi ışık, kelebek yok)
    if (!C.az()) { a.castShadow = true; a.shadow.mapSize.set(1024, 1024); Object.assign(a.shadow.camera, { left: -3.4, right: 3.4, top: 3.2, bottom: -2.4, near: 1, far: 18 }); a.shadow.bias = -.0005; a.shadow.normalBias = .012; }
    s.yer = new THREE.Mesh(new THREE.PlaneGeometry(18, 12), new THREE.ShadowMaterial({ opacity: .42, depthWrite: false })); s.yer.rotation.x = -Math.PI / 2; s.yer.receiveShadow = true; S.add(s.yer);
    s.kl = new KelebekSuru(C.az() ? 4 : 9); S.add(s.kl.m); };
  const at = () => { const n = s?.n; if (!n) return; s.n = null; n.kok.removeFromParent(); try { n.birak?.(); } catch (e) { console.warn('rp önizleme', e); } };
  A.kapat = () => { if (!s) return; no++; at(); s.kl.birak(); for (const l of s.L) l.dispose(); s.yer.geometry.dispose(); s.yer.material.dispose(); s.S.environment = null; s.S.clear(); s = null; C.bitti?.(); };

  // ---- karakter: giysisi inene kadar bekler
  async function kisi(kar, eq, o = {}) { const kur = () => { const r = new C.Rig(C.karModel(kar, null), C.CLIPS()); r.ds = o.ds || DS.kodla(C.prof, true); if (o.silah && C.ASSETS[o.silah]) r.attachWeapon(o.silah, false); if (eq.kask !== '') r.attachHelmet?.(); r.carry = 'lobi'; r.giy({ ...C.prof.eq, kostum: '', tac: '', kanat: '', ...eq }); r.holstered = !o.silah; r.silahGizli = !o.silah; r.play(o.silah ? 'Idle' : 'Idle', 0); r.mixer.update(.05); return r; };
    if (!C.ASSETS[kar]) await C.loadSet([kar], 'karakter', () => {}); if (o.silah && !C.ASSETS[o.silah]) await C.loadSet([o.silah], 'silah', () => {}); const r = kur(); DS.rigUygula(r); for (let i = 0; i < 80 && r.eq?.kostum && !r.kosM; i++) await W8(75); if (eq.tac || eq.sac || eq.kanat || /^ayi/.test(eq.canta || '')) await W8(350);
    r.root.traverse(m => { if (m.isMesh) { m.castShadow = true; m.frustumCulled = false; } }); return { r, kare(d) { r.mixer.update(d); C.tut(r, d); }, birak() { r.root.removeFromParent(); C.kokSil(r.root); } }; }
  // ---- karşılama sahnesi: set giyen karakter, elinde M416; arkada araba (düşük grafikte araba sayfadaki resimdir)
  async function kahraman() { const K = await kisi('Elif', SET, { silah: 'M416', ds: DS.kodla(SILAH_DS, false) }), kok = new THREE.Group(); let v = null; kok.add(K.r.root); K.r.root.position.set(-.62, 0, 1.75); if (!C.az()) try { const L = ARAC_YUK('PembeCabrio'); if (!L.every(n => C.ASSETS[n])) await C.loadSet(L, 'arac', () => {}); v = C.arac('PembeCabrio'); v.root.position.set(1.35, 0, -2.3); v.root.rotation.y = -.92; kok.add(v.root); } catch (e) { console.warn('rp araba', e); }
    let t = 0; return { kok, tur: 'set', cy: 1.0, boy: 2.42, en: 1.0, ox: v ? .62 : -.62, yaw: 0, p: .1, yer: 1, don: K.r.root, y0: .16, kare(d) { t += d; K.kare(d); K.r.root.position.x = -.62 + .012 * Math.sin(t * .8); K.r.root.rotation.z = .006 * Math.sin(t * .8); if ((this.sk = (this.sk || 6) - d) < 0) { this.sk = 9; C.kelebek?.(K.r); } }, birak() { K.birak(); v?.root.removeFromParent(); } }; }
  // hazır bir nesneyi ortalar, boyunu ölçer
  function nesne(o, e = {}) { const w = new THREE.Group(); w.add(o); w.updateMatrixWorld(true); const b = new THREE.Box3().setFromObject(o), m = b.getCenter(new V3()), g = b.getSize(new V3()); o.position.sub(m); return { kok: w, cy: 0, boy: g.y * 1.12, en: Math.max(g.x, g.z) * 1.12, yaw: 0, ...e }; }
  const silah = (g, id, e) => { const w = C.normalized(g); DS.uygula(w, g, id); return nesne(w, { yaw: Math.PI / 2, p: .04, otom: .35, ...e }); };
  async function yap(o) { const k = o.k[o.k.length - 1], [h, a, b] = k.split('.'), kr = C.kar();
    if (h === 'o' || h === 'd') { const g = h === 'o' ? a : 'M416'; if (!C.ASSETS[g]) await C.loadSet([g], 'silah', () => {}); return silah(g, h === 'o' ? k.slice(2) : a, { tur: 'silah' }); }
    if (h === 'k') { const q = C.kutuYap(a, false); const n = nesne(q.g, { yaw: .5, p: .22, otom: .3, tur: 'sandik' }); let t = 0; n.kare = d => q.kare(t += d); n.birak = () => q.birak?.(); return n; }
    if (h === 'b') { if (!C.ASSETS.Bicak) await C.loadSet(['Bicak'], 'oyun', () => {}); return nesne(DS.bicakUygula(bicakModel(a, C.normalized), a, ''), { yaw: .4, otom: .5, tur: 'bicak' }); }
    if (h === 'a') { const L = ARAC_YUK(a); if (!L.every(n => C.ASSETS[n])) await C.loadSet(L, 'arac', () => {}); const v = C.arac(a); v.root.updateMatrixWorld(true); const g = new THREE.Box3().setFromObject(v.root).getSize(new V3()), w = new THREE.Group(); w.add(v.root); return { kok: w, cy: g.y * .46, boy: g.y * 1.25, en: g.z * .92, yaw: -.75, p: .16, yer: 1, otom: .18, tur: 'arac' }; }
    if (h === 'y' && a === 'parasut') { const P = new Parasut(b); P.acil(); for (let i = 0; i < 60; i++) P.guncelle(1 / 30); P.kok.updateMatrixWorld(true); const g = new THREE.Box3().setFromObject(P.kok), w = new THREE.Group(); w.add(P.kok); const m = g.getCenter(new V3()); return { kok: w, cy: m.y, boy: (g.max.y - g.min.y) * 1.1, en: (g.max.x - g.min.x) * 1.08, yaw: .3, p: -.22, otom: .2, tur: 'parasut', kare: d => P.guncelle(d), birak: () => { P.birak?.(); } }; }
    const dans = h === 'j', set = a === 'set', eq = dans ? SET : h === 'e' ? { kostum: '' } : set ? Object.fromEntries(['ust', 'pantolon', 'ayakkabi', 'eldiven'].map(x => [x, b])) : { [a]: b }, bas = a === 'tac'; if (bas) Object.assign(eq, { kask: '', maske: '', gozluk: '' }); if (a === 'kostum') Object.assign(eq, { kask: '', maske: '', gozluk: '', canta: '', aksesuar: '' }); if (a === 'kanat') eq.canta = ''; if (o.set) Object.assign(eq, SET);
    let ds = null; if (h === 'e') { ds = DS.kodla(C.prof, true).split(''); ds[12] = DS.ELDIVEN[a]?.k || '-'; ds = ds.join(''); }
    const K = await kisi(dans || a === 'kostum' ? 'Elif' : kr, eq, { ds, silah: h === 'e' ? 'M416' : '' }), B = BAK[h === 'e' ? 'eldiven' : BAK[a] ? a : 'tum'], n = { kok: new THREE.Group(), cy: B[0], boy: B[1], en: B[1] * .6, yaw: B[2], yer: 1, p: .04, tur: dans ? 'dans' : 'giysi', rig: K.r, kare: K.kare, birak: K.birak }; n.kok.add(K.r.root); n.kok.traverse(() => {});
    if (dans) { let d0 = 0; n.boy = 2.3; n.en = 1.9; n.yaw = 0; n.kare = d => { if (!K.r.dns || K.r.dns.son) { d0 += d; if (d0 > .8) { d0 = 0; K.r.dns = null; C.dans(K.r); } } K.kare(d); }; C.dans(K.r); } return n; }
  // o: ödül ya da null (karşılama). Dönen söz model ekrana gelince biter; önceki model hemen kalkar (yeni ödül yüklenirken eski araba görünmez), arada başka ödül istenirse eskisi atılır
  A.goster = async o => { if (!s) A.ac(); const n0 = ++no; at(); s.yer.visible = false; s.ciz = 1; s.bek = true; let n = null; try { n = o ? await yap(o) : await kahraman(); } catch (e) { console.warn('rp önizleme', e); } if (!s || n0 !== no) { if (n) { n.kok.removeFromParent(); n.birak?.(); } return false; } s.bek = false; if (!n) return false; s.n = n; s.S.add(n.kok); s.y = n.y0 ?? n.yaw ?? 0; s.p = n.p ?? .05; s.z = s.zh = 1; s.bos = 9; s.yer.visible = !!n.yer; s.ciz = 1; yerles(); return true; };
  A.bosalt = () => { no++; if (s) { at(); s.bek = false; s.ciz = 1; s.yer.visible = false; } };
  A.yer = k => { if (s) { s.kutu = k; yerles(); } }; // modelin ekranda duracağı dikdörtgen: [x, y, en, boy] (oyun pikseli)
  A.cevir = (x, y) => { if (!s) return; s.y += x * .011; s.p = kis(s.p + y * .006, -.45, 1.15); s.bos = 0; s.ciz = 1; }; A.yakin = f => { if (s) { s.zh = kis(s.zh * f, .7, 4); s.bos = 0; } }; A.sifirla = () => { if (s?.n) { s.y = s.n.y0 ?? s.n.yaw ?? 0; s.p = s.n.p ?? .05; s.zh = 1; } };
  function yerles() { const n = s?.n, K = s?.kutu; if (!K || !n) return; const W = EK.W, H = EK.H, k = s.k; s.W = W; s.H = H; const pm = Math.min(K[3] / n.boy, K[2] / Math.max(.05, n.en)) * s.z, D = H / (2 * pm * TG), cx = K[0] + K[2] / 2, cyp = K[1] + K[3] / 2, m = new V3((n.ox || 0) * (1 - kis(s.z - 1, 0, 1)), n.cy, 0);
    k.aspect = W / H; const p = s.p; k.position.set(m.x, m.y + Math.sin(p) * D, Math.cos(p) * D); k.near = Math.max(.02, D * .12); k.far = D * 3 + 16; k.lookAt(m); k.setViewOffset(W, H, W / 2 - cx, H / 2 - cyp, W, H); k.updateProjectionMatrix(); }
  // oyun döngüsünden: sayfa açıkken lobi yerine bu sahne çizilir
  A.kare = dt => { if (!s) return false; if (A.gizli) return true; s.son += dt; const n = s.n, hiz = s.bos < 1.2 || Math.abs(s.z - s.zh) > .004; if (s.son < (hiz ? 0 : 1 / 31) - .004 && !s.ciz) return true; const d = Math.min(.1, s.son); s.son = 0; s.ciz = 0; s.t += d; s.bos += d; s.z += (s.zh - s.z) * Math.min(1, d * 10);
    if (n) { if (n.otom && s.bos > 2.5) s.y += n.otom * d; if (n.don) n.don.rotation.y = s.y; else n.kok.rotation.y = s.y; n.kare?.(d); yerles(); s.kl.m.visible = !s.sade; const g = n.yer ? n.boy * .42 : Math.max(n.boy, n.en) * .5; s.kl.m.matrixAutoUpdate = true; s.kl.m.position.set(n.ox ? n.ox * .4 : 0, n.yer ? n.cy - n.boy * .12 : -g * .15, 0); halka(s.kl, s.t, g, 0, g * .085); } else s.kl.m.visible = false;
    C.zaman(d); C.renderer.render(s.S, s.k); return true; };
  return A; }

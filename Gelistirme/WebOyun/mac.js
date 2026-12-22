// SON CEPHE – 100 kişilik maçın telefondaki tarafı. Botları, hasarı, bayılmayı, eşyayı ve sonucu maç sunucusu hesaplar;
// burada oyuncunun kendi hareketi önceden oynatılır, ötekiler gelen konumların arası doldurularak gösterilir.
import { Ara } from './ara.js';
import { macGanimet, botIcerik, tohumla } from './ganimet.js';
import { Parasut } from './parasut.js';
import { havaUzak, havaBitti } from './hareket.js';
import { mermiKur } from './canta.js';
const TEKSEFER = /^(Death|Hit_|Jump_Land|Roll|Takla|Pickup|Knife|Grenade|Climb|Reload|Pistol_Reload|Heal_Use)/;
export function macKur(C) {
  const { THREE, scene, camera, Unit, Rig, $, NET, TAK, GIRIS, GOS, SANDIK, units, vehicles, loot, ANIM_ID, GUN_ID, GUNS, KV, clamp, rand, msg, feed, play } = C, V3 = THREE.Vector3, N = window.SC_NET, TEL = C.TOUCH;
  const EN_COK = TEL ? 26 : 44, tampon = new ArrayBuffer(21), dv = new DataView(tampon);
  const M = { cevrim: !!N, acik: false, hazir: false, B: null, U: new Map(), K: [], uyeler: [], sayi: { s: 1, g: 1, tk: 1 }, durum: null, sonuc: null, sira: 0 };
  let kuyruk = [], bekleyen = null, son = 0, sonP = '', secT = 0, cntT = 0, sonCnt = '', izS = -1, mkS = 'null', mikS = 0, havuz = [], ayrildi = false, sonD = 0;
  const p = () => C.player(), ad = i => M.K[i]?.n || 'Düşman', ben = () => M.B?.ben, takimda = i => M.uyeler.find(m => m.i === i);
  M.m = o => N.m(o); M.ad = ad;

  // ---- düşman: yalnız yakındakilerin 3B gövdesi olur
  class Dusman extends Unit { constructor(rig, d) { super(rig, 'dusman', 100); this.d = d; this.i = d.i; this.kukla = this.mc = true; this.stance = 0; this.downed = false; this.vv = 0; this.kalan = 0; this.atT = 0; this.adT = 0; }
    damage(n, by, from, kind) { if (by === p() && (kind === 'bicak' || kind === 'arac')) M.m({ k: 'vur', i: this.i, tur: kind }); return 0; } die() {} }
  M.vur = (u, o, d, kafa) => { const y = v => Math.round(v * 1000) / 1000; M.m({ k: 'vur', i: u.i, x: y(o.x), y: y(o.y), zz: y(o.z), a: y(d.x), b: y(d.y), c: y(d.z), kafa: kafa ? 1 : 0, tur: 'mermi' }); };

  function govde(d) { const k = M.K[d.i] || { b: 1 }; let r; if (k.b) { r = havuz.pop() || new Rig('Tererist', C.CLIPS()); } else { r = new Rig(C.karModel(k.ch, () => { if (d.u && d.u.rig === r) birak(d.u); }), C.CLIPS()); /* modeli henüz inmediyse asker gövdesiyle görünür, inince yenilenir */ r.attachHelmet(); r.giy(C.coz(k.eq || '')); }
    r.legYaw = 0; r.root.visible = true; scene.add(r.root); r.root.position.set(d.x, d.y, d.z); r.root.rotation.set(0, d.yaw, 0); const g = GUN_ID[d.g] || 'AKM'; r.ds = k.b ? '' : C.DS.kodDuz(k.ds); r.attachWeapon(C.ASSETS[g] ? g : 'AKM'); r.yok = !GUN_ID[d.g]; r.holstered = r.yok || !!d.sirt; r.play(ANIM_ID[d.klip] || 'Rifle_Hold', 0); const u = d.u = new Dusman(r, d); u.gun = g; u.alive = !!d.al; u.s = d.s; u.bot = !!k.b; units.bots.push(u); return u; }
  function birak(u) { const d = u.d, i = units.bots.indexOf(u); if (i >= 0) units.bots.splice(i, 1); scene.remove(u.rig.root); if (u.chute) { u.chute.sil(); u.chute = null; } if (d.u === u) d.u = null; if (u.bot && havuz.length < 14) { u.rig.mixer.stopAllAction(); u.rig.cur = u.rig.curName = null; havuz.push(u.rig); } }
  // en yakın düşmanlar seçilir; seçili olana küçük öncelik verilir ki sınırda gidip gelmesin
  function sec(now) { const c = camera.position, sinir = camera.far + 25, L = []; for (const d of M.U.values()) { if (takimda(d.i)) continue; if (d.u && !d.u.alive) { if (now - d.u.olT > 7000) birak(d.u); continue; } if (!d.al || now - d.son > 3600 || d.durum === 1) { if (d.u) birak(d.u); continue; } const q = Math.hypot(d.x - c.x, d.z - c.z) - (d.u ? 14 : 0); if (q < sinir) L.push([q, d]); else if (d.u) birak(d.u); }
    L.sort((a, b) => a[0] - b[0]); let yeni = 0; L.forEach(([, d], i) => { if (i >= EN_COK) { if (d.u) birak(d.u); } else if (!d.u && yeni < 2) { yeni++; govde(d); } }); if (yeni) secT = 0.03; }

  // ---- konum paketleri
  M.ikili = buf => { if (!M.hazir) return; const v = new DataView(buf), now = performance.now(), t = v.getUint32(1, true), n = v.getUint8(5), nz = v.getUint8(6), na = v.getUint8(7); let q = 8; M.gelen = (M.gelen || 0) + 1;
    for (let k = 0; k < n; k++, q += 22) { const i = v.getUint8(q); if (i === ben()) continue; let d = M.U.get(i); if (!d) M.U.set(i, d = { i, ara: new Ara(), hiz: 0 }); const f = v.getUint8(q + 2), f3 = v.getUint8(q + 3), dn = d.durum; d.q = t - v.getUint8(q + 1) * 4; d.al = f & 1; d.dn = f >> 1 & 1; d.lamba = f & 4; d.nisan = f & 8; d.par = f & 16; d.nv = f & 32; d.kal = f & 64; d.sus = f & 128; d.sirt = v.getUint8(q + 20) & 1; d.durum = f3 & 3; d.durus = f3 >> 2; d.x = v.getInt16(q + 4, true) / 20; d.y = v.getInt16(q + 6, true) / 20; d.z = v.getInt16(q + 8, true) / 20; d.yaw = v.getUint16(q + 10, true) / 65535 * 6.28319; d.pitch = v.getInt8(q + 12) / 80; d.klip = v.getUint8(q + 13); d.leg = v.getInt8(q + 14) / 70; d.g = v.getUint8(q + 15); d.s = v.getUint8(q + 16); d.rl = v.getUint8(q + 17) / 255; d.hp = v.getUint8(q + 18); d.vh = v.getUint8(q + 19); d.kol = v.getUint8(q + 21); d.son = now; if (dn === 0 && d.durum) d.ara = new Ara(); if (d.al || !d.yer) d.ara.ekle(d.q, d.x, d.y, d.z, d.yaw, now); }
    q += nz * 9;
    for (let k = 0; k < na; k++, q += 9) { const a = vehicles[v.getUint8(q)]; if (a) { const h = a.h = { x: v.getInt16(q + 1, true) / 20, z: v.getInt16(q + 3, true) / 20, r: v.getUint16(q + 5, true) / 65535 * 6.28319, hiz: v.getInt8(q + 7) / 4, sur: v.getUint8(q + 8), t: now }; (a.ara ||= new Ara()).ekle(t, h.x, 0, h.z, h.r, now); } } };

  // ---- gönderim: 80 ms'de bir, hiçbir şey değişmiyorsa seyrek
  function gonder(now) { const q = p(); if (!q || !q.alive || C.state() === 'spec' || C.state() === 'end' || now - son < 78) return; const vh = q.vehicle, ds = GIRIS.faz === 'bekle' ? 0 : q.state === 'ucak' ? 1 : q.state === 'air' ? 2 : 3, g = C.gst(q.gun), sof = vh && !(q.koltuk > 0), yer = sof ? vh.pos : q.pos, klip = sof ? 'Vehicle_Driver' : q.rig.curName, y = (((sof ? vh.yaw : q.yaw) % 6.28319) + 6.28319) % 6.28319, /* şoför aracın yerini ve yönünü bildirir */ b8 = (o, v) => dv.setInt8(o, clamp(Math.round(v), -127, 127));
    dv.setUint8(0, 2); dv.setUint8(1, ds); dv.setUint8(2, (C.lamba() ? 1 : 0) | (C.nisan() || q.nisT > 0 ? 2 : 0) | (q.chute ? 4 : 0) | (C.nvg() ? 8 : 0) | (g.namlu === 'susturucu' ? 16 : 0) | (q.holstered ? 32 : 0)); dv.setInt16(3, Math.round(yer.x * 20), true); dv.setInt16(5, Math.round(clamp(yer.y, -50, 1600) * 20), true); dv.setInt16(7, Math.round(yer.z * 20), true); dv.setUint16(9, Math.round(y / 6.28319 * 65535), true); b8(11, q.pitch * 80); dv.setUint8(12, Math.max(0, ANIM_ID.indexOf(klip))); b8(13, (q.rig.legYaw || 0) * 70); dv.setUint8(14, GUN_ID.indexOf(q.gun) & 255); dv.setUint8(15, NET.shots & 255); dv.setUint8(16, q.reload > 0 ? clamp(Math.round((1 - q.reload / (q.reloadT || 2.2)) * 255), 1, 255) : 0); dv.setUint8(17, vh ? vehicles.indexOf(vh) : 255); b8(18, sof ? vh.speed * 4 : 0);
    const iz = String.fromCharCode(...new Uint8Array(tampon)); if (iz === sonP && now - son < 330) return; if (N.konum(tampon)) { son = now; sonP = iz; M.giden = (M.giden || 0) + 1; } }

  // ---- her kare
  M.guncelle = dt => { if (!M.acik || !M.hazir) return; const now = performance.now(); gonder(now); if ((secT -= dt) <= 0) { secT = 0.25; sec(now); }
    for (const u of [...units.bots]) kisi(u, dt, now); takim(); araclar(dt, now);
    const q = p(), o = GOS.izlenen?.m.i ?? -1; if (o !== izS) { izS = o; if (o >= 0) M.m({ k: 'izle', i: o }); } const mk = JSON.stringify(NET.mk || null); if (mk !== mkS && q.alive) { mkS = mk; M.m({ k: 'isr', p: NET.mk }); } const mi = NET.mic ? 1 : 0; if (mi !== mikS) { mikS = mi; M.m({ k: 'mik', a: mi }); }
    if ((cntT -= dt) <= 0) { cntT = 3; if (q.alive && C.sahada()) { const v = { s: q.slots, a: q.ammo, g: q.gun, e: q.esya, k: q.ekler, d: q.scopes, c: q.scope }, t = JSON.stringify(v); if (t !== sonCnt) { sonCnt = t; M.m({ k: 'cnt', v }); } } } };
  function kisi(u, dt, now) { const d = u.d, r = u.rig, kok = r.root; if (!u.alive) return; const k = d.ara.oku(now, dt); if (!k) return; const x0 = u.pos.x, z0 = u.pos.z; u.pos.set(k.x, k.y, k.z); const v = Math.min(12, Math.hypot(k.x - x0, k.z - z0) / Math.max(dt, .001)); u.vv += (v - u.vv) * Math.min(1, dt * 7); u.hp = d.hp; u.downed = !!d.dn; u.stance = d.durus; u.aimP = clamp(d.pitch, -1, 1); u.yaw = k.r; r.legYaw += (clamp(d.leg, -1.7, 1.7) - r.legYaw) * Math.min(1, dt * 9); { const h = d.durum === 2 ? havaUzak(r, k.x, k.y, k.z, k.r, !!d.par, dt) : null; if (!h && r.hv) havaBitti(r); kok.rotation.set(h ? h.x : 0, k.r - (h ? 0 : r.legYaw), h ? h.z : 0, 'YXZ'); } u.vehicle = d.vh < 255 && vehicles[d.vh] || null; u.koltuk = u.vehicle ? d.kol || 0 : 0; if (!u.vehicle) u.sark = 0; kok.visible = (!u.vehicle || C.arac.gorunur(u)) && (GIRIS.faz !== 'bekle' || d.durum === 0);
    const g = GUN_ID[d.g]; r.yok = !g; if (g && g !== u.gun && C.ASSETS[g]) { u.gun = g; r.attachWeapon(g, !u.bot); } r.holstered = !!d.sirt; r.nisanda = !!d.nisan; if (d.rl > 0 && !(u.rlO > 0)) C.sarjorSes(u.gun, u.pos, .7, GUNS[u.gun]?.reload); u.rlO = d.rl; if (r.T) r.T.rl = d.rl > 0 ? (r.T.rl < 0 || Math.abs(r.T.rl - d.rl) > .25 ? d.rl : Math.min(1, r.T.rl + dt / (GUNS[u.gun]?.reload || 2.2))) : -1;
    let c = ANIM_ID[d.klip] || 'Rifle_Hold'; const ns = r.natSpeed(c), bir = TEKSEFER.test(c); r.play(c, .2, bir ? 1.2 : ns > 0 ? clamp(u.vv / ns, .5, 3.9) : 1, bir);
    if (d.par) { if (!u.chute) { u.chute = new Parasut('haki'); kok.add(u.chute.kok); u.chute.acil(); } } else if (u.chute && u.chute.durum !== 'kapaniyor' && u.chute.durum !== 'kapali') u.chute.kapan(); if (u.chute && !u.chute.guncelle(dt)) { u.chute.sil(); u.chute = null; }
    if (d.nv || r.gzl) { r.gzl = true; C.gozluk(r, !!d.nv, dt); }
    if (d.s !== u.s) { u.kalan = Math.min(6, u.kalan + ((d.s - u.s) & 255)); u.s = d.s; } u.atT -= dt; if (u.kalan > 0 && u.atT <= 0) { u.kalan--; u.atT = Math.min(.12, (GUNS[u.gun]?.rate || .1) * .9); if (GIRIS.faz === 'bekle' || d.durum === 3) atis(u, d); }
    if ((u.adT -= dt) <= 0 && u.vv > 1.8 && d.durum === 3 && d.vh === 255) { u.adT = u.vv > 5 ? .3 : u.vv > 3 ? .38 : .52; C.adim(u.pos, u.vv, u.stance, u); } }
  function atis(u, d) { u.lastShot = performance.now(); const mz = u.rig.muzzleWorld(new V3()), y = u.yaw, e = Math.cos(d.pitch); if (camera.position.distanceTo(mz) < 240) { if (!d.sus) C.muzzle(mz); C.tracer(mz, mz.clone().add(new V3(Math.sin(y) * e * 70, Math.sin(d.pitch) * 70 + rand(-1, 1), Math.cos(y) * e * 70)), u.gun); } KV.atis(u.rig); C.atisSes(u.gun, mz, !!d.sus); if (!d.sus) GOS.iz('mermi', u.pos, u); }
  // takım arkadaşları: eski takım çizimi (etiket, mini harita, izleme) aynı alanları okur
  function takim() { for (const m of M.uyeler) { const d = M.U.get(m.i), t = m.t; if (!d && !t) continue; const g = m.g ||= { x: 0, y: 0, z: 0, r: 0, p: 0, h: 100, s: 0, a: 0, k: 0, gn: 0, al: 1, dn: 0, u: 0, ly: 0, rl: -1, ni: 0, nv: 0, q: 0, f: 1, kl: 0, wn: 0, mc: 0, mk: null, vh: null, rv: null, rd: null, rt: 0 };
      if (d) { g.x = d.x; g.y = d.y; g.z = d.z; g.r = d.yaw - Math.PI; g.p = d.pitch; g.s = d.s; g.a = d.klip; g.gn = d.g; g.u = d.sirt; g.ly = d.leg; g.rl = d.rl > 0 ? d.rl : -1; g.ni = d.nisan ? 1 : 0; g.nv = d.nv ? 1 : 0; g.q = d.q; g.vh = d.vh < 255 ? [d.vh] : null; g.kol = d.kol; g.par = d.par; g.f = d.durum === 0 ? (GIRIS.faz === 'bekle' ? 0 : 1) : d.durum === 1 ? 1 : 2; }
      if (t) { g.h = t[1]; g.al = t[2]; g.dn = t[3]; g.kl = t[4]; g.k = t[5]; g.mk = t[6] || null; g.mc = t[7]; g.kop = t[8] ? 0 : 1; g.kan = t[10]; } }
    for (const m of M.uyeler) if (m.g) { const h = M.uyeler.find(o => o.t && o.t[9] === m.i); m.g.rv = M.kurtaran === m.i ? NET.gid : h ? h.gid : null; } }
  function araclar(dt, now) { const ben_ = p(); for (const v of vehicles) { if (v === ben_.vehicle && !(ben_.koltuk > 0)) { v.ara = null; continue; } const h = v.h; if (!h) { v.speed = 0; C.arac.uzak(v, dt); continue; } const k = v.ara?.oku(now, dt); if (k) { v.pos.x = k.x; v.pos.z = k.z; v.yaw = k.r; }
      if (h.sur < 255) { v.uzak = now; v.dolu = now; v.speed = now - h.t < 1200 ? h.hiz : 0; C.motor(v, Math.abs(h.hiz) / v.max, dt); } else { v.speed = 0; C.motor(v, -1); } C.arac.uzak(v, dt); } }

  // ---- maça giriş ve çıkış
  function uyeYaz(L) { M.uyeler = L.filter(u => u.i !== ben()).map(u => { const e = M.uyeler.find(o => o.gid === u.gid); return { ...(e || {}), i: u.i, no: u.no, gid: u.gid, peer: u.gid, n: u.n, lv: u.lv, ch: u.ch, eq: C.coz(u.eq || ''), ds: C.DS.kodDuz(u.ds), kd: u.kd | 0, w: u.w, mi: M.B.mi, g: e?.g || null, t: e?.t }; }); TAK.kadro = [...L].sort((a, b) => a.no - b.no).map(u => u.gid); }
  // sunucudan maç ister; dönen değer maçın başlangıç bilgisidir (iptal: null)
  M.bul = async ek => { if (M.B) return M.B; const t = $('loadTxt'), y = $('macIptal'); t.textContent = 'Oyuncular aranıyor…'; y.style.display = ''; try { const s = new Promise((r, x) => { bekleyen = r; y.onclick = () => { N.mac({ is: 'iptal' }).catch(() => {}); r(null); }; setTimeout(() => M.B || M.sira || x({ message: 'Maç sunucusu yanıt vermedi' }), 15000); }); await N.mac(ek); return await s; } finally { bekleyen = null; M.sira = 0; y.style.display = 'none'; } };
  M.ganimet = (tohum, o) => macGanimet(tohum, o);
  M.basla = () => { const B = M.B; M.acik = true; M.hazir = false; M.mi = B.mi; M.K = []; for (const k of B.kisi) M.K[k.i] = k; C.DS.hazirla(B.kisi.map(k => k.ds)); M.U.clear(); M.uyeler = []; M.sonuc = null; M.kurtaran = -1; ayrildi = false; izS = -1; mkS = 'null'; mikS = 0; sonCnt = ''; sonP = ''; TAK.basla(B.uye.map(u => u.gid), B.mi); TAK.sunucu = true; uyeYaz(B.uye); M.fark = window.SC_PING?.fark ?? B.sn - Date.now(); };
  M.mesafe = g => { const q = p(), i = M.K.findIndex(k => k?.gid === g), d = M.U.get(i), c = GOS.izlenen?.m.g || q?.pos; return d && c && performance.now() - d.son < 4000 ? Math.hypot(d.x - c.x, d.y - c.y, d.z - c.z) : null; };
  M.savasSn = () => M.B ? (Date.now() + M.fark - M.B.t0) / 1000 - (M.B.bek || 40) : 0; // uçağa binildiğinden beri geçen süre
  M.t0 = () => performance.now() - (Date.now() + M.fark - M.B.t0); // bekleme alanının başladığı an (bu cihazın saatiyle)
  // sahne kurulduktan sonra çağrılır: bekleyen olaylar işlenir
  M.basladi = () => { const B = M.B, q = p(); M.hazir = true; if (B.arac) savasKur(B); if (B.don) geriDon(B, q); const L = kuyruk; kuyruk = []; for (const o of L) isle(o); };
  function savasKur(B) { for (const k of B.kisi || []) M.K[k.i] = k; if (!vehicles.length) for (const [a, x, z, y, gor, can] of B.arac) { const v = new C.Vehicle(a, x, z, y, gor); vehicles.push(v); if (can != null) C.arac.canYaz(v, can); } }
  const koltugaDon = B => { const q = p(), v = B.bin && vehicles[B.bin[0]]; if (v && q.alive && !B.dn) { if (q.vehicle !== v || (q.koltuk || 0) !== B.bin[1]) C.arac.bindi(v, B.bin[1]); } else if (q.vehicle) C.arac.birak(); }; // yeniden bağlanınca koltuk korunur
  function geriDon(B, q) { const al = new Set(B.alinan || []); for (const id of al) { eksilt(id); } for (const l of B.dusen || []) if (!loot.some(e => e.id === l.id)) { C.spawnLoot(l.kind, l.x, l.z, l.y, l.n, l.id); const q = loot.at(-1); if (l.ds && q?.id === l.id) C.DS.uygula(q.m, l.kind.slice(2), C.DS.harfDesen(l.ds)); } for (const s of B.sandik || []) sandik(s);for (const i of B.olu || []) { const d = M.U.get(i); if (d) d.al = 0; }
    if (B.faz !== 'savas') return; [q.kills, , q.dmgDone, , q.revives] = B.st; const v = B.cnt; if (v && !M.canta) { try { q.slots = v.s; q.ammo = mermiKur(v.a); q.esya = { ...q.esya, ...v.e }; q.ekler = v.k || {}; q.scopes = v.d; q.gst = {}; for (const g in q.ekler) C.ekDegisti(g); q.rig.yuvalar = q.slots; if (GUN_ID.includes(v.g)) { q.gun = v.g; q.holstered = q.rig.holstered = q.rig.yok = false; q.rig.attachWeapon(v.g); } C.setScope(v.c); C.yuvaUi(); } catch (e) { console.warn('çanta', e.message); } } M.canta = false;
    if (B.durum >= 2) { q.pos.set(...B.konum); q.yaw = B.konum[3]; q.state = B.durum === 3 ? 'ground' : 'air'; } if (!B.al) { q.alive = false; q.hp = 0; q.rig.root.visible = false; setTimeout(() => GOS.izlenecek().length ? C.izle() : bekleSon(), 900); } else if (B.dn) q.yarala(true); q.kaldirildi = !!B.kal; koltugaDon(B); C.updateHud(true); }
  const eksilt = id => { if (SANDIK.cikar(id)) return true; const i = loot.findIndex(l => String(l.id) === id); if (i >= 0) { C.lootSil(loot[i]); loot.splice(i, 1); } };
  function sandik(s) { const [id, x, y, z, a, L] = s, sk = id[0] === 's' ? s[5] : s[6]; if (id[0] === 's') { const i = +id.slice(1); SANDIK.ekle(id, x + .7, C.zemin(x + .7, z + .3, y), z + .3, 'Düşman · sandık', botIcerik(GUN_ID[a], tohumla((M.B.mi % 1e9) * 31 + i * 7919)), sk); } else SANDIK.ekle(id, x + .7, C.zemin(x + .7, z + .3, y), z + .3, C.esc(a) + ' · sandık', L.filter(([k]) => C.esyaGecer(k)), sk); }
  function bekleSon() { if (M.sonuc) return C.endMatch(!!M.sonuc.won); if (!ayrildi) { ayrildi = true; M.m({ k: 'ayril' }); setTimeout(() => { if (M.acik && !M.sonuc && C.state() !== 'lobby') C.toLobby(); }, 4000); } } M.bekleSon = bekleSon;
  M.kapat = () => { if (!M.acik) { M.B = null; return; } if (!ayrildi && !M.kapandi) M.m({ k: 'ayril' }); for (const u of units.bots) { scene.remove(u.rig.root); u.chute?.sil(); } havuz = []; M.acik = M.hazir = M.kapandi = false; M.B = null; M.U.clear(); M.uyeler = []; kuyruk = []; };

  // ---- sunucudan gelen olaylar
  function olay(m) { if (m.k === 'sira') { M.sira = m.yer; if (bekleyen) $('loadTxt').textContent = `Sunucu şu an dolu · sıradaki yerin: ${m.yer}`; return; }
    if (m.k === 'basla') { if (M.acik) { if (m.don && m.mi === M.mi) { M.B = { ...M.B, ...m }; for (const k of m.kisi) M.K[k.i] = k; uyeYaz(m.uye); if (M.hazir) { M.canta = true; if (m.arac) savasKur(m); geriDon2(m); } } return; } M.B = m; kuyruk = []; if (bekleyen) bekleyen(m); else if (C.state() === 'lobby') C.liderBasladi(); else { M.B = null; N.mac({ is: 'birak' }).catch(() => {}); } return; }
    if (!M.B) return; if (m.k === 'yeniden') { if (M.hazir) isle(m); else { M.B = { ...M.B, ben: m.ben, tk: m.tk, no: m.no, kisi: m.kisi, uye: m.uye }; } return; } if (!M.hazir) { if (kuyruk.length < 4000) kuyruk.push(m); return; } isle(m); }
  // kısa kopmadan sonra: sahne duruyor, yalnız kaçırılanlar uygulanır
  function geriDon2(B) { for (const id of B.alinan || []) eksilt(id); for (const l of B.dusen || []) if (!loot.some(e => e.id === l.id)) { C.spawnLoot(l.kind, l.x, l.z, l.y, l.n, l.id); const q = loot.at(-1); if (l.ds && q?.id === l.id) C.DS.uygula(q.m, l.kind.slice(2), C.DS.harfDesen(l.ds)); } for (const s of B.sandik || []) sandik(s); for (const i of B.olu || []) { const d = M.U.get(i); if (d?.al) { d.al = 0; if (d.u) { d.u.alive = false; d.u.olT = 0; } } } const q = p(); if (B.faz === 'savas' && !B.al && q.alive) { q.alive = false; q.downed = false; q.die(null, 'mermi'); } if (B.faz === 'savas') koltugaDon(B); msg('Maça geri bağlandın', 1.6); }
  const EL = {
    durum(m) { M.durum = m; GIRIS.ek = `Gerçek oyuncu ${m.g} · bot ${m.b}`; },
    kisi(m) { for (const k of m.L) M.K[k.i] = k; C.DS.hazirla(m.L.map(k => k.ds)); if (m.uye) uyeYaz(m.uye); if (m.L.length && GIRIS.faz === 'bekle') for (const k of m.L.slice(0, 2)) if (k.n && k.i !== ben()) feed(`${k.n} bekleme alanına geldi`); },
    yeniden(m) { for (const u of [...units.bots]) birak(u); M.U.clear(); Object.assign(M.B, { ben: m.ben, tk: m.tk, no: m.no }); M.K = []; for (const k of m.kisi) M.K[k.i] = k; const e = M.uyeler; M.uyeler = e.map(o => ({ ...o, g: null })); uyeYaz(m.uye); },
    savas(m) { savasKur(m); }, say(m) { M.sayi = m; C.updateHud(true); },
    can(m) { const q = p(), y = m.v > 0; if (GIRIS.faz === 'bekle') return; q.hp = m.h; q.armor = m.z; if (m.kd <= 0 && q.helmet.dur > 0) msg('Kask kırıldı!', 1.5); q.helmet = { lvl: m.kl, dur: m.kd }; if (m.dn) q.bleed = m.kan; if (y && q.alive) q.onHit(m.v, null, m.vx != null ? new V3(m.vx, 1, m.vz) : null); C.updateHud(true); },
    bayil(m) { const q = p(); if (m.i === ben()) return q.yarala(); if (m.kim === ben()) { serit(m, { ben: 1, bayil: 1 }); C.hitMarker(true); } else if (takimda(m.i)) feed(`${ad(m.i)} yaralandı`); else if (takimda(m.kim)) serit(m, { dost: 1, bayil: 1 }); },
    kalk(m) { if (m.i === ben()) return C.revivePlayer(m.kim === ben() ? prof() : ad(m.kim)); if (m.kim === ben()) { C.actBitti(); feed(`${ad(m.i)} kaldırıldı`); p().revives = (p().revives || 0) + 1; } },
    kurt(m) { M.kurtaran = m.kim; }, kurtS(m) { if (!m.ok) C.actBitti('İptal edildi'); },
    olum(m) { const q = p(), d = M.U.get(m.i), gercek = !M.K[m.i]?.b;
      if (m.kim === ben() && m.i !== ben()) { q.kills++; serit(m, { ben: 1, sayi: q.kills }); C.hitMarker(true); } else if (m.i !== ben() && (gercek || takimda(m.kim) || takimda(m.i))) serit(m, { dost: takimda(m.kim) });
      if (m.i === ben()) { if (!q.alive) return; q.alive = false; q.downed = false; q.hp = 0; q.pos.set(m.x, m.y, m.z); q.vehicle = null; q.die(null, m.tur); return; }
      if (M.K[m.i]?.b) sandik(['s' + m.i, m.x, m.y, m.z, m.g, M.K[m.kim]?.ds?.[8]]); if (d) d.al = 0; const u = d?.u; if (u && u.alive) { u.alive = false; u.downed = false; u.olT = performance.now(); u.chute?.sil(); u.chute = null; u.rig.play(u.stance === 2 ? 'Prone_Idle' : m.tur === 'patlama' && u.rig.clips.Hit_Knockback ? 'Hit_Knockback' : Math.random() < .5 && u.rig.clips.Death_Back ? 'Death_Back' : 'Death_Forward', .15, 1, true); C.silahDusur(u); } C.updateHud(true); },
    tk(m) { for (const t of m.L) { const o = takimda(t[0]); if (o) o.t = t; } C.takip.gelen(m.L); },
    sis(m) { C.sisAc(new V3(m.x, m.y, m.z)); }, gorS(m) { C.gorme.durum(m.a); }, gr(m) { C.gorme.gelen(m.L); },
    isb(m) { p().dmgDone += m.n; C.hitMarker(m.o > 0); },
    vz(m) { C.vizilti(m); },
    al(m) { const q = p(), l = m.i === ben() && (loot.find(l => String(l.id) === m.id) || sandikta(m.id)); if (l) { l.onay = true; C.pickUp(l); } SANDIK.alinan.add(m.id); eksilt(m.id); },
    alyok(m) { const l = loot.find(l => String(l.id) === m.id) || sandikta(m.id); if (l) l.ist = 0; if (m.yok) eksilt(m.id); },
    dr(m) { C.spawnLoot(m.kind, m.x, m.z, m.y, m.n, m.id); const l = loot.at(-1); if (l?.id === m.id) { l.at = 1; C.DS.uygula(l.m, l.kind.slice(2), m.kind[0] === 'w' ? C.DS.harfDesen(m.ds) : ''); } },
    nd(m) { if (m.i !== ben()) C.throwNade(new V3(m.x, m.y, m.z), new V3(m.a, m.b, m.c), m.sis ? 'sis' : 'nade'); }, pat(m) { C.patla(new V3(m.x, m.y, m.z), m.r); },
    sn(m) { sandik(m.s); },
    binS(m) { C.binSonuc(m); }, agr(m) { C.arac.agr(m); }, aCan(m) { C.arac.canGel(m); }, kor(m) { C.arac.kornaGel(m); }, aIn(m) { const q = p(); if (q.vehicle) C.arac.in(1); },
    duz(m) { const q = p(); if (!q.alive || GIRIS.faz === 'bekle' || q.state === 'ucak') return; M.duz = (M.duz || 0) + 1; if (C.arac.duz(m)) return; q.pos.set(m.x, m.y, m.z); q.vel.y = 0; },

    son(m) { M.sonuc = m; const st = C.state(); if (m.won) setTimeout(() => C.endMatch(true), 1500); else if (st === 'spec') setTimeout(() => C.endMatch(false), 900); },
    bitti() { M.kapandi = true; if (!M.sonuc && C.state() !== 'lobby') { C.toLobby(); C.toast('Maç sona erdi'); } } };
  // öldürme/bayıltma şeridi: zemini öldürenin silah deseni
  function serit(m, o) { const s = GUN_ID[m.s], k = m.kim >= 0 && m.kim !== m.i; C.SERIT.at({ kim: !k ? '' : m.kim === ben() ? prof() : ad(m.kim), olen: m.i === ben() ? prof() : ad(m.i), silah: k ? s : '', desen: k && s ? C.DS.silahDesen(M.K[m.kim]?.ds, s) : '', tur: k ? m.tur : 'alan', kafa: m.kf, bana: m.i === ben(), ...o }); }
  const sandikta = id => { for (const s of SANDIK.L) { const i = s.esya.find(i => i.id === id); if (i) return i; } }, prof = () => C.prof.name;
  function isle(m) { const f = EL[m.k]; if (!f) return; try { f(m); } catch (e) { console.warn('maç olayı', m.k, e); } }
  if (N) N.dinle({ olay, ikili: b => M.ikili(b), koptu() { clearTimeout(kopT); if (M.acik && C.state() !== 'end') kopT = setTimeout(kopGoster, 2500); }, // kısa kopmalar oyuncuya gösterilmez
    baglandi(mac) { clearTimeout(kopT); $('kopuk').classList.remove('on'); if (!M.acik) return C.macaDon(); if (mac && mac.mi === M.mi) { sonP = ''; N.mac({ is: 'bagla' }).catch(() => {}); } else if (C.state() !== 'end' && !M.sonuc) { M.kapandi = true; C.toLobby(); mac ? C.macaDon() : C.toast('Maç sen yokken sona erdi'); } } });
  let kopT = 0; function kopGoster() { if (!M.acik || C.state() === 'end' || N.bagli()) return; $('kopuk').classList.add('on'); } $('kopLobi').onclick = () => { $('kopuk').classList.remove('on'); C.toLobby(); };
  M.don = () => window.SC_HS?.mac; M.birak = () => { if (window.SC_HS) SC_HS.mac = null; return N.mac({ is: 'birak' }).catch(() => {}); };
  return M;
}

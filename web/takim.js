// Takım maçı eşitlemesi: düşmanlar tek cihazda (yetkili oyuncu) hesaplanır, ötekiler aynı düşmanları görür.
// Kanal: oda bilgisi (presence). mi = maç kimliği, bt = düşman durumu (yalnız yetkili yazar), ev = son olaylar halkası [sıra, tür, ...].
const s36 = n => Math.round(n).toString(36), i36 = s => parseInt(s, 36);
const EV_N = 22, TUR = new Set(['d', 'h', 'al', 'dr', 'nd', 'ms', 'rh', 'sn']);
export function evTemiz(a) { // karşıdan gelen olaylar: yalnız sayı ve kısa metin
  if (!Array.isArray(a)) return []; return a.slice(-EV_N).filter(e => Array.isArray(e) && e.length <= 9 && Number.isFinite(e[0]) && TUR.has(e[1]) && e.every(v => Number.isFinite(v) || (typeof v === 'string' && v.length <= (e[1] === 'sn' ? 240 : 24)))); }
export class Takim {
  // C: gid(), kadro (gid listesi), uyeler() → [{gid, g, bt, ev, mi}], mates(), units, player(), ANIM_ID, GUN_ID, isle: {tür: fn}, botVur, zombiYap, atisGoster, botOldu
  constructor(C) { this.C = C; this.kadro = []; this.mi = 0; this.ev = []; this.seq = 0; this.son = new Map(); this.yet = null; this.t = 0; }
  basla(kadro, mi) { this.kadro = kadro; this.mi = mi; this.ev = []; this.seq = 0; this.son.clear(); this.yet = null; this.donus = 0; this.sunucu = false; }
  get acik() { return this.kadro.length > 1; }
  no(gid) { const i = this.kadro.indexOf(gid); return i < 0 ? 0 : i + 1; } // 1–4, maç boyunca sabit
  uye(gid) { return this.C.uyeler().find(m => m.gid === gid && m.mi === this.mi && m.g); }
  // yetkili: listedeki ilk maçta olan oyuncu (lider başta)
  yetkili() { if (this.sunucu) return false; if (!this.acik) return true; const ben = this.C.gid(); if (this.donus) { if (this.kadro.some(g => g !== ben && this.uye(g) && !this.uye(g).sz)) return false; if (performance.now() - this.donus < 4000) return false; this.donus = 0; }
    for (const g of this.kadro) { if (g === ben) return true; const u = this.uye(g); if (u && !u.sz) return false; } return true; }
  // bağlantısı kopup dönen oyuncu önce güncel durumu öğrenir, sonra yetkiyi geri alır (yoksa kopukken ölen düşmanlar dirilirdi)
  baglandi() { if (this.acik && !this.sunucu) { this.donus = performance.now(); this.sonBt = null; } }
  olay(tur, ...v) { if (!this.acik || this.sunucu) return; this.ev.push([++this.seq, tur, ...v.map(x => typeof x === 'number' ? Math.round(x * 100) / 100 : x)]); if (this.ev.length > EV_N) this.ev.shift(); this.kirli = true; }
  // yetkilinin yayını: "x,z,y,yön,klip,can,atış,silah" ; ölü bot: "x<öldüren>"
  durum() { const { units, ANIM_ID, GUN_ID } = this.C; const bot = units.bots.map(b => !b.alive ? 'x' + (b.oldK || 0) : [s36(b.pos.x * 10), s36(b.pos.z * 10), s36(b.pos.y * 10), s36(((b.rig.root.rotation.y % 6.2832) + 6.2832) % 6.2832 * 10), s36(Math.max(0, ANIM_ID.indexOf(b.rig.curName))), s36(b.downed ? 0 : Math.max(1, b.hp)), s36((b.atis || 0) % 1000), s36(Math.max(0, GUN_ID.indexOf(b.gun)))].join(','));
    const zom = units.zombies.filter(z => z.alive || performance.now() - (z.olT || 0) < 3000).map(z => [s36(z.zid), z.alive ? 1 : 0, s36(z.pos.x * 10), s36(z.pos.z * 10), s36(((z.rig.root.rotation.y % 6.2832) + 6.2832) % 6.2832 * 10), { yavas: 0, kosan: 1, guclu: 2 }[z.type] || 0, z.oldK || 0].join(',')); return bot.join(';') + '|' + zom.join(';'); }
  // her ağ adımında gönderilecek ek alanlar
  yayin() { if (!this.acik) return {}; this.t++; const o = { mi: this.mi, ev: this.ev, sz: this.donus ? 1 : null }; if (this.yetkili()) { if (this.t % 2) o.bt = this.durum(); } else if (this.bt) { o.bt = null; this.bt = 0; } if (o.bt) this.bt = 1; return o; }
  // gelenleri işle
  guncelle(dt) { if (!this.acik || this.sunucu) return; const C = this.C, ben = C.gid(), y = this.yetkili();
    if (y !== this.yet) { this.yet = y; for (const u of [...C.units.bots, ...C.units.zombies]) u.kukla = !y; }
    for (const m of C.uyeler()) { if (m.mi !== this.mi || !this.kadro.includes(m.gid)) continue; let s = this.son.get(m.gid) || 0;
      for (const e of m.ev) { if (e[0] <= s) continue; s = e[0]; try { C.isle[e[1]]?.(m, ...e.slice(2)); } catch (x) { console.warn('olay', e[1], x.message); } } this.son.set(m.gid, s); }
    if (y) return; const L = this.kadro.map(g => g !== ben && this.uye(g)).find(u => u && !u.sz); if (L?.bt && L.bt !== this.sonBt) { const ilk = this.sonBt === null; this.sonBt = L.bt; this.oku(L.bt); if (this.donus && !ilk && performance.now() - this.donus > 700) this.donus = 0; }
    for (const b of C.units.bots) if (b.alive && b.h) { const k = Math.min(1, dt * 9), p = b.pos, d = Math.hypot(b.h.x - p.x, b.h.z - p.z); if (d > 12) p.set(b.h.x, b.h.y, b.h.z); else { p.x += (b.h.x - p.x) * k; p.y += (b.h.y - p.y) * k; p.z += (b.h.z - p.z) * k; } const r = b.rig.root.rotation; r.y += Math.atan2(Math.sin(b.h.r - r.y), Math.cos(b.h.r - r.y)) * k; b.yaw = r.y; const ns = b.rig.natSpeed?.(b.h.c) || 0; b.vv = (b.vv || 0) + (d / Math.max(dt, .001) * k - (b.vv || 0)) * .15; b.rig.play(b.h.c, .2, ns > 0 ? Math.min(2.6, Math.max(.6, b.vv / ns)) : 1); }
    for (const z of C.units.zombies) if (z.alive && z.h) { const k = Math.min(1, dt * 8), p = z.pos; p.x += (z.h.x - p.x) * k; p.z += (z.h.z - p.z) * k; const r = z.rig.root.rotation; r.y += Math.atan2(Math.sin(z.h.r - r.y), Math.cos(z.h.r - r.y)) * k; z.yaw = r.y; } }
  oku(txt) { const C = this.C, { units, ANIM_ID, GUN_ID } = C; if (typeof txt !== 'string' || txt.length > 3500) return; const [B, Z = ''] = txt.split('|'); let i = 0;
    for (const q of B.split(';')) { const b = units.bots[i++]; if (!b) break; if (q[0] === 'x' && q.length < 4) { if (b.alive) C.botOldu(b, +q[1] || 0); continue; } const v = q.split(',').map(i36); if (v.length !== 8 || v.some(n => !Number.isFinite(n)) || !b.alive) continue;
      b.h = { x: v[0] / 10, z: v[1] / 10, y: v[2] / 10, r: v[3] / 10, c: ANIM_ID[v[4]] || 'Rifle_Hold' }; b.hp = v[5]; b.downed = v[5] <= 0; b.stance = b.downed ? 2 : 0; const g = GUN_ID[v[7]]; if (g && g !== b.gun) C.botSilah(b, g); if (b.atis != null && v[6] !== b.atis) C.atisGoster(b); b.atis = v[6]; }
    if (Z) for (const q of Z.split(';')) { const v = q.split(',').map(i36); if (v.length !== 7 || v.some(n => !Number.isFinite(n))) continue; let z = units.zombies.find(a => a.zid === v[0]); if (!z) { if (!v[1] || units.zombies.length > 80) continue; z = C.zombiYap(v[2] / 10, v[3] / 10, ['yavas', 'kosan', 'guclu'][v[5]] || 'yavas', v[0]); z.kukla = true; } if (!v[1]) { if (z.alive) C.botOldu(z, v[6]); continue; } z.h = { x: v[2] / 10, z: v[3] / 10, r: v[4] / 10 }; } }
}

S='/tmp/claude-0/s/063057783081/scratchpad'; W=S+'/web/site/'; V='/home/user/SonCephe_VPS/sunucu/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
import re
g=open(W+'game.js').read()
yama(W+'game.js',[
 ("import { Sandiklar, botIcerik, oyuncuIcerik, paketle, paketAc } from './sandik.js';","import { Sandiklar, botIcerik, oyuncuIcerik, paketle, paketAc } from './sandik.js'; import { can55Kur } from './can55.js';"),
 ("setTimeout(() => { if (state !== 'game') return; if (GOS.izlenecek().length) izle(); else endMatch(false); }, 2200); }","setTimeout(() => { if (state !== 'game' || C55.revirde) return; if (GOS.izlenecek().length) izle(); else endMatch(false); }, 2200); }"),
 ("GOS.guncelle(dt); DUS.guncelle();","GOS.guncelle(dt); C55.guncelle(dt); DUS.guncelle();"),
 ("if (GIRIS.kamera(camera)) { VM.on = false;","if (C55.kamera(camera) || GIRIS.kamera(camera)) { VM.on = false;"),
 ("m.g.dn ? 'YARALI' : '' : 'Öldü';","m.g.dn ? 'YARALI' : '' : C55.durum(m.i) || 'Öldü';"),
 ("function toLobby() { AR.bitir();","function toLobby() { C55.bitir(); AR.bitir();"),
 ("function macSonu(S) { OYAZ.basla();","function macSonu(S) { C55.bitir(); OYAZ.basla();"),
 ("const GOS = gostergeKur({ sey:","const GOS = gostergeKur({ rol: i => C55.rolAd(i), sey:"),
 ("const MC = macKur({ get KAPI()","const MC = macKur({ get C55() { return C55; }, get KAPI()"),
 ("const SEC = silahSecKur({","const C55 = can55Kur({ $, scene, camera, Rig, CLIPS: () => CLIPS, karModel: (ch, f) => karModel(ch, f, false), coz, kokSil, NET, GIRIS, GOS, CESET, ASSETS, normalized, THREE, zemin: groundAt, MC: () => MC, player: () => player, state: () => state, setState: s => { state = s; }, msg, feed, play }); // Çanakkale: doğma hakkı, revir, kişisel uçak, roller\nconst SEC = silahSecKur({"),
 ("p.rig.yuvalar = p.slots; IKZ.uygula(p, IKZ.isaret(p, i), g => donat(p, g, DB, ekDegisti));","if (ad === 'AWM' && MC.B?.hr === 'canakkale' && String(l.id)[0] === 'h') { p.scopes.push('x8'); if (!p.tk?.AWM?.a) DB.tak('AWM', 'x8', false); } /* yardım sandığındaki AWM 8x takılı gelir */ p.rig.yuvalar = p.slots; IKZ.uygula(p, IKZ.isaret(p, i), g => donat(p, g, DB, ekDegisti));"),
])
yama(W+'mac.js',[
 ("|| C.SEC?.EL[m.k]; if (!f) return;","|| C.SEC?.EL[m.k] || C.C55?.EL[m.k]; if (!f) return;"),
 ("cnk55 = B.hr === 'canakkale'; M.KAMO = {};","cnk55 = B.hr === 'canakkale'; C.C55.basla(); M.KAMO = {};"),
 ("function savasKur(B) { for (const k of B.kisi || []) M.K[k.i] = k;","function savasKur(B) { for (const k of B.kisi || []) M.K[k.i] = k; C.C55.savas(B.c55, B.don);"),
 ("M.olduren = M.K[m.kim].gid; if (!q.alive) return;","M.olduren = M.K[m.kim].gid; C.C55.oldum(m); if (!q.alive) return;"),
 ("seyBasla(0); } else if (!B.al) {","seyBasla(0); } else if (C.C55.geri(B)) { /* revirde ya da kişisel uçakta */ } else if (!B.al) {"),
 ("const q = p(); if (B.faz === 'savas' && !B.al && q.alive) {","const q = p(); if (B.faz === 'savas' && C.C55.geri(B)) { /* revirde ya da kişisel uçakta */ } else if (B.faz === 'savas' && !B.al && q.alive) {"),
])
yama(W+'giris.js',[
 ("this.J = v(x, IRTIFA, z);","this.J = v(x, this.irt || IRTIFA, z);"),
 ("basla(hedef, si) { // hedef {x,z,y}: iniş noktası ve uçuş yönü (herkeste aynı)\n    this.kur();","basla(hedef, si) { // hedef {x,z,y}: iniş noktası ve uçuş yönü (herkeste aynı)\n    this.irt = 0; /* kişisel uçakta (can55.js) daha alçak */ this.kur();"),
])
yama(W+'gosterge.js',[
 ("e.innerHTML = '<i></i><b></b><span></span><em></em><u><s></s></u>';","e.innerHTML = '<small class=\"rlE\"></small><i></i><b></b><span></span><em></em><u><s></s></u>';"),
 ("yaz(e, 'm', d, d => e.querySelector('span').textContent = d + ' m'); yaz(e, 'h',","yaz(e, 'rl', C.rol?.(o.m.i) || null, r => { e.querySelector('.rlE').innerHTML = r ? r[1] + r[0] : ''; }); yaz(e, 'm', d, d => e.querySelector('span').textContent = d + ' m'); yaz(e, 'h',"),
])
yama(W+'sandik.js',[
 ("uniform float uE; varying vec2 vU; varying vec4 vT; varying float vY; float gur","uniform float uE; uniform float uS; varying vec2 vU; varying vec4 vT; varying float vY; float gur"),
 ("  if (a < .004) discard; gl_FragColor","  a *= uS; if (a < .004) discard; gl_FragColor"),
 ("uE: { value: id ? efTur(id) : -1 } }","uE: { value: id ? efTur(id) : -1 }, uS: { value: 1 } }"),
 ("this.L.push(s); if (!s.esya.length) this.bosalt(s); return s; }","this.L.push(s); s.t0 = this.t; s.isik = 1; h.onBeforeRender = () => { I.m.uniforms.uS.value = s.isik; I.m.uniformsNeedUpdate = true; }; if (!s.esya.length) this.bosalt(s); return s; }"),
 ("s.g.visible = d < (s.bos ? 60 : 260);","s.g.visible = d < (s.bos ? 60 : 260); if (s.isik > 0) { s.isik = Math.max(0, Math.min(1, (ISIK_SN - this.t + s.t0) / 1.2)); if (!s.isik) s.h.visible = false; } /* ışık 5 sn sonra yumuşakça söner, kutu kalır */"),
 ("export class Sandiklar {","const ISIK_SN = 6.2; // 5 sn tam ışık + 1,2 sn sönme\nexport class Sandiklar {"),
])
yama(W+'index.html',[('<link rel="stylesheet" href="stil52.css">','<link rel="stylesheet" href="stil52.css"><link rel="stylesheet" href="stil55d.css">')])

import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'game.js') as g:
    g.r("import './kaydir.js';","import './kaydir.js';\nimport { efektKur } from './efekt.js';")
    g.r("const SERIT = seritKur({ $, esc: t => esc(t) });","const SERIT = seritKur({ $, esc: t => esc(t) });\nconst EFEKT = efektKur(scene), oldurEfekt = (pos, ds, silah, tur) => EFEKT.at(pos, DS.oldurenDesen(ds, silah, tur)); // öldürme efekti: öldürenin desenine göre (efekt.js)")
    g.r("desen: DS.silahDesen(player.rig.ds, player.gun), tur: kind, ben: 1,","desen: DS.oldurenDesen(player.rig.ds, player.gun, kind), tur: kind, ben: 1,")
    g.r("if (by === player) { player.kills++; SERIT.at(","if (by === player) oldurEfekt(this.pos, player.rig.ds, player.gun, kind); else if (by?.o) oldurEfekt(this.pos, by.o.m.ds, by.o.m.w, 'mermi'); if (by === player) { player.kills++; SERIT.at(")
    g.r("updateFx(dt); if (player.alive) updateLoot(dt);","updateFx(dt); EFEKT.guncelle(dt); if (player.alive) updateLoot(dt);")
    g.r("dusen.length = 0; SANDIK.temizle();","dusen.length = 0; SANDIK.temizle(); EFEKT.temizle();",2)
    g.r("if (TEST) window.__scL = { bicakAl,","if (TEST) window.__scL = { EFEKT, SERIT, SANDIK, bicakAl,")
    g.r("hit.damage(V.ag ? 105 : 60, p, p.pos, V.ag ? 'bicakA' : 'bicak')","(p.bcAg = V.ag, hit.damage(V.ag ? 105 : 60, p, p.pos, 'bicak'))")
with F(W+'mac.js') as g:
    g.r("(kind === 'bicak' || kind === 'bicakA' || kind === 'arac')) M.m({ k: 'vur', i: this.i, tur: kind === 'bicakA' ? 'bicak' : kind, ag: kind === 'bicakA' ? 1 : undefined });","(kind === 'bicak' || kind === 'arac')) M.m({ k: 'vur', i: this.i, tur: kind, ag: kind === 'bicak' && p().bcAg ? 1 : undefined });")
    g.r("desen: k && s ? C.DS.silahDesen(M.K[m.kim]?.ds, s) : ''","desen: k && (s || m.tur === 'bicak') ? C.DS.oldurenDesen(M.K[m.kim]?.ds, s, m.tur) : ''")
    g.r("    olum(m) { const q = p(), d = M.U.get(m.i), gercek = !M.K[m.i]?.b;","    olum(m) { const q = p(), d = M.U.get(m.i), gercek = !M.K[m.i]?.b; if (m.kim >= 0 && m.kim !== m.i && (GUN_ID[m.s] || m.tur === 'bicak')) C.oldurEfekt(m, M.K[m.kim]?.ds, GUN_ID[m.s], m.tur);")
with F(W+'game.js') as g:
    i=g.t.index('macKur({'); g.t=g.t[:i]+'macKur({ oldurEfekt,'+g.t[i+len('macKur({'):]
with F(W+'serit.js') as g:
    g.r("import { DESEN, renkler, desenResim, seritZemin } from './desen.js';","import { DESEN, renkler, desenResim, seritZemin, efTur } from './desen.js';")
    g.r("d.className = `srt ${id ? 'ds ds-' + id : ''}","d.className = `srt ${id ? 'ds ds-' + id + ' ef' + efTur(id) : ''}")
    g.r("buy.className = `on ${id ? 'ds ds-' + id : ''}`;","buy.className = `on ${id ? 'ds ds-' + id + ' ef' + efTur(id) : ''}`;")
with F(W+'stil27b.css') as g:
    g.t=g.t.rstrip()+"""
/* öldürme şeridi: zemin tek sayfa resminden; kayma transform ile (ucuz). ef0-ef7: desenin efekt türü, bedendeki efektle aynı dil */
.srZ,#srB .srZ{background:var(--z)}.srt .srZ{left:-14%;right:-14%}.srt.ds .srZ{animation:srK 3s linear both}@keyframes srK{from{transform:translateX(-9%)}to{transform:translateX(9%)}}
#srB.ds .srZ{left:-10%;right:-10%;animation:srK 2.2s ease-out both}
.srt.ds::after,#srB.ds::before{content:"";position:absolute;inset:-40% -10%;z-index:1;pointer-events:none;mix-blend-mode:screen;opacity:0}
.ef0.ds::after,#srB.ef0::before{background:repeating-linear-gradient(115deg,transparent 0 26px,var(--a) 27px 28px,transparent 30px 47px);animation:sf0 .7s .1s ease-out 2}@keyframes sf0{0%{transform:translateX(-30%);opacity:.9}100%{transform:translateX(30%);opacity:0}}
.ef1.ds::after,#srB.ef1::before{background:radial-gradient(22px 26px at 12% 100%,#ffd36b,transparent),radial-gradient(26px 34px at 34% 100%,var(--a),transparent),radial-gradient(20px 26px at 55% 100%,#ffd36b,transparent),radial-gradient(28px 36px at 76% 100%,var(--a),transparent),radial-gradient(20px 26px at 94% 100%,#ff8a2a,transparent);transform-origin:50% 100%;animation:sf1 .28s ease-in-out 9 alternate}@keyframes sf1{from{transform:scaleY(.7);opacity:.55}to{transform:scaleY(1.25) translateX(4px);opacity:.95}}
.ef2.ds::after,#srB.ef2::before{background:linear-gradient(68deg,transparent 18%,rgba(255,255,255,.85) 18.500% 19%,transparent 19.500% 41%,var(--a) 41.500% 42%,transparent 42.500% 63%,rgba(255,255,255,.8) 63.500% 64%,transparent 64.500%),linear-gradient(-58deg,transparent 30%,rgba(255,255,255,.7) 30.500% 31%,transparent 31.500% 72%,var(--a) 72.500% 73%,transparent 73.500%);animation:sf2 1.1s .1s ease-out 2}@keyframes sf2{0%{opacity:0;transform:scale(.8)}18%{opacity:1;transform:scale(1)}100%{opacity:0;transform:scale(1.14)}}
.ef3.ds::after,#srB.ef3::before{background:linear-gradient(90deg,transparent,var(--a) 12%,#fff 13%,transparent 20% 46%,#fff 47%,var(--a) 49%,transparent 58% 80%,#fff 81%,transparent 90%);animation:sf3 .9s steps(6) 2}@keyframes sf3{0%,40%,70%{opacity:0;transform:translateX(-6%)}20%{opacity:.85}55%{opacity:.7;transform:translateX(5%)}100%{opacity:0;transform:translateX(9%)}}
.ef4.ds::after,#srB.ef4::before{background:radial-gradient(1.5px 1.5px at 8px 9px,#fff3c4,transparent 90%),radial-gradient(1.5px 1.5px at 21px 24px,var(--a),transparent 90%),radial-gradient(1px 1px at 32px 14px,#fff,transparent 90%);background-size:38px 34px;animation:sf4 2.6s linear both}@keyframes sf4{0%{opacity:0;transform:translateY(16px)}15%,75%{opacity:1}100%{opacity:0;transform:translateY(-14px)}}
.ef5.ds::after,#srB.ef5::before{background:radial-gradient(6px 3px at 14px 10px,var(--a),transparent 85%),radial-gradient(3px 6px at 48px 28px,var(--a),transparent 85%),radial-gradient(5px 3px at 74px 16px,#fff,transparent 80%);background-size:92px 40px;animation:sf5 2.8s linear both}@keyframes sf5{0%{opacity:0;transform:translate(-22px,-14px)}15%,80%{opacity:.9}100%{opacity:0;transform:translate(26px,14px)}}
.ef6.ds::after,#srB.ef6::before{background:radial-gradient(circle at 16px 14px,transparent 3px,var(--a) 4px,transparent 5px),radial-gradient(circle at 44px 30px,transparent 2px,#fff 3px,transparent 4px);background-size:58px 42px;animation:sf4 2.4s linear both}
.ef7.ds::after,#srB.ef7::before{background:radial-gradient(1.5px 7px at 18px 16px,#fff,transparent),radial-gradient(7px 1.5px at 18px 16px,#fff,transparent),radial-gradient(1px 5px at 62px 30px,var(--a),transparent),radial-gradient(5px 1px at 62px 30px,var(--a),transparent);background-size:84px 44px;animation:sf7 .8s ease-in-out 3}@keyframes sf7{0%,100%{opacity:.1}50%{opacity:1}}
@media (prefers-reduced-motion:reduce){.srt.ds::after,#srB.ds::before,.srt.ds .srZ,#srB.ds .srZ{animation:none!important}}
"""
with F(W+'sandik.js') as g:
    g.r("import { kasaDesen, kasaUygula, renkler, KASA } from './desen.js';","import { kasaDesen, kasaUygula, renkler, KASA, efTur } from './desen.js';")
    g.x("const _i = {}; // ışık huzmesi","export class Sandiklar {","""// ışık: huzme + yer halkası + uçuşan parıltılar tek geometri, tek çizim çağrısı. Hepsi ortak ZS zamanıyla gölgelendiricide canlanır; 45 metreden uzakta parıltılar ve akış kapanır.
const _i = {}, ZS = { value: 0 }, renkli = id => id ? renkler(KASA[id].d).slice(0, 2).map(c => new THREE.Color(c)) : [new THREE.Color(0x28eb3c), new THREE.Color(0x63ff6a)];
function isikGeo() { const P = [], ekle = (g, tur, a, b, c) => { const n = g.attributes.position.count, t = new Float32Array(n * 4); for (let i = 0; i < n; i++) t.set([tur, a || 0, b || 0, c || 0], i * 4); g.setAttribute('aT', new THREE.BufferAttribute(t, 4)); g.deleteAttribute('normal'); P.push(g); }; const h = new THREE.PlaneGeometry(.8, 9).translate(0, 4.9, 0); ekle(h, 0); ekle(h.clone().rotateY(Math.PI / 2), 0); ekle(new THREE.PlaneGeometry(2.3, 2.3).rotateX(-Math.PI / 2).translate(0, .05, 0), 1); let k = 7; const R = () => (k = k * 16807 % 2147483647) / 2147483647; for (let i = 0; i < 22; i++) ekle(new THREE.PlaneGeometry(1, 1), 2, R(), R(), R()); return mergeGeometries(P); }
const IVS = `attribute vec4 aT; uniform float uZ; varying vec2 vU; varying vec4 vT; varying float vY; void main(){ vU = uv; vT = aT; vec3 p = position; float d = distance(cameraPosition, modelMatrix[3].xyz); vY = 1. - smoothstep(30., 45., d);
  if (aT.x > 1.5) { if (vY <= 0.) { gl_Position = vec4(2., 2., 2., 1.); return; } float a = aT.y * 6.2832 + uZ * (.5 + aT.z), y = fract(aT.w + uZ * (.22 + aT.y * .16)), r = .62 + .22 * sin(uZ * .9 + aT.z * 9.); vT.w = y; vec4 m = modelViewMatrix * vec4(cos(a) * r, .1 + y * 1.5, sin(a) * r, 1.); m.xy += position.xy * (.045 + .05 * aT.z) * (1. - y * .6); gl_Position = projectionMatrix * m; return; }
  gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.); }`;
const IFS = `precision mediump float; uniform float uZ; uniform vec3 uA; uniform vec3 uB; uniform float uE; varying vec2 vU; varying vec4 vT; varying float vY; float gur(vec2 p){ return fract(sin(dot(floor(p), vec2(12.99, 78.23))) * 43758.5); } float yum(vec2 p){ vec2 f = fract(p); f = f * f * (3. - 2. * f); return mix(mix(gur(p), gur(p + vec2(1., 0.)), f.x), mix(gur(p + vec2(0., 1.)), gur(p + 1.), f.x), f.y); }
void main(){ vec3 c = uA; float a; if (vT.x < .5) { float u = abs(vU.x * 2. - 1.), v = vU.y; a = pow(1. - u, 2.2) * pow(1. - v, 1.3) * min(1., v * 30.) * (.82 + .14 * sin(uZ * 3.)); c = mix(uA, vec3(1.), pow(1. - u, 8.) * .5);
    if (vY > 0. && uE > -.5) { float f = uE > .5 && uE < 1.5 ? yum(vec2(vU.x * 5., v * 14. - uZ * 2.6)) : uE > 2.5 && uE < 3.5 ? step(.62, yum(vec2(vU.x * 7. + floor(uZ * 12.), v * 26. - uZ * 6.))) : .5 + .5 * sin(v * 46. - uZ * 4. + vU.x * 3.); a *= 1. + vY * (f - .4) * .9; c = mix(c, uB, vY * .25 * f); } }
  else if (vT.x < 1.5) { vec2 q = vU * 2. - 1.; float r = length(q), k = atan(q.y, q.x); float h = smoothstep(.05, .0, abs(r - .60)); if (uE < -.5) { a = h * .75; } else { float d = smoothstep(.30, .55, abs(fract(k * .9549 + uZ * .22) - .5) + .12), e = smoothstep(.028, .0, abs(r - .74)) * smoothstep(.35, .5, abs(fract(k * .4775 - uZ * .15) - .5)), n = smoothstep(.035, 0., abs(r - fract(uZ * .45) * .95)) * (1. - fract(uZ * .45)); a = h * (.35 + .65 * d) + e * .9 + n * .5 + smoothstep(1., 0., r) * .16; c = mix(uA, vec3(1.), h * d * .35); } a *= .8 + .2 * sin(uZ * 3.); }
  else { vec2 q = vU * 2. - 1.; float r = length(q), y = vT.w; if (uE > 1.5 && uE < 2.5 || uE > 3.5 && uE < 4.5) a = smoothstep(1., .2, abs(q.x) * 1.5 + abs(q.y)); else if (uE > 5.5 && uE < 6.5) a = smoothstep(1., .9, r) * smoothstep(.5, .95, r); else if (uE > 6.5) a = max(0., 1. - abs(q.x) * abs(q.y) * 22. - r) * 1.6; else a = pow(max(0., 1. - r), 1.6) * 1.4; a *= smoothstep(0., .12, y) * (1. - y) * vY; if (uE < -.5) a *= .5; c = mix(uA, vec3(1.), .35 + .3 * sin(uZ * 9. + vT.y * 40.)); }
  if (a < .004) discard; gl_FragColor = vec4(c, a);
#include <colorspace_fragment>
}`;
function isik(id = '') { if (_i[id]) return _i[id]; const [a, b] = renkli(id); return _i[id] = { g: _i['']?.g || isikGeo(), m: new THREE.ShaderMaterial({ uniforms: { uZ: ZS, uA: { value: a }, uB: { value: b }, uE: { value: id ? efTur(KASA[id].d) : -1 } }, vertexShader: IVS, fragmentShader: IFS, transparent: true, depthWrite: false, side: THREE.DoubleSide }) }; }

""")
    g.r("const h = new THREE.Mesh(I.g, I.m), r = new THREE.Mesh(I.h, I.hm); r.position.y = .05; h.renderOrder = 5; g.add(k, h, r);","const h = new THREE.Mesh(I.g, I.m); h.renderOrder = 5; h.frustumCulled = false; g.add(k, h);")
    g.r("const s = { id, ad, g, h, r, k, ds,","const s = { id, ad, g, h, k, ds, fz: (x * 3.7 + z * 1.9) % 6.28,")
    g.r("s.h.visible = s.r.visible = false; if","s.h.visible = false; if (s.yk) s.yk.position.y = 0; if")
    g.r("this.t += dt; const o = 0.75 + Math.sin(this.t * 3) * .2; for (const k in _i) { _i[k].hm.opacity = o * .8; _i[k].m.opacity = .7 + o * .25; } for","this.t += dt; ZS.value = this.t % 3600; for")
    g.r("if (s.yk) { s.yk.visible = d < 38; s.k.visible = !s.yk.visible; }","if (s.yk) { s.yk.visible = d < 38; s.k.visible = !s.yk.visible; if (s.ds && !s.bos && d < 24) { s.yk.position.y = .15 + Math.sin(this.t * 1.7 + s.fz) * .055; s.yk.rotation.y += dt * .55; } }")

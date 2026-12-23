import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'takip.js') as g: g.t=open('/tmp/claude-0/s/063057783081/scratchpad/v31/t/mac_takip_yeni.js',encoding='utf-8').read()
with F(W+'index.html') as g:
    g.r('<button id="takipB" class="tc" aria-label="Takip et"></button>','<div id="takipB" class="tc" role="group" aria-label="Takım: takip et"></div>')
    g.r('<link rel="stylesheet" href="stil29durbun.css">','<link rel="stylesheet" href="stil29durbun.css"><link rel="stylesheet" href="stil31mac.css">')
with F(W+'stil23.css') as g: g.x("/* takip / devret */","/* alttaki sohbet satırı */","")
with F(W+'mac.js') as g:
    g.r("C.takip.gelen(m.L); },","C.takip.gelen(m.L); }, dvrI(m) { C.takip.istek(m); }, dvrS(m) { C.takip.sonuc(m); },")
with F(W+'game.js') as g:
    g.x("function mateRows() {","// lobi: takım arkadaşları yuvalarda","""// sol üst takım listesi: sıra herkeste takım numarasına göredir (1 en üstte); kendi satırın da kendi numarasının yerine geçer
function mateRows() { const box = $('mates'); if (!box) return; const list = [...NET.mates.values()].map(o => o.m).filter(Boolean).sort((a, b) => (TAK.no(a.gid) || 9) - (TAK.no(b.gid) || 9)), numara = (r, n) => { if (r.dataset.no === String(n)) return; r.dataset.no = n; r.style.setProperty('--sira', n); const i = r.querySelector('.tn'); i.className = 'tn n' + n; i.textContent = n; };
  numara($('tNo').parentNode, TAK.no(NET.gid) || 1); while (box.childElementCount > list.length) box.lastChild.remove(); while (box.childElementCount < list.length) { const r = document.createElement('div'); r.className = 'trow'; r.innerHTML = '<i class="tn"></i><b></b><span></span><div class="thb"><i></i></div>'; box.append(r); }
  list.forEach((m, i) => { const r = box.children[i]; numara(r, TAK.no(m.gid) || i + 2); { const e = r.querySelector('b'), a = m.n + (m.pc ? '|' : ''); if (e.dataset.a !== a) { e.dataset.a = a; e.textContent = m.n; if (m.pc) e.insertAdjacentHTML('beforeend', '<i class="pcR">PC</i>'); } } r.querySelector('span').textContent = m.g.al ? m.g.kop ? 'Koptu' : m.g.dn ? 'YARALI' : '' : 'Öldü'; r.querySelector('.thb i').style.width = clamp(m.g.h, 0, 100) + '%'; }); }
""")
    g.r("8 sn satın alma, 1:45 tur. Elenen, tur bitene kadar takımını izler. 7 tur kazanan maçı alır, 6. turdan sonra taraflar değişir.","Maç 5 dakika sürer; süre bitince çok tur alan takım kazanır. Tur 1:45, önce 8 sn satın alma. Elenen, tur bitene kadar takımını izler. Maçın yarısında taraflar değişir.")
with F(W+'gosterge.js') as g:
    g.r("$('tNo').textContent = n; $('tNo').className = 'tn n' + n;","{ const e = $('tNo'), r = e.parentNode; e.textContent = n; e.className = 'tn n' + n; r.dataset.no = n; r.style.setProperty('--sira', n); }")
    g.r("    const bb = mm ? 20 : 9 * b;","""    // kendi işaretine çizgi: bulunduğun yerden işarete, takım numaranın renginde; uçakta ve havada da işler
    const mk = NET.mk, bn = TAK().no(NET.gid) || 1, mkV = mk && p.alive && Math.abs(p.pos.z) < 1000; if (mkV) { const X0 = tx(p.pos.x), Z0 = tz(p.pos.z), [X1, Z1] = kenar(tx(mk[0]), tz(mk[1])); g.save(); g.lineCap = 'round'; g.beginPath(); g.moveTo(X0, Z0); g.lineTo(X1, Z1); g.strokeStyle = 'rgba(0,0,0,.55)'; g.lineWidth = mm ? 8 : 4.4 * b; g.stroke(); g.strokeStyle = RENK[bn]; g.lineWidth = mm ? 4.5 : 2.4 * b; g.stroke(); g.restore(); }
    const bb = mm ? 20 : 9 * b;""")
    g.r("g.fillText(n2, 0, -16.5); g.restore(); } }","""g.fillText(n2, 0, -16.5); g.restore(); }
    if (mkV) { const [X, Z] = kenar(tx(mk[0]), tz(mk[1])), t = Math.round(Math.hypot(mk[0] - p.pos.x, mk[1] - p.pos.z)) + ' m', B = mm ? 26 : 13 * b; g.save(); g.translate(X, Z); g.rotate(-aci); g.font = `700 ${B}px "Barlow Condensed",Arial,sans-serif`; g.textAlign = 'center'; g.textBaseline = 'middle'; const w = g.measureText(t).width + B * .7, y = B * .85; g.fillStyle = 'rgba(8,11,14,.78)'; g.fillRect(-w / 2, y - B * .62, w, B * 1.24); g.fillStyle = RENK[bn]; g.fillText(t, 0, y + B * .05); g.restore(); } }""")

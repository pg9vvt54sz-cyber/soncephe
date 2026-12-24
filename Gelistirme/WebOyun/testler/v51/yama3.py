import sys; W=sys.argv[1]; V=sys.argv[2]
exec(open('/tmp/claude-0/s/063057783081/scratchpad/v51/t/yama1.py').read().split("aralik('game.js'")[0].replace('W=sys.argv[1]',''))
if W!='-':
    yama('ambarplan.js',[("'m_R870', 'nade', 'sis', 'holo', 'x3',","'m_R870', 'm_AWM', 'nade', 'sis', 'holo', 'x3',")])
    yama('mac.js',[("const botDu = i => ANA.indexOf(botDurbun(i)) + 1;","const botDu = (i, g) => ANA.indexOf(botDurbun(i, g)) + 1;"),
      ("isb(m) { p().dmgDone += m.n; C.hitMarker(m.o > 0); C.DUS.metre(m.m); }","isb(m) { p().dmgDone += m.n; C.hitMarker(m.o > 0, undefined, m.kf); C.DUS.metre(m.m); }")])
    yama('game.js',[
     ("hitMarker(!hitU.alive); DUS.isabet(hitU, best);","hitMarker(!hitU.alive, undefined, head); DUS.isabet(hitU, best);"),
     ("let hitTO = 0;\nfunction hitMarker(kill, id) { const h = $('hit'), p = player;","let hitTO = 0, kafaT = 0;\n// kafa: merminin kafaya geldiğini sunucu (çevrimdışında oyun) söyler. İşaret kırmızı ve biraz büyük olur, kısa metalik tık çalar\nfunction hitMarker(kill, id, kafa) { const h = $('hit'), p = player, t = performance.now(); if (kafa) { if (t - kafaT > 60) play('kafa_tik', null, .95, rand(.97, 1.04)); kafaT = t; } const kz = t - kafaT < 260;"),
     ("h.className = 'hit on' + (kill ? ' k' : ''); clearTimeout(hitTO); hitTO = setTimeout(() => h.className = 'hit', 140); }","if (kz) h.style.filter = 'drop-shadow(0 0 3px #ff1a12)'; h.className = 'hit on' + (kill ? ' k' : '') + (kz ? ' kf' : ''); clearTimeout(hitTO); hitTO = setTimeout(() => h.className = 'hit', kz ? 260 : 140); }"),
     ("Silah modelleri (opengameart.org): M60: mightydinosaurcol, CC-BY 4.0 · Skorpion vz. 61: kutejnikov, CC-BY 4.0 · KSR-29: taradavies, CC0 · Remington 870: mikemoon, CC0","Silah modelleri: M416, AKM, M16, AUG, Groza, M249, Uzi, UMP45, Kar98k ve M24 SON CEPHE için Tripo ile üretildi; opengameart.org: Remington 870: mikemoon, CC0"),
     ("AWM: Pichuliru (Ultimate Low Poly Guns, L115A3), CC-BY 4.0 · AUG ve Groza: SON CEPHE için yapıldı · M1911","AWM: Pichuliru (Ultimate Low Poly Guns, L115A3), CC-BY 4.0 · M1911"),
    ])
    s=open(W+'mac.js').read(); print('botDu çağrıları', s.count('botDu('))
    p=W+'stil49.css'; s=open(p).read(); assert '.hit.kf' not in s; open(p,'w').write(s.rstrip('\n')+'\n/* kafadan isabet: kırmızı ve biraz büyük */\n.hit.kf{width:40px;height:40px}.hit.kf:before,.hit.kf:after{background:#ff1a12}.hit.kf:before{left:18px;width:4px;height:40px}.hit.kf:after{top:18px;height:4px;width:40px}\n')
    yama('LISANSLAR.md',[("| M60 | https://opengameart.org/content/m60-machine-gun | mightydinosaurcol | CC-BY 4.0 |\n| Skorpion vz. 61 | https://opengameart.org/content/submachine-gun-scorpion-inspired | kutejnikov | CC-BY 4.0 |\n| KSR-29 | https://opengameart.org/content/sniper-rifle-ksr-29 | taradavies | CC0 |\n","| M416, AKM, M16, AUG, Groza, M249, Uzi, UMP45, Kar98k, M24 | Tripo Studio ile üretildi, oyuna uyarlandı | SON CEPHE | – |\n")])
W=V
yama('mac.js',[
 ("const GUN = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM'],","const GUN = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24'], /* ağ numarası = sıra; KSR29, M60, VZ61 kalktı, yer tutar */"),
 ("KSR29: [88, .95, 420, 1], R870: [13, .85, 45, 8], M60: [31, .105, 220, 1], VZ61: [18, .066, 110, 1], AUG:","M249: [26, .075, 230, 1], Uzi: [17, .05, 95, 1], UMP: [28, .096, 140, 1], Kar98: [84, 1.25, 420, 1], M24: [92, 1.05, 460, 1], R870: [13, .85, 45, 8], AUG:"),
 ("x[23468]|armor3","x[3468]|armor3"),
 ("[wm]_(M416|AKM|M1911|M16|KSR29|R870|M60|VZ61|AUG|Groza|AWM))$/","[wm]_(M416|AKM|M1911|M16|R870|AUG|Groza|AWM|M249|Uzi|UMP|Kar98|M24))$/"),
 ("oy === 'AWM' || oy === 'KSR29' || tur === 'kirmizi' ? 999","oy === 'AWM' || oy === 'Kar98' || oy === 'M24' || tur === 'kirmizi' ? 999"),
 ("if (oy === 'AWM') n = Math.max(n, u.hp); else if (oy === 'KSR29') n = sin(n, 50, 99); /* AWM tek mermi, KSR-29 her zaman iki mermi */","if (oy === 'AWM' || (kafa && (oy === 'Kar98' || oy === 'M24'))) n = Math.max(n, u.hp); else if (oy === 'Kar98' || oy === 'M24') n = sin(n, 50, 99); /* AWM tek mermi; Kar98 ve M24 kafadan tek, gövdeye iki mermi */"),
 ("u, 'mermi', kf), ed); }","u, 'mermi', kf), ed, kf); }"),
 ("  isabet(u, h, n, m) { if (!(n > 0)) return; this.yolla(u, { k: 'isb', n: y1(n), o: h.al ? h.dn ? 2 : 0 : 1,","  isabet(u, h, n, m, kf) { if (!(n > 0)) return; this.yolla(u, { k: 'isb', n: y1(n), kf: kf ? 1 : undefined, o: h.al ? h.dn ? 2 : 0 : 1,"),
])
yama('bot.js',[
 ("VZ61: [17, .066, 20, 20], R870:","Uzi: [15, .06, 25, 18], UMP: [20, .1, 30, 26], R870:"),
 ("M60: [29, .105, 100, 36], M416:","M249: [25, .09, 100, 36], M416:"),
 ("KSR29: [60, 1.4, 5, 62], M1911:","Kar98: [58, 1.5, 5, 58], M24: [60, 1.4, 5, 62], M1911:"),
 ("return r < .5 ? 'AKM' : r < .68 ? 'VZ61' : r < .82 ? 'R870' : r < .93 ? 'M16' : 'M60'; };","return r < .36 ? 'AKM' : r < .5 ? 'Uzi' : r < .64 ? 'UMP' : r < .76 ? 'R870' : r < .9 ? 'M16' : 'M249'; };"),
])
yama('arena.js',[
 ("const SILAH = ['VZ61', 'R870', 'M16', 'AKM', 'M416', 'AUG', 'Groza', 'M60', 'KSR29'], BOT_SILAH = ['M416', 'M416', 'AKM', 'AKM', 'M16', 'AUG', 'Groza', 'VZ61', 'R870', 'M60', 'KSR29'];",
  "const SILAH = ['Uzi', 'UMP', 'R870', 'M16', 'AKM', 'M416', 'AUG', 'Groza', 'M249', 'Kar98', 'M24'], BOT_SILAH = ['M416', 'M416', 'AKM', 'AKM', 'M16', 'AUG', 'Groza', 'Uzi', 'UMP', 'R870', 'M249', 'Kar98', 'M24'];"),
 ("const MERMI = { M1911: 70, VZ61: 160,","const MERMI = { M1911: 70, Uzi: 165, UMP: 162,"),
 ("M60: 240, KSR29: 42, AWM: 15 };","M249: 240, Kar98: 42, M24: 42, AWM: 15 };"),
])
yama('ambarmac.js',[
 ("const KAP = { M1911: 70, VZ61: 160,","const KAP = { M1911: 70, Uzi: 165, UMP: 162,"),
 ("M60: 240, KSR29: 42, AWM: 15 }, TURDES = { M416: ['M416', 'M16', 'AUG'], AKM: ['AKM', 'M60', 'Groza'], KSR29: ['KSR29', 'AWM'] };","M249: 240, Kar98: 42, M24: 42, AWM: 15 }, TURDES = { M416: ['M416', 'M16', 'AUG', 'M249'], AKM: ['AKM', 'Groza', 'Kar98', 'M24'], UMP: ['UMP', 'M1911'] };"),
])
yama('server.js',[
 ("w: ['M416', 'AKM', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM'].includes(m.w) ? m.w : 'M416',","w: silahTemiz(m.w),"),
 ("const kisiTemiz = (m, c) =>","const ESKI_SILAH = { KSR29: 'M24', M60: 'M249', VZ61: 'Uzi' }, silahTemiz = w => { w = ESKI_SILAH[w] || w; return ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24', 'AWM', 'R870'].includes(w) ? w : 'M416'; }; // kalkan silahı seçmiş eski uygulama karşılığını alır\nconst kisiTemiz = (m, c) =>"),
])

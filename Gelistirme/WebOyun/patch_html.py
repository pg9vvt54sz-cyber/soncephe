import re,sys
p='index.html'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:80]); s=s.replace(a,b)
# PWA + yazı tipi
rep('<title>Son Cephe</title>','''<title>Son Cephe</title>
<link rel="manifest" href="manifest.json">
<meta name="theme-color" content="#14171b">
<meta name="mobile-web-app-capable" content="yes">
<meta name="apple-mobile-web-app-capable" content="yes">
<meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
<meta name="apple-mobile-web-app-title" content="Son Cephe">
<link rel="apple-touch-icon" href="img/apple-touch-icon.png">
<link rel="icon" type="image/png" href="img/ikon192.png">''')
rep('family=Oswald:wght@500;700&family=Barlow:wght@500;700','family=Oswald:wght@500;700&family=Barlow:wght@500;700&family=Barlow+Condensed:ital,wght@0,600;1,700;1,800')
# eski lobi CSS'ini kaldır, yenisini ekle
a=s.index('/* lobi */'); b=s.index('.frh{')
s=s[:a]+'''/* lobi (Lobi.PNG referansı) */
#lobiArka{position:fixed;inset:0;background:#2a1e16 url(img/lobi_arka.jpg) center/cover no-repeat;display:none}
body.inLobby #lobiArka{display:block}
#lobby{pointer-events:none;--u:min(calc(100vh / 461),calc(100vw / 1000));--sl:env(safe-area-inset-left);--sr:env(safe-area-inset-right)}
#lobby>*{pointer-events:auto}
#lobby .cond{font-family:"Barlow Condensed",Oswald,sans-serif;font-style:italic;font-weight:800;text-transform:uppercase}
.slant{clip-path:polygon(calc(var(--u)*9) 0,100% 0,calc(100% - var(--u)*9) 100%,0 100%)}
.lpan{background:linear-gradient(100deg,rgba(24,26,29,.9),rgba(30,32,36,.62));box-shadow:inset 0 1px 0 rgba(255,255,255,.14)}
#lobby .logo{position:absolute;left:calc(var(--sl) + var(--u)*8);top:calc(var(--u)*8);height:calc(var(--u)*54);display:flex;align-items:center;gap:calc(var(--u)*10);padding:0 calc(var(--u)*22) 0 calc(var(--u)*12);background:linear-gradient(90deg,rgba(18,19,22,.82),rgba(18,19,22,.35) 85%,transparent)}
#lobby .logo img{height:calc(var(--u)*42)}
#lobby .logo .bar2{width:calc(var(--u)*3);height:calc(var(--u)*40);background:var(--gold);transform:skewX(-18deg)}
#lobby .logo h1{font:800 italic calc(var(--u)*34)/1 "Barlow Condensed",Oswald,sans-serif;color:#fff;letter-spacing:.01em;text-shadow:0 2px 10px rgba(0,0,0,.6)}
.menu{position:absolute;left:calc(var(--sl) + var(--u)*10);top:calc(var(--u)*80);display:flex;flex-direction:column;gap:calc(var(--u)*8)}
.menu button{display:flex;gap:calc(var(--u)*12);align-items:center;width:calc(var(--u)*164);height:calc(var(--u)*36);min-height:40px;padding:0 0 0 calc(var(--u)*18);border:0;border-radius:0;font:700 italic calc(var(--u)*16)/1 "Barlow Condensed",Oswald,sans-serif;color:#fff;text-align:left;letter-spacing:.02em}
.menu button svg{width:calc(var(--u)*24);height:calc(var(--u)*24);fill:var(--gold2);flex:none}
.menu button:active,.mapc:active,.fslot:active{filter:brightness(1.3)}
.friends{position:absolute;left:calc(var(--sl) + var(--u)*8);bottom:calc(var(--u)*24);width:calc(var(--u)*262);padding:calc(var(--u)*6) calc(var(--u)*12) calc(var(--u)*12)}
.frh{display:flex;justify-content:space-between;align-items:center;gap:8px;height:calc(var(--u)*30);border-bottom:1px solid rgba(255,255,255,.12);margin-bottom:calc(var(--u)*10)}
.frh b{font:700 italic calc(var(--u)*16)/1 "Barlow Condensed",Oswald,sans-serif;display:flex;align-items:center}
.frh button{min-height:36px;height:calc(var(--u)*26);background:none;border:0;border-left:1px solid rgba(255,255,255,.2);border-radius:0;font:700 italic calc(var(--u)*14)/1 "Barlow Condensed",Oswald,sans-serif;padding:0 0 0 12px}
.dot{display:inline-block;width:calc(var(--u)*8);height:calc(var(--u)*8);border-radius:50%;background:#3ad65a;margin-right:calc(var(--u)*7);box-shadow:0 0 6px #3ad65a}
.fslots{display:flex;gap:calc(var(--u)*10)}
.fslot{position:relative;width:calc(var(--u)*72);height:calc(var(--u)*72);background:rgba(10,11,13,.55);border:1px solid rgba(255,255,255,.18);display:grid;place-items:center;cursor:pointer;padding:0;min-height:0;border-radius:2px}
.fslot svg{width:55%;height:55%;fill:rgba(255,255,255,.16)}
.fslot i{position:absolute;right:3px;bottom:3px;width:calc(var(--u)*16);height:calc(var(--u)*16);background:rgba(255,255,255,.85);color:#111;font:700 calc(var(--u)*14)/calc(var(--u)*16) Oswald;text-align:center;font-style:normal}
.prof{position:absolute;right:calc(var(--sr) + var(--u)*58);top:calc(var(--u)*10);height:calc(var(--u)*52);width:calc(var(--u)*210);display:flex;gap:calc(var(--u)*10);align-items:center;padding:0 calc(var(--u)*14) 0 calc(var(--u)*6);cursor:pointer}
.prof img{width:calc(var(--u)*44);height:calc(var(--u)*44);border:2px solid var(--gold);object-fit:cover;flex:none}
.prof b{display:block;font:700 italic calc(var(--u)*17)/1.1 "Barlow Condensed",Oswald,sans-serif;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.prof .lv{display:flex;align-items:center;gap:calc(var(--u)*8);font:600 calc(var(--u)*12)/1 "Barlow Condensed",Barlow,sans-serif;margin-top:calc(var(--u)*4)}
.prof small{font-size:calc(var(--u)*10);opacity:.6;display:block;margin-top:2px}
.xp{flex:1;height:calc(var(--u)*5);background:rgba(255,255,255,.15);overflow:hidden}.xp i{display:block;height:100%;background:linear-gradient(90deg,#ff9b1f,#ffc23a)}
.gear{position:absolute;right:calc(var(--sr) + var(--u)*6);top:calc(var(--u)*10);width:calc(var(--u)*50);height:calc(var(--u)*52);min-height:0;padding:0;display:grid;place-items:center;border:1px solid rgba(232,178,58,.7);border-radius:0;background:rgba(20,22,25,.85);color:#fff}
.gear svg{width:58%;height:58%}
.play{position:absolute;right:calc(var(--sr) + var(--u)*10);bottom:calc(var(--u)*24);display:flex;flex-direction:column;gap:calc(var(--u)*9);width:calc(var(--u)*292)}
.chips{display:flex;gap:calc(var(--u)*6)}
.chip{flex:1;cursor:pointer;padding:calc(var(--u)*4) calc(var(--u)*12);min-height:36px;display:flex;flex-direction:column;justify-content:center}
.chip small{font:600 calc(var(--u)*10)/1 Barlow,sans-serif;opacity:.65;letter-spacing:.08em}.chip b{font:700 italic calc(var(--u)*14)/1.15 "Barlow Condensed",Oswald,sans-serif}
.mapc{display:flex;align-items:center;gap:calc(var(--u)*12);height:calc(var(--u)*84);padding:calc(var(--u)*4);cursor:pointer;border:1px solid rgba(255,255,255,.14)}
.mapc img{height:100%;aspect-ratio:1.45;object-fit:cover}
.mapc div{flex:1}.mapc small{display:block;font:600 calc(var(--u)*11)/1 Barlow,sans-serif;opacity:.75;letter-spacing:.06em}.mapc b{font:700 italic calc(var(--u)*24)/1.2 "Barlow Condensed",Oswald,sans-serif}
.mapc span{font:700 calc(var(--u)*28)/1 Oswald;padding-right:calc(var(--u)*10);opacity:.9}
#startBtn{height:calc(var(--u)*68);min-height:54px;border:0;border-radius:0;background:linear-gradient(100deg,#ffd21f,#ffb10f 55%,#ff8a00);color:#111;font:800 italic calc(var(--u)*46)/1 "Barlow Condensed",Oswald,sans-serif;letter-spacing:.02em;display:flex;align-items:center;justify-content:center;gap:calc(var(--u)*18);box-shadow:0 6px 24px rgba(255,140,0,.35)}
#startBtn span{font-size:.8em;transform:translateY(-.04em)}
'''+s[b:]
rep('.frh{display:flex;justify-content:space-between;align-items:center;gap:8px;margin-bottom:6px}.frh button{min-height:36px;font-size:13px;padding:0 10px}.dot{display:inline-block;width:9px;height:9px;border-radius:50%;background:#7a7f86;margin-right:6px}\n','')
rep('.friends{position:absolute;left:calc(14px + env(safe-area-inset-left));bottom:calc(14px + env(safe-area-inset-bottom));background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:8px 12px;font-size:13px;max-width:260px}\n','')
rep('.hint{position:absolute;left:50%;bottom:calc(16px + env(safe-area-inset-bottom));transform:translateX(-50%);font-size:13px;opacity:.65;white-space:nowrap}\n','')
# küçük ekran kuralındaki lobi parçalarını çıkar
rep('.gear{width:50px;height:50px}.prof{right:calc(72px + env(safe-area-inset-right))}#lobby .logo h1{font-size:30px}.menu button{width:120px;font-size:13px;min-height:40px}.play{width:min(240px,44vw)}#startBtn{font-size:24px;min-height:54px}','')
rep('.feed{top:calc(178px + env(safe-area-inset-top))}.friends{display:none}}','.feed{top:calc(178px + env(safe-area-inset-top))}}')
# nişangâh: 4 çizgi + nokta (aralık --g)
rep('''.xh{position:absolute;left:50%;top:50%;width:24px;height:24px;transform:translate(-50%,-50%)}
.xh:before,.xh:after{content:"";position:absolute;background:#fff;box-shadow:0 0 2px #000}
.xh:before{left:11px;top:0;width:2px;height:24px;clip-path:polygon(0 0,100% 0,100% 35%,0 35%,0 65%,100% 65%,100% 100%,0 100%)}
.xh:after{top:11px;left:0;height:2px;width:24px;clip-path:polygon(0 0,35% 0,35% 100%,0 100%,0 0,65% 0,100% 0,100% 100%,65% 100%)}''',
'''.xh{position:absolute;left:50%;top:50%;width:0;height:0;--g:6px}
.xh i{position:absolute;background:#fff;box-shadow:0 0 2px rgba(0,0,0,.9)}
.xh i:nth-child(1){left:-1px;top:calc(-1*var(--g) - 9px);width:2px;height:9px}.xh i:nth-child(2){left:-1px;top:var(--g);width:2px;height:9px}
.xh i:nth-child(3){top:-1px;left:calc(-1*var(--g) - 9px);height:2px;width:9px}.xh i:nth-child(4){top:-1px;left:var(--g);height:2px;width:9px}
.xh i:nth-child(5){left:-1.5px;top:-1.5px;width:3px;height:3px;border-radius:50%}
.xh.red i{background:#ff4a3a}
/* dürbün / nişangâh katmanı */
#scope{position:absolute;inset:0;display:none;pointer-events:none}
#scope.on{display:block}
#scope .rd{position:absolute;left:50%;top:50%;width:6px;height:6px;margin:-3px 0 0 -3px;border-radius:50%;background:#ff2a1a;box-shadow:0 0 6px 2px rgba(255,40,20,.8)}
#scope .ring{position:absolute;left:50%;top:50%;width:min(22vh,160px);height:min(22vh,160px);transform:translate(-50%,-50%);border-radius:50%;border:3px solid rgba(20,20,20,.75);box-shadow:0 0 0 1px rgba(255,255,255,.15)}
#scope .glass{position:absolute;inset:0;background:radial-gradient(circle at 50% 50%,transparent 0,transparent 41vh,rgba(0,0,0,.92) 41.5vh,#000 60vh)}
#scope .ret{position:absolute;left:50%;top:50%;width:82vh;height:82vh;transform:translate(-50%,-50%)}
#scope .ret:before,#scope .ret:after{content:"";position:absolute;background:#111}
#scope .ret:before{left:50%;top:0;width:2px;height:100%;margin-left:-1px;clip-path:polygon(0 0,100% 0,100% 47%,0 47%,0 53%,100% 53%,100% 100%,0 100%)}
#scope .ret:after{top:50%;left:0;height:2px;width:100%;margin-top:-1px;clip-path:polygon(0 0,47% 0,47% 100%,0 100%,0 0,53% 0,100% 0,100% 100%,53% 100%)}
#scope .lbl{position:absolute;left:50%;bottom:calc(150px + env(safe-area-inset-bottom));transform:translateX(-50%);font:700 14px Oswald;color:#fff;text-shadow:0 1px 3px #000;opacity:.8}
.iron{position:absolute;left:50%;top:50%;width:0;height:0}
.iron:before{content:"";position:absolute;left:-14px;top:2px;width:28px;height:26px;background:#1d1e20;clip-path:polygon(0 0,38% 0,38% 40%,62% 40%,62% 0,100% 0,100% 100%,0 100%)}
.iron:after{content:"";position:absolute;left:-3px;top:-2px;width:6px;height:16px;background:#2a2b2e;border-top:3px solid #ffd36b}
/* HUD düzenleyici */
#hudEd{position:fixed;left:0;right:0;top:0;z-index:40;display:none;pointer-events:auto}
body.editing #hudEd{display:block}
body.editing #hud{display:block!important}
body.editing #hud .tc{display:block!important}
body.editing [data-ed]{outline:2px dashed rgba(255,211,107,.55);outline-offset:2px}
body.editing [data-ed].sel{outline:2px solid #ffd36b}
body.editing #lobby,body.editing #lobiArka{display:none!important}
body.editing #edDim{display:block}
#edDim{position:fixed;inset:0;background:linear-gradient(#2a2d33,#15171a);display:none;z-index:-1}
.edbar{display:flex;gap:6px;align-items:center;padding:calc(6px + env(safe-area-inset-top)) calc(10px + env(safe-area-inset-right)) 6px calc(10px + env(safe-area-inset-left));background:rgba(12,13,15,.92);border-bottom:1px solid var(--line);flex-wrap:wrap}
.edbar button{min-height:38px;padding:0 12px;font-size:14px}
.edbar .sp{flex:1}
.edsel{display:flex;gap:14px;align-items:center;padding:6px calc(10px + env(safe-area-inset-left));background:rgba(12,13,15,.8);font-size:13px;flex-wrap:wrap}
.edsel label{display:flex;gap:6px;align-items:center;margin:0}.edsel input{width:140px}
#rotate{position:fixed;inset:0;z-index:99;background:#0d0f12;display:none;align-items:center;justify-content:center;flex-direction:column;gap:14px;text-align:center;padding:24px}
@media (orientation:portrait) and (pointer:coarse){#rotate{display:flex}}''')
# lobi işaretlemesi
a=s.index('<div id="lobby" class="scr">'); b=s.index('<div id="hud" class="scr">')
s=s[:a]+'''<div id="lobby" class="scr">
  <div class="logo"><img src="img/amblem.png" alt=""><span class="bar2"></span><h1>SON CEPHE</h1></div>
  <div class="prof lpan slant" id="profBtn" role="button" tabindex="0" aria-label="Profil"><img id="pImg" src="img/avatar.jpg" alt=""><div style="flex:1"><b id="pName">Asker</b><div class="lv"><span id="pLv">Sv. 1</span><div class="xp"><i id="pXp"></i></div></div><small id="pId">ID</small></div></div>
  <button class="gear" id="gearBtn" aria-label="Ayarlar"><svg viewBox="0 0 24 24" fill="currentColor"><path d="M19.4 13a7.6 7.6 0 0 0 0-2l2.1-1.6-2-3.5-2.5 1a7.4 7.4 0 0 0-1.7-1L15 3.3h-4l-.4 2.6a7.4 7.4 0 0 0-1.7 1l-2.5-1-2 3.5L6.6 11a7.6 7.6 0 0 0 0 2l-2.1 1.6 2 3.5 2.5-1a7.4 7.4 0 0 0 1.7 1l.4 2.6h4l.4-2.6a7.4 7.4 0 0 0 1.7-1l2.5 1 2-3.5zM13 15.5A3.5 3.5 0 1 1 13 8.5a3.5 3.5 0 0 1 0 7z" transform="translate(-1 0)"/></svg></button>
  <div class="menu">
    <button class="lpan slant" data-p="inv"><svg viewBox="0 0 24 24"><path d="M9 2h6v2h2a3 3 0 0 1 3 3v13a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V7a3 3 0 0 1 3-3h2zm2 2h2V3.5h-2zM7 11v3h10v-3zm2 6v2h6v-2z"/></svg>ENVANTER</button>
    <button class="lpan slant" data-p="char"><svg viewBox="0 0 24 24"><path d="M13 2.5a2.5 2.5 0 1 1 0 5 2.5 2.5 0 0 1 0-5zM9 9h6l2 4 4-1 .5 1.5-5 2-1.5-2-1 3 2 7h-2.2l-2-6-1.8 6H7.8l2-8-1.8 1-2.5-1L7 13l2-.8z"/></svg>KARAKTER</button>
    <button class="lpan slant" data-p="msg"><svg viewBox="0 0 24 24"><path d="M2 5h20v14H2zm2.2 2L12 12.2 19.8 7zM4 9v8h16V9l-8 5.4z"/></svg>MESAJLAR</button>
    <button class="lpan slant" data-p="quest"><svg viewBox="0 0 24 24"><path d="M5 3h14v18l-7-4-7 4zm4 6 2 2 4-4-1.4-1.4L11 8.2l-.6-.6z"/></svg>GÖREVLER</button>
    <button class="lpan slant" data-p="stats"><svg viewBox="0 0 24 24"><path d="M4 20V10h4v10zm6 0V4h4v16zm6 0v-7h4v7z"/></svg>İSTATİSTİKLER</button>
  </div>
  <div class="friends lpan slant">
    <div class="frh"><b><i class="dot"></i>ARKADAŞLAR</b><button id="addFr">&#x1F464;&#xFE0E;+ EKLE</button></div>
    <div class="fslots">${SLOT}${SLOT}${SLOT}</div>
  </div>
  <div class="play">
    <div class="chips"><div class="chip lpan slant" id="modeCard" role="button" tabindex="0"><small>MOD</small><b id="modeName">Tek kişilik</b></div><div class="chip lpan slant" id="diffCard" role="button" tabindex="0"><small>ZORLUK</small><b id="diffName">Orta</b></div></div>
    <div class="mapc lpan slant" id="mapCard" role="button" tabindex="0"><img src="img/harita.jpg" alt=""><div><small>HARİTA</small><b id="mapName">Yıkık Şehir</b></div><span>&rsaquo;</span></div>
    <button class="slant" id="startBtn">BAŞLAT <span>&raquo;</span></button>
  </div>
</div>

'''.replace('${SLOT}','<button class="fslot" aria-label="Takıma davet et"><svg viewBox="0 0 24 24"><path d="M12 3a4 4 0 1 1 0 8 4 4 0 0 1 0-8zm-8 18c0-4.4 3.6-7 8-7s8 2.6 8 7z"/></svg><i>+</i></button>')+s[b:]
rep('<canvas id="c"></canvas>','<div id="lobiArka"></div>\n<canvas id="c"></canvas>\n<div id="rotate"><img src="img/amblem.png" alt="" style="width:120px"><b style="font:700 22px Oswald">Telefonu yan çevir</b><span style="opacity:.75">SON CEPHE yatay ekranda oynanır.</span></div>')
# HUD: nişangâh çizgileri, dürbün katmanı, yeni butonlar, düzenleyici
rep('<div class="xh" id="xh"></div>','<div id="scope"><div class="glass"></div><div class="ret"></div><div class="ring"></div><div class="rd"></div><div class="iron"></div><div class="lbl" id="scopeLbl"></div></div>\n  <div class="xh" id="xh"><i></i><i></i><i></i><i></i><i></i></div>')
rep('''  <button class="tb tc p" id="bChute"''','''  <button class="tb tc p" id="bScope" style="right:calc(250px + env(safe-area-inset-right));bottom:calc(200px + env(safe-area-inset-bottom))">DÜRBÜN</button>
  <button class="tb tc p" id="bMode" style="right:calc(240px + env(safe-area-inset-right));bottom:calc(75px + env(safe-area-inset-bottom))">OTO</button>
  <button class="tb tc p" id="bChute"''')
rep('<div id="fullmap">','''<div id="hudEd"><div id="edDim"></div>
  <div class="edbar"><b style="font:700 16px Oswald;color:var(--gold2)">HUD DÜZENLE</b>
    <button data-lay="0">Düzen 1</button><button data-lay="1">Düzen 2</button><button data-lay="2">Düzen 3</button><span class="sp"></span>
    <button id="edReset">SIFIRLA</button><button class="gold" id="edSave">KAYDET</button><button id="edExit">ÇIKIŞ</button></div>
  <div class="edsel"><span id="edName">Bir butona dokun, sürükleyerek taşı.</span>
    <label>Boyut <input type="range" id="edSize" min="0.5" max="1.8" step="0.05" value="1"> <b id="edSizeV">100%</b></label>
    <label>Şeffaflık <input type="range" id="edAlpha" min="0.15" max="1" step="0.05" value="0.85"> <b id="edAlphaV">85%</b></label></div>
</div>

<div id="fullmap">''')
open(p,'w',encoding='utf-8').write(s); print('ok')

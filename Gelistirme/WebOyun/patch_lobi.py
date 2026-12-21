p='site/index.html'; s=open(p).read()
def R(a,b,n=1):
    global s
    c=s.count(a); assert c==n,(c,a[:90]); s=s.replace(a,b)
css = r"""
/* v9: profesyonel lobi */
#lobiVig{position:fixed;inset:0;pointer-events:none;display:none;background:radial-gradient(ellipse 75% 70% at 50% 45%,transparent 45%,rgba(8,5,3,.55) 100%),linear-gradient(180deg,rgba(10,8,6,.35),transparent 18%,transparent 70%,rgba(10,8,6,.55));z-index:1}
body.inLobby #lobiVig{display:block}
#lobby{z-index:2}
#embers{position:absolute;inset:0;pointer-events:none!important;overflow:hidden}
#embers i{position:absolute;bottom:-10px;width:3px;height:3px;border-radius:50%;background:#ffb347;box-shadow:0 0 6px 2px rgba(255,140,40,.7);opacity:0;animation:ember linear infinite}
@keyframes ember{0%{transform:translate(0,0);opacity:0}10%{opacity:.95}70%{opacity:.6}100%{transform:translate(var(--dx),-92vh);opacity:0}}
@keyframes lin{from{opacity:0;transform:translateX(calc(var(--u)*-40))}to{opacity:1;transform:none}}
@keyframes rin{from{opacity:0;transform:translateX(calc(var(--u)*40))}to{opacity:1;transform:none}}
@keyframes din{from{opacity:0;transform:translateY(calc(var(--u)*-24))}to{opacity:1;transform:none}}
#lobby.on .logo,#lobby.on .friends{animation:lin .6s cubic-bezier(.2,.8,.2,1) both}
#lobby.on .menu button{animation:lin .55s cubic-bezier(.2,.8,.2,1) both}
#lobby.on .menu button:nth-child(2){animation-delay:.06s}#lobby.on .menu button:nth-child(3){animation-delay:.12s}#lobby.on .menu button:nth-child(4){animation-delay:.18s}
#lobby.on .prof,#lobby.on .gear{animation:din .6s .1s cubic-bezier(.2,.8,.2,1) both}
#lobby.on .play>*{animation:rin .6s cubic-bezier(.2,.8,.2,1) both}#lobby.on .play>*:nth-child(2){animation-delay:.07s}#lobby.on .play>*:nth-child(3){animation-delay:.14s}
.lpan{position:relative;overflow:hidden;transition:filter .15s,transform .15s}
.lpan::after{content:"";position:absolute;top:0;bottom:0;left:-60%;width:40%;background:linear-gradient(100deg,transparent,rgba(255,255,255,.13),transparent);transform:skewX(-18deg);transition:left .5s;pointer-events:none}
.lpan:hover::after{left:120%}
.menu button{border-left:3px solid transparent!important}.menu button:hover{border-left-color:var(--gold)!important;filter:brightness(1.15)}
.menu button{position:relative}.menu button::before{content:"";position:absolute;left:0;right:0;bottom:0;height:1px;background:linear-gradient(90deg,var(--gold),transparent 70%);opacity:.5}
#startBtn{position:relative;overflow:hidden;animation:glow 2.4s ease-in-out infinite}
#startBtn::after{content:"";position:absolute;top:0;bottom:0;width:30%;left:-40%;background:linear-gradient(100deg,transparent,rgba(255,255,255,.55),transparent);transform:skewX(-20deg);animation:shine 3.2s ease-in-out infinite}
@keyframes glow{0%,100%{box-shadow:0 0 18px rgba(255,170,20,.35),0 6px 18px rgba(0,0,0,.45)}50%{box-shadow:0 0 34px rgba(255,190,40,.75),0 6px 18px rgba(0,0,0,.45)}}
@keyframes shine{0%,55%{left:-40%}85%,100%{left:130%}}
#startBtn:active{transform:scale(.97)}
#onl{position:absolute;left:50%;top:calc(var(--u)*14);transform:translateX(-50%);padding:calc(var(--u)*5) calc(var(--u)*16);font:700 italic calc(var(--u)*13)/1 "Barlow Condensed",Oswald,sans-serif;letter-spacing:.08em;background:rgba(12,14,16,.72);border:1px solid rgba(58,214,90,.55);color:#bff5c9;clip-path:polygon(8px 0,100% 0,calc(100% - 8px) 100%,0 100%);pointer-events:none!important;white-space:nowrap}
#onl::before{content:"";display:inline-block;width:7px;height:7px;border-radius:50%;background:#3ad65a;box-shadow:0 0 6px #3ad65a;margin-right:8px;vertical-align:middle}
#onl.off{border-color:rgba(255,255,255,.25);color:#cfd3d8}#onl.off::before{background:#888;box-shadow:none}
#addFr{position:relative}
#frBadge{position:absolute;right:-8px;top:-2px;min-width:18px;height:18px;padding:0 4px;border-radius:9px;background:var(--red);color:#fff;font:700 11px/18px Oswald;display:none;place-items:center;font-style:normal}
.fslot.full{border-color:rgba(232,178,58,.7);background:linear-gradient(180deg,rgba(232,178,58,.18),rgba(10,11,13,.65))}
.fslot.full svg,.fslot.full>i{display:none}
.fslot .fn{position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:2px;padding:2px}
.fslot .fn b{font:700 italic calc(var(--u)*13)/1.05 "Barlow Condensed",Oswald,sans-serif;max-width:100%;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.fslot .fn small{font:600 calc(var(--u)*9.5)/1 Barlow,sans-serif;color:var(--gold2)}
#toast{position:fixed;left:50%;top:14%;transform:translate(-50%,-10px);background:rgba(16,18,21,.92);border:1px solid var(--line);border-left:3px solid var(--gold);padding:10px 18px;font:600 14px Barlow,sans-serif;opacity:0;transition:.25s;z-index:40;pointer-events:none;max-width:80vw}
#toast.on{opacity:1;transform:translate(-50%,0)}
#invToast{position:fixed;right:calc(env(safe-area-inset-right) + 14px);top:84px;width:min(330px,80vw);background:linear-gradient(100deg,#1b1f24,#15181c);border:1px solid var(--gold);padding:12px 14px;z-index:41;display:none;box-shadow:0 10px 30px rgba(0,0,0,.6);animation:rin .35s both}
#invToast.on{display:block}#invToast p{margin:0 0 10px;font:600 14px Barlow,sans-serif}#invToast p b{color:var(--gold2)}#invToast .row{margin:0}
#invToast small{display:block;font:700 italic 12px "Barlow Condensed",Oswald;color:var(--gold);letter-spacing:.1em;margin-bottom:4px}
.box.fr{width:min(720px,100%)}
.myid{display:flex;align-items:center;gap:12px;background:#1b1f24;border:1px solid #2c3138;padding:10px 12px;border-radius:8px;flex-wrap:wrap}
.myid small{display:block;font:600 10px Barlow;opacity:.6;letter-spacing:.12em}.myid b{font:700 22px Oswald;letter-spacing:.08em;color:var(--gold2)}
.myid #netSt{margin-left:auto;font:600 13px Barlow}.myid #netSt.ok{color:#5be07a}.myid #netSt.no{color:#e6a33a}
.srch{display:flex;gap:8px;margin:12px 0}.srch input{flex:1;min-width:0;height:44px;background:#0f1215;border:1px solid #39404a;border-radius:6px;color:#fff;font:600 18px Oswald;letter-spacing:.12em;padding:0 12px}
.srch input:focus{outline:none;border-color:var(--gold)}
.frc{display:flex;align-items:center;gap:12px;background:#1b1f24;border:1px solid #2c3138;border-radius:8px;padding:8px 10px;margin:6px 0}
.frc .av{width:40px;height:40px;flex:none;display:grid;place-items:center;background:linear-gradient(135deg,#3a3f47,#22262b);border:1px solid var(--gold);font:700 20px Oswald;color:var(--gold2)}
.frc .fi{flex:1;min-width:0}.frc .fi b{display:block;font:700 17px Oswald;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.frc .fi small{font:500 12px Barlow;opacity:.85}
.frc em{font-style:normal}.frc em.on{color:#5be07a}.frc em.mac{color:#ffb547}.frc em.off{color:#8a9099}
.frc .fb{display:flex;gap:6px;flex-wrap:wrap;justify-content:flex-end}.frc .fb button{min-height:36px;padding:0 12px;font-size:13px}
.mut{opacity:.65;font-size:13px}.warn2{color:#ffb547}.note{font-size:12.5px;opacity:.75;line-height:1.45;margin-top:12px}
.box.fr h3{display:flex;justify-content:space-between;align-items:center;color:var(--gold2);font:700 16px Oswald;margin:14px 0 4px;letter-spacing:.04em}
.box.fr h3 button{min-height:32px;font-size:12px;padding:0 10px}
.sqm{display:flex;gap:6px;flex-wrap:wrap}.sqm span{background:#22272d;border:1px solid #39404a;padding:6px 10px;border-radius:4px;font:600 13px Barlow}.sqm span.me{border-color:var(--gold)}
#mates .trow .tn{background:#3aa8ff}
"""
R("</style>", css+"</style>")
R('<canvas id="c"></canvas>','<canvas id="c"></canvas>\n<div id="lobiVig"></div>')
R('<div id="lobby" class="scr">','<div id="lobby" class="scr">\n  <div id="embers"></div><div id="onl" class="off">BAĞLANIYOR…</div>')
R('<button id="addFr">&#x1F464;&#xFE0E;+ EKLE</button>','<button id="addFr">&#x1F464;&#xFE0E;+ EKLE<em id="frBadge"></em></button>')
R('<small id="tGear"></small></div>','<div id="mates"></div><small id="tGear"></small></div>')
R('<div id="edDim"></div>','<div id="toast"></div><div id="invToast"><small>TAKIM DAVETİ</small><p><b></b> seni takımına davet ediyor.</p><div class="row"><button class="gold" id="invYes">KATIL</button><button id="invNo">REDDET</button></div></div>\n<div id="edDim"></div>')
open(p,'w').write(s); print('ok')

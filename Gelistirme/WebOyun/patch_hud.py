p='index.html'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:90]); s=s.replace(a,b)
W='fill="none" stroke="#fff" stroke-width="3.6" stroke-linecap="round" stroke-linejoin="round"'
IC={
'fire':'<g transform="rotate(45 24 24)"><path d="M24 3c4.5 4 5.5 9.5 5.5 14h-11c0-4.5 1-10 5.5-14z" fill="#e3a46e"/><rect x="18.5" y="17" width="11" height="21" rx="1.2" fill="#d6dadf"/><rect x="17.5" y="38" width="13" height="4.5" rx="1" fill="#9aa1a8"/></g>',
'aim':'<path d="M7 14V7h7M34 7h7v7M41 34v7h-7M14 41H7v-7" fill="none" stroke="#fff" stroke-width="2.2"/><circle cx="24" cy="24" r="11" fill="none" stroke="#fff" stroke-width="2.8"/><path d="M24 8v9M24 31v9M8 24h9M31 24h9" stroke="#fff" stroke-width="2.8" stroke-linecap="round"/><circle cx="24" cy="24" r="2.2" fill="#fff"/>',
'sprint':f'<circle cx="30" cy="8" r="4.2" fill="#fff"/><path d="M27 15l-6 11 8 6-2 10M21 26l-7 6-7-1M26 16l7 6 6-2M26 16l-8 2-4 6" {W}/>',
'crouch':f'<circle cx="27" cy="9" r="4.2" fill="#fff"/><path d="M8 17h30" stroke="#fff" stroke-width="2.6" stroke-linecap="round"/><path d="M25 15l-4 12 9 4v11M21 27l-6 9 6 5M24 18l8 1" {W}/>',
'prone':f'<circle cx="9" cy="27" r="4.2" fill="#fff"/><path d="M14 30l20 2 9 4M22 31l6-4" {W}/><path d="M3 24h18" stroke="#fff" stroke-width="2.6" stroke-linecap="round"/><path d="M4 40h40" stroke="#fff" stroke-width="1.6" opacity=".5"/>',
'jump':f'<circle cx="26" cy="7" r="4.2" fill="#fff"/><path d="M25 13l-3 11M23 16l-9-4M23 16l9 5M22 24l8 6-2 10M22 24l-8 4-4 8" {W}/>',
'lean':f'<circle cx="31" cy="9" r="4.2" fill="#fff"/><path d="M28 15l-8 14 2 13M20 29l8 13M26 18l-12-2M26 18l-6 7" {W}/><path d="M8 13h12" stroke="#fff" stroke-width="2.6" stroke-linecap="round"/>',
'reload':'<path d="M19 12h9l2.5 16-4 11h-7.5l2.5-11z" fill="#fff"/><path d="M38 15a15 15 0 1 1-7-5" fill="none" stroke="#fff" stroke-width="3"/><path d="M29 4l7 5-6 5z" fill="#fff"/>',
'nade':'<ellipse cx="22" cy="29" rx="10.5" ry="12.5" fill="#fff"/><rect x="18" y="12" width="9" height="6" rx="1" fill="#fff"/><path d="M27 14l9 7" stroke="#fff" stroke-width="3" stroke-linecap="round"/><circle cx="35" cy="11" r="3.4" fill="none" stroke="#fff" stroke-width="2.2"/><path d="M14 29h16M22 18v22" stroke="#2a2c30" stroke-width="1.6"/>',
'med':'<rect x="7" y="14" width="34" height="25" rx="3" fill="#fff"/><path d="M18 14v-4h12v4" fill="none" stroke="#fff" stroke-width="3"/><path d="M24 20v13M17.5 26.5h13" stroke="#2a2c30" stroke-width="4.5"/>',
'bag':'<path d="M16 14a8 8 0 0 1 16 0v3h2a5 5 0 0 1 5 5v18a3 3 0 0 1-3 3H12a3 3 0 0 1-3-3V22a5 5 0 0 1 5-5h2z" fill="#fff"/><path d="M19 14a5 5 0 0 1 10 0" stroke="#2a2c30" stroke-width="2.6" fill="none"/><rect x="15" y="27" width="18" height="9" rx="2" fill="#2a2c30"/>',
'eye':'<path d="M4 24s7-12 20-12 20 12 20 12-7 12-20 12S4 24 4 24z" fill="none" stroke="#fff" stroke-width="3"/><circle cx="24" cy="24" r="6.5" fill="#fff"/>',
'light':'<path d="M8 19h17l9-6v22l-9-6H8z" fill="#fff"/><path d="M38 16l6-3M38 24h7M38 32l6 3" stroke="#fff" stroke-width="2.6" stroke-linecap="round"/>',
'wheel':'<circle cx="24" cy="24" r="15" fill="none" stroke="#fff" stroke-width="3.6"/><circle cx="24" cy="24" r="4" fill="#fff"/><path d="M10 22h10M28 22h10M24 28v10" stroke="#fff" stroke-width="3.6"/>',
'knife':'<path d="M9 39 31 17l10-10-2 12-22 22z" fill="#fff"/><path d="M6 42l7-7 4 4-7 7z" fill="#8b9096"/>',
'scope':'<circle cx="24" cy="24" r="12" fill="none" stroke="#fff" stroke-width="3"/><path d="M24 7v9M24 32v9M7 24h9M32 24h9" stroke="#fff" stroke-width="2.6" stroke-linecap="round"/>',
'gear':'<path d="M38.8 26a15 15 0 0 0 0-4l4.2-3.2-4-7-5 2a15 15 0 0 0-3.4-2L29.9 6.6h-8l-.8 5.2a15 15 0 0 0-3.4 2l-5-2-4 7 4.2 3.2a15 15 0 0 0 0 4l-4.2 3.2 4 7 5-2a15 15 0 0 0 3.4 2l.8 5.2h8l.8-5.2a15 15 0 0 0 3.4-2l5 2 4-7zM25.9 31a7 7 0 1 1 0-14 7 7 0 0 1 0 14z" fill="#fff" transform="translate(-2 0)"/>',
'spk':'<path d="M7 18h8l11-8v28l-11-8H7z" fill="#fff"/><path class="w" d="M32 17a10 10 0 0 1 0 14M36 12a16 16 0 0 1 0 24" fill="none" stroke="#fff" stroke-width="3" stroke-linecap="round"/><path class="mute" d="M33 18l11 12M44 18 33 30" stroke="#fff" stroke-width="3" stroke-linecap="round"/>',
'mic':'<rect x="18" y="5" width="12" height="23" rx="6" fill="#fff"/><path d="M12 22a12 12 0 0 0 24 0M24 34v7M17 42h14" fill="none" stroke="#fff" stroke-width="3" stroke-linecap="round"/><path d="M8 8l32 32" stroke="#e5483b" stroke-width="3.6" stroke-linecap="round"/>',
'rifle':'<path d="M2 20h30l2-3h10v3h4v4H36l-3 3h-6l-2 8h-6l1-8h-4l-3 5h-5l2-5H2z" fill="#fff"/>',
}
svg=lambda k,cls='':f'<svg class="ic {cls}" viewBox="0 0 48 48" aria-hidden="true">{IC[k]}</svg>'
def B(id,icon,label,css,sz,extra='',txt=''):
    return f'  <button class="tb tc p {extra}" id="{id}" aria-label="{label}" style="--sz:{sz}px;{css}">{svg(icon, "flip" if id=="bLeanL" else "")}{txt}</button>\n'
R=lambda r,b:f'right:calc({r}px + env(safe-area-inset-right));bottom:calc({b}px + env(safe-area-inset-bottom))'
L=lambda l,b:f'left:calc({l}px + env(safe-area-inset-left));bottom:calc({b}px + env(safe-area-inset-bottom))'
btns=(B('bFire','fire','Ateş',R(31,92),86,'fire big')+B('bAim','aim','Nişan al',R(184,210),80)+B('bLeanL','lean','Sola eğil',R(253,149),52)+B('bLeanR','lean','Sağa eğil',R(143,149),52)
 +B('bScope','scope','Dürbün',R(82,198),44,'',f'<span class="tl" id="bScopeT">KN</span>')+B('bJump','jump','Zıpla',R(13,184),52)+B('bCrouch','crouch','Eğil',R(113,21),62)+B('bProne','prone','Yat',R(33,14),52)
 +B('bReload','reload','Şarjör değiştir',R(189,20),50)+B('bKnife','knife','Bıçak',R(190,96),44)+B('bNade','nade','El bombası',R(260,94),48)+B('bCam','eye','Kamera (1./3. şahıs)',R(318,299),42)+B('bLight','light','Fener',R(318,249),42)
 +B('bFire2','fire','Sol ateş',L(169,226),92,'fire')+B('bAuto','sprint','Otomatik koşu',L(105,183),50,'',f'<span class="tl">Koş</span>')+B('bBag','bag','Çanta',L(12,8),44))
hud=f'''<div id="hud" class="scr">
  <div class="look tc p" id="look"></div>
  <div id="scope"><div class="glass"></div><div class="ret"></div><div class="rd"></div><div class="lbl" id="scopeLbl"></div></div>
  <div class="team"><div class="trow"><i class="tn">1</i><b id="tName">Asker</b><span id="tState">Hayatta</span><div class="thb"><i id="tHp"></i></div></div><div class="trow"><i class="tn dogn">K</i><b>Köpek</b><span id="tDog">yanında</span></div><small id="tGear"></small></div>
  <div class="compass" id="compass">K</div>
  <div class="mmInfo"><span id="alive">Kalan: 0</span> · <span id="kills">Etkisiz: 0</span> · <span id="clock">17:30</span></div>
  <canvas class="mm p" id="mm" width="300" height="300"></canvas>
  <div class="topIc"><button class="ib p" id="pauseBtn" aria-label="Ayarlar">{svg('gear')}</button><button class="ib p" id="bSpk" aria-label="Hoparlör">{svg('spk')}</button><button class="ib p" id="bMic" aria-label="Mikrofon">{svg('mic')}</button></div>
  <div class="feed" id="feed"></div>
  <div class="vig" id="vig"></div>
  <div class="dmgDir" id="dmgDir"><i id="dmgI"></i></div>
  <div class="xh" id="xh"><i></i><i></i><i></i><i></i><i></i></div><div class="hit" id="hit"></div>
  <div class="msg" id="msg"></div>
  <div class="warn" id="warn">FÜZE SALDIRISI! KIRMIZI ALANDAN ÇIK</div>
  <div class="pick" id="pick"></div>
  <div class="bottom">
    <div class="slots">
      <div class="qs p" id="sNade">{svg('nade')}<small id="aNade">2</small></div>
      <div class="qs p" id="sMed">{svg('med')}<small id="aMed">2</small></div>
      <div class="ws p sel" id="s1"><div class="fm">Oto <span>&#x21E2;</span></div><div class="wp">{svg('rifle','wr')}<b>M416</b><small id="a1">30 / 150</small></div></div>
      <div class="ws p" id="s2"><div class="fm">Oto <span>&#x21E2;</span></div><div class="wp">{svg('rifle','wr')}<b>AKM</b><small id="a2">30 / 90</small></div></div>
    </div>
    <div class="arb"><i id="arm" style="width:0"></i></div>
    <div class="hpb"><i id="hp" style="width:100%"></i></div>
  </div>
  <div class="joy tc p" id="joy"><svg class="jarr" viewBox="0 0 100 100" aria-hidden="true"><path d="M44 12l6-6 6 6M44 88l6 6 6-6M12 44l-6 6 6 6M88 44l6 6-6 6" fill="none" stroke="rgba(255,255,255,.55)" stroke-width="2.5"/><circle cx="50" cy="50" r="30" fill="none" stroke="rgba(255,255,255,.12)" stroke-width="1.5"/></svg><i id="joyK"></i></div>
{btns}  <button class="tr tc p ctxoff" id="bUse" style="right:calc(364px + env(safe-area-inset-right));bottom:calc(254px + env(safe-area-inset-bottom))">{svg('wheel')}<span id="bUseT">BİN</span></button>
  <button class="tr tc p" id="bChute" style="left:50%;bottom:calc(120px + env(safe-area-inset-bottom));transform:translateX(-50%);display:none">PARAŞÜT AÇ</button>
</div>
'''
a=s.index('<div id="hud" class="scr">'); b=s.index('<div id="hudEd">')
s=s[:a]+hud+'\n'+s[b:]
# eski CSS'leri değiştir
import re
def cssrep(sel_start, new):
    global s
    i=s.index(sel_start); j=s.index('\n',i); s=s[:i]+new+s[j:]
cssrep('.team{position:absolute;','''.team{position:absolute;left:calc(10px + env(safe-area-inset-left));top:calc(10px + env(safe-area-inset-top));width:186px;font-size:12px;display:flex;flex-direction:column;gap:3px}
.trow{position:relative;display:flex;align-items:center;gap:6px;height:22px;background:rgba(40,43,48,.72);padding-right:6px;overflow:hidden}
.trow b{font:600 13px Barlow;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;flex:1;position:relative}.trow span{font-size:11px;opacity:.75;position:relative}
.tn{width:18px;height:22px;display:grid;place-items:center;background:#e0b12a;color:#111;font:700 13px Oswald;font-style:normal;flex:none;position:relative}.tn.dogn{background:#4a8fd8;color:#fff}
.thb{position:absolute;left:18px;right:0;bottom:0;height:3px;background:rgba(0,0,0,.4)}.thb i{display:block;height:100%;background:#7ee07e}
.team small{opacity:.8;text-shadow:0 1px 2px #000}''')
rep('.team .hb{height:5px;background:#333;border-radius:3px;overflow:hidden;margin-top:3px}.team .hb i{display:block;height:100%;background:#7ee07e}\n','')
cssrep('.mmInfo{position:absolute;','.mmInfo{position:absolute;left:50%;top:calc(40px + env(safe-area-inset-top));transform:translateX(-50%);font:600 13px Oswald;text-shadow:0 1px 3px #000;white-space:nowrap;opacity:.9}')
rep('.mmInfo span{display:block}\n','')
cssrep('.setBtn{position:absolute;','''.topIc{position:absolute;right:calc(170px + env(safe-area-inset-right));top:calc(8px + env(safe-area-inset-top));display:flex;flex-direction:column;gap:6px}
.ib{width:38px;height:38px;min-height:0;padding:7px;border:0;background:rgba(20,22,26,.35);border-radius:50%}.ib svg{width:100%;height:100%}
#bSpk .mute{display:none}#bSpk.off .mute{display:inline}#bSpk.off .w{display:none}''')
cssrep('.slots{display:flex;gap:6px}','.slots{display:flex;gap:5px;align-items:flex-end}')
cssrep('.slot{background:','''.qs{position:relative;width:40px;height:44px;background:rgba(20,22,26,.6);display:grid;place-items:center;padding:5px}.qs svg{width:26px;height:26px}.qs small{position:absolute;right:3px;bottom:1px;font:700 11px Oswald}
.ws{flex:1;min-width:120px;display:flex;flex-direction:column;align-items:flex-start}
.ws .fm{font:700 13px Oswald;padding:1px 18px 1px 10px;background:rgba(20,22,26,.6);clip-path:polygon(0 0,82% 0,100% 100%,0 100%);opacity:.75}
.ws .wp{width:100%;height:42px;background:rgba(20,22,26,.6);display:grid;grid-template-columns:44px 1fr;grid-template-rows:1fr 1fr;align-items:center;column-gap:6px;padding:2px 8px;border-bottom:3px solid transparent}
.ws .wr{grid-row:1/3;width:44px;height:30px;opacity:.85}.ws b{font:700 14px Oswald;line-height:1}.ws small{font:600 12px Oswald;opacity:.85;line-height:1}
.ws.sel .wp{border-bottom-color:#f0a020;background:rgba(30,32,36,.75)}.ws.sel .fm{opacity:1}''')
rep('.slot.sel{border-color:var(--gold);color:var(--gold2)}\n','')
rep('.slot small{display:block;font:500 12px Barlow;opacity:.85}\n','')
cssrep('.bottom{position:absolute;','.bottom{position:absolute;left:50%;bottom:calc(6px + env(safe-area-inset-bottom));transform:translateX(-50%);display:flex;flex-direction:column;align-items:stretch;gap:4px;width:min(360px,44vw)}')
cssrep('.joy{position:absolute;','.joy{position:absolute;left:calc(60px + env(safe-area-inset-left));bottom:calc(36px + env(safe-area-inset-bottom));width:calc(140px*var(--js,1));height:calc(140px*var(--js,1));opacity:var(--ba,.85);border-radius:50%;background:radial-gradient(circle,rgba(30,32,36,.25),rgba(30,32,36,.5));border:2px solid rgba(255,255,255,.16)}\n.jarr{position:absolute;inset:0;width:100%;height:100%}')
cssrep('.joy i{','.joy i{position:absolute;left:calc(50% - 25px);top:calc(50% - 25px);width:50px;height:50px;border-radius:50%;background:radial-gradient(circle at 40% 35%,rgba(120,124,130,.75),rgba(50,53,58,.8));border:1px solid rgba(255,255,255,.25)}')
cssrep('.tb{position:absolute;','''.tb{position:absolute;width:calc(var(--sz,58px)*var(--bs,1));height:calc(var(--sz,58px)*var(--bs,1));opacity:var(--ba,.85);border-radius:50%;background:radial-gradient(circle at 50% 40%,rgba(52,56,62,.62),rgba(18,20,24,.62));border:1.5px solid rgba(255,255,255,.16);color:#fff;display:grid;place-items:center;padding:0;min-height:0}
.tb .ic{width:56%;height:56%;pointer-events:none}.tb .ic.flip{transform:scaleX(-1)}
.tb .tl{position:absolute;left:50%;top:100%;transform:translateX(-50%);font:600 12px Oswald;text-shadow:0 1px 3px #000;white-space:nowrap;margin-top:2px}
.tb.fire{border:2px solid rgba(255,255,255,.4);background:radial-gradient(circle at 50% 40%,rgba(70,74,80,.6),rgba(22,24,28,.62))}.tb.fire .ic{width:62%;height:62%}
.tr{position:absolute;height:44px;min-height:0;padding:0 16px 0 10px;display:flex;align-items:center;gap:8px;border:2px solid #e8b23a;border-radius:2px;background:rgba(14,15,17,.55);font:700 17px Oswald;color:#fff;opacity:var(--ba,.9)}
.tr .ic{width:26px;height:26px}
.tr.ctxoff{display:none!important}body.editing .tr.ctxoff{display:flex!important}''')
rep('.tb.big{width:calc(84px*var(--bs,1));height:calc(84px*var(--bs,1));font-size:16px;background:rgba(200,50,40,.45);border-color:rgba(255,170,160,.6)}\n','')
cssrep('.tb.on{','.tb.on{border:3px solid #f0b429;box-shadow:0 0 12px rgba(240,180,41,.45)}')
rep('.compass{position:absolute;left:50%;top:calc(8px + env(safe-area-inset-top));','.compass{position:absolute;left:50%;top:calc(6px + env(safe-area-inset-top));')
rep('.mmInfo{top:calc(132px + env(safe-area-inset-top));width:118px}.setBtn{right:calc(136px + env(safe-area-inset-right))}','.topIc{right:calc(136px + env(safe-area-inset-right))}')
rep('#scope.s-kirmizi .rd,#scope.s-kirmizi .ring{display:block}','#scope.s-kirmizi .rd{display:block}')
rep('#scope.s-demir .iron{display:block}\n','')
rep("body.editing #bChute{display:none!important}","body.editing #bChute{display:none!important}\n.tb.dim{filter:brightness(.55)}")
open(p,'w',encoding='utf-8').write(s); print('html ok')

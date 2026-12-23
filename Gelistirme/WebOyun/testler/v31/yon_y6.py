import sys,re; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'yonetim.js') as g:
    g.r("k._yon = id; ciz(k, id); };","k._yon = id; const kapali = () => { ACIK = ''; k.classList.remove('yonP'); k.innerHTML = '<button class=\"yonAc\">YÖNETİM</button>'; k.firstChild.onclick = () => { ACIK = id; ciz(k, id, kapali); }; }; ACIK === id ? ciz(k, id, kapali) : kapali(); };")
    g.r("  const profil = e => {","  let ACIK = ''; // profilde açık duran bölüm: sayfa yeniden çizilince açık kalır\n  const profil = e => {")
    g.r("async function ciz(kap, id) {","async function ciz(kap, id, kapat) {")
    g.r("""if (!kap.isConnected && !kap.parentNode) return;""","""if (!kap.isConnected) return;""")
    g.r("""'çevrim dışı'}</span></div>""","""'çevrim dışı'}</span>${kapat ? '<button class="yonX" aria-label="Yönetim bölümünü kapat">✕</button>' : ''}</div>""")
    g.r("    function bagla() { ","    function bagla() { const x = q('.yonX'); if (x) x.onclick = kapat; ")
c=open(W+'stil31yonetim.css',encoding='utf-8').read(); bas,gov=c.split('\n',1)
def on(m): return ','.join('#sayfa '+s.strip() for s in m.group(1).split(','))+'{'
gov=re.sub(r'([^{}\n]+)\{',on,gov)
gov=gov.replace('.yonU{display:flex;','.yonU{position:relative;padding-right:46px;display:flex;').replace('flex:3 1 190px','flex:3 1 170px').replace('button{flex:1 1 88px;','button{flex:1 1 84px;')
gov+='''#sayfa .yonYer:not(.yonP){pointer-events:none}#sayfa .yonAc{pointer-events:auto;min-height:44px;padding:0 18px;margin:0;border:1px solid #e2574c;border-radius:6px;background:rgba(10,13,16,.78);color:#ffc2bb;font:700 14px "Barlow Condensed",Oswald,Arial,sans-serif;letter-spacing:.04em}
#sayfa.sf-prof .yonYer.yonP{display:block;box-sizing:border-box;bottom:8px;overflow-y:auto;overscroll-behavior:contain;-webkit-overflow-scrolling:touch;background:rgba(10,13,16,.93)}#sayfa.sf-prof .yonP>*+*{margin-top:10px}#sayfa.sf-prof .yonI{max-height:none}
#sayfa .yonX{position:absolute;right:-4px;top:-6px;width:44px;height:44px;min-height:44px;margin:0;padding:0;border:0;background:none;color:#fff;font-size:18px}
'''
open(W+'stil31yonetim.css','w',encoding='utf-8').write(bas+'\n'+gov)

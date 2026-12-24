# gerçek sunuculu test için güncel site → v26/w_bil (ağır dosyalar w_v49b'den bağ)
import re,os,glob,shutil
S='/tmp/claude-0/s/063057783081/scratchpad/'; K=S+'web/site/'; V=S+'web/vps/'; B=S+'v26/w_v49b/'; W=S+'v26/w_bil/'
os.makedirs(W,exist_ok=True)
os.path.lexists(W+'harita') and os.path.islink(W+'harita') and os.unlink(W+'harita'); os.symlink(K+'harita',W+'harita')
for d in ('mj','s','img','harita','lib','lod.bin','paket.json','paketler.json','agir.json','manifest.json'):
    if not os.path.lexists(W+d): os.symlink(os.path.realpath(B+d),W+d)
def yaz(f,s): open(W+f,'w').write(s)
yol=lambda s:re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three\2""",lambda m:m[1]+m[2]+'./lib/three.module.js'+m[2],re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three/addons/""",lambda m:m[1]+m[2]+'./lib/x/',s))
for p in glob.glob(K+'*.js')+glob.glob(K+'*.css'): yaz(os.path.basename(p),yol(open(p).read()) if p.endswith('.js') else open(p).read())
shutil.copy(B+'boyut.js',W); shutil.copy(B+'config.js',W)
for f in ('net-vps.js','ws-isci.js','kapi.js','kapi.css'): yaz(f,open(V+f).read())
s=re.sub(r'<script type="importmap">.*?</script>','<script src="config.js"></script>\n<script src="net-vps.js"></script>',open(K+'index.html').read(),count=1,flags=re.S); k=open(V+'kapi.html').read()
for a,b in (('<script type="module" src="game.js"></script>','<script type="module" src="kapi.js"></script>'),('<link rel="stylesheet" href="stil19.css">','<link rel="stylesheet" href="stil19.css">\n<link rel="stylesheet" href="kapi.css">'),('<div id="lobiArka"></div>',k+'<div id="lobiArka"></div>')):
    assert s.count(a)==1,a; s=s.replace(a,b)
yaz('index.html',s); print('hazır')

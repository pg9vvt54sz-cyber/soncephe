# Kaynak modülleri web/ klasörüne taşır ('three' adı dosya yoluna çevrilir). Kullanım: python3 esitle80.py game.js salin.js …
import re,sys,os
S=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..')); W=os.path.abspath(S+'/../../web')
for f in sys.argv[1:]:
    s=open(S+'/'+f).read(); s=re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three/addons/""",lambda m:m[1]+m[2]+'./lib/x/',s); s=re.sub(r"""((?:from|import)\s*\(?\s*)(['"])three\2""",lambda m:m[1]+m[2]+'./lib/three.module.js'+m[2],s); open(W+'/'+f,'w').write(s)

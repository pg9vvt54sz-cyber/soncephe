# harita/d dokularının hangi Poly Haven kaynağından geldiğini içerik benzerliğiyle bulur
from PIL import Image; import numpy as np,glob,os
S='/tmp/claude-0/s/063057783081/scratchpad/'
def v(p): return np.asarray(Image.open(p).convert('RGB').resize((48,48),Image.BOX),float)
K={os.path.basename(p)[:-6]:v(p) for p in glob.glob(S+'v42/model/doku/*_d.jpg')}
for p in sorted(glob.glob(S+'web/site/harita/d/*_d.jpg')):
    a=v(p); a=a-a.mean((0,1)); r=sorted(((np.corrcoef(a.ravel(),(b-b.mean((0,1))).ravel())[0,1]),k) for k,b in K.items())[::-1][:2]; print(os.path.basename(p)[:-6],[(k,round(float(c),2)) for c,k in r])

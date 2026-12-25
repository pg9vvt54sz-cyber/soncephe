# iki.py <dosya> <yama.py>: kendi dosyamı hem P/ hem W'de aynı yamayla değiştirir. yama: L=[(eski,yeni),...]
import sys,runpy
f=sys.argv[1]; L=runpy.run_path(sys.argv[2])['L']
for d in ('/tmp/claude-0/s/063057783081/scratchpad/v56/P/','/tmp/claude-0/s/063057783081/scratchpad/web/site/'):
    s=open(d+f).read()
    for a,b in L: assert s.count(a)==1,(d,s.count(a),a[:80]); s=s.replace(a,b)
    open(d+f,'w').write(s)

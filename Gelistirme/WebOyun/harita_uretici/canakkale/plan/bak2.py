import json, sys
from PIL import Image, ImageDraw, ImageFont
import subprocess
subprocess.run(['python3','bak1.py','tmp/h.f32','tmp/a1.jpg'],check=True)
im=Image.open('tmp/a1.jpg').resize((2000,2000)); d=ImageDraw.Draw(im); P=json.load(open('tmp/p.json')); K=.25
q=lambda p:((p[0]+4000)*K,(p[1]+4000)*K)
for L in P['YOL']: d.line([q(p) for p in L],fill=(236,214,170),width=3)
for h in P['SIP']: d.line([q(p) for p in h['P']],fill=[(60,30,14),(110,60,30),(200,60,40),(20,20,20)][h['t']],width=2)
f=ImageFont.load_default(18)
for y in P['YER']: d.text(q((y[1],y[2])),y[0],fill=(255,255,255),font=f,anchor='mm',stroke_width=2,stroke_fill=(40,20,10))
im.save(sys.argv[1],quality=88)

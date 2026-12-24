import sys
from PIL import Image, ImageDraw
D='/tmp/claude-0/s/063057783081/scratchpad/v53/g/'; F=sys.argv[2:]; w,h=896,414; k=Image.new('RGB',(w*2+4,(len(F)+1)//2*(h+4)))
for i,a in enumerate(F): q=Image.open(D+a+'.png').convert('RGB').resize((w,h)); ImageDraw.Draw(q).text((400,30),a,fill='yellow'); k.paste(q,(i%2*(w+4),i//2*(h+4)))
k.save(D+sys.argv[1]+'.jpg',quality=88)

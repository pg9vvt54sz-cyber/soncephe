# ref görselleriyle yan yana: python3 R_yan.py çıktı ref=resim …
import sys; from PIL import Image
S='/tmp/claude-0/s/063057783081/scratchpad/v53/'; L=[a.split('=') for a in sys.argv[2:]]; c=Image.new('RGB',(1600,450*len(L)))
for i,(r,g) in enumerate(L):
    a=Image.open(S+'ref/'+r+'.png').convert('RGB'); c.paste(a.resize((800,450)),(0,i*450)); c.paste(Image.open(S+'g/'+g+'.png').convert('RGB').resize((800,450)),(800,i*450))
c.save(S+'g/'+sys.argv[1]+'.jpg',quality=88)

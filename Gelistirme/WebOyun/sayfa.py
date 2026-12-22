import sys
from PIL import Image
out=sys.argv[1]; fs=sys.argv[2:]
W,H=640,320; cols=2; rows=(len(fs)+1)//2
im=Image.new('RGB',(W*cols,H*rows))
for i,f in enumerate(fs):
    a=Image.open(f).convert('RGB').resize((W,H)); im.paste(a,((i%cols)*W,(i//cols)*H))
im.save(out,quality=88)

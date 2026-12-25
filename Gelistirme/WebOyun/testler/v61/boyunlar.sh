S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v61/t; for k in ${@:-Can Ali Askim Ahu Aysun Kumru}; do echo $k; done | xargs -P 3 -I{} bash -c "timeout 55 node boyun119.cjs {} $S/v61/g/b_{}.jpg" 2>&1 | cut -c1-300
cd $S/v61/g; $S/tut/bin/python -c "
from PIL import Image
for n,L in (('b1',['Can','Ali','Askim']),('b2',['Ahu','Aysun','Kumru'])):
    k=Image.new('RGB',(1200,1440))
    for i,a in enumerate(L): k.paste(Image.open(f'b_{a}.jpg'),(0,480*i))
    k.save(n+'.jpg',quality=88)"

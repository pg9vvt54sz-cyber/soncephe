import sys,glob
from PIL import Image
ek=sys.argv[1]; A=sorted({f.split('_')[-2] if False else f[len(f'v38/g/ar_{ek}_'):-6] for f in glob.glob(f'v38/g/ar_{ek}_*.png')})
m=Image.new('RGB',(448*4,207*((len(A)+1)//2)))
for i,k in enumerate(A):
  for f in (0,1): m.paste(Image.open(f'v38/g/ar_{ek}_{k}_{f}.png').convert('RGB').resize((448,207)),((i%2)*896+f*448,(i//2)*207))
m.save(f'v38/g/ar_{ek}.jpg',quality=85); print(A)

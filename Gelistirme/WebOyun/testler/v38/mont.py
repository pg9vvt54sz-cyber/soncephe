from PIL import Image
L='M416 AKM M16 KSR29 R870 M60 M1911 VZ61'.split()
m=Image.new('RGB',(448*4,414*4))
for i,g in enumerate(L):
  for j,k in enumerate('kn'):
    im=Image.open(f'v38/g/nis_{g}_{k}.png').convert('RGB').crop((224,0,672,414)); m.paste(im,((i%2)*2*448+j*448,(i//2)*414))
m.save('v38/g/nis.jpg',quality=88)

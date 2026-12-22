import sys; from PIL import Image
o,n,k,*L=sys.argv[1:]; n=int(n); k=float(k); I=[]
for f in L:
    m=Image.open(f).convert('RGB'); w,h=m.size; a=int(h*k/2); I.append(m.crop((w//2-a,h//2-a,w//2+a,h//2+a)).resize((480,480),Image.LANCZOS))
R=-(-len(I)//n); M=Image.new('RGB',(480*n,480*R))
for i,m in enumerate(I): M.paste(m,(i%n*480,i//n*480))
M.save(o)

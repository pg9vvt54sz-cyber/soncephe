import sys; from PIL import Image
o,n,*L=sys.argv[1:]; n=int(n); I=[Image.open(f).convert('RGB') for f in L]; w,h=I[0].size; k=min(1,1000/w) if n<=2 else min(1,480/w); w,h=int(w*k),int(h*k); R=-(-len(I)//n); M=Image.new('RGB',(w*n,h*R))
for i,m in enumerate(I): M.paste(m.resize((w,h)),(i%n*w,i//n*h))
M.save(o)

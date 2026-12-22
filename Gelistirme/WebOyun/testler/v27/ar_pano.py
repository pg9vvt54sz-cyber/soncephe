import sys; from PIL import Image,ImageDraw
o,n,*L=sys.argv[1:]; n=int(n); I=[Image.open(f).convert('RGB') for f in L]; w,h=I[0].size; k=float(1000/w) if n==2 else 1
w2,h2=(1000*2//n)//1,int(h*(2000//n)/w); w2=2000//n; P=Image.new('RGB',(w2*n,h2*((len(L)+n-1)//n)))
for i,m in enumerate(I): P.paste(m.resize((w2,h2)),(i%n*w2,i//n*h2))
P.save(o,quality=88)

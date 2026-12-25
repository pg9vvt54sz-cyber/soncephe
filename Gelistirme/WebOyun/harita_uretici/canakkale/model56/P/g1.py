s=open('webp.py').read(); i=s.index("b=np.clip("); j=s.index("a=Image.fromarray((")
s=s[:i]+'''Y=np.arange(1453,dtype=np.float32)[:,None]/1453*1190-150 # tasarım satırı
r=lambda a,b: np.clip((Y-a)/(b-a),0,1)
b=np.clip((x[...,2]-x[...,0]-.10)*3.5,0,1)*(1-r(455,470)) # yalnız dışarının mavisi
den=(b*r(254,262))[...,None]; gok=(b*(1-r(254,262)))[...,None]; ic=(r(462,480)*np.ones_like(b))[...,None]
x=np.clip((x-.012)*1.06,0,1)**.95
x=x*(1-den*np.array([.45,.27,.10],np.float32)) # deniz daha koyu ve mavi
x=x*(1-gok*np.array([.30,.08,-.04],np.float32))
g=x.mean(2,keepdims=True); x=g+(x-g)*(1.22-.22*ic); x=np.clip(x,0,1); x=x+(.20+.16*ic)*x*(1-x)*(2*x-1)
'''+s[j:]
open('webp.py','w').write(s)

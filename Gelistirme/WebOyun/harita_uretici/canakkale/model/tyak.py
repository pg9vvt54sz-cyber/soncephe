from tbak2 import *
L=liste(0); a=ciz(L,(.8,1.6,3.6),(.2,1.15,1.6),900,560,22,gunes=(-.5,.6,.62)); TD2=dict(renk=TD['renk']); L2=[(q[0],q[1],q[2],q[3],dict(renk=q[4]['renk'])) for q in L]; b=ciz(L2,(.8,1.6,3.6),(.2,1.15,1.6),900,560,22,gunes=(-.5,.6,.62)); im=Image.new('RGB',(1800,560)); im.paste(a,(0,0)); im.paste(b,(900,0)); im.save(KOK+'/../g/O_t.jpg',quality=92)

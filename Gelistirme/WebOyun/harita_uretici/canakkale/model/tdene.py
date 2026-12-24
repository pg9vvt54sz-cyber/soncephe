from tankag import *
print('çevre',CEVRE,'adım',HAT,'bakla üçgen',bakla().ucgen)
for d in range(3):
    T=tank(d); n=0
    for k,g in T.items():
        c=dict(yan=2,on=2,arka=2,yolteker=14).get(k,1); q=g.ucgen+len(g.per)*5; n+=q*c; print(d,k,g.ucgen,'perçin',len(g.per),'x',c)
    print('TOPLAM',n,'+palet',2*BAKLA*bakla().ucgen if d==0 else 0)

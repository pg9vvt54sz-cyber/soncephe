# Silah tarifleri (silah uzayı, cm: +Z namlu, +Y yukarı, +X karakterin solu). (z,y) yan görünüşten okunur.
S=.82/.92
TARIF={
 'AKM':dict(tur='taarruz',ad='AKM',r=((-14.5,16.0),(-19,6.8)),tetik=(-11.3,14.9),l=('alt',12.5,17.6),dip=(-43.5,14),gez=25.4,muz=(44,20),sar=[(-7,16.6),(1.2,17.0),(3.4,11),(9,5.6),(4.7,-1),(-.6,3.2),(-4.8,9.5)]),
 'M416':dict(tur='taarruz',ad='M416',r=((-12*S,20.5*S),(-16*S,7*S)),tetik=(-6.3*S,19*S),l=('dikey',(21.5*S,21.5*S),(21.5*S,10.5*S)),dip=(-45.5*S,22*S),gez=36.9*S,muz=(46*S,27.5*S),sar=[(-1.6*S,16.2*S),(8.6*S,18.4*S),(8.6*S,12*S),(11.8*S,3*S),(4*S,-1),(.6*S,6*S)]),
 'M16':dict(tur='taarruz',ad='M16',r=((-11.3,3.6),(-15,-6.2)),tetik=(-7.5,2.7),l=('dikey',(19.8,5.2),(20.6,-1.8)),dip=(-41.5,2.5),gez=17.8,muz=(56,8),sar=[(-1.6,4.8),(6.8,4.8),(9.4,-1),(15.6,-8.3),(10.8,-14.6),(4.4,-9),(.4,-1.5)],sarF=(-.9,0,.44)),
 'KSR29':dict(tur='keskin',ad='KSR-29',r=((-20.2,-.3),(-24,-8.4)),tetik=(-17.2,-1.1),l=('alt',4.5,-.6),dip=(-56.5,0),gez=15,muz=(57.5,5.5),sar='parca'),
 'R870':dict(tur='pompali',ad='Remington 870',r=((-25.5,6.2),(-30.5,-.5)),tetik=(-20.8,2.6),l=('alt',5.0,2.6),dip=(-56.3,-1.5),gez=10.4,muz=(56.5,8),sar=None,kovan=(-9,3.6)),
 'M60':dict(tur='agir',ad='M60',r=((-20.3,20.2),(-22.6,11.6)),tetik=(-16.4,20.0),l=('alt',0.0,20.8),dip=(-55,26),gez=33.2,muz=(55.6,27.5),sar='parca'),
 'M1911':dict(tur='tabanca',ad='M1911',r=((-7.2,9.8),(-9.3,2.2)),tetik=(-.9,10.3),l=('tabanca',),dip=None,gez=15.6,muz=(12,14),sar='parca'),
 'VZ61':dict(tur='hafif',ad='Skorpion vz. 61',r=((-11.0,.6),(-12.2,-7.8)),tetik=(-6.2,.2),l=('dikey',(-.2,1.0),(1.6,-6.5)),dip=None,gez=9.6,muz=(15,5.9),sar='parca'),
 'Bicak':dict(tur='bicak',ad='Bıçak',r=((4.6,1.2),(-5.4,2.2)),on=(0,-1,0),tetik=None,l=None,dip=None,gez=0,muz=(22.5,-2),sar=None),
 'ElBombasi':dict(tur='bomba',ad='El bombası',r=((0,3.0),(0,-4.5)),tetik=None,l=None,dip=None,gez=0,muz=(0,5),sar=None),
}
KAR=['Erkek','Askim','Tererist']

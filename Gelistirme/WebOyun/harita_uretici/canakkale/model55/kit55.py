import json
def r(k): return [round(v,3) for v in k]
K={}
yat=[r([sx*2-.98 if sx>0 else -2.98, sx*2+.98 if sx>0 else -1.02,0,.55,z-.42,z+.42]) for z in (-3.0,-.4,2.2) for sx in (-1,1)]
duv=lambda X,Z,h,kap:[[-X-.08,-X+.04,0,h,-Z,Z],[X-.04,X+.08,0,h,-Z,Z],[-X,X,0,h,-Z-.08,-Z+.04],[-X,-kap,0,h,Z-.04,Z+.08],[kap,X,0,h,Z-.04,Z+.08]]
cati=lambda X,Z,h,t,n=3:[[sg*0-(X+.15)*(1-i/n),(X+.15)*(1-i/n),h+(t-h)*i/n,h+(t-h)*(i+1)/n,-Z-.1,Z+.1] for sg in (1,) for i in range(n)]
K['Cadir_Revir']=dict(dis=[6,9],kapi=1.6,sacak=1.75,tepe=3.3,kutular=[r(k) for k in duv(3,4.5,1.75,.8)],
 cati=[r(k) for k in cati(3,4.5,1.95,3.35)],
 esya=yat+[r(k) for k in ([-.55,.55,0,1.7,-4.4,-4.05],[-2.95,-2.5,0,.7,-1.95,-1.5],[2.5,2.95,0,.7,-1.95,-1.5],[-.06,.06,0,3.2,4.34,4.46],[1.0,1.9,0,.75,3.55,4.1])],
 yatak=[dict(x=sx*2.0,y=.55,z=z,bas=[sx,0,0]) for z in (-3.0,-.4,2.2) for sx in (-1,1)],
 doktor=dict(bekle=[0,0,-3.8],yan=[[sx*1.0,0,z] for z in (-3.0,-.4,2.2) for sx in (-1,1)]))
K['Cadir_Revir']['esya'][-2]=r([-.06,.06,0,3.2,-.1,.02])  # orta direk (z=-.04) – yatak yanları açık
K['Cadir_Komuta']=dict(dis=[5,6],kapi=1.6,sacak=1.7,tepe=3.0,kutular=[r(k) for k in duv(2.5,3.0,1.7,.8)],cati=[r(k) for k in cati(2.5,3.0,1.9,3.05)],
 esya=[r(k) for k in ([-1.0,1.0,0,.78,-.95,.15],[-.25,.25,0,.95,-1.75,-1.3],[-1.65,-1.2,0,.95,-.65,-.15],[1.2,1.65,0,.95,-.65,-.15],[-2.35,-1.65,0,1.35,-2.8,-2.1],[1.35,2.3,0,.5,-2.8,-2.2],[-2.4,-1.95,0,.9,.9,1.9])])
K['BayrakDirek']=dict(boy=7,kutular=[[-.07,.07,0,7,-.07,.07],[-.35,.35,0,.18,-.35,.35]])
K['Merdiven_Siper']=dict(boy=2.6,en=.52,kutular=[[-.28,.28,0,2.6,-.06,.06]],**{'not':'dik durur, kök alt ortada; +z tırmanan kişi yanı; duvara dayamak için x ekseninde yatırılır'})
json.dump(dict(surum=1,birim='m; y yukarı; kapı +z; kök yerde ortada',kutu_bicimi='[x0,x1,y0,y1,z0,z1]',**{'not':'kutular = bez duvarlar (mermi+yürüme), cati = basamaklı çatı, esya = yatak/masa gibi iç eşya'},dosya='Cadir55.glb',model=K),open('/tmp/claude-0/s/063057783081/scratchpad/v55/C/kit55.json','w'),ensure_ascii=False,indent=1)

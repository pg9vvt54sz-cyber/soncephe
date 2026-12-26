# Dokunmatik düğme ikonları (özgün, kodla çizilir). python3 ikon.py CIKTI_KLASORU
import sys, os, math
from PIL import Image, ImageDraw
D=sys.argv[1]; N=512; W=(255,255,255,255)
def yeni(): i=Image.new('RGBA',(N,N),(255,255,255,0)); return i,ImageDraw.Draw(i)
def cz(d,*p,w=34):
    d.line(p,fill=W,width=w,joint='curve')
    for x,y in p: d.ellipse((x-w/2,y-w/2,x+w/2,y+w/2),fill=W)
def da(d,x,y,r,dolu=True,w=26): d.ellipse((x-r,y-r,x+r,y+r),fill=W if dolu else None,outline=W,width=w)
def ok(d,x,y,dx,dy,b=70): a=math.atan2(dy,dx); d.polygon([(x+b*math.cos(a+k),y+b*math.sin(a+k)) for k in (0,2.4,-2.4)],fill=W)
def kaydet(ad,f):
    i,d=yeni(); f(d); i.resize((128,128),Image.LANCZOS).save(os.path.join(D,ad+'.png'))
I={}
I['Fire']=lambda d:(d.rounded_rectangle((206,210,306,410),20,fill=W),d.pieslice((206,100,306,320),180,360,fill=W),d.rectangle((196,424,316,450),fill=W))
I['Aim']=lambda d:(da(d,256,256,140,0),da(d,256,256,18),cz(d,(256,60),(256,150),w=26),cz(d,(256,362),(256,452),w=26),cz(d,(60,256),(150,256),w=26),cz(d,(362,256),(452,256),w=26))
I['Scope']=lambda d:(da(d,256,256,180,0,34),cz(d,(100,256),(412,256),w=14),cz(d,(256,100),(256,412),w=14),da(d,256,256,16))
I['Crouch']=lambda d:(da(d,300,120,46),cz(d,(280,190),(230,300),w=54),cz(d,(230,310),(340,320),(320,430)),cz(d,(230,310),(200,400),(130,420)),cz(d,(275,205),(350,260),(400,230),w=28))
I['Prone']=lambda d:(da(d,400,250,44),cz(d,(340,290),(190,320),w=54),cz(d,(190,320),(70,330)),cz(d,(330,290),(390,340),(450,330),w=28),cz(d,(50,390),(460,390),w=16))
I['Jump']=lambda d:(da(d,280,90,44),cz(d,(265,160),(235,270),w=52),cz(d,(235,275),(310,310),(290,390)),cz(d,(235,275),(180,340),(110,330)),cz(d,(260,175),(350,140),w=28),cz(d,(255,180),(170,150),w=28),cz(d,(180,450),(330,450),w=16))
I['Climb']=lambda d:(d.rectangle((300,230,450,450),fill=W),da(d,230,110,42),cz(d,(230,175),(215,290),w=50),cz(d,(230,185),(320,205),w=28),cz(d,(215,295),(275,340),w=32),cz(d,(215,295),(190,430),w=32))
def egil(s):
    def f(d): m=lambda x:x if s>0 else N-x; da(d,m(330),130,44); cz(d,(m(310),190),(m(240),310),w=52); cz(d,(m(240),310),(m(270),440)); cz(d,(m(240),310),(m(190),440)); cz(d,(m(390),250),(m(450),250),w=22); ok(d,m(440),250,s,0,46)
    return f
I['LeanRight']=egil(1); I['LeanLeft']=egil(-1)
I['Reload']=lambda d:(d.arc((106,106,406,406),-60,210,fill=W,width=36),ok(d,340,122,1,.45,80),d.rounded_rectangle((216,190,296,330),14,fill=W))
I['Switch']=lambda d:(cz(d,(100,190),(370,190),w=34),ok(d,390,190,1,0),cz(d,(412,330),(140,330),w=34),ok(d,122,330,-1,0))
I['Holster']=lambda d:(d.polygon([(150,120),(362,120),(330,420),(182,420)],outline=W,width=30),cz(d,(256,60),(256,300),w=30),ok(d,256,320,0,1))
I['PickUp']=lambda d:(cz(d,(256,70),(256,250),w=36),ok(d,256,280,0,1,84),cz(d,(100,330),(100,430),(412,430),(412,330),w=34))
I['Vehicle']=lambda d:(da(d,256,256,170,0,38),da(d,256,256,44),cz(d,(90,256),(210,256),w=30),cz(d,(302,256),(422,256),w=30),cz(d,(256,300),(256,420),w=30))
I['Seat']=lambda d:(cz(d,(170,90),(200,300),(360,300),w=56),cz(d,(360,310),(360,430),w=30),cz(d,(200,310),(200,430),w=30))
def su(yon):
    def f(d):
        for y in (330,410): d.line([(60+i*8,y+18*math.sin(i*.4)) for i in range(50)],fill=W,width=24,joint='curve')
        cz(d,(256,100 if yon>0 else 250),(256,190),w=36); ok(d,256,220 if yon>0 else 120,0,yon,80)
    return f
I['Dive']=su(1); I['Surface']=su(-1)
I['Parachute']=lambda d:(d.pieslice((70,60,442,420),180,360,fill=W),cz(d,(80,240),(256,420),(432,240),w=16),cz(d,(200,240),(256,420),(312,240),w=16),da(d,256,430,34))
I['Eye']=lambda d:(d.chord((60,60,452,420),25,155,outline=W,width=30),d.chord((60,92,452,452),205,335,outline=W,width=30),da(d,256,256,56))
I['Heal']=lambda d:(d.rounded_rectangle((90,150,422,410),40,outline=W,width=32),d.rectangle((226,200,286,360),fill=W),d.rectangle((176,250,336,310),fill=W),cz(d,(200,140),(200,100),(312,100),(312,140),w=26))
I['Grenade']=lambda d:(da(d,240,310,120),d.rectangle((205,140,275,200),fill=W),cz(d,(275,150),(370,170),(390,260),w=26),da(d,330,110,34,0,18))
I['Melee']=lambda d:(d.polygon([(100,412),(330,120),(420,90),(390,190),(150,440)],fill=W),cz(d,(130,330),(200,410),w=34))
I['Revive']=lambda d:(da(d,190,190,90),da(d,322,190,90),d.polygon([(112,235),(400,235),(256,430)],fill=W))
I['Sprint']=lambda d:(da(d,320,90,44),cz(d,(300,160),(230,270),w=52),cz(d,(230,275),(320,320),(290,430)),cz(d,(230,275),(170,350),(80,350)),cz(d,(295,175),(380,240),(430,200),w=28),cz(d,(290,175),(200,170),(160,230),w=28))
I['AutoRun']=lambda d:(cz(d,(130,120),(256,256),(130,392),w=44),cz(d,(270,120),(396,256),(270,392),w=44))
I['Shoulder']=lambda d:(da(d,256,150,56),d.pieslice((130,230,382,520),180,360,fill=W),ok(d,440,190,1,0,56),ok(d,72,190,-1,0,56))
I['Settings']=lambda d:(da(d,256,256,100,0,56),[cz(d,(256+150*math.cos(a),256+150*math.sin(a)),(256+185*math.cos(a),256+185*math.sin(a)),w=56) for a in [k*math.pi/4 for k in range(8)]])
for a,f in I.items(): kaydet(a,f)
def tek(ad,f,b=256): i,d=yeni(); f(d); i.resize((b,b),Image.LANCZOS).save(os.path.join(D,ad+'.png'))
tek('_Disc',lambda d:d.ellipse((4,4,508,508),fill=W)); tek('_Ring',lambda d:d.ellipse((6,6,506,506),outline=W,width=16)); tek('_Dot',lambda d:d.ellipse((216,216,296,296),fill=W),128)
tek('_Holo',lambda d:(d.ellipse((60,60,452,452),outline=W,width=16),d.ellipse((240,240,272,272),fill=W),[d.line(p,fill=W,width=16) for p in ((256,20,256,90),(256,422,256,492),(20,256,90,256),(422,256,492,256))]))
tek('_Hit',lambda d:[d.line(p,fill=W,width=24) for p in ((120,120,200,200),(392,120,312,200),(120,392,200,312),(392,392,312,312))],128)
g=Image.new('L',(1024,1024),255); dd=ImageDraw.Draw(g); dd.ellipse((40,40,984,984),fill=0); k=Image.new('RGBA',(1024,1024),(0,0,0,0)); k.putalpha(g); dd=ImageDraw.Draw(k); [dd.line(p,fill=(0,0,0,255),width=w) for p,w in (((40,512,984,512),3),((512,40,512,984),3),((40,512,340,512),9),((684,512,984,512),9),((512,684,512,984),9))]; [dd.line((500-(4-i%2)*4,512+i*36,524+(4-i%2)*4,512+i*36),fill=(0,0,0,255),width=3) for i in range(1,6)]; k.save(os.path.join(D,'_Scope.png'))

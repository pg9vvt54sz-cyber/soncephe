from PIL import Image,ImageDraw,ImageFont,ImageFilter,ImageChops
import math,os,shutil
R=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Ikon/'; N=768; B=255
def yeni(): i=Image.new('L',(N,N),0); return i,ImageDraw.Draw(i)
def kay(ad,i,s=128,golge=True): a=i.resize((s,s),Image.LANCZOS); o=Image.new('RGBA',(s,s),(255,255,255,0)); o.putalpha(a); o.save(R+ad+'.png')
def c(d,x,y,r,f=B,w=0): d.ellipse((x-r,y-r,x+r,y+r),fill=f if not w else None,outline=f if w else None,width=w)
def l(d,p,w,f=B): d.line(p,fill=f,width=w,joint='curve'); [c(d,*q,w/2,f) for q in(p[0],p[-1])]
i,d=yeni(); [d.rounded_rectangle((250,330-0,518,640),40,fill=B)]; i,d=yeni()
# ates: mermi
d.polygon([(300,330),(300,250),(340,150),(384,95),(428,150),(468,250),(468,330)],fill=B); d.rectangle((300,352,468,590),fill=B); d.rounded_rectangle((280,612,488,672),18,fill=B); kay('ates',i.rotate(-38,Image.BICUBIC))
i,d=yeni(); c(d,384,384,235,w=34); [d.rounded_rectangle(b,14,fill=B) for b in((366,70,402,270),(366,498,402,698),(70,366,270,402),(498,366,698,402))]; c(d,384,384,26); kay('nisan',i)
i,d=yeni(); [ (d.rounded_rectangle((x,170,x+150,330),30,fill=B),d.polygon([(x-30 if x<384 else x-10,330),(x+160 if x<384 else x+180,330),(x+175 if x<384 else x+215,520),(x-65 if x<384 else x-25,520)],fill=B),c(d,x+55 if x<384 else x+95,520,118)) for x in(180,438)]; d.rectangle((330,250,440,400),fill=B); [c(d,x,520,72,0) for x in(235,533)]; [c(d,x,520,72,B,16) for x in(235,533)]; kay('durbun',i)
i,d=yeni(); d.rounded_rectangle((70,300,300,470),40,fill=B); d.rectangle((280,335,520,435),fill=B); d.rounded_rectangle((500,280,700,490),40,fill=B); d.rounded_rectangle((350,215,440,340),20,fill=B); d.rectangle((330,435,460,530),fill=B); kay('durbun1',i)
i,d=yeni(); d.polygon([(60,384)]+[(384+math.cos(a)*324,384-math.sin(a)*200) for a in [math.pi*(1-k/40) for k in range(41)]]+[(384+math.cos(a)*324,384+math.sin(a)*200) for a in [math.pi*k/40 for k in range(41)]],fill=B); c(d,384,384,128,0); c(d,384,384,84); c(d,412,352,26,0); kay('goz',i)
i,d=yeni(); d.arc((150,150,618,618),-60,210,fill=B,width=58); d.polygon([(455,60),(660,140),(490,290)],fill=B); d.rounded_rectangle((330,290,438,500),16,fill=B); d.polygon([(330,290),(345,240),(384,215),(423,240),(438,290)],fill=B); kay('sarjor',i)
i,d=yeni(); d.rounded_rectangle((170,230,598,680),90,fill=B); d.arc((280,80,488,330),180,360,fill=B,width=46); d.rounded_rectangle((230,430,538,620),30,fill=0); d.rounded_rectangle((252,452,516,598),20,fill=B); d.rectangle((360,430,408,520),fill=0); kay('canta',i)
i,d=yeni(); [d.polygon(p,fill=B) for p in([(80,180),(270,110),(270,600),(80,670)],[(292,110),(476,180),(476,670),(292,600)],[(498,180),(688,110),(688,600),(498,670)])]; l(d,[(140,520),(240,380),(384,470),(500,300),(600,330)],26,0); c(d,600,300,48,0); kay('harita',i)
i,d=yeni(); d.rounded_rectangle((80,130,688,520),90,fill=B); d.polygon([(200,500),(200,670),(370,510)],fill=B); [c(d,x,325,38,0) for x in(250,384,518)]; kay('sohbet',i)
i,d=yeni(); c(d,384,384,290); c(d,280,310,42,0); c(d,488,310,42,0); d.chord((220,300,548,590),15,165,fill=0); kay('ifade',i)
def hop(k):
    i,d=yeni(); d.polygon([(90,280),(220,280),(390,130),(390,638),(220,488),(90,488)],fill=B)
    if k: [d.arc((384-r,384-r,384+r,384+r),-48,48,fill=B,width=44) for r in(150,250)]
    else: l(d,[(480,280),(680,490)],44); l(d,[(680,280),(480,490)],44)
    kay('hoparlor' if k else 'hoparlor0',i)
hop(1);hop(0)
def mik(k):
    i,d=yeni(); d.rounded_rectangle((280,70,488,460),104,fill=B); d.arc((190,200,578,588),0,180,fill=B,width=44); d.rectangle((362,570,406,680),fill=B); d.rounded_rectangle((260,660,508,704),20,fill=B)
    if not k: l(d,[(130,110),(640,680)],90,0); l(d,[(130,110),(640,680)],42)
    kay('mikrofon' if k else 'mikrofon0',i)
mik(1);mik(0)
i,d=yeni(); [d.polygon([(384+math.cos(a+s)*r,384+math.sin(a+s)*r) for s,r in((-.20,220),(-.13,320),(.13,320),(.20,220))],fill=B) for a in [k*math.pi/4 for k in range(8)]]; c(d,384,384,240); c(d,384,384,105,0); kay('ayar',i)
i,d=yeni(); [d.rounded_rectangle((x,y,x+78,520),39,fill=B) for x,y in((210,190),(302,110),(394,120),(486,190))]; d.rounded_rectangle((210,380,564,690),110,fill=B); l(d,[(180,560),(105,420)],80); d.polygon([(130,480),(230,460),(300,680),(220,600)],fill=B); kay('el',i)
i,d=yeni(); d.ellipse((190,250,560,680),fill=B); d.rectangle((310,170,440,270),fill=B); d.line((440,180,570,240,610,430),fill=B,width=40,joint='curve'); c(d,250,175,62,w=26); [d.line(p,fill=0,width=18) for p in((190,400,560,400),(190,530,560,530),(310,260,310,680),(440,260,440,680))]; kay('bomba0',i)
i,d=yeni(); d.rounded_rectangle((250,260,518,690),30,fill=B); d.rectangle((320,170,448,270),fill=B); d.line((448,185,570,230,590,400),fill=B,width=36,joint='curve'); d.rectangle((250,400,518,450),fill=0); d.rectangle((250,560,518,590),fill=0); [c(d,x,y,r) for x,y,r in((200,130,60),(130,190,44),(265,90,44))]; kay('bomba1',i)
i,d=yeni(); d.rounded_rectangle((270,360,498,700),50,fill=B); d.polygon([(300,370),(345,250),(423,250),(468,370)],fill=B); d.rectangle((345,200,423,260),fill=B); d.polygon([(384,20),(470,120),(450,200),(320,200),(295,130),(350,130)],fill=B); d.rectangle((300,480,468,600),fill=0); d.rectangle((318,498,450,582),fill=B); kay('bomba2',i)
i,d=yeni(); d.rounded_rectangle((90,210,678,650),70,fill=B); d.arc((270,100,498,320),180,360,fill=B,width=44); d.rectangle((340,300,428,560),fill=0); d.rectangle((254,386,514,474),fill=0); kay('ilkyardim',i)
i,d=yeni(); d.rounded_rectangle((90,250,678,500),110,fill=B); d.rectangle((60,330,708,400),fill=B); [c(d,x,370,92,0) for x in(240,528)]; [c(d,x,370,62) for x in(240,528)]; d.rectangle((330,470,438,560),fill=B); d.rectangle((345,300,423,440),fill=0); kay('gece',i)
i,d=yeni(); c(d,384,210,120); d.pieslice((150,360,618,900),180,360,fill=B); kay('kisi',i)
i,d=yeni(); d.ellipse((150,80,618,520),fill=B); d.rounded_rectangle((260,440,508,660),40,fill=B); c(d,280,320,68,0); c(d,488,320,68,0); d.polygon([(384,380),(345,460),(423,460)],fill=0); [d.rectangle((x,570,x+20,660),fill=0) for x in(320,374,428)]; kay('kurukafa',i)
i,d=yeni(); c(d,384,170,95); d.rounded_rectangle((260,280,508,560),70,fill=B); l(d,[(290,330),(190,470),(330,540)],62); l(d,[(478,330),(578,470),(438,540)],62); d.rounded_rectangle((290,500,478,580),30,fill=0); d.rounded_rectangle((302,512,466,568),24,fill=B); d.rectangle((280,600,370,730),fill=B); d.rectangle((398,600,488,730),fill=B); kay('rehine',i)
i,d=yeni(); d.polygon([(384,70),(650,170),(650,390),(384,710),(118,390),(118,170)],fill=B); d.polygon([(384,130),(384,640),(170,370),(170,205)],fill=170); kay('yelek',i)
i,d=yeni(); d.pieslice((120,130,648,690),180,360,fill=B); d.rounded_rectangle((90,400,678,470),30,fill=B); d.arc((200,350,568,680),20,160,fill=B,width=34); kay('kask',i)
i,d=yeni(); d.polygon([(384,60),(640,660),(384,520),(128,660)],fill=B); kay('ok',i)
i,d=yeni(); d.line((200,384,568,384),fill=B,width=70); kay('eksi',i); d.line((384,200,384,568),fill=B,width=70); kay('arti',i)
i,d=yeni(); l(d,[(200,200),(568,568)],70); l(d,[(568,200),(200,568)],70); kay('kapat',i)
i,d=yeni(); l(d,[(470,170),(260,384),(470,598)],76); kay('geri',i)
i,d=yeni(); d.rounded_rectangle((150,170,340,600),36,fill=B); d.rounded_rectangle((430,170,620,600),36,fill=B); kay('duraklat',i)
i,d=yeni(); [ (d.rectangle((x-30,150,x+30,620),fill=B)) for x in(250,518)]; d.polygon([(130,310),(250,110),(370,310)],fill=B); d.polygon([(398,450),(518,660),(638,450)],fill=B); kay('degis',i)
# arayuz parcalari
def rr(ad,s,r,kenar=0): i=Image.new('L',(s*4,s*4),0); d=ImageDraw.Draw(i); d.rounded_rectangle((2,2,s*4-3,s*4-3),r*4,fill=B if not kenar else None,outline=B,width=kenar*4 or 4); a=i.resize((s,s),Image.LANCZOS); o=Image.new('RGBA',(s,s),(255,255,255,0)); o.putalpha(a); o.save(R+ad+'.png')
rr('kutu',48,8); rr('kutu_cizgi',48,8,2); rr('hap',64,31)
i,d=yeni(); c(d,384,384,380); kay('daire',i,256); i,d=yeni(); c(d,384,384,378,w=20); kay('halka',i,256); i,d=yeni(); c(d,384,384,378,w=60); kay('halka_kalin',i,256)
import numpy as np
def sekil(ad,a,s): o=np.zeros((s,s,4),np.uint8); o[...,:3]=255; o[...,3]=(np.clip(a,0,1)*255).astype(np.uint8); Image.fromarray(o).save(R+ad+'.png')
s=256; y,x=np.mgrid[0:s,0:s]/(s-1)*2-1; r=np.hypot(x,y); sekil('yumusak',np.clip(1-r,0,1)**1.6,s); sekil('vinyet',np.clip((r-.55)/.85,0,1)**1.5,s)
rng=np.random.default_rng(3); g=np.zeros((s,s)); 
for k in(4,8,16,32): g+=np.asarray(Image.fromarray((rng.random((k,k))*255).astype('uint8')).resize((s,s),3)).astype(float)/255/(k/4)**.8
g=(g-g.min())/(g.max()-g.min()); sekil('duman',np.clip(1-r,0,1)**.8*np.clip(g*1.7-.25,0,1),s); al=np.clip(1-np.hypot(x*1.5,(y-.15)*(1+.35*(y<0))),0,1); sekil('alev',np.clip(al*1.5*(.35+g),0,1)**1.2,s)
a=np.arctan2(y,x); sekil('namlu',np.clip(1-r/(.42+.5*np.abs(np.cos(a*3))**5),0,1)**.7,s); h=np.clip(1-r/(.5+.35*g),0,1); sekil('delik',np.clip(h*2.4,0,1),s); sekil('kan',np.clip(np.clip(1-r,0,1)*2.2*(g-.25),0,1),s)
ad=sorted(f[:-4] for f in os.listdir(R) if f.endswith('.png')); o=Image.new('RGB',(110*12,126*((len(ad)+11)//12)),(52,56,60)); d=ImageDraw.Draw(o)
for k,f in enumerate(ad): im=Image.open(R+f+'.png').resize((96,96)); p=(k%12*110+7,k//12*126+4); o.paste(im,p,im); d.text((p[0],p[1]+100),f,fill=(255,220,120))
o.save('ikonlar.png'); print(len(ad))

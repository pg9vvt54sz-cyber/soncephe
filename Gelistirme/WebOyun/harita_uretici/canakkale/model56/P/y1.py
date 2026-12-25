s=open('garaj.py').read()
def R(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:80]); s=s.replace(a,b)
R("""serit(G(1180,740),G(1700,1040),.085,zK); serit(G(1180,740)-n*.09,G(1700,1040)-n*.09,.075,zW)\n""","")
R("for x in (-3.3,1.9): serit((x,-2,0),(x-1.1,YE,0),.012,zG)","for x in (-3.3,): serit((x,-2,0),(x-1.1,YE,0),.008,zG)")
R("mx.inputs[0].default_value=(.118,.114,.112)","mx.inputs[0].default_value=(.205,.198,.194)")
# dev kolon: üstü izleyiciye yaklaşır
R("T=lambda X,Y:P(X,Y,D-e); return prizma('egik',[T(Xb+a0,Yb),T(Xb+a1,Yb),T(Xt+a1*1.05,Yt),T(Xt+a0*1.05,Yt)]","return prizma('egik',[P(Xb+a0,Yb,D-e),P(Xb+a1,Yb,D-e),P(Xt+a1*1.12,Yt,D-e),P(Xt+a0*1.12,Yt,D-e)]")
R("XT,YT,XB,YB=565,-150,176,472","XT,YT,XB,YB=535,-190,118,472")
R("P(1462,338,10.93)","P(1462,338,10.93)")
# kara
R("x-6,y+6,26,24,21,m0,3,300,agac=70,agb=1.0,cali=170,kaya=230,sert=.62)","x-9,y+3,17,17,11,m0,3,300,agac=75,agb=.62,cali=90,kaya=170,sert=.62)")
R("x,y=su(60,322); kara('burunB',x-14,y+16,44,30,19,m1,8,260,agac=120,agb=1.25,cali=200,kaya=200,sert=.7)","x,y=su(20,330); kara('burunB',x-20,y+18,46,30,21,m1,8,300,agac=230,agb=1.15,cali=120,kaya=200,sert=.72)")
R("agac=70,agb=1.0,cali=150,kaya=230,sert=.6)","agac=130,agb=.9,cali=110,kaya=200,sert=.6)")
R("x+16,y+14,27,24,24,m0,61","x+18,y+16,27,24,17,m0,61")
R("x-100,y+500,460,380,95,m3,41,240,sert=.9","x-100,y+500,460,380,62,m3,41,240,sert=.8,agac=0")
R("430,330,175,m3,47,240,sert=1.0)","470,330,105,m3,47,260,sert=.75)"); R("560,300,85,m3,52,200,sert=1.)","560,300,70,m3,52,200,sert=.8)"); R("420,300,150,m3,58,200)","420,300,120,m3,58,200)")
R("m3=karaM('kara3',.010,.52,.6,.9)","m3=karaM('kara3',.0045,.40,.95,.62)"); R("m1=karaM('kara1',.10,.08,.6)","m1=karaM('kara1',.10,.06,.8)")
# korkuluk arkası çalılar: ağaç modelinin küçültülmüşü
R("p=P(X,Y,D); koy(CL[k],p,s,dz=-.75*s)","p=P(X,Y,D); s*=.30; koy(AG[0],p,s,dz=-2.0*s)")
R("koy(CL[(k+j+1)%4],p+Vector((rnd.uniform(-.25,.25),rnd.uniform(0,.5),0)),s*.8,dz=-.8*s)","koy(AG[0],p+Vector((rnd.uniform(-.3,.3),rnd.uniform(0,.5),0)),s*.8,dz=-2.1*s)")
# gök, ışık
R("(0,0,math.radians(118))","(math.radians(7),0,math.radians(AZ))"); R("OUT,EN,SPP=sys.argv[1],int(sys.argv[2]),int(sys.argv[3])","OUT,EN,SPP=sys.argv[1],int(sys.argv[2]),int(sys.argv[3])\nimport os; AZ=float(os.environ.get('AZ','118'))")
R("v.inputs['To Min'].default_value=1.25; v.inputs['To Max'].default_value=1.35","v.inputs['To Min'].default_value=1.7; v.inputs['To Max'].default_value=1.15")
R("5.2,(1,.90,.74),1.2","8.5,(1,.88,.70),1.2"); R("3.4,(1,.95,.85)","4.6,(1,.95,.85)"); R("7,3,170,(1,.95,.88)","7,3,230,(1,.95,.88)")
R("bpy.ops.render.render(write_still=True)\n","""if os.environ.get('ONIZ')!='yok': bpy.ops.render.render(write_still=True)
# dev kolon tavanın önünde görünür: tavan gizli ikinci çizim + kolon maskesi
for o in KATKI: o.visible_camera=False
r.use_border=True; r.use_crop_to_border=False; r.border_min_x,r.border_max_x,r.border_min_y,r.border_max_y=(60-X0)/(X1-X0),(700-X0)/(X1-X0),1-(200-Y0)/(Y1-Y0),1.
r.filepath=OUT.replace('.png','_k.png'); bpy.ops.render.render(write_still=True)
for o in col.objects:
    if o.type=='MESH' and o.name.split('.')[0]!='egik': o.hide_render=True
    elif o.type=='LIGHT': o.hide_render=True
w.node_tree.nodes.clear(); mm=mat('mask',(0,0,0),1,emi=(1,1,1),guc=1); sc.view_layers[0].material_override=mm; y.samples=24; y.use_denoising=False; sc.view_settings.view_transform='Raw'; sc.view_settings.look='None'; sc.view_settings.exposure=0; r.filepath=OUT.replace('.png','_m.png'); bpy.ops.render.render(write_still=True)
""")
R("sc.view_settings.exposure=.35","sc.view_settings.exposure=.75")
open('garaj.py','w').write(s)

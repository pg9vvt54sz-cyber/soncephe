# Oyundaki durus matematigi (C# AskerDurus.cs ile ayni): klip + nisan egimi + yana egilme + silah yeri + iki kol IK
from ortak import *
S=None
def eylem(o,ha,t,ust=None,ut=0):
    a=bpy.data.actions[ha]
    if not o.animation_data: o.animation_data_create()
    o.animation_data.action=a; o.animation_data.action_slot=a.slots[0]; f=a.frame_range; x=f[0]+(f[1]-f[0])*t; bpy.context.scene.frame_set(int(x),subframe=x-int(x)); bpy.context.view_layer.update()
    return {b.name:b.matrix.copy() for b in o.pose.bones}
SIRT=['Spine','Chest','UpperChest']
def rot(m): return m.to_3x3().normalized()
class Poz:
    def __init__(s,o,ha,t): s.o=o; s.w=eylem(o,ha,t); s.rest={b.name:b.matrix_local for b in o.data.bones}; s.ch={b.name:[c.name for c in b.children] for b in o.data.bones}; s.loc={b.name:(s.w[b.parent.name].inverted()@s.w[b.name] if b.parent else s.w[b.name]) for b in o.data.bones}
    def pos(s,n): return s.w[n].to_translation()
    def yay(s,n):
        for c in s.ch[n]: s.w[c]=s.w[n]@s.loc[c]; s.yay(c)
    def cevir(s,n,R): # dunya donusu, eklem etrafinda
        p=s.pos(n); s.w[n]=Matrix.Translation(p)@(R@rot(s.w[n])).to_4x4(); s.yay(n)
        b=s.o.data.bones[n]; s.loc[n]=(s.w[b.parent.name].inverted()@s.w[n]) if b.parent else s.w[n]
    def don(s,n,R): p=s.pos(n); s.cevir(n,R@rot(s.w[n]).inverted())
    def ustten(s,ha,t,kok='Spine'): # ust govde baska klipten
        tut=dict(s.w); w2=eylem(s.o,ha,t); b=s.o.data.bones
        def yur(n):
            p=b[n].parent.name; s.loc[n]=w2[p].inverted()@w2[n]; [yur(c) for c in s.ch[n]]
        yur(kok); s.w[kok]=s.w[b[kok].parent.name]@s.loc[kok]; s.yay(kok)
    def ik(s,yan,T,HR,dir):
        a,b,c=yan+'UpperArm',yan+'LowerArm',yan+'Hand'; A=s.pos(a); la=(s.pos(b)-A).length; lb=(s.pos(c)-s.pos(b)).length; d=T-A; L=min(d.length,(la+lb)*.999); u=d.normalized(); T=A+u*L
        x=(la*la-lb*lb+L*L)/(2*L); h=math.sqrt(max(0,la*la-x*x)); v=(dir-u*dir.dot(u)).normalized(); E=A+u*x+v*h
        s.cevir(a,(s.pos(b)-A).rotation_difference(E-A).to_matrix()); s.cevir(b,(s.pos(c)-s.pos(b)).rotation_difference(T-s.pos(b)).to_matrix()); s.don(c,HR)
    def uygula(s):
        s.o.animation_data.action=None
        for b in s.o.pose.bones:
            r=b.bone.matrix_local; p=b.parent; b.rotation_mode='QUATERNION'; b.matrix_basis=(r.inverted()@s.w[b.name]) if not p else ((p.bone.matrix_local.inverted()@r).inverted()@(s.w[p.name].inverted()@s.w[b.name]))
        bpy.context.view_layer.update()
def nisanR(yaw,pit): return Matrix.Rotation(yaw,3,'Z')@Matrix.Rotation(-pit,3,'X') # yaw: +Z sola, pit: yukari +
SAB=None
def sabit(I):
    global SAB; p=Poz(I,'T_Dur',.3); rh,lh=p.w['Right_Hand'],p.w['Left_Hand']; q=Poz(I,'P_Nisan',.5); r2,l2=q.w['Right_Hand'],q.w['Left_Hand']
    pal=lambda P,y:P.w[y+'Hand'].inverted()@(P.pos(y+'Hand').lerp(P.pos(y+'MiddleProximal'),.80))
    SAB=dict(rR=rot(rh),lR=rot(lh),rp=pal(p,'Right_'),lp=pal(p,'Left_'),pr=rot(r2),pl=rot(l2),pf={n:p.loc[n] for n in p.loc if any(k in n for k in('Thumb','Index','Middle','Ring','Pinky'))},ff={n:q.loc[n] for n in q.loc if any(k in n for k in('Thumb','Index','Middle','Ring','Pinky'))}); return SAB
# silah yerleri nisan uzayinda (x: sola+, y: -ileri, z yukari), omuz ortasindan
TUT={'Tufek':dict(yer=Vector((-.095,-.30,-.045)),sag=Vector((-.022,.0,-.045)),sol=Vector((.012,-.285,-.040))),
     'Tabanca':dict(yer=Vector((-.02,-.50,.02)),sag=Vector((-.018,.012,-.02)),sol=Vector((.026,-.012,-.035)))}
def tut(P,silah,yaw=0,pit=0,yat=0,geri=0,egik=0,yer=None):
    """silahi omza yerlestirir, iki eli baglar; silahin dunya matrisini verir"""
    K=TUT[silah]; R=nisanR(yaw,pit)@Matrix.Rotation(yat,3,'Y'); om=(P.pos('Right_UpperArm')+P.pos('Left_UpperArm'))/2; g=om+R@((yer or K['yer'])+Vector((0,geri,0)))
    for n,l in (SAB['pf'] if silah=='Tufek' else SAB['ff']).items(): P.loc[n]=l
    sR,lR=(SAB['rR'],SAB['lR']) if silah=='Tufek' else (SAB['pr'],SAB['pl'])
    for y,HR,h in(('Right_',R@sR,K['sag']),('Left_',R@lR,K['sol'])):
        el=g+R@h; P.ik(y,el-HR@SAB['rp' if y[0]=='R' else 'lp'],HR,R@Vector((-.55 if y[0]=='R' else .45,.15,-1)))
    return Matrix.Translation(g)@R.to_4x4()
def bak(P,yaw,pit): P.don('Head',nisanR(yaw,pit)@rot(P.rest['Head']))
def egil(P,pit,yana):
    for n in SIRT: P.cevir(n,Matrix.Rotation(-pit/3,3,'X')@Matrix.Rotation(yana/3,3,'Y'))

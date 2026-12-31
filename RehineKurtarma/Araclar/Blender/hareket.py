import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import json, numpy as np
R0=__import__('os').environ.get('REHINE_DEPO','.')+'/Unity/'; KUT=R0+'Assets/SonCephe/Art/Animations/Kutuphane/'
bpy.ops.wm.open_mainfile(filepath=W+'kar.blend'); hed=bpy.data.objects['Ali_I']; bpy.context.scene.render.fps=30
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
TR={b.name:b.matrix_local.to_3x3() for b in hed.data.bones}; TH={b.name:b.matrix_local.to_translation() for b in hed.data.bones}; TP={b.name:b.parent.name if b.parent else None for b in hed.data.bones}; SIRA=[b.name for b in hed.data.bones]
COC={'Hips':'Spine','Spine':'Chest','Chest':'UpperChest','UpperChest':'Neck','Neck':'Head'}
for s in('Left_','Right_'):
    COC.update({s+'Shoulder':s+'UpperArm',s+'UpperArm':s+'LowerArm',s+'LowerArm':s+'Hand',s+'Hand':s+'MiddleProximal',s+'UpperLeg':s+'LowerLeg',s+'LowerLeg':s+'Foot',s+'Foot':s+'Toes',s+'Toes':s+'ToesEnd'})
    for f in('Thumb','Index','Middle','Ring','Pinky'): COC.update({s+f+'Proximal':s+f+'Intermediate',s+f+'Intermediate':s+f+'Distal',s+f+'Distal':s+f+'DistalEnd'})
A8=['F','FL','L','BL','B','BR','R','FR']
BL=[('Ali_SBekle','T_Dur',1),('Ali_Crouch_IdleS','T_Egil',1),('Ali_Prone_Idle','T_Yat',1),('Ali_Prone_Crawl_F','T_Surun_F',1),('Ali_Prone_Crawl_B','T_Surun_B',1),('Ali_Zipla','T_Zipla',0),('Ali_Dus','T_Dus',1),('Ali_Inis','T_Inis',0),('Ali_Sarjor','T_Sarjor',0),('Ali_Bomba','T_Bomba',0)]
BL+=[('Ali_SYuru_'+y,'T_Yuru_'+y,1) for y in A8]+[('Ali_SKos_'+y,'T_Kos_'+y,1) for y in A8]+[('Ali_SCrouch_Walk_'+y,'T_EgilYuru_'+y,1) for y in A8]+[('Ali_SDepar_'+y,'T_Depar_'+y,1) for y in('F','FL','FR')]
BL+=[('Ali_Bekle','S_Dur',1),('Ali_Yuru_F','S_Yuru_F',1),('Ali_Kos_F','S_Kos_F',1),('Ali_Crouch_Idle','S_Egil',1)]
KL=[('Pistol_Aim','P_Nisan',1),('Pistol_Reload','P_Sarjor',0),('Death_Back','Olum_Arka',0),('Death_Forward','Olum_On',0),('Hit_Chest','Vurul',0),('Interact','Etkiles',0),('Revive_Kneel','Kaldir',1),('Downed_Crawl','Yarali',1),('Vehicle_Driver','Surucu',1),('Punch_Cross','B_Vur1',0),('Punch_Jab','B_Vur2',0),('Emote_Dance','E_Dans',1),('Emote_Yes','E_Evet',0)]
SL=[('El_Salla','E_Salla',0),('Zafer','E_Zafer',0)]
def ata(o,a):
    if not o.animation_data: o.animation_data_create()
    o.animation_data.action=a
    if len(a.slots): o.animation_data.action_slot=a.slots[0]
rap={}
def aktar(src,liste,fps):
    Sr={b.name:(src.matrix_world@b.matrix_local) for b in src.data.bones}; ns={n:m.to_3x3().normalized() for n,m in Sr.items()}; kf=TH['Hips'].z/Sr['Hips'].to_translation().z
    HZ={}
    for n in SIRA:
        if n not in ns: continue
        A=Matrix.Identity(3); c=COC.get(n)
        if c and c in Sr:
            u=(Sr[c].to_translation()-Sr[n].to_translation()).normalized(); v=(TH[c]-TH[n]).normalized(); A=v.rotation_difference(u).to_matrix()
        HZ[n]=A@TR[n]
    for sa,ha,don in liste:
        ak=[a for a in bpy.data.actions if a.name==sa or a.name.endswith('|'+sa) or a.name.split('|')[-1].split('.')[0]==sa]
        if not ak: print('YOK',sa); continue
        ata(src,ak[0]); f0,f1=ak[0].frame_range; sn=(f1-f0)/fps; n=max(2,round(sn*30)+1); Q={b:[] for b in SIRA}; HP=[]
        for i in range(n):
            f=f0+(f1-f0)*i/(n-1); bpy.context.scene.frame_set(int(f),subframe=f-int(f)); W3={}
            for b in SIRA:
                p=TP[b]
                if b in HZ: r=(src.matrix_world@src.pose.bones[b].matrix).to_3x3().normalized()@ns[b].inverted()@HZ[b]
                else: r=W3[p]@TR[p].inverted()@TR[b]
                W3[b]=r; rl=TR[p].inverted()@TR[b] if p else TR[b]; q=(rl.inverted()@((W3[p].inverted()@r) if p else r)).to_quaternion()
                if Q[b] and Q[b][-1].dot(q)<0: q=-q
                Q[b].append(q)
            h=(src.matrix_world@src.pose.bones['Hips'].matrix).to_translation(); d=(h-Sr['Hips'].to_translation())*kf; HP.append(TR['Hips'].inverted()@d)
        a=bpy.data.actions.new(ha); a.use_fake_user=True; sl=a.slots.new('OBJECT','I'); cb=a.layers.new('L').strips.new(type='KEYFRAME').channelbag(sl,ensure=True)
        fr=np.arange(1,n+1,dtype=float)
        def eg(yol,ix,v,g):
            fc=cb.fcurves.new(yol,index=ix); fc.keyframe_points.add(n); fc.keyframe_points.foreach_set('co',np.stack([fr,np.array(v)],1).ravel()); fc.keyframe_points.foreach_set('interpolation',[1]*n); fc.update()
        for b in SIRA:
            for k in range(4): eg(f'pose.bones["{b}"].rotation_quaternion',k,[q[k] for q in Q[b]],b)
        for k in range(3): eg('pose.bones["Hips"].location',k,[p[k] for p in HP],'Hips')
        rap[ha]=dict(sure=round(sn,4),kare=n,dongu=bool(don))
def yukle_blend():
    with bpy.data.libraries.load(R0+'Tools/Animasyon/ali100/Ali_Animasyon.blend') as (a,b): b.objects=['Ali_Iskelet']; b.actions=a.actions
    o=bpy.data.objects['Ali_Iskelet']; bpy.context.collection.objects.link(o); return o
o=yukle_blend(); bpy.context.view_layer.update(); aktar(o,BL,30)
for a in [a for a in bpy.data.actions if a.name.startswith('Ali_')]: bpy.data.actions.remove(a)
bpy.data.objects.remove(o)
for f,l in((KUT+'SC_AnimKutuphanesi.fbx',KL),(KUT+'SC_AnimSosyal.fbx',SL)):
    v=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); y=[x for x in bpy.data.objects if x not in v]; o=[x for x in y if x.type=='ARMATURE'][0]; print(bpy.context.scene.render.fps,[a.name for a in bpy.data.actions][:3]); aktar(o,l,bpy.context.scene.render.fps)
    for x in y: bpy.data.objects.remove(x)
    for a in [a for a in bpy.data.actions if a.name not in rap]: bpy.data.actions.remove(a)
bpy.context.scene.render.fps=30; hed.animation_data_clear()
for b in hed.pose.bones: b.rotation_mode='QUATERNION'; b.matrix_basis=Matrix()
json.dump(rap,open(W+'hareket.json','w'),indent=0); print(len(rap),rap['T_Kos_F'],rap['P_Nisan']); bpy.ops.wm.save_as_mainfile(filepath=W+'har.blend')

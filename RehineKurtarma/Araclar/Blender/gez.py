import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortam import *
bpy.ops.wm.open_mainfile(filepath=W+'sehir.blend'); hava(gun=3.6); oyunisigi()
V=dict(a=((2.5,1.8,-100),(0,3,-40),24),b=((95,62,-112),(0,0,0),30),c=((-3,1.7,-34),(6,3.5,10),24),e=((-40,1.8,-10),(-15,2.5,30),22),d=None)
for k in sys.argv[1:]:
    if k=='d':
        import pickle; D=pickle.load(open(W+'sehir.pkl','rb')); o=[o for o in D['oda'] if o['saglam'] and o['kat']==0][7]; x,y,z=o['p']; a=math.radians(o['yaw']); bz=o['boy'][1]/2-.4; bx=o['boy'][0]/2-.4; p=(x-bx*math.cos(a)-bz*math.sin(a),1.6,z+bx*math.sin(a)-bz*math.cos(a)); h=(x+bx*math.cos(a)+bz*math.sin(a),1.1,z-bx*math.sin(a)+bz*math.cos(a)); V['d']=(p,h,18)
    p,h,l=V[k]; kamera(U(*p),U(*h),l); oyunciz(W+f'gez_{k}.png')

from yukle import *
bos(); J=json.load(open(W+'dn/poz.json'))['kisi']
for i,(k,yw) in enumerate(((0,215),(0,150),(4,215),(9,215),(6,240))): x=dict(J[k]); x['p']=[i*1.0,0,0]; x['yaw']=yw; kisi(x)
isik(); c=UB@np.array((2,1.6,-3.4)); h=UB@np.array((2,1.05,0)); kamera(tuple(c),tuple(h),34); ciz(W+'yakin.png',1700,760,12)

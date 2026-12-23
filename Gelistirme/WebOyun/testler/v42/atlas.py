from PIL import Image; import numpy as np
from scipy.ndimage import distance_transform_edt as edt
K='/tmp/claude-0/s/063057783081/scratchpad/v42/'; A=Image.new('RGBA',(2048,2048)); T={'mese':'tree_small_02/textures/tree_small_02_diff_1k.jpg','cinar':'island_tree_02/textures/island_tree_02_diff_1k.jpg','koknar':'fir_sapling_medium/textures/fir_sapling_medium_branches_diff_1k.jpg'}
def doldur(q):
    a=np.array(q).astype(float); al=a[...,3]; ix=edt(al<200,return_distances=False,return_indices=True); a[...,:3]=a[ix[0],ix[1],:3]; a[...,3]=np.clip((al-20)*1.25,0,255); return Image.fromarray(a.astype('u1'))
def parlat(q,g,sat):
    a=np.array(q).astype(float); c=a[...,:3]/255; l=c.mean(-1,keepdims=True); a[...,:3]=np.clip((l+(c-l)*sat)*g,0,1)*255; return Image.fromarray(a.astype('u1'))
for s,ad in enumerate(T):
    for i in range(4): A.paste(parlat(doldur(Image.open(K+f'agac/{ad}_{i}.png').convert('RGBA')),1.08,1.2),(512*i,512*s))
    A.paste(Image.open(K+'model/'+T[ad]).convert('RGBA').resize((512,512),Image.LANCZOS),(512*s,1536))
A.save(K+'agac/atlas.png'); B=Image.new('RGBA',(1536,512))
for s,ad in enumerate(T): B.paste(parlat(doldur(Image.open(K+f'agac/{ad}_tam.png').convert('RGBA').resize((512,512),Image.LANCZOS)),1.0,1.2),(512*s,0))
B.save(K+'agac/pano.png')

exec(open('exp.py').read().split("M=A+'Models/'")[0])
M=A+'Models/'; T=A+'Textures/'
run('Kask', M+'Kask.fbx', T+'Kask/Kask_BaseColor.jpg', T+'Kask/Kask_Normal.jpg', 512, 'LOD1', None)

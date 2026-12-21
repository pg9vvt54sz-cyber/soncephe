import bpy
im=bpy.data.images.load('/home/user/SonCephe/Assets/SonCephe/Art/Map/Duzen/Arazi_Splat_1024.png'); im.colorspace_settings.name='Non-Color'
print(im.alpha_mode, im.size[:])
px=im.pixels[:]; W=im.size[0]
for (x,y) in [(360,1470),(400,1500)]:
    i=((y//2)*W + x//2)*4; print((x,y),[round(v*255) for v in px[i:i+4]])

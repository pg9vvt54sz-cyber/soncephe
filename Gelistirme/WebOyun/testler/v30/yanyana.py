# yanyana.py <harita> <bakış> : üstte tam görüntü (önce | sonra), altta kişilerin 4 kat büyütülmüş kırpıkları
import json,sys; from PIL import Image,ImageDraw
G='/tmp/claude-0/s/063057783081/scratchpad/v30/g/'; hr,bk=sys.argv[1:3]; o=Image.new('RGB',(1800,1290),(20,20,20)); d=ImageDraw.Draw(o)
for c,et in enumerate(['once','yeni']):
    im=Image.open(f'{G}{et}_{hr}_{bk}.png').convert('RGB'); J=json.load(open(f'{G}{et}_{hr}_{bk}.json')); W,H=im.size; o.paste(im.resize((896,414)),(c*902,0)); d.text((c*902+8,8),('ONCE (v26)' if c==0 else 'YENI')+f" dikey aci {J['fov']}",fill=(255,255,0))
    for i,k in enumerate(J['k']):
        x=(k[4]+1)/2*W; y=(1-k[5])/2*H; r=54; q=im.crop((int(x-r),int(y-r),int(x+r),int(y+r))).resize((216,216),Image.LANCZOS); px=c*902+(i%4)*222; py=424+(i//4)*224*1; o.paste(q,(px,py)); d.text((px+4,py+4),f"{k[0]} m  {k[1]} px",fill=(255,255,0))
o=o.crop((0,0,1800,424+448)); o.save(f'{G}yan_{hr}_{bk}.jpg',quality=88)

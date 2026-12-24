# önce/sonra resimleri: tel (üç açı), kule ayağı, kıyı
from PIL import Image
G='/tmp/claude-0/s/063057783081/scratchpad/v53/g/'; ac=lambda k:Image.open(G+k+'.jpg').convert('RGB'); kes=lambda im,b,k:im.crop(b).resize((int((b[2]-b[0])*k),int((b[3]-b[1])*k)),Image.LANCZOS)
def yan(L,ad,dik): W=max(x.width for x in L) if dik else sum(x.width+6 for x in L); H=sum(x.height+6 for x in L) if dik else max(x.height for x in L); c=Image.new('RGB',(W,H),(255,255,255)); p=0; [(c.paste(x,(0,sum(q.height+6 for q in L[:i])) if dik else (sum(q.width+6 for q in L[:i]),0))) for i,x in enumerate(L)]; c.save(G+ad+'.jpg',quality=92)
yan([kes(ac(k+'yeni'),(80,215,1280,370),1.2) for k in ('O_once_','O_k_')],'O_tel1_once_sonra',True)
yan([kes(ac(k+'engel'),(780,150,1200,430),1.7) for k in ('O_once_','O_k_')],'O_tel2_once_sonra',False)
yan([kes(ac(k+'siper'),(0,170,640,300),2.) for k in ('O_once_','O_k_')],'O_tel3_once_sonra',True)
yan([kes(ac(k+'kule'),(260,420,780,960),1.4) for k in ('O_once_','O_k_')],'O_ayak_once_sonra',False)
yan([ac(k+'kiyi').crop((0,80,1400,620)) for k in ('O_once_','O_k_')],'O_kiyi_once_sonra',True)

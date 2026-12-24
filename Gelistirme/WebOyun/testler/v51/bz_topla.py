from PIL import Image
import os,sys
S='/tmp/claude-0/s/063057783081/scratchpad/v51/g/'+sys.argv[1]+'_'
L=[a for a in ['t','f','n','yan','on','yan2','sirt','o0','o1','o2','k'] if os.path.exists(S+a+'.jpg')]
k=Image.new('RGB',(760*3,352*((len(L)+2)//3)))
for i,a in enumerate(L): k.paste(Image.open(S+a+'.jpg'),(i%3*760,i//3*352))
k.save(S+'hep.jpg',quality=88); print(L)

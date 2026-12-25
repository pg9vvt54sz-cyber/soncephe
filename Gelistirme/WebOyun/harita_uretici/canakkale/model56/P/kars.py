import sys; from PIL import Image
S='/tmp/claude-0/s/063057783081/scratchpad/v56/'
a=Image.open(sys.argv[1]).convert('RGB')
if a.width>2000: k=2400/1965; a=a.crop((int(75*k),int(150*k),int(1890*k),int(1016*k)))
h=int(1000*a.height/a.width); a=a.resize((1000,h)); b=Image.open(S+'ref/profil66.png').convert('RGB').resize((1000,477)); c=Image.new('RGB',(1000,477+h)); c.paste(b,(0,0)); c.paste(a,(0,477)); c.save(sys.argv[2])

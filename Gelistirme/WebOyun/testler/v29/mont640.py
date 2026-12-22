import sys; from PIL import Image
G='/tmp/claude-0/s/063057783081/scratchpad/v29/g/'; o=sys.argv[1]; L=[x+"_640" for x in sys.argv[2:]]; I=[Image.open(G+'rk_'+x+'.png').convert('RGB') for x in L]; w,h=I[0].size; n=(len(I)+1)//2; T=Image.new('RGB',(w*2,h*n))
for i,m in enumerate(I): T.paste(m.resize((w,h)),(i%2*w,i//2*h))
T.save(G+o+'.jpg',quality=88)

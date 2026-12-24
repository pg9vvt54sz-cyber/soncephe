import subprocess,numpy as np,os
D='/tmp/claude-0/s/063057783081/scratchpad/'; SR=44100; H=D+'sesler_gercek/ham/ffsl/'
def oku(f,h=1.):
    y=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',H+f,'-ac','1','-ar',str(SR),'-af','highpass=f=90','-f','f32le','-'],capture_output=True).stdout,np.float32).astype(float); y=np.interp(np.arange(0,len(y)-1,h),np.arange(len(y)),y); e=np.abs(y)>np.abs(y).max()*.06; i=np.argmax(e); j=len(e)-np.argmax(e[::-1]); return y[max(0,i-300):j+1500]/np.abs(y).max()
def yaz(ad,o): o=o/np.abs(o).max()*.85; o[-1200:]*=np.linspace(1,0,1200); p=D+'web/site/s/'+ad+'.mp3'; subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-b:a','80k',p],input=o.astype(np.float32).tobytes(),check=True); print(ad,round(len(o)/SR,2),os.path.getsize(p)//1024,'KB')
a=oku('D_14.wav',.92); q=oku('D_10.wav',.9); r=oku('D_13.wav',.95); o=np.zeros(int(.78*SR)); z=[(a,0.,.8),(q,.17,.9),(r,.44,1.)]
for y,g,v in z: k=int(g*SR); m=min(len(y),len(o)-k,int(.3*SR)); o[k:k+m]+=y[:m]*v*np.minimum(1,(m-np.arange(m))/800)
yaz('surgu',o)
b=oku('D_10.wav',.8); c=oku('D_13.wav',.82); o=np.zeros(int(.62*SR)); m=min(len(b),int(.34*SR)); o[:m]+=b[:m]; k=int(.26*SR); m=min(len(c),len(o)-k); o[k:k+m]+=c[:m]; yaz('pompa',o)

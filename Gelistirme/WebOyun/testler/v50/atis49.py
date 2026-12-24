# hangi kayıtta kaç temiz atış var: dosya, atış zamanları, tepe, kuyruk uzunluğu (-40 dB)
import subprocess,numpy as np,glob,os,json
D='/tmp/claude-0/s/063057783081/scratchpad/'; SR=44100
F={os.path.basename(f)[:-4]:f for d in('sesler_gercek/ham/ffsl/','sesler_gercek/ham/ffsl_prep/','v23/ses/ham/','v23/ses/ham2/') for f in glob.glob(D+d+'*.wav')}
SEC='B_23 B_24 B_24P C_25 C_28 C_28P C_31P C_39 C_42 D_23 D_24 D_24P D_25 D_26 D_27 D_28 D_29 D_30 D_31 D_32 D_32P M_19 M_21 M_21P N_28 N_30P O_21P U_14P W_26 W_27 W_28 W_29 W_29P X_19 X_39P X_41 H_21P A_42P'.split(); O={}
for k in SEC:
    x=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',F[k],'-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,np.float32)
    e=np.sqrt(np.convolve(x*x,np.ones(441)/441,'same'))[::441]; mx=e.max(); i=0; L=[]
    while i<len(e):
        if e[i]>mx*.3 and (i<3 or e[i]>4*e[max(0,i-4)]):
            j=i+15; m=e[i:i+12].max(); s=e[max(0,i-30):max(1,i-3)].mean()+1e-9
            q=np.where(e[i:i+250]<m*.02)[0]; n=(q[0] if len(q) else 250); w=x[max(0,i*441-600):i*441+4410]; p=np.abs(w).max(); L.append([round(i/100,2),round(float(p),2),int((np.abs(w)>.985).sum()),round(n/100,2)]); i+=30
        else: i+=1
    O[k]=L; print(k,round(len(x)/SR,1),L[:7])
json.dump(O,open(D+'v50/atis.json','w'))

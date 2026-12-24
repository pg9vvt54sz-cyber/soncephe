# sürüm 50 silah sesleri: v50/t/ses49.py'deki aynı yöntem, yeni silahlar. + kafa vuruşu "tık" (kendi sentezimiz)
K0=open('/tmp/claude-0/s/063057783081/scratchpad/v50/t/ses49.py').read(); exec(K0[:K0.index("silah('ates_m416'")])
silah('ates_m249',[('D_30',0),('D_31',2),('D_32',1)],[('D_25',1),('D_23',0),('D_25',0)],.93,.95,.42,1.05,.3,100)   # 5.56 tarama: daha tok, ağır gövde
silah('ates_kar98',[('M_21',1),('M_19',0)],[('W_28',1),('N_28',0)],.98,.85,.5,1.9,.52,85)                              # Mosin 7.62x54: sert, uzun kuyruk
silah('ates_m24',[('W_29',0),('W_27',0)],[('W_28',0),('W_28',1)],1.05,.6,.6,1.8,.46,95)                               # Tikka T3: daha kuru ve tiz
silah('ates_ump',[('A_42P',0),('A_42P',1),('A_42P',0)],[('X_41',1),('X_41',0),('X_41',2)],.86,.95,.22,.95,.26,110)    # .45: boğuk, tok
v0=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+'v50/yedek/s/ates_vz61.mp3','-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,np.float32).astype(float); v0=v0[max(0,int(np.argmax(np.abs(v0)>.2))-60):]
for v,h in enumerate((1.12,1.08,1.17)):                                                                              # Carl Gustav M45 (9 mm hafif makineli) + PPQ 9 mm çıtırtısı
    y=np.interp(np.arange(0,len(v0)-1,h),np.arange(len(v0)),v0); p=al('X_39P',v,.7,1.1); g=sz(y,'lowpass',150,3); g/=np.abs(g).max(); bitir('ates_uzi'+('' if not v else f'_{v+1}'),kat([(y/np.abs(y).max(),1,0),(sz(zarf(p,.004,.03),'highpass',2600),.55,0),(zarf(g,.03,.1),.28,.001),(yanki(sz(y,'lowpass',7000),.7,v+60),.1,.004)],.7))
# kafa vuruşu: kısa metalik tık. Gerçek kayıt değil: uyumsuz sönümlü sinüsler + 1,5 ms'lik vuruş gürültüsü
n=int(.16*SR); t=np.arange(n)/SR; R=np.random.default_rng(5); o=np.zeros(n)
for f,g,s in ((2380,.55,.030),(3570,1.,.024),(5210,.7,.017),(6890,.42,.011),(9100,.25,.007)): o+=g*np.sin(2*np.pi*f*t+.3)*np.exp(-t/s)
o+=sosfilt(butter(2,3000,'highpass',fs=SR,output='sos'),R.standard_normal(n))*np.exp(-t/.0015)*1.1; o[-900:]*=np.linspace(1,0,900); o*=np.minimum(1,t/.0002); o/=np.abs(o).max(); o=np.tanh(o*1.6)/np.tanh(1.6)*.92
p=D+'web/site/s/kafa_tik.mp3'; subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-b:a','96k',p],input=o.astype(np.float32).tobytes(),check=True); print('kafa_tik',os.path.getsize(p))

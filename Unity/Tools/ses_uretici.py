import numpy as np, scipy.signal as ss, scipy.io.wavfile as wf, os
SR=44100; rng=np.random.default_rng(7); OUT='out'; os.makedirs(OUT,exist_ok=True)
def t(d): return np.arange(int(SR*d))/SR
def noise(d): return rng.standard_normal(int(SR*d))
def bp(x,lo,hi,o=2): return ss.sosfilt(ss.butter(o,[lo,hi],'band',fs=SR,output='sos'),x)
def lp(x,f,o=2): return ss.sosfilt(ss.butter(o,f,'low',fs=SR,output='sos'),x)
def hp(x,f,o=2): return ss.sosfilt(ss.butter(o,f,'high',fs=SR,output='sos'),x)
def env(n,a,d): tt=np.arange(n)/SR; return np.minimum(tt/max(a,1e-4),1)*np.exp(-tt/d)
def reverb(x,amt=0.25,dec=0.6):
    ir=noise(dec)*np.exp(-t(dec)/(dec/5)); ir=lp(ir,4000); ir/=np.abs(ir).sum()/8
    y=np.convolve(x,ir)[:len(x)+int(SR*dec)]; z=np.zeros_like(y); z[:len(x)]=x
    return z+amt*y
def norm(x,p=0.9): return x/(np.abs(x).max()+1e-9)*p
def save(n,x,p=0.9):
    wf.write(f'{OUT}/{n}.wav',SR,(norm(x,p)*32767).astype(np.int16)); print(n, round(len(x)/SR,2))
def loopfade(x,f=0.15):
    n=int(SR*f); y=x[:-n].copy(); y[:n]=y[:n]*np.linspace(0,1,n)+x[-n:]*np.linspace(1,0,n); return y
def gun(name,crack=1.0,body=180,tail=0.9,bright=6000):
    d=1.4; n=int(SR*d)
    c=hp(noise(d),1500)*env(n,0.0003,0.012)*crack            # süpersonik çatlama
    b=bp(noise(d),60,bright)*env(n,0.0008,0.05)              # namlu patlaması
    th=np.sin(2*np.pi*body*t(d)*np.exp(-t(d)*6))*env(n,0.001,0.07)*1.4  # gövde gümbürtüsü
    sub=lp(noise(d),200,4)*env(n,0.002,0.18)*2.5
    x=c+b+th+sub; x=np.tanh(x*2.2)
    x=reverb(x,0.55*tail,1.2); save(name,x[:int(SR*1.5)])
gun('ates_m416',1.0,170,1.0,7000); gun('ates_akm',1.2,130,1.1,5000); gun('ates_m16',0.9,190,0.9,8000)
gun('ates_tabanca',0.6,240,0.6,6000); gun('ates_keskin',1.6,90,1.6,6000)
gun('ates_makineli',1.3,110,1.2,5000)
# pompalı: daha kalın
d=1.5;n=int(SR*d); x=np.tanh((lp(noise(d),1800)*env(n,0.001,0.09)*3+np.sin(2*np.pi*80*t(d))*env(n,0.002,0.12)*2)*2); save('ates_pompali',reverb(x,0.6,1.3)[:int(SR*1.6)])
def click(f=3000,d=0.02,amp=1): n=int(SR*d); return bp(noise(d),f*0.6,min(f*1.6,20000))*env(n,0.0002,d/4)*amp
def place(buf,x,at): i=int(at*SR); buf[i:i+len(x)]+=x[:len(buf)-i]
r=np.zeros(int(SR*2.2)); place(r,click(2500,0.04,1),0.05); place(r,click(1200,0.06,.8),0.12); place(r,click(900,0.08,1.2),0.9); place(r,click(3500,0.03,1),1.0); place(r,click(2000,0.05,1.3),1.6); place(r,click(4500,0.03,1),1.7)
save('sarjor_degistir',reverb(r,0.15,0.3))
save('bos_tetik',reverb(np.concatenate([click(5000,0.03,1),np.zeros(2000)]),0.1,0.2))
# patlama
d=3.5;n=int(SR*d); x=lp(noise(d),900,4)*env(n,0.004,0.6)*3+np.sin(2*np.pi*45*t(d)*np.exp(-t(d)))*env(n,0.01,0.5)*3+hp(noise(d),2000)*env(n,0.001,0.05)
x=np.tanh(x*1.5); save('patlama',reverb(x,0.5,2.0)[:int(SR*4)])
d=0.25;n=int(SR*d); save('bomba_sekme',bp(noise(d),800,3000)*env(n,0.0005,0.03)+np.sin(2*np.pi*1400*t(d))*env(n,0.0005,0.04)*0.5)
# helikopter rotor (döngü)
d=4.15; tt=t(d); rate=5.0*4/ (1)  # 4 pala ~ 20 Hz darbe
pulse=(0.5+0.5*np.sin(2*np.pi*20*tt))**6
x=lp(noise(d),700,4)*pulse*2+np.sin(2*np.pi*40*tt)*pulse*0.6+bp(noise(d),2000,5000)*0.08+np.sin(2*np.pi*340*tt)*0.05
save('helikopter_motor',loopfade(x),0.8)
# nakliye uçağı (4 pervaneli turboprop döngü)
x=lp(noise(d),500,4)*1.2+sum(np.sin(2*np.pi*f*tt+rng.random()*6)*a for f,a in [(68,0.5),(136,0.35),(204,0.2),(272,0.12),(1150,0.04)])
x*= (1+0.15*np.sin(2*np.pi*0.7*tt)); save('ucak_motor',loopfade(x),0.8)
def engine(name,rpmhz,harsh):
    tt=t(d); ph=2*np.pi*rpmhz*tt; x=np.zeros_like(tt)
    for k,a in [(1,1),(2,0.6),(3,0.35),(4,0.25),(6,0.12)]: x+=a*np.sign(np.sin(k*ph))*(0.3 if k>1 else 1)*0.4+a*np.sin(k*ph)
    x=lp(x,1200)+lp(noise(d),400)*harsh; save(name,loopfade(x),0.75)
engine('araba_motor',38,0.4); engine('kamyon_motor',24,0.8); engine('zirhli_motor',28,0.9)
d=1.2;n=int(SR*d); save('carpma',np.tanh((lp(noise(d),2500)*env(n,0.001,0.12)*2+bp(noise(d),3000,9000)*env(n,0.002,0.3)*0.4)*2))
# zombi inlemesi (formant)
def groan(name,f0,dur,seed):
    g=np.random.default_rng(seed); tt=t(dur); f=f0*(1+0.15*np.sin(2*np.pi*g.uniform(1,3)*tt))+g.standard_normal(len(tt)).cumsum()*0.002
    src=ss.sawtooth(2*np.pi*np.cumsum(f)/SR)+0.6*noise(dur)
    x=bp(src,300,900)*1.2+bp(src,1000,1500)*0.6+bp(src,2300,2800)*0.3
    save(name,x*env(len(tt),0.25,dur*0.6),0.8)
groan('zombi_1',85,1.8,1); groan('zombi_2',70,2.2,2); groan('zombi_3',110,1.4,3)
d=0.5;n=int(SR*d); save('zombi_saldiri',np.tanh(bp(ss.sawtooth(2*np.pi*150*t(d))+noise(d),400,2500)*env(n,0.01,0.15)*3))
# köpek havlaması
def bark(name,f0,seed):
    d=0.35;tt=t(d);f=f0*(1+0.6*np.exp(-tt*25)); src=ss.sawtooth(2*np.pi*np.cumsum(f)/SR)+0.4*noise(d)
    x=bp(src,500,1400)+bp(src,1800,3200)*0.5; save(name,reverb(x*env(len(tt),0.005,0.07),0.2,0.4),0.85)
bark('kopek_havla_1',420,1); bark('kopek_havla_2',360,2)
# ayak sesleri
for i,(lo,hi,dd) in enumerate([(100,1500,0.03),(150,2200,0.025),(80,900,0.04)]):
    d=0.18;n=int(SR*d); save(f'adim_{i+1}',bp(noise(d),lo,hi)*env(n,0.002,dd)+bp(noise(d),2000,6000)*env(n,0.001,0.01)*0.3,0.6)
# mermi çarpmaları
d=0.3;n=int(SR*d); save('carpma_beton',bp(noise(d),800,5000)*env(n,0.0005,0.03)+lp(noise(d),1000)*env(n,0.001,0.06)*0.5,0.7)
save('carpma_metal',(np.sin(2*np.pi*2300*t(d))+np.sin(2*np.pi*3700*t(d))*0.6)*env(n,0.0005,0.06)+hp(noise(d),3000)*env(n,0.0005,0.01),0.6)
save('carpma_et',lp(noise(d),800)*env(n,0.002,0.04),0.6)
d=0.45;n=int(SR*d); tt=t(d); save('mermi_vizilti',bp(noise(d),2500,7000)*np.exp(-((tt-0.15)/0.05)**2),0.5)
# kapı
d=0.9;tt=t(d); cr=bp(ss.sawtooth(2*np.pi*(300+200*tt)*tt)+0.3*noise(d),400,2500)*np.exp(-((tt-0.35)/0.25)**2)
save('kapi_ac',cr+np.concatenate([np.zeros(int(SR*0.75)),click(800,0.15,2)])[:len(cr)],0.7)
# ortam: rüzgâr ve yağmur döngüleri
d=6.15;tt=t(d); w=bp(noise(d),150,900)*(0.6+0.4*np.sin(2*np.pi*0.18*tt)); save('ruzgar',loopfade(w),0.5)
rr=hp(noise(d),3000)*0.4+lp(noise(d),600)*0.3
drops=np.zeros(len(tt)); idx=rng.integers(0,len(tt)-500,900)
for i in idx: drops[i:i+300]+=bp(noise(300/SR),2000,8000)*np.exp(-np.arange(300)/40)*rng.uniform(.2,1)
save('yagmur',loopfade(rr+drops),0.5)
# uzak savaş ortamı
amb=bp(noise(d),80,500)*0.3
for k in range(7):
    at=rng.uniform(0.2,5.5); i=int(at*SR); s=lp(noise(1),600)*env(SR,0.003,0.15)*rng.uniform(.3,1)
    amb[i:i+SR]+=s[:len(amb)-i]
save('uzak_savas',loopfade(reverb(amb,0.6,1.5)[:len(tt)]),0.5)
# füze ıslığı + uyarı
d=3;tt=t(d); save('fuze_islik',np.sin(2*np.pi*np.cumsum(2200-1400*tt/d)/SR)*np.minimum(tt/2,1)*0.7+hp(noise(d),3000)*0.1*tt,0.6)
d=1;tt=t(d); save('uyari',np.sign(np.sin(2*np.pi*880*tt))*(np.sin(2*np.pi*4*tt)>0)*0.5,0.4)
d=0.35;n=int(SR*d); save('bicak',bp(noise(d),2000,9000)*np.exp(-((t(d)-0.1)/0.04)**2),0.6)
save('esya_al',np.concatenate([click(3000,0.03,1),np.zeros(800),click(4500,0.03,1)]),0.5)
save('iyiles',bp(noise(1.5),300,3000)*(0.5+0.5*np.sin(2*np.pi*6*t(1.5)))*env(int(SR*1.5),0.05,0.6),0.5)
d=2.5;n=int(SR*d); save('parasut_ac',bp(noise(d),100,1500)*env(n,0.01,0.4)+lp(noise(d),300)*0.3*env(n,0.2,1.2),0.7)

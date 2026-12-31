# Butun sesler burada sentezlenir (hazir kayit yok)
import numpy as np, wave, os
K=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Ses/'; os.makedirs(K,exist_ok=True); H=32000; R=np.random.default_rng(9)
def t(s): return np.arange(int(s*H))/H
def gur(s): return R.normal(0,1,int(s*H))
def alt(x,f,q=1):
    F=np.fft.rfft(x); w=np.fft.rfftfreq(len(x),1/H); return np.fft.irfft(F/(1+(w/f)**(2*q))**.5,len(x))
def ust(x,f,q=1): 
    F=np.fft.rfft(x); w=np.fft.rfftfreq(len(x),1/H); return np.fft.irfft(F*((w/f)**q/(1+(w/f)**(2*q))**.5),len(x))
def bant(x,a,b,q=2): return ust(alt(x,b,q),a,q)
def zar(s,a,d,p=1): x=t(s); return np.minimum(1,x/max(a,1e-5))*np.exp(-x/d)**p
def ek(x,y,at=0,g=1): i=int(at*H); n=min(len(y),len(x)-i); x[i:i+n]+=y[:n]*g; return x
def yankı(x,s=.5,g=.25,d=.18,lp=2500): u=np.zeros(len(x)+int(s*H)); u[:len(x)]=x; h=alt(gur(s)*np.exp(-t(s)/d),lp); h/=np.sqrt((h*h).sum()); n=len(u); y=np.fft.irfft(np.fft.rfft(x,2*n)*np.fft.rfft(h,2*n),2*n)[:n]; return u+y*g
def yaz(ad,x,tepe=.9,don=False):
    x=x-x.mean(); x=np.tanh(x/np.abs(x).max()*1.3); x=x/np.abs(x).max()*tepe
    if not don: n=min(len(x),int(.02*H)); x[-n:]*=np.linspace(1,0,n)
    w=wave.open(K+ad+'.wav','wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(H); w.writeframes((x*32767).astype('<i2').tobytes()); w.close()
def don(x,n=.25): k=int(n*H); r=np.linspace(0,1,k); y=x[:-k].copy(); y[:k]=x[:k]*np.sqrt(r)+x[-k:]*np.sqrt(1-r); return y
def silah(s,vur,ses,kuy,pes):
    x=np.zeros(int(s*H)); ek(x,ust(gur(.03),2500)*zar(.03,.0003,.004),0,1.3); ek(x,bant(gur(s),300,ses)*zar(s,.0008,vur),0,1.6); ek(x,np.sin(2*np.pi*pes*t(.18)*np.exp(-t(.18)*5))*zar(.18,.001,.035),0,1.8); ek(x,alt(gur(s),700)*zar(s,.004,kuy),0,.9); return x
for i in range(3): yaz(f'Tufek{i+1}',yankı(silah(.35,.022+.003*i,5200+500*i,.07,118-6*i),.6,.35))
yaz('TufekUzak',alt(yankı(silah(.4,.03,1800,.12,90),1.1,.9,.35,900),1500),.8); yaz('Tabanca',yankı(silah(.28,.016,6500,.045,165),.5,.3))
def patla(s,p,k): x=np.zeros(int(s*H)); ek(x,gur(.05)*zar(.05,.0004,.012),0,1.4); ek(x,np.sin(2*np.pi*p*t(s)*np.exp(-t(s)*1.6))*zar(s,.002,.28),0,2.2); ek(x,alt(gur(s),900)*zar(s,.006,k),0,2.4); ek(x,bant(gur(s),1500,6000)*zar(s,.05,.35)*(R.random(int(s*H))>.985),.1,3.5); return x
yaz('Patlama',yankı(patla(1.9,62,.42),1.0,.5,.4,900)); yaz('PatlamaUzak',alt(yankı(patla(2.0,45,.6),1.2,.8,.5,500),500))
x=np.zeros(int(.9*H)); 
for i in range(16): f=R.uniform(2200,7000); ek(x,np.sin(2*np.pi*f*t(.12))*zar(.12,.0005,.022),R.uniform(0,.09),R.uniform(.2,1))
ek(x,ust(gur(.2),3000)*zar(.2,.001,.03),0,1); ek(x,alt(gur(.85),1400)*zar(.85,.12,.25),.04,1.6); yaz('CamKir',x)
yaz('SisCik',bant(gur(2.6),1200,7000)*zar(2.6,.04,.9),.5)
def ates(s): x=alt(gur(s),420)*1.4+bant(gur(s),500,2500)*.35*(1+.6*alt(gur(s),6)*60/3); [ek(x,ust(gur(.012),2000)*zar(.012,.0002,.003),R.uniform(0,s-.05),R.uniform(.5,2.6)) for _ in range(int(s*16))]; return x
yaz('Ates',don(ates(4.3)),.5,True)
def adim(z,p,k): x=np.zeros(int(.22*H)); ek(x,alt(gur(.1),z)*zar(.1,.002,.018),0,1.5); ek(x,np.sin(2*np.pi*p*t(.08))*zar(.08,.001,.016),0,.9); ek(x,bant(gur(.16),1800,6500)*zar(.16,.01,.03)*(R.random(int(.16*H))>k),.015,2.2); return x
for i in range(4): yaz(f'Adim{i+1}',adim(900+120*i,95+7*i,.90),.55)
def tik(f,d,s=.09): return (np.sin(2*np.pi*f*t(s))*.5+np.sin(2*np.pi*f*2.73*t(s))*.35+ust(gur(s),2500)*.6)*zar(s,.0004,d)
x=np.zeros(int(1.9*H)); ek(x,tik(1500,.012),.12); ek(x,bant(gur(.25),700,3000)*zar(.25,.05,.08),.15,.5); ek(x,tik(900,.02),1.02,1.2); ek(x,alt(gur(.08),500)*zar(.08,.001,.02),1.02,1.6); ek(x,tik(1900,.012),1.48); ek(x,tik(1300,.02),1.6,1.3); yaz('Sarjor',x,.6)
yaz('Bos',tik(2300,.006,.06),.4); x=np.zeros(int(.3*H)); ek(x,bant(gur(.22),900,5000)*np.sin(np.pi*np.minimum(1,t(.22)/.22))**2,0); yaz('Bicak',x,.45); x=np.zeros(int(.5*H)); ek(x,tik(2600,.02),0); ek(x,bant(gur(.3),500,2600)*np.sin(np.pi*np.minimum(1,t(.3)/.3))**2,.12,.9); yaz('BombaAt',x,.5)
for i in range(3): x=np.zeros(int(.3*H)); ek(x,ust(gur(.05),1800)*zar(.05,.0003,.007),0,1.5); ek(x,alt(gur(.2),1200)*zar(.2,.001,.03),0); [ek(x,ust(gur(.02),2500)*zar(.02,.0003,.004),R.uniform(.03,.2),.5) for _ in range(5)]; yaz(f'Seken{i+1}',x,.5)
x=np.zeros(int(.35*H)); f=3200*np.exp(-t(.3)*2.2); ek(x,np.sin(2*np.pi*np.cumsum(f)/H)*zar(.3,.004,.07),0,1); ek(x,ust(gur(.03),3000)*zar(.03,.0003,.005),0); yaz('Vizilti',x,.35)
x=np.zeros(int(.2*H)); ek(x,alt(gur(.12),700)*zar(.12,.001,.025),0,1.5); ek(x,np.sin(2*np.pi*130*t(.1))*zar(.1,.001,.02),0); yaz('Isabet',x,.6)
yaz('Vurdun',np.sin(2*np.pi*1750*t(.07))*zar(.07,.0008,.014)+ust(gur(.07),4000)*zar(.07,.0003,.004)*.5,.4); x=np.zeros(int(.25*H)); ek(x,np.sin(2*np.pi*1250*t(.1))*zar(.1,.001,.02),0); ek(x,np.sin(2*np.pi*1900*t(.14))*zar(.14,.001,.03),.055); yaz('Oldurdun',x,.45)
def heli(s): z=t(s); f=17.; v=((z*f)%1); w=np.exp(-v*9)*np.minimum(1,v*40); return alt(gur(s),260)*w*5+np.sin(2*np.pi*34*z)*w*1.6+bant(gur(s),350,1900)*(.25+.6*w)+(np.sin(2*np.pi*1480*z)+.6*np.sin(2*np.pi*2210*z))*.05
yaz('Helikopter',don(heli(3+4/17+.25),.25)[:int(3*H)],.8,True)
def motor(s): z=t(s); return sum(np.sin(2*np.pi*31*k*z+k*k)*(1/k**.8) for k in range(1,14))*(1+.25*np.sin(2*np.pi*15.5*z))+alt(gur(s),300)*1.5
yaz('Motor',don(motor(2.0),.5-.0),.5,True)
def ruz(s): z=t(s); m=1+.55*np.sin(2*np.pi*z/s*2)+.25*np.sin(2*np.pi*z/s*5+1); return bant(gur(s),120,650)*m*1.2+bant(gur(s),900,1800)*.12*m
yaz('Ruzgar',don(ruz(8.0),1.0),.35,True)
def nota(l,s=.5,d=.12): 
    x=np.zeros(int(s*H)); [ek(x,(np.sin(2*np.pi*f*t(.4))+.3*np.sin(4*np.pi*f*t(.4)))*zar(.4,.004,d),a,g) for f,a,g in l]; return x
yaz('Dugme',nota([(900,0,1)],.12,.018),.3); yaz('Al',nota([(660,0,1),(990,.07,1)],.4,.05),.35); yaz('Cozuldu',nota([(523,0,1),(659,.1,1),(784,.2,1)],.8),.4); yaz('Kurtuldu',nota([(523,0,1),(659,.12,1),(784,.24,1),(1047,.36,1.2)],1.1,.2),.45); yaz('Kotu',nota([(330,0,1),(262,.18,1),(196,.36,1.2)],1.1,.2),.45); yaz('Telsiz',bant(gur(.22),700,3200)*zar(.22,.004,.08)+nota([(1150,0,.3)],.22,.03)[:int(.22*H)],.3); yaz('GeceGozlugu',np.sin(2*np.pi*np.cumsum(900+3400*(1-np.exp(-t(.7)*5)))/H)*zar(.7,.02,.2)*.6+nota([(2100,.02,.6)],.7,.02),.3)
x=np.zeros(int(1.2*H)); [ek(x,np.sin(2*np.pi*58*t(.2))*zar(.2,.006,.045),a,g) for a,g in((0,1),(.24,.7))]; yaz('Kalp',x,.7)
x=np.zeros(int(.7*H)); ek(x,bant(gur(.6),400,2400)*np.sin(np.pi*np.minimum(1,t(.6)/.6))*(.5+.5*np.sin(2*np.pi*11*t(.6))),0); yaz('Sargi',x,.35)
print(len(os.listdir(K)),sum(os.path.getsize(K+f) for f in os.listdir(K))//1024,'KB')

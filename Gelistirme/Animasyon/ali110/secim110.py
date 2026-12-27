# (110) seçilen kayıtlar → web/ali110.js (yeni set) ve web/ali110q.js (panelden seçilebilen Quaternius seti). Kullanım uret110.py ile aynı, [4] çıktı klasörü, [6] eski npz klasörü yoksa '-'
import sys
exec(compile(open(__file__.rsplit('/',1)[0]+'/uret110.py').read().split("\nif __name__==")[0],'uret110','exec'))
EK=['2']
def adla():
    for k in list(C):
        if re.search(r'_[FBLR]+$',k): m=re.match(r'(.*?)(#(\d))?_([FBLR]+)$',k); C[f'{m[1]}_{m[4]}{m[3] or EK[0]}']=C.pop(k)
def set_(M,b,k,c,UB=None):
    L,R=M['sB'],M['sA']
    for p,F,B in((b,'yF','yB'),(k,'kF','pB')):
        if not p: continue
        yon(p+'_F',M[F],0); yon(p+'_FL',M[F],45,8); yon(p+'_FR',M[F],-45,-8); yon(p+'_B',M[B],180); yon(p+'_BL',M[B],135,-8); yon(p+'_BR',M[B],-135,8)
        if p==b: yon(p+'_L',M['yF'],90,22); yon(p+'_R',M['yF'],-90,-22) # yavaş yan adım: koşu hızındaki yan kayıt yavaşlatılınca havada asılı kalıyor
        else: yon(p+'_L',L,90,-20); yon(p+'_R',R,-90,-20)
    for p,u in c:
        for y,k,g,b in(('F','cF',0,0),('FL','cF',45,8),('FR','cF',-45,-8),('L','cL',90,-20),('R','cR',-90,-20),('BL','cL',135,-14),('BR','cR',-135,-14),('B','cR',180,0)): yon(p+'_'+y,M[k],g,b,ust=u)
YOL=sys.argv[4]; BAS="// SON CEPHE – (110) %s Üretim: Gelistirme/Animasyon/ali110/secim110.py. Elle düzenlenmez. Biçim ali100.js ile aynı (d: gidiş yönü, derece, + sol).\nexport const %s = "
def kaydet(ad,ac): 
    global C; adla(); open(f'{YOL}/{ad.lower()}.js','w').write(BAS%(ac,ad)+json.dumps(C,separators=(',',':'))+';\n'); print('==',ad,len(C),'kayıt'); C.clear()
M={k:tab('m_'+n) for k,n in dict(yF='walk_forward',yB='walk_backward',kF='run_forward',sA='strafe_left',sB='strafe_right',cF='crouch_walk_forward',cL='crouch_strafe_left',cR='crouch_strafe_right',pB='pistol_run_backward').items()}
UB,_=al('q_Crouch_Idle_Loop'); UB=duzUst(UB); set_(M,'Ali_Yuru','Ali_Kos',[('Ali_Crouch_Walk',None),('Ali_Crouch_Walk#4',UB)])
ucus('Ali_KosZipla2',[('m_jump_forward',4,16)],16); inis('Ali_KosInis2','m_jump_forward',16,25,12,True); ucus('Ali_Zipla2',[('m_rifle_jump_in_place',19,32)],18); inis('Ali_Inis2','m_rifle_jump_in_place',32,52,20)
kaydet('ALI110','Ali’nin silahlı yürüme, koşma, zıplama ve eğilme hareketleri: fpp-tpp-shooter-starter paketindeki Mixamo (Adobe) kayıtlarından; silahsız eğilmenin üst gövdesi Quaternius UAL (CC0).')
EK[0]='3'
for p,n,e in(('Ali_Yuru','Walk_Loop',0),('Ali_Kos','Jog_Fwd_Loop',0),('Ali_Depar','Sprint_Loop',0)):
    Q,h,T,yol=tab('q_'+n); P=fk(Q,h); hz=[]
    for s in('Left','Right'): q=P[s+'_Toes']; a=q[:,1]<np.percentile(q[:,1],25); hz+=list(-np.gradient(np.r_[q[-1:,2],q[:,2],q[:1,2]])[1:-1][a]*K/T)
    kay=(Q,h,T,np.array([0,0,np.median(hz)*T]))
    for y,a in YON.items():
        if abs(a)<=90: yon(p+'_'+y,kay,a,a*.35)
kaydet('ALI110Q','Panelden seçilebilen ikinci set: Quaternius Universal Animation Library (CC0), ecctrl paketinden.')

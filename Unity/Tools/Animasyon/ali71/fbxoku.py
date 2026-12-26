import struct,zlib
import numpy as np
H,B=25,"<QQQB"   # 7.5+ sürüm 64 bit, eskisi 32 bit başlık (oku() sürüme göre seçer)
def prop(b,p):
    t=chr(b[p]); p+=1
    if t in 'YCILFD':
        f={'Y':'<h','C':'<?','I':'<i','L':'<q','F':'<f','D':'<d'}[t]; n=struct.calcsize(f); return struct.unpack(f,b[p:p+n])[0],p+n
    if t in 'SR': n=struct.unpack('<I',b[p:p+4])[0]; return b[p+4:p+4+n],p+4+n
    n,e,c=struct.unpack('<III',b[p:p+12]); p+=12; d=b[p:p+c]
    if len(d)<c: raise EOFError
    if e: d=zlib.decompress(d)
    return np.frombuffer(d,{'f':'<f4','d':'<f8','l':'<i8','i':'<i4','b':'?'}[t],n),p+c
def dugum(b,o,kesik):
    if o+H>len(b): kesik.append(o); return None,o
    e,n,pl,nl=struct.unpack(B,b[o:o+H])
    if e==0: return None,o+H
    ad=b[o+H:o+H+nl].decode('latin1'); p=o+H+nl; P=[]; C=[]; q=p+pl
    try:
        for _ in range(n): v,p=prop(b,p); P.append(v)
    except (EOFError,struct.error,IndexError): kesik.append((o,ad)); return (ad,P,C,True),len(b)
    tam=e<=len(b)
    while q<min(e,len(b)):
        c,q=dugum(b,q,kesik)
        if c is None: break
        C.append(c)
    return (ad,P,C,not tam),(e if tam else len(b))
def oku(f):
    global H,B
    b=open(f,"rb").read(); o=27; K=[]; R=[]; H,B=(25,"<QQQB") if struct.unpack("<I",b[23:27])[0]>=7500 else (13,"<IIIB")
    while o<len(b):
        d,o=dugum(b,o,K)
        if d is None: break
        R.append(d)
    return R,K

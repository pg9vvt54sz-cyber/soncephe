import struct,zlib,sys,os
def oku(p):
    d=open(p,'rb').read(); 
    def dugum(o):
        e,n,l=struct.unpack_from('<III',d,o); nl=d[o+12]; ad=d[o+13:o+13+nl].decode('latin1'); o+=13+nl
        if e==0: return None,o
        P=[]
        for _ in range(n):
            t=chr(d[o]); o+=1
            if t in 'SR': k,=struct.unpack_from('<I',d,o); v=d[o+4:o+4+k]; o+=4+k; v=v.decode('latin1') if t=='S' else v
            elif t in 'YCIFDL': f={'Y':'<h','C':'<b','I':'<i','F':'<f','D':'<d','L':'<q'}[t]; v,=struct.unpack_from(f,d,o); o+=struct.calcsize(f)
            else:
                k,en,cl=struct.unpack_from('<III',d,o); v=None; o+=12+(cl if en else k*{'f':4,'d':8,'i':4,'l':8,'b':1}[t])
            P.append(v)
        C=[]
        while o<e:
            c,o=dugum(o)
            if c is None: break
            C.append(c)
        return (ad,P,C),e
    o=27; R=[]
    while o<len(d)-13:
        c,o=dugum(o)
        if c is None: break
        R.append(c)
    return R
if __name__=='__main__':
    for p in sys.argv[1:]:
        R=oku(p); print('##',os.path.basename(p),[r[0] for r in R])
        for r in R:
            if r[0]=='Objects': print([(c[1][0][:40],c[1][1]) for c in r[2] if c[0]=='Model'][:90]); print({c[0] for c in r[2]})
            if r[0]=='Takes':
                for t in r[2]:
                    if t[0]=='Take': print('TAKE',t[1],[ (x[0],x[1]) for x in t[2] if x[0] in('FileName','LocalTime','ReferenceTime')], sum(1 for x in t[2] if x[0]=='Model'))

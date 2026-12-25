import json,numpy as np,sys
D='/tmp/claude-0/s/063057783081/scratchpad/web/site/harita/'
J=json.load(open(D+'canakkale.json')); u=np.frombuffer(open(D+'canakkale.bin','rb').read(),np.uint8); N=J['N']; NN=N*N
d=(u[:NN].astype(np.int32)|(u[NN:2*NN].astype(np.int32)<<8)).reshape(N,N)
H=np.cumsum(d,axis=1)&0xffff; H=np.where(H>32767,H-65536,H)/64
MN=J['MN']; m=u[2*NN:2*NN+4*MN*MN].reshape(4,MN,MN); mac=np.cumsum(m,axis=2)&255

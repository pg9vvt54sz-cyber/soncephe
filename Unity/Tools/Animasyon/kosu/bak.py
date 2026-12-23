import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v27/kosu'); from iskelet import *
S='/tmp/claude-0/s/063057783081/scratchpad/web/site/mj/'
for k in ['Erkek','Askim','Can','Elif','Mert','Tererist']:
    H=Hedef(S+k+'.json'); p=lambda n:H.dp[H.ad[n]]; d=lambda a,b:np.linalg.norm(p(a)-p(b))
    if k=='Erkek':
        for a in H.sira: i=H.ad[a]; print(a,H.N[H.ust[i]].get('name'),np.round(H.dp[i],3),np.round(H.dq[i],2),np.round(H.ds[i],3)[0])
    print(k,len(H.sk),'uyluk',round(d('Left_UpperLeg','Left_LowerLeg'),3),'baldir',round(d('Left_LowerLeg','Left_Foot'),3),'ayak',round(d('Left_Foot','Left_Toes'),3),'kalca y',p('Hips').round(3),'bas',p('Head').round(3),'parmak y',p('Left_Toes').round(3),'bilek',p('Left_Foot').round(3))

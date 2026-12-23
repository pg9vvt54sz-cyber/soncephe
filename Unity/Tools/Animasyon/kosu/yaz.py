import json,re
C=json.load(open('klip.json')); p='/tmp/claude-0/s/063057783081/scratchpad/web/site/kosuklip.js'; t=open(p).read()
i=t.index('export const KLIP = {'); j=t.index('\nconst ac = b'); ks=','.join(f"{a}: {json.dumps(v,separators=(',',':'))}" for a,v in C['klip'].items()); open(p,'w').write(t[:i]+'export const KLIP = { '+ks+' };'+t[j:])

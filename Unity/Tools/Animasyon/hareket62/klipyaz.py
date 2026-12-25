import json; S='/tmp/claude-0/s/063057783081/scratchpad/'; W=S+'web/site/klip62.js'; s=open(W).read(); i=s.index('export const KLIP = ')
open(W,'w').write(s[:i]+'export const KLIP = '+json.dumps(json.load(open(S+'v62/A/klip62.json')),separators=(',',':')).replace('"},"','"},\n"')+';\n')

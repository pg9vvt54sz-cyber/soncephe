import json,hashlib,base64,os
F='/root/.claude/projects/-home-user/a5c97f65-7a67-534c-9e37-8c900ebd1c8c.jsonl'; n=0
def gez(o,yol=''):
    if isinstance(o,dict):
        if o.get('type')=='image' and isinstance(o.get('source'),dict): yield yol,o
        else:
            for k,v in o.items(): yield from gez(v,yol+'.'+k)
    elif isinstance(o,list):
        for i,v in enumerate(o): yield from gez(v,yol+f'[{i}]')
for i,l in enumerate(open(F)):
    try: d=json.loads(l)
    except: continue
    t=d.get('type'); ts=d.get('timestamp','')
    if ts<'2026-12-24T13:20': continue
    if t in('user','queue-operation','attachment'):
        s=json.dumps(d,ensure_ascii=False)
        if 'tool_result' in s[:3000] and t=='user': continue
        G=list(gez(d)); 
        if G or 'Çanakkale yazsın' in s or 'yeşimler' in s or '8 görselleri' in s or '.png' in s[:4000] and t!='user': print(i,ts,t,len(G),[ (y[-40:],hashlib.md5(json.dumps(g['source'])[:4000].encode()).hexdigest()[:6],len(json.dumps(g))) for y,g in G][:10], s[:0])

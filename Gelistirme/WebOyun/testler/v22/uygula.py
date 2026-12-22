import json,sys
hedef=sys.argv[1]
for l in open('/root/.claude/projects/-home-user/a5c97f65-7a67-534c-9e37-8c900ebd1c8c.jsonl'):
    if hedef not in l: continue
    d=json.loads(l)
    for b in (d.get('message') or {}).get('content') or []:
        if isinstance(b,dict) and b.get('type')=='tool_use' and b['input'].get('description')==hedef:
            sys.stdout.write(b['input']['command'].split("python3 - <<'EOF'\n",1)[1].split("\nEOF\n",1)[0]); sys.exit()

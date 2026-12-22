W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'; import re
h=open(W+'index.html',encoding='utf-8').read()
h=h.replace('https://fonts.googleapis.com/css2','http://127.0.0.1:1/css2').replace('href="https://fonts.googleapis.com"','href="http://127.0.0.1:1"')
h=re.sub(r'<script type="importmap">.*?</script>','<script type="importmap">{"imports":{"three":"./lib/three.module.js","three/addons/":"./lib/x/"}}</script>',h)
open(W+'test.html','w',encoding='utf-8').write(h)

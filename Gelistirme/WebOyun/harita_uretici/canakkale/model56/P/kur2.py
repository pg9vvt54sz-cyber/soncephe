W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
s=open(W+'game.js').read(); a="if (TEST) window.__scL = { HAVAN,"; assert s.count(a)==1
open(W+'game.js','w').write(s.replace(a,"if (TEST) window.__scL = { SALON, HAVAN,"))

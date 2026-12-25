p='/tmp/claude-0/s/063057783081/scratchpad/web/site/gemi56.js'; s=open(p).read()
def d(a,b):
    global s; assert s.count(a)==1,a; s=s.replace(a,b)
d("vertexColors: true }); m.onBeforeCompile","vertexColors: true, emissive: 0xffffff, emissiveMap: harita, emissiveIntensity: .13 /* güneşe karşı da ayrıntısı seçilsin */ }); m.onBeforeCompile")
d("float q = smoothstep(1., .1, r + (n - .5) * .5) * vA; E = mix(vec3(1., .34, .06), vec3(1., .88, .58), q) * q * 2.2; a = q * .2; }","float q = smoothstep(1., 0., r + (n - .5) * .7) * vA; E = mix(vec3(1., .27, .03), vec3(1., .74, .36), q * q) * q * 1.35; a = q * .55; }")
d("a = smoothstep(2.6 + smoothstep(20., 56., z) * 2.4, -.2, d + (n - .5) * 3.2) * (.34 + .5 * smoothstep(18., 54., z)); }","a = smoothstep(3.2 + smoothstep(20., 56., z) * 3., -.2, d + (n - .5) * 3.4) * (.52 + .4 * smoothstep(18., 54., z)); }")
open(p,'w').write(s)

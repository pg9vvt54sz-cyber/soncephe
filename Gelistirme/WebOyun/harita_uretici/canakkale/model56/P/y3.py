s=open('garaj.py').read()
def R(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:80]); s=s.replace(a,b)
R("m3=karaM('kara3',.0045,.62,1.0,.42)","m3=karaM('kara3',.0045,.66,1.2,.30)"); R("h.inputs['B'].default_value=(.085,.19,.30,1)","h.inputs['B'].default_value=(.035,.085,.13,1)")
R("def gunes(","""# kameranın gördüğü gök: açık mavi geçiş + ufka yakın küme bulutlar
def tn(t,**k):
    n=T.nodes.new(t)
    for a,v_ in k.items():
        if a.startswith('_'): n.inputs[a[1:].replace('_',' ')].default_value=v_
        else: setattr(n,a,v_)
    return n
def tb(a,b_): T.links.new(a,b_)
sz=tn('ShaderNodeSeparateXYZ'); tb(tc.outputs['Generated'],sz.inputs[0]); gr=tn('ShaderNodeValToRGB'); e=gr.color_ramp.elements; e[0].position=0; e[0].color=(.42,.70,.93,1); e[1].position=.34; e[1].color=(.018,.12,.46,1); q=e.new(.05); q.color=(.27,.58,.90,1); q=e.new(.14); q.color=(.085,.34,.76,1); tb(sz.outputs['Z'],gr.inputs['Fac'])
mm_=tn('ShaderNodeMapping'); mm_.inputs['Scale'].default_value=(5.5,5.5,17); mm_.inputs['Location'].default_value=(float(os.environ.get('BX','3.1')),1.7,.35); tb(tc.outputs['Generated'],mm_.inputs[0]); nb=tn('ShaderNodeTexNoise',_Scale=1.35,_Detail=9.,_Roughness=.60); tb(mm_.outputs[0],nb.inputs['Vector'])
zf=tn('ShaderNodeValToRGB'); e=zf.color_ramp.elements; e[0].position=0; e[0].color=(.02,)*3+(1,); e[1].position=.30; e[1].color=(-.0,)*3+(1,); q=e.new(.045); q.color=(.10,)*3+(1,); q=e.new(.12); q.color=(.05,)*3+(1,); tb(sz.outputs['Z'],zf.inputs['Fac'])
sm=tn('ShaderNodeMath',operation='ADD'); tb(nb.outputs['Fac'],sm.inputs[0]); tb(zf.outputs['Color'],sm.inputs[1]); br=tn('ShaderNodeMapRange'); br.interpolation_type='SMOOTHSTEP'; br.inputs['From Min'].default_value=.60; br.inputs['From Max'].default_value=.735; br.inputs['To Max'].default_value=.93; tb(sm.outputs[0],br.inputs['Value'])
bc=tn('ShaderNodeMix',data_type='RGBA'); bc.inputs['A'].default_value=(.66,.78,.90,1); bc.inputs['B'].default_value=(1.05,1.03,.99,1); tb(br.outputs['Result'],bc.inputs['Factor']); go=tn('ShaderNodeMix',data_type='RGBA'); tb(br.outputs['Result'],go.inputs['Factor']); tb(gr.outputs['Color'],go.inputs['A']); tb(bc.outputs['Result'],go.inputs['B'])
bg2=tn('ShaderNodeBackground'); tb(go.outputs['Result'],bg2.inputs['Color']); bg2.inputs['Strength'].default_value=1.25; mxs=tn('ShaderNodeMixShader'); tb(lp.outputs['Is Camera Ray'],mxs.inputs[0]); tb(bgn.outputs[0],mxs.inputs[1]); tb(bg2.outputs[0],mxs.inputs[2]); tb(mxs.outputs[0],T.nodes['World Output'].inputs['Surface'])
def gunes(""")
open('garaj.py','w').write(s)

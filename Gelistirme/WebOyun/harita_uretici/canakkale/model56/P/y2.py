s=open('garaj.py').read()
def R(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:80]); s=s.replace(a,b)
R("'AZ','118'","'AZ','95'"); R("(math.radians(7),0,","(math.radians(2.5),0,")
R("hs.inputs['Saturation'].default_value=1.08; hs.inputs['Hue'].default_value=.475","hs.inputs['Saturation'].default_value=1.4; hs.inputs['Hue'].default_value=.470")
R("m3=karaM('kara3',.0045,.40,.95,.62)","m3=karaM('kara3',.0045,.62,1.0,.42)"); R("h.inputs['B'].default_value=(.20,.36,.60,1)","h.inputs['B'].default_value=(.085,.19,.30,1)")
R("(2.3,2.5,.85,1)","(1.95,2.6,.75,1)")
R("P(600,180,9.75)","P(628,158,9.75)"); R("payanda(P(480,215,9.6),P(448,180,9.3),.08,.08)","payanda(P(480,225,9.6),P(425,160,9.0),.08,.08)")
R("12,10.95,11.3,P(0,196,q0).z","12,10.76,11.3,P(0,196,q0).z"); R("P(1560,170,11.05)","P(1575,150,11.05)")
R("sc.view_settings.exposure=.75","sc.view_settings.exposure=.85")
open('garaj.py','w').write(s)

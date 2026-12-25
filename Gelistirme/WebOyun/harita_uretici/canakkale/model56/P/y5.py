s=open('profil50.js').read(); a=s.split('\n')
k=[i for i,x in enumerate(a) if 'macK = () =>' in x]; assert len(k)==1; a.pop(k[0])
k=[i for i,x in enumerate(a) if x.startswith('const once = ')]; assert len(k)==1; a.pop(k[0])
s='\n'.join(a); 
i=s.find('D.roz'); print(s[i-200:i+200]); print([l[:120] for l in a if 'EK_' in l or 'KIYAFET' in l]); i=s.find('haber'); print(s[i-100:i+100])
open('profil50.js','w').write(s)

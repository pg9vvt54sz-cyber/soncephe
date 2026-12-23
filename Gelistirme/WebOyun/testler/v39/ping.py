import os,time,http.client,ssl
from urllib.parse import urlparse
h=os.environ['SITE']; px=urlparse(os.environ.get('HTTPS_PROXY') or os.environ['https_proxy'])
def ac(host):
    c=http.client.HTTPSConnection(px.hostname,px.port,context=ssl.create_default_context(cafile='/root/.ccr/ca-bundle.crt'),timeout=10); c.set_tunnel(host,443); return c
for host,yol in ((h,'/saglik'),(h,'/config.js'),('api.github.com','/zen'),('pypi.org','/robots.txt')):
    c=ac(host); L=[]
    for i in range(9):
        t=time.perf_counter(); c.request('GET',yol,headers={'User-Agent':'olcum'}); r=c.getresponse(); r.read(); L.append((time.perf_counter()-t)*1000)
    print(yol,'aynı bağlantıda ms:',[round(x) for x in sorted(L)])

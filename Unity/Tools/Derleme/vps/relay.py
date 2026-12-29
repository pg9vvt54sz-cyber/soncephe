import os, time, re, shutil, secrets, threading, hashlib
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

base = '/ipa-transfer/'
key = os.environ['SC_VPS_TOKEN']
assert len(key) >= 40
lock = threading.Lock()
def clean():
    for p in Path('.').glob('*.part'):
        if time.time()-p.stat().st_mtime > 21600:
            p.unlink()
class Relay(BaseHTTPRequestHandler):
    timeout = 90
    def log_message(self,*a): pass
    def do_PUT(self):
        if not secrets.compare_digest(self.headers.get('Authorization','').encode(),('Bearer '+key).encode()):
            return self.send_error(403)
        m = re.fullmatch(base+r'([a-f0-9]{64})/(\d{1,10})/(\d{1,10})',self.path)
        n = self.headers.get('Content-Length','')
        if not m or not re.fullmatch('[0-9]{1,8}',n) or 'Transfer-Encoding' in self.headers:
            return self.send_error(400)
        ident, pos, total = m.groups()
        pos,total,n = int(pos),int(total),int(n)
        if not (0<n<=8388608 and pos+n<=total<=2147483648):
            return self.send_error(413)
        data=self.rfile.read(n)
        if len(data)!=n: return self.send_error(400)
        with lock:
            clean()
            p=Path(ident+'.part')
            if not p.exists() and len(list(Path('.').glob('*.part')))>=12:
                return self.send_error(507)
            size=p.stat().st_size if p.exists() else 0
            if size==pos:
                with p.open('ab') as f: f.write(data)
            elif size==pos+n:
                with p.open('rb') as f:
                    f.seek(pos)
                    if f.read(n)!=data: return self.send_error(409)
            else: return self.send_error(409)
        self.send_response(204)
        self.end_headers()
    def do_GET(self):
        m=re.fullmatch(base+r'([a-f0-9]{64})/(\d{1,10})\.zip',self.path)
        if not m: return self.send_error(404)
        with lock:
            clean()
            p=Path(m[1]+'.part')
            if not p.exists() or p.stat().st_size!=int(m[2]): return self.send_error(404)
            f=p.open('rb')
        with f:
            self.send_response(200)
            self.send_header('Cache-Control','private, no-store')
            self.send_header('Content-Type','application/octet-stream')
            self.send_header('Content-Length',m[2])
            self.end_headers()
            shutil.copyfileobj(f,self.wfile,262144)
class Server(ThreadingHTTPServer):
    def service_actions(self):
        if time.monotonic()>=getattr(self,'due',0):
            with lock: clean()
            self.due=time.monotonic()+60
if __name__=='__main__':
    Server(('127.0.0.1',18947),Relay).serve_forever()

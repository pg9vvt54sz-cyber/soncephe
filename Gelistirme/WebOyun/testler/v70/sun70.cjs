// node sun70.cjs 8790 <depo>/web — /site/ altında web kökü + test.html
const http=require('http'),fs=require('fs'),path=require('path');const [,,P,K]=process.argv;const G=path.join(__dirname,'../../');
const T={'.js':'text/javascript','.json':'application/json','.html':'text/html','.css':'text/css','.png':'image/png','.webp':'image/webp','.jpg':'image/jpeg','.wasm':'application/wasm','.svg':'image/svg+xml'};
const html=()=>fs.readFileSync(G+'index.html','utf8').replace('https://fonts.googleapis.com/css2','http://127.0.0.1:1/css2').replace('href="https://fonts.googleapis.com"','href="http://127.0.0.1:1"').replace(/<script type="importmap">.*?<\/script>/s,'<script type="importmap">{"imports":{"three":"./lib/three.module.js","three/addons/":"./lib/x/"}}</script>');
http.createServer((q,r)=>{let u=decodeURIComponent(q.url.split('?')[0]).replace(/^\/site\//,'');if(u==='test.html'){r.setHeader('content-type','text/html');return r.end(html());}
const f=path.join(K,path.normalize('/'+u));fs.readFile(f,(e,b)=>{if(e){r.statusCode=404;return r.end();}r.setHeader('content-type',T[path.extname(f)]||'application/octet-stream');r.end(b);});}).listen(+P,'127.0.0.1');

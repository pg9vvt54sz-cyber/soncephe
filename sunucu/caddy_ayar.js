// kurulum.sh tarafından çağrılır: node caddy_ayar.js <Caddyfile> <alan adı> <eklenecek dosya>
// Caddyfile'daki başka siteler korunur; yalnız aynı alan adının eski bloğu ve Caddy'nin hazır karşılama sayfası çıkarılır.
const fs = require('fs'), [, , dosya, alan, ek] = process.argv, L = fs.readFileSync(dosya, 'utf8').split('\n'), out = [];
for (let i = 0; i < L.length; i++) {
  const bas = L[i].trim();
  if (bas === alan + ' {' || bas === ':80 {') { // blok, satır başındaki kapanışa kadar
    let j = i; while (j < L.length && L[j] !== '}') j++;
    const blok = L.slice(i, j + 1);
    if (bas !== ':80 {' || blok.some(s => s.includes('/usr/share/caddy'))) { i = j; continue; }
  }
  out.push(L[i]);
}
fs.writeFileSync(dosya, out.join('\n').trimEnd() + '\n\nimport ' + ek + '\n');

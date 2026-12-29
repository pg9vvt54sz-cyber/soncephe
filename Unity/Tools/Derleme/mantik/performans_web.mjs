// Web oyununun gerçek kodunu çalıştırıp PerformansTesti.cs'nin karşılaştıracağı değerleri yazar: kalite.js (Tempo, lobiHizi) node'da, gece.js'nin GLSL'i tarayıcıda (WebGL).
// Kullanım: node performans_web.mjs <web klasörü> <çıktı.json>   (web 150.0-1; playwright gerekir)
import { readFileSync, writeFileSync } from 'fs'; import { createRequire } from 'module'; import { execSync } from 'child_process';
const [web, cikti] = process.argv.slice(2), oku = f => readFileSync(web + '/' + f, 'utf8');
const km = await import('data:text/javascript;base64,' + Buffer.from(oku('kalite.js').replace(/^import .*$/gm, '')).toString('base64'));
let toh = 7; const rs = () => (toh = (toh * 16807) % 2147483647) / 2147483647;
// Tempo: farklı hız, ısı ve iş süresi evreleri; girdi evreleri de yazılır
const tempo = []; for (const hedef of [30, 60, 90, 120]) for (let s = 0; s < 6; s++) { const T = new km.Tempo(); if (s === 5) T.hazirla(true); const ev = []; let iz = '';
  for (let e = 0; e < 9; e++) { const v = [+(hedef * (.35 + rs() * .75) / (rs() < .3 ? 2 : 1)).toFixed(3), +(2 + rs() * 22).toFixed(3), rs() < .25 ? 1 : 0, rs() < .75 ? 1 : 0, 200 + Math.floor(rs() * 2600)]; ev.push(v);
    for (let i = 0; i < v[4]; i++) { T.kare(1 / v[0], hedef, v[1], v[2], !!v[3]); if (i % 40 === 39) iz += T.hal; } iz += '|' + T.bekle + '|'; }
  tempo.push({ hedef, yari: s === 5 ? 1 : 0, ev, iz }); }
const lobi = []; for (const cap of [30, 60, 120]) for (const bos of [0, .7, 3]) for (const o of [0, 1]) for (const d of [0, 1]) lobi.push([cap, bos, o, d, km.lobiHizi(cap, bos, !!o, !!d)]);
// karlod.js: animAra ve boyMesafe; duzey.js: duzeySinir (kaynak metinden alınır)
const kl = oku('karlod.js'), ek = (m, re) => m.match(re)[0].replace(/export /g, ''), F = new Function(ek(kl, /export function animAra[\s\S]*?\n}/) + ';' + ek(oku('duzey.js'), /export const duzeySinir = [^;]*;/).replace('ULTRA', '5') + ';return { animAra, duzeySinir }')();
const Bo = new Function('yukseklik', 'fov', 'b', 'd', 'let P, DK; ' + ek(kl, /DK = Math\.min\(3[^;]*;/).replace('buyut', 'b') + ek(kl, /P = yukseklik[^;]*;/).replace('camera.fov', 'fov') + 'const f = ' + ek(kl, /export const boyMesafe = [^;]*;/).split(' = ').slice(1).join(' = ') + 'return f(d);');
const anim = [], boy = []; for (const b of [70, 30, 18, 9, 4]) for (const g of [1, 0]) for (const d of [5, 30, 90]) for (const y of [0, 1, 2]) anim.push([b, g, d, y, F.animAra(b, !!g, d, y)]);
for (const [d, h, f, b] of [[10, 410, 60, 1], [120, 410, 60, 1], [200, 390, 20, 4], [.1, 430, 80, 1.5], [60, 900, 55, 8]]) boy.push([d, h, f, b, Bo(h, f, b, d)]);
const mesafe = []; const uz = [...oku('duzey.js').matchAll(/uzak: ([\d.]+)/g)].map(m => +m[1]); for (let d = 0; d < 6; d++) for (const y of [0, 1, 2]) for (const i of [0, 1, 2]) mesafe.push([d, y, i, km.mesafeOrani(uz[d], false, y, i)]);
const sinir = [30, 45, 60, 90, 120].map(f => [f, F.duzeySinir(f)]);
// GLSL: gece.js'deki işlevler olduğu gibi alınır, three.js'nin RRTAndODTFit'i ve sRGB dönüşümü three dosyasından
const g = oku('gece.js'), ton = g.match(/`(vec3 CustomToneMapping[\s\S]*?)`\);/)[1], stil = g.match(/vec3 stilHesap[\s\S]*?vec3 stilRenk[^\n]*/)[0];
const uc = oku('lib/three.module.js'), rrt = uc.match(/vec3 RRTAndODTFit\( vec3 v \) \{.*?\\n\}/)[0].replace(/\\n/g, '\n').replace(/\\t/g, ' ');
const nokta = []; for (let i = 0; i < 160; i++) { const p = Math.pow(10, -2.6 + rs() * 3.4); nokta.push([p * (.15 + rs()), p * (.15 + rs()), p * (.15 + rs())].map(x => +x.toFixed(6))); }
const poz = []; for (const st of [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]) for (const [e, h, n] of [[1, 0, 0], [1.3, 1, 0], [1.05, 0, 1], [1.15, 1, .5]]) poz.push([st, h, n, e, st * 10000 + h * 2000 + e + 100 * Math.round(n * 10)]);
const pw = createRequire(execSync('npm root -g').toString().trim() + '/')('playwright'), b = await pw.chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), s = await b.newPage();
const ton_ = await s.evaluate(({ ton, stil, rrt, nokta, poz }) => { const c = document.createElement('canvas'), gl = c.getContext('webgl2'); if (!gl || !gl.getExtension('EXT_color_buffer_float')) throw Error('WebGL2 float yok');
  const W = nokta.length, H = poz.length, k = (t, x) => { const o = gl.createShader(t); gl.shaderSource(o, x); gl.compileShader(o); if (!gl.getShaderParameter(o, gl.COMPILE_STATUS)) throw Error(gl.getShaderInfoLog(o)); return o; };
  const p = gl.createProgram(); gl.attachShader(p, k(gl.VERTEX_SHADER, '#version 300 es\nvoid main(){ gl_Position = vec4( gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0, 0, 1 ); }'));
  gl.attachShader(p, k(gl.FRAGMENT_SHADER, `#version 300 es\nprecision highp float; precision highp sampler2D; uniform sampler2D N, P; float toneMappingExposure; out vec4 o;\n${rrt}\n${ton}\n${stil}
    vec3 srgb( vec3 c ) { return mix( pow( c, vec3( 0.41666 ) ) * 1.055 - vec3( 0.055 ), c * 12.92, vec3( lessThanEqual( c, vec3( 0.0031308 ) ) ) ); }
    void main() { toneMappingExposure = texelFetch( P, ivec2( gl_FragCoord.y, 0 ), 0 ).r; o = vec4( stilRenk( srgb( CustomToneMapping( texelFetch( N, ivec2( gl_FragCoord.x, 0 ), 0 ).rgb ) ) ), 1 ); }`)); gl.linkProgram(p); gl.useProgram(p);
  const doku = (u, w, h, v) => { const t = gl.createTexture(); gl.activeTexture(gl.TEXTURE0 + u); gl.bindTexture(gl.TEXTURE_2D, t); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA32F, w, h, 0, gl.RGBA, gl.FLOAT, v); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.NEAREST); return t; };
  doku(0, W, 1, new Float32Array(nokta.flatMap(x => [...x, 1]))); doku(1, H, 1, new Float32Array(poz.flatMap(x => [x[4], 0, 0, 1]))); gl.uniform1i(gl.getUniformLocation(p, 'N'), 0); gl.uniform1i(gl.getUniformLocation(p, 'P'), 1);
  const h = doku(2, W, H, null), f = gl.createFramebuffer(); gl.bindFramebuffer(gl.FRAMEBUFFER, f); gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, h, 0); gl.viewport(0, 0, W, H); gl.drawArrays(gl.TRIANGLES, 0, 3);
  const d = new Float32Array(W * H * 4); gl.readPixels(0, 0, W, H, gl.RGBA, gl.FLOAT, d); return Array.from(d).filter((_, i) => i % 4 < 3).map(x => +x.toFixed(4)); }, { ton, stil, rrt, nokta, poz });
await b.close(); writeFileSync(cikti, JSON.stringify({ tempo, lobi, anim, boy, sinir, mesafe, nokta, poz: poz.map(x => x.slice(0, 4)), renk: ton_ })); console.log('yazıldı', tempo.length, 'tempo,', ton_.length / 3, 'renk');

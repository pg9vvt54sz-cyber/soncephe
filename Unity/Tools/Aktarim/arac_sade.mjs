// Araç GLB'leri: görünümü değiştirmeyen sadeleştirme (yakın: 1,8 mm, uzak: 25 mm sapma; 30 m'de bir piksel 32 mm) ve 30 m'den uzakta çizilen _LOD1 ağları (AracGorunum.Lod).
// Yalnız dizinler değişir; köşeler ve bütün öznitelikler aynıdır. Gerekli: npm i meshoptimizer (klasörü MESHOPT ile verilir)
//   MESHOPT=/yol/node_modules/meshoptimizer node arac_sade.mjs a.glb b.glb …
import fs from 'node:fs'; import path from 'node:path'; import { pathToFileURL } from 'node:url';
const { MeshoptSimplifier: S } = await import(pathToFileURL(path.join(process.env.MESHOPT, 'index.js')).href); await S.ready;
const YAKIN = .0018, UZAK = .025, LODSUZ = /^(Cam|Onarkacam|Kokpit_Yakin|Govde_Ic|Kabin|Gosterge|Kokpit$|Direksiyon|Simit)/;
for (const yol of process.argv.slice(2)) {
  const b = fs.readFileSync(yol), n = b.readUInt32LE(12), J = JSON.parse(b.subarray(20, 20 + n)), B = b.subarray(28 + n); const oku = i => { const a = J.accessors[i], v = J.bufferViews[a.bufferView], g = { SCALAR: 1, VEC2: 2, VEC3: 3, VEC4: 4 }[a.type], T = { 5121: Uint8Array, 5123: Uint16Array, 5125: Uint32Array, 5126: Float32Array }[a.componentType], o = (v.byteOffset || 0) + (a.byteOffset || 0), z = T.BYTES_PER_ELEMENT, s = (v.byteStride || g * z), c = new T(a.count * g), D = new DataView(B.buffer, B.byteOffset + o), f = { 1: 'getUint8', 2: 'getUint16', 4: T === Float32Array ? 'getFloat32' : 'getUint32' }[z]; for (let k = 0; k < a.count; k++) for (let q = 0; q < g; q++) c[k * g + q] = D[f](k * s + q * z, true); return c; };
  const ek = [], EK = []; let son = B.length; const doldur = () => { const k = (4 - son % 4) % 4; if (k) { ek.push(Buffer.alloc(k)); son += k; } };
  const dizinYaz = u => { doldur(); const kisa = u.reduce((a, x) => x > a ? x : a, 0) < 65535, t = kisa ? Uint16Array.from(u) : Uint32Array.from(u), d = Buffer.from(t.buffer, t.byteOffset, t.byteLength); J.bufferViews.push({ buffer: 0, byteOffset: son, byteLength: d.length, target: 34963 }); ek.push(d); son += d.length; J.accessors.push({ bufferView: J.bufferViews.length - 1, componentType: kisa ? 5123 : 5125, count: u.length, type: 'SCALAR' }); return J.accessors.length - 1; };
  const sade = (p, sapma, kilit) => {
    const A = p.attributes, V = oku(A.POSITION), N = oku(A.NORMAL), U = A.TEXCOORD_0 != null ? oku(A.TEXCOORD_0) : null, m = V.length / 3, ix = Uint32Array.from(oku(p.indices)), at = new Float32Array(m * 5); for (let k = 0; k < m; k++) { at.set(N.subarray(k * 3, k * 3 + 3), k * 5); if (U) at.set(U.subarray(k * 2, k * 2 + 2), k * 5 + 3); }
    const s = S.getScale(V, 3), w = sapma === YAKIN ? [1, 1, 1, .5, .5] : [.12, .12, .12, .1, .1]; return S.simplifyWithAttributes(ix, V, 3, at, 5, w, null, 0, sapma / s, kilit ? ['LockBorder'] : ['Prune'])[0]; };
  // öksüz düğümler atılır
  const canli = new Set(), gez = i => { canli.add(i); (J.nodes[i].children || []).forEach(gez); }; J.scenes[J.scene || 0].nodes.forEach(gez); const yeni = new Map(); let k = 0; J.nodes.forEach((_, i) => { if (canli.has(i)) yeni.set(i, k++); }); J.nodes = J.nodes.filter((_, i) => canli.has(i)); J.nodes.forEach(d => { if (d.children) d.children = d.children.map(c => yeni.get(c)); }); J.scenes.forEach(s => s.nodes = s.nodes.map(c => yeni.get(c)));
  const kul = new Map(); let once = 0, yak = 0, uz = 0, uz0 = 0; const say = m => J.meshes[m].primitives.reduce((t, p) => t + J.accessors[p.indices].count / 3, 0); const ust = new Map(); J.nodes.forEach((d, i) => (d.children || []).forEach(c => ust.set(c, i))); const icde = i => { for (; i != null; i = ust.get(i)) if (LODSUZ.test(J.nodes[i].name)) return true; return false; };
  const N0 = J.nodes.length;
  for (let i = 0; i < N0; i++) {
    const d = J.nodes[i]; if (d.mesh == null) continue; const ic = icde(i), a = say(d.mesh); if (!kul.has(d.mesh)) {
      const M = J.meshes[d.mesh], M1 = { name: M.name + '_LOD1', primitives: [] }; if (!ic) { for (const p of M.primitives) { const q = J.materials[p.material]; if (J.accessors[p.indices].count < 60) { M1.primitives.push({ ...p, attributes: { ...p.attributes } }); continue; } const r = sade(p, UZAK, false); if (r.length) M1.primitives.push({ ...p, attributes: { ...p.attributes }, indices: dizinYaz(r) }); } }
      if (!/Govde_Ic/.test(d.name)) for (const p of M.primitives) if (J.accessors[p.indices].count > 600) p.indices = dizinYaz(sade(p, YAKIN, true));
      kul.set(d.mesh, ic ? -1 : (J.meshes.push(M1), J.meshes.length - 1)); }
    once += ic ? 0 : a; if (ic) continue; const m1 = kul.get(d.mesh); yak += say(d.mesh);
    if (d.children) { const c = { name: d.name + '_ag_LOD0', mesh: d.mesh, ...(d.extras ? { extras: d.extras } : {}) }; delete d.mesh; J.nodes.push(c); d.children.push(J.nodes.length - 1); J.nodes.push({ ...c, name: d.name + '_ag_LOD1', mesh: m1 }); d.children.push(J.nodes.length - 1); }
    else { const u = J.nodes[ust.get(i)]; const c = { ...d, name: d.name + '_LOD1', mesh: m1 }; d.name += '_LOD0'; J.nodes.push(c); u.children.push(J.nodes.length - 1); }
    uz += say(m1);
  }
  // kullanılmayan görünümler atılır, tampon yeniden dizilir
  const kulM = new Set(J.nodes.filter(d => d.mesh != null).map(d => d.mesh)), mh = new Map(); J.meshes = J.meshes.filter((_, i) => { if (!kulM.has(i)) return false; mh.set(i, mh.size); return true; }); J.nodes.forEach(d => { if (d.mesh != null) d.mesh = mh.get(d.mesh); });
  const H = Buffer.concat([B, ...ek]), ah = new Map(), vh = new Map(), YA = [], YV = [], P = []; let o = 0; const aktar = i => { if (ah.has(i)) return ah.get(i); const a = { ...J.accessors[i] }, v = a.bufferView; if (!vh.has(v)) { const w = { ...J.bufferViews[v] }, d = H.subarray(w.byteOffset || 0, (w.byteOffset || 0) + w.byteLength); const g = (4 - o % 4) % 4; P.push(Buffer.alloc(g)); o += g; w.byteOffset = o; P.push(d); o += d.length; YV.push(w); vh.set(v, YV.length - 1); } a.bufferView = vh.get(v); YA.push(a); ah.set(i, YA.length - 1); return YA.length - 1; };
  J.meshes.forEach(m => m.primitives.forEach(p => { p.indices = aktar(p.indices); for (const q in p.attributes) p.attributes[q] = aktar(p.attributes[q]); })); if (J.animations || J.skins) throw Error('iskeletli'); J.accessors = YA; J.bufferViews = YV; P.push(Buffer.alloc((4 - o % 4) % 4)); const G = Buffer.concat(P); J.buffers = [{ byteLength: G.length }];
  let j = Buffer.from(JSON.stringify(J)); j = Buffer.concat([j, Buffer.alloc((4 - j.length % 4) % 4, 32)]); const h = Buffer.alloc(20), h2 = Buffer.alloc(8); h.write('glTF'); h.writeUInt32LE(2, 4); h.writeUInt32LE(28 + j.length + G.length, 8); h.writeUInt32LE(j.length, 12); h.write('JSON', 16); h2.writeUInt32LE(G.length, 0); h2.write('BIN\0', 4); fs.writeFileSync(yol, Buffer.concat([h, j, h2, G]));
  console.log(`     sade ${path.basename(yol)}: dıştan ${once} → yakın ${yak}, uzak ${uz} yüz, ${(fs.statSync(yol).size / 1024).toFixed(0)} KB`);
}

(async () => { const L = __scL, P = L.player, K = L.KAPI, bek = ms => new Promise(r => setTimeout(r, ms)), O = [];
 const denet = ad => { let h = 0, q = 0, f = 0, kapi = 0; for (const G of [L.bgrid151, L.fgrid]) for (const a of G.values()) { h++; if (!a.q || a.q.length !== a.length * 4) continue; q++; a.forEach((b, i) => { if (a.q[i * 4] !== b.x0 || a.q[i * 4 + 1] !== b.x1 || a.q[i * 4 + 2] !== b.z0 || a.q[i * 4 + 3] !== b.z1) f++; }); } O.push(`${ad}: hücre ${h}, sıkı dizisi olan ${q}, UYUŞMAYAN ${f}`); };
 // bütün hücrelerin dizisi kurulsun diye geniş bir alan taranır
 const tara = () => { for (let x = P.pos.x - 150; x < P.pos.x + 150; x += 3) for (let z = P.pos.z - 150; z < P.pos.z + 150; z += 3) { const v = P.pos.clone(); v.x = x; v.z = z; v.y = 1; L.collide?.(v, .4); } };
 try { tara(); } catch (e) { O.push('tara ' + e.message); } denet('ilk'); const Kp = K.K || []; O.push('kapı ' + Kp.length);
 const yk = Kp.map((k, i) => [k, Math.hypot(k.x - P.pos.x, k.z - P.pos.z)]).sort((a, b) => a[1] - b[1]).slice(0, 40).map(q => q[0]); O.push('en yakın kapı ' + (yk[0] ? Math.hypot(yk[0].x - P.pos.x, yk[0].z - P.pos.z).toFixed(0) : '-'));
 for (let t = 0; t < 6; t++) { K.ag({ k: 'kapi', L: yk.map(k => [k.i, [1, 0, 2, 1, 0, 3][t], -1]) }); try { tara(); } catch {} denet('tur ' + t + ' hemen'); await bek(700); try { tara(); } catch {} denet('tur ' + t + ' bitti'); }
 return O.join('\n'); })()

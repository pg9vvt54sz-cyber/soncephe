import { NodeIO } from '@gltf-transform/core';
import { prune, resample, dedup } from '@gltf-transform/functions';
import fs from 'fs';
const [,, inp, out, keepCsv] = process.argv;
const keep = new Set(keepCsv.split(','));
const io = new NodeIO(); const doc = await io.read(inp);
for (const a of doc.getRoot().listAnimations()) if (!keep.has(a.getName())) a.dispose();
for (const a of doc.getRoot().listAnimations()) for (const c of a.listChannels()) { const t = c.getTargetPath(), n = c.getTargetNode()?.getName(); if (t === 'scale' || (t === 'translation' && n !== 'Hips')) c.dispose(); }
// görünür mesh gerekmez: yalnız iskelet + animasyon
for (const m of doc.getRoot().listMeshes()) m.dispose();
for (const n of doc.getRoot().listNodes()) if (n.getSkin()) n.setSkin(null);
for (const s of doc.getRoot().listSkins()) s.dispose();
await doc.transform(resample({ tolerance: 1e-4 }), dedup(), prune({ keepLeaves: true }));
fs.writeFileSync(out, await io.writeBinary(doc));
console.log(doc.getRoot().listAnimations().map(a => a.getName()).join(','));

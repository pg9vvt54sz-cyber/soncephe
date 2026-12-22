import { NodeIO } from '@gltf-transform/core';
import { prune } from '@gltf-transform/functions';
import fs from 'fs';
const [,, inp, out] = process.argv; const io = new NodeIO(), d = await io.read(inp), r = d.getRoot();
for (const m of r.listMaterials()) m.dispose(); for (const t of r.listTextures()) t.dispose();
const used = new Set(r.listAnimations().flatMap(a => a.listSamplers().flatMap(s => [s.getInput(), s.getOutput()])));
for (const a of r.listAccessors()) if (!used.has(a)) a.dispose();
await d.transform(prune({ keepLeaves: true })); fs.writeFileSync(out, await io.writeBinary(d));

import json, struct, glob, sys
import numpy as np
sys.path.insert(0, '.')
from glb_inspect import node_matrix

def load(p):
    d = open(p, 'rb').read()
    jl, = struct.unpack_from('<I', d, 12)
    g = json.loads(d[20:20 + jl])
    b = d[20 + jl + 8:]
    return g, b

def world_mats(g):
    nodes = g['nodes']
    parent = {}
    for i, n in enumerate(nodes):
        for c in n.get('children', []):
            parent[c] = i
    W = {}
    def w(i):
        if i in W: return W[i]
        M = np.array(node_matrix(nodes[i]), dtype=np.float64)
        if i in parent:
            M = w(parent[i]) @ M
        W[i] = M
        return M
    for i in range(len(nodes)): w(i)
    return W, parent

def main():
  for p in sorted(glob.glob('raw/*/*.glb')):
      g, b = load(p)
      if not g.get('skins'): continue
      sk = g['skins'][0]
      W, parent = world_mats(g)
      acc = g['accessors'][sk['inverseBindMatrices']]
      bv = g['bufferViews'][acc['bufferView']]
      off = bv.get('byteOffset', 0) + acc.get('byteOffset', 0)
      if off + 64 * acc['count'] > len(b):
          print(p, 'IBM missing (truncated)'); continue
      ibm = np.frombuffer(b[off: off + 64 * acc['count']], dtype=np.float32).reshape(-1, 4, 4).transpose(0, 2, 1)
      # mesh node world
      meshnode = [i for i, n in enumerate(g['nodes']) if 'skin' in n][0]
      errs = []
      for k, j in enumerate(sk['joints']):
          pred = np.linalg.inv(W[j])
          errs.append(np.abs(pred - ibm[k]).max())
      print(p, 'joints', len(sk['joints']), 'max|inv(world)-IBM| =', round(float(max(errs)), 6), 'skeleton root', sk.get('skeleton'), 'meshnode parent', g['nodes'][parent.get(meshnode)]['name'] if meshnode in parent else None)

if __name__=='__main__':
    main()

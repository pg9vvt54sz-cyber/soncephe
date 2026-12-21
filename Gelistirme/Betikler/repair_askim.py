import json, struct, glob, io, sys
import numpy as np
from PIL import Image, ImageFile
sys.path.insert(0, '.')
import ibm_check
from ibm_check import load, world_mats
ImageFile.LOAD_TRUNCATED_IMAGES = True
src = [x for x in glob.glob('raw/Assitler/*.glb') if x.endswith('m.glb') and 'AKM' not in x][0]
dst = sys.argv[1]
g, b = load(src)
bvs = g['bufferViews']
# 1) truncated BASE_COLOR jpeg -> decode what exists, measure damage, re-encode
img_bv = bvs[7]
s = img_bv['byteOffset']
jpg = b[s: s + img_bv['byteLength']]
print('jpeg present', len(jpg), 'of', img_bv['byteLength'])
im = Image.open(io.BytesIO(jpg)); im.load()
a = np.asarray(im.convert('RGB')).astype(int)
# detect decoder-filled gray area: pixels ~ (128,128,128) with no variation, per 8x8 block, bottom-up
H, Wd = a.shape[:2]
first_bad = H
for r in range(H - 1, H - 257, -1):
    row = a[r]
    grayish = (np.abs(row - 128).max(axis=1) <= 6).mean()
    if grayish > 0.02: first_bad = r
print('first damaged row', first_bad)
bad = H - first_bad
if bad > 0:
    # inpaint: for each column copy upward neighbour where pixel is decoder gray
    for r in range(first_bad, H):
        m = np.abs(a[r] - 128).max(axis=1) <= 6
        a[r][m] = a[r - 1][m]
fixed = Image.fromarray(a.astype('uint8'))
fixed.save('askim_basecolor_preview.jpg', quality=80)
out = io.BytesIO(); fixed.save(out, format='JPEG', quality=95, subsampling=0)
newjpg = out.getvalue()
# 2) recompute inverse bind matrices
W, _ = world_mats(g)
sk = g['skins'][0]
ibm = np.stack([np.linalg.inv(W[j]) for j in sk['joints']]).astype(np.float32)
ibm_bytes = ibm.transpose(0, 2, 1).tobytes()  # column-major
assert len(ibm_bytes) == bvs[8]['byteLength']
# 3) rebuild BIN
parts = []
newbin = bytearray()
for i, bv in enumerate(bvs):
    if i == 7: data = newjpg
    elif i == 8: data = ibm_bytes
    else: data = b[bv.get('byteOffset', 0): bv.get('byteOffset', 0) + bv['byteLength']]
    while len(newbin) % 4: newbin += b'\0'
    bv['byteOffset'] = len(newbin); bv['byteLength'] = len(data)
    newbin += data
while len(newbin) % 4: newbin += b'\0'
g['buffers'][0]['byteLength'] = len(newbin)
g['asset']['extras'] = {'repairNote': 'SON CEPHE: truncated original repaired (BASE_COLOR re-encoded, inverseBindMatrices recomputed)'}
js = json.dumps(g, separators=(',', ':')).encode('utf-8')
while len(js) % 4: js += b' '
total = 12 + 8 + len(js) + 8 + len(newbin)
with open(dst, 'wb') as f:
    f.write(struct.pack('<III', 0x46546C67, 2, total))
    f.write(struct.pack('<II', len(js), 0x4E4F534A)); f.write(js)
    f.write(struct.pack('<II', len(newbin), 0x004E4942)); f.write(newbin)
print('written', dst, total)

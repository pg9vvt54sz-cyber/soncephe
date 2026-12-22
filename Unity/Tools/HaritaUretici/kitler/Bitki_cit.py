# SON CEPHE - Bitki kiti: tel örgü çit paneli (direkli) kaynağı. Blender gerekmez (numpy + PIL).
# Poly Haven "modular_chainlink_fence" (CC0) DOKULARI kullanılır; geometri burada kurulur:
#   - kaynak modelde tel dokusu KHR_texture_transform ile 4x döşeniyor (atlasa sığmaz) ve çerçeve boruları ince olduğu için
#     collapse ile parçalanıyor. Bu yüzden tel düzlemi, dokunun TAM periyotluk bir kırpımını gösteren 2x2 dörtgenden,
#     direkler / raylar 10 kenarlı prizmalardan kurulur. Her tel dörtgeni karonun tamamını gösterir (periyodik => eklem görünmez).
#   - örgü gerçek ölçünün 1.5 katı (9.5 x 12.75 cm baklava) ve tel biraz kalın: telefonda uzakta kaybolmasın diye.
#   - boşlukların alfası 0 değil BOSLUK (0.2): alfa testinde (0.5) yine saydam, ama küçük mip'lerde tel daha geç kaybolur.
# çıktı: <hedef>/cit_tel_1/cit_tel_1.gltf + .bin + textures/ (ph_kit.py'nin beklediği adlarla: _diff_/_alpha_/_nor_gl_/_arm_)
# kullanım: python -I Bitki_cit.py <S/ph/src/modular_chainlink_fence> <hedef kök (S/ph/src_Bitki)>
import sys, os, json, math
import numpy as np
from PIL import Image
from scipy import ndimage

AD = 'cit_tel_1'
NH, NV = 15, 9                  # karodaki yatay / düşey periyot sayısı
PH, PV = 0.09525, 0.1275        # periyodun dünya ölçüsü (m): gerçek 6.35 x 8.5 cm'nin 1.5 katı
KARO = 512; KARO_D = 256
BOSLUK = 0.2
TEL_ALT = 0.06                  # tel düzleminin alt kenarı (m)
R_DIREK, R_RAY, KENAR = 0.038, 0.021, 10
DIREK_Y = 2.48


def main():
    src, dst = sys.argv[1], sys.argv[2]
    tx = os.path.join(src, 'textures'); out = os.path.join(dst, AD); os.makedirs(os.path.join(out, 'textures'), exist_ok=True)

    # ---- tel karosu: kaynak doku 90 derece döndürülür (modeldeki texture transform gibi), tam periyot kırpılır
    def tel(name, mode):
        im = Image.open(os.path.join(tx, f'modular_chainlink_fence_wire_{name}_1k.jpg')).convert(mode).rotate(90, expand=True)
        w, h = im.size      # döndürülmüş: yatay periyot = w/20, düşey periyot = h/15
        return im.resize((KARO, KARO), Image.LANCZOS, box=(0, 0, NH * w / 20.0, NV * h / 15.0))
    al = np.asarray(tel('alpha', 'L')).astype(np.float32) / 255.0
    al = np.clip(ndimage.gaussian_filter(al, 0.7, mode='wrap') * 2.3, 0, 1)           # teli yarım piksel kadar kalınlaştır
    rgb = np.asarray(tel('diff', 'RGB')).astype(np.float32) / 255.0
    mask = al > 0.6
    idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
    rgb = rgb[idx[0], idx[1]]                                                         # boşluklara tel rengini yay
    gri = rgb.mean(-1, keepdims=True); rgb = np.clip((gri + (rgb - gri) * 0.55) * 1.12, 0, 1)   # yeşil kaplamayı galvanize yaklaştır
    al = BOSLUK + (1 - BOSLUK) * al
    Image.fromarray((rgb * 255 + 0.5).astype(np.uint8), 'RGB').save(os.path.join(out, 'textures', f'{AD}_tel_diff_1k.png'))
    Image.fromarray((al * 255 + 0.5).astype(np.uint8), 'L').save(os.path.join(out, 'textures', f'{AD}_tel_alpha_1k.png'))
    tel('arm', 'RGB').save(os.path.join(out, 'textures', f'{AD}_tel_arm_1k.png'))

    # ---- direk karosu: kaynak direk dokusunun düz galvaniz şeridi (sağ kenar)
    BOX = (812, 140, 1000, 990)
    for name in ('diff', 'nor_gl', 'arm'):
        im = Image.open(os.path.join(tx, f'modular_chainlink_fence_posts_{name}_1k.jpg')).convert('RGB')
        im.resize((KARO_D, KARO_D), Image.LANCZOS, box=BOX).save(os.path.join(out, 'textures', f'{AD}_direk_{name}_1k.png'))

    # ---- geometri (Blender uzayı: x çit boyunca, y kalınlık, z yukarı) -> glTF (x, z, -y)
    P = [[], []]; N = [[], []]; UV = [[], []]; I = [[], []]         # 0 = tel, 1 = direk

    def quad(k, pts, uvs, n):
        b = len(P[k])
        for p, u in zip(pts, uvs):
            P[k].append((p[0], p[2], -p[1])); N[k].append((n[0], n[2], -n[1])); UV[k].append(u)
        I[k] += [b, b + 1, b + 2, b, b + 2, b + 3]

    qw, qh = NH * PH, NV * PV
    for ix in range(2):
        for iz in range(2):
            x0 = -qw + ix * qw; z0 = TEL_ALT + iz * qh
            quad(0, [(x0, 0, z0), (x0 + qw, 0, z0), (x0 + qw, 0, z0 + qh), (x0, 0, z0 + qh)], [(0, 1), (1, 1), (1, 0), (0, 0)], (0, -1, 0))
    tel_ust = TEL_ALT + 2 * qh; xd = qw + R_DIREK * 0.75           # direk ekseni

    def prizma(a, b, r, kapak):
        """a -> b ekseninde KENAR kenarlı boru; u = çevre, v = boy."""
        a = np.array(a, float); b = np.array(b, float); ax = (b - a) / np.linalg.norm(b - a)
        e1 = np.cross(ax, (0, 1, 0)); e1 = e1 / np.linalg.norm(e1) if np.linalg.norm(e1) > 1e-6 else np.array((1.0, 0, 0)); e2 = np.cross(ax, e1)
        ring = [(math.cos(2 * math.pi * i / KENAR), math.sin(2 * math.pi * i / KENAR)) for i in range(KENAR + 1)]
        for i in range(KENAR):
            (c0, s0), (c1, s1) = ring[i], ring[i + 1]
            n0 = e1 * c0 + e2 * s0; n1 = e1 * c1 + e2 * s1
            b0 = len(P[1])
            for q, n, u, v in ((a + n0 * r, n0, i / KENAR, 1), (a + n1 * r, n1, (i + 1) / KENAR, 1), (b + n1 * r, n1, (i + 1) / KENAR, 0), (b + n0 * r, n0, i / KENAR, 0)):
                P[1].append((q[0], q[2], -q[1])); N[1].append((n[0], n[2], -n[1])); UV[1].append((u, v))
            I[1] += [b0, b0 + 1, b0 + 2, b0, b0 + 2, b0 + 3]
        if kapak:
            b0 = len(P[1])
            for c, s in ring[:-1]:
                q = b + (e1 * c + e2 * s) * r
                P[1].append((q[0], q[2], -q[1])); N[1].append((ax[0], ax[2], -ax[1])); UV[1].append((0.5 + 0.2 * c, 0.05 + 0.03 * s))
            for i in range(1, KENAR - 1):
                I[1] += [b0, b0 + i, b0 + i + 1]

    prizma((-xd, 0, 0), (-xd, 0, DIREK_Y), R_DIREK, True)
    prizma((xd, 0, 0), (xd, 0, DIREK_Y), R_DIREK, True)
    prizma((-xd, 0, tel_ust + R_RAY * 0.6), (xd, 0, tel_ust + R_RAY * 0.6), R_RAY, False)
    prizma((-xd, 0, TEL_ALT - R_RAY * 0.3), (xd, 0, TEL_ALT - R_RAY * 0.3), R_RAY, False)

    blob = b''; views = []; accs = []; prims = []
    for k in range(2):
        pos = np.array(P[k], np.float32); nor = np.array(N[k], np.float32); uv = np.array(UV[k], np.float32); ind = np.array(I[k], np.uint16)
        a0 = len(accs)
        for arr, tp, tg in ((pos, 'VEC3', 34962), (nor, 'VEC3', 34962), (uv, 'VEC2', 34962), (ind, 'SCALAR', 34963)):
            while len(blob) % 4:
                blob += b'\0'
            views.append(dict(buffer=0, byteOffset=len(blob), byteLength=arr.nbytes, target=tg)); blob += arr.tobytes()
            ac = dict(bufferView=len(views) - 1, componentType=5123 if tp == 'SCALAR' else 5126, count=len(arr), type=tp)
            if arr is pos:
                ac['min'] = pos.min(0).tolist(); ac['max'] = pos.max(0).tolist()
            accs.append(ac)
        prims.append(dict(attributes=dict(POSITION=a0, NORMAL=a0 + 1, TEXCOORD_0=a0 + 2), indices=a0 + 3, material=k))
    img = [f'{AD}_tel_diff_1k.png', f'{AD}_tel_arm_1k.png', f'{AD}_direk_diff_1k.png', f'{AD}_direk_nor_gl_1k.png', f'{AD}_direk_arm_1k.png']
    g = dict(asset=dict(version='2.0', generator='SonCephe Bitki_cit'), scene=0, scenes=[dict(nodes=[0])], nodes=[dict(mesh=0, name=AD)],
             meshes=[dict(name=AD, primitives=prims)],
             materials=[dict(name=f'{AD}_tel', doubleSided=True, alphaMode='MASK', alphaCutoff=0.5,
                             pbrMetallicRoughness=dict(baseColorTexture=dict(index=0), metallicRoughnessTexture=dict(index=1))),
                        dict(name=f'{AD}_direk', doubleSided=True, normalTexture=dict(index=3),
                             pbrMetallicRoughness=dict(baseColorTexture=dict(index=2), metallicRoughnessTexture=dict(index=4)))],
             textures=[dict(source=i) for i in range(5)], images=[dict(uri='textures/' + n) for n in img],
             buffers=[dict(uri=f'{AD}.bin', byteLength=len(blob))], bufferViews=views, accessors=accs)
    open(os.path.join(out, f'{AD}.bin'), 'wb').write(blob)
    json.dump(g, open(os.path.join(out, f'{AD}.gltf'), 'w'))
    tri = sum(len(i) for i in I) // 3
    json.dump(dict(ad=AD, kaynak=['modular_chainlink_fence'], ucgen=tri, adim=round(2 * xd, 3), boy=round(2 * (xd + R_DIREK), 3), yukseklik=DIREK_Y,
                   not_='adim = direk ekseninden direk eksenine; paneller bu adımla dizilirse komşu direkler üst üste gelir'),
              open(os.path.join(out, 'kart.json'), 'w'), ensure_ascii=False)
    print('CIT', AD, 'üçgen', tri, 'boy', round(2 * (xd + R_DIREK), 3), 'adım', round(2 * xd, 3), 'tel', round(2 * qw, 3), 'x', round(2 * qh, 3),
          'tel dolulugu', round(float(((al - BOSLUK) / (1 - BOSLUK) > 0.5).mean()), 3))


main()

import json, struct, sys, os, glob, math, io

COMP_SIZE = {5120: 1, 5121: 1, 5122: 2, 5123: 2, 5125: 4, 5126: 4}
TYPE_N = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4, "MAT2": 4, "MAT3": 9, "MAT4": 16}


def mat_mul(a, b):
    return [[sum(a[i][k] * b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]


def node_matrix(n):
    if "matrix" in n:
        m = n["matrix"]
        return [[m[c * 4 + r] for c in range(4)] for r in range(4)]
    t = n.get("translation", [0, 0, 0])
    r = n.get("rotation", [0, 0, 0, 1])
    s = n.get("scale", [1, 1, 1])
    x, y, z, w = r
    R = [[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)],
         [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)],
         [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]]
    return [[R[0][0] * s[0], R[0][1] * s[1], R[0][2] * s[2], t[0]],
            [R[1][0] * s[0], R[1][1] * s[1], R[1][2] * s[2], t[1]],
            [R[2][0] * s[0], R[2][1] * s[1], R[2][2] * s[2], t[2]],
            [0, 0, 0, 1]]


def xform(m, p):
    return [m[i][0] * p[0] + m[i][1] * p[1] + m[i][2] * p[2] + m[i][3] for i in range(3)]


def inspect(path):
    out = {"file": os.path.relpath(path), "size_mb": round(os.path.getsize(path) / 1e6, 2), "problems": []}
    data = open(path, "rb").read()
    if len(data) < 20:
        out["problems"].append("Dosya çok küçük")
        return out
    magic, ver, length = struct.unpack_from("<III", data, 0)
    if magic != 0x46546C67:
        out["problems"].append("GLB magic hatalı (glTF binary değil)")
        return out
    out["gltf_version"] = ver
    if length != len(data):
        out["problems"].append(f"Header uzunluğu {length} != dosya {len(data)} (kesik/bozuk olabilir)")
    off = 12
    js = None
    binchunk = None
    while off < len(data):
        clen, ctype = struct.unpack_from("<II", data, off)
        chunk = data[off + 8: off + 8 + clen]
        if len(chunk) != clen:
            out["problems"].append("Chunk kesik")
        if ctype == 0x4E4F534A:
            js = json.loads(chunk.decode("utf-8"))
        elif ctype == 0x004E4942:
            binchunk = chunk
        off += 8 + clen
    g = js
    out["generator"] = g.get("asset", {}).get("generator")
    out["extensionsUsed"] = g.get("extensionsUsed", [])
    out["extensionsRequired"] = g.get("extensionsRequired", [])
    meshes = g.get("meshes", [])
    acc = g.get("accessors", [])
    bvs = g.get("bufferViews", [])
    tri = 0
    verts = 0
    prims = 0
    attrs = set()
    for m in meshes:
        for p in m["primitives"]:
            prims += 1
            attrs |= set(p["attributes"].keys())
            vc = acc[p["attributes"]["POSITION"]]["count"]
            verts += vc
            mode = p.get("mode", 4)
            if "indices" in p:
                ic = acc[p["indices"]]["count"]
            else:
                ic = vc
            if mode == 4:
                tri += ic // 3
            if "targets" in p:
                out.setdefault("morph_targets", 0)
                out["morph_targets"] += len(p["targets"])
    out["meshes"] = len(meshes)
    out["primitives"] = prims
    out["vertices"] = verts
    out["triangles"] = tri
    out["vertex_attributes"] = sorted(attrs)
    out["nodes"] = len(g.get("nodes", []))
    out["node_names"] = [n.get("name") for n in g.get("nodes", [])][:40]
    # materials
    mats = []
    for m in g.get("materials", []):
        pbr = m.get("pbrMetallicRoughness", {})
        mats.append({
            "name": m.get("name"),
            "baseColorTex": "baseColorTexture" in pbr,
            "metalRoughTex": "metallicRoughnessTexture" in pbr,
            "normalTex": "normalTexture" in m,
            "occlusionTex": "occlusionTexture" in m,
            "emissiveTex": "emissiveTexture" in m,
            "alphaMode": m.get("alphaMode", "OPAQUE"),
            "doubleSided": m.get("doubleSided", False),
            "baseColorFactor": pbr.get("baseColorFactor"),
            "metallic": pbr.get("metallicFactor", 1.0),
            "roughness": pbr.get("roughnessFactor", 1.0),
            "ext": list(m.get("extensions", {}).keys()),
        })
    out["materials"] = mats
    # images
    imgs = []
    for im in g.get("images", []):
        info = {"name": im.get("name"), "mime": im.get("mimeType")}
        if "bufferView" in im and binchunk is not None:
            bv = bvs[im["bufferView"]]
            b = binchunk[bv.get("byteOffset", 0): bv.get("byteOffset", 0) + bv["byteLength"]]
            info["kb"] = round(len(b) / 1024)
            try:
                from PIL import Image
                I = Image.open(io.BytesIO(b))
                info["res"] = f"{I.size[0]}x{I.size[1]}"
                info["mode"] = I.mode
            except Exception as e:
                info["res"] = f"OKUNAMADI ({e.__class__.__name__})"
                out["problems"].append(f"Doku okunamadı: {im.get('name')}")
        elif "uri" in im:
            info["uri"] = im["uri"][:60]
            if not im["uri"].startswith("data:"):
                out["problems"].append(f"Harici doku dosyası eksik: {im['uri']}")
        imgs.append(info)
    out["images"] = imgs
    # skins
    skins = []
    for s in g.get("skins", []):
        joints = s["joints"]
        names = [g["nodes"][j].get("name", "") for j in joints]
        skins.append({"name": s.get("name"), "joints": len(joints), "joint_names_sample": names[:60]})
    out["skins"] = skins
    # animations
    anims = []
    for a in g.get("animations", []):
        dur = 0
        for smp in a["samplers"]:
            ia = acc[smp["input"]]
            if "max" in ia:
                dur = max(dur, ia["max"][0])
        paths = {}
        for ch in a["channels"]:
            paths[ch["target"].get("path")] = paths.get(ch["target"].get("path"), 0) + 1
        anims.append({"name": a.get("name"), "channels": len(a["channels"]), "duration_s": round(dur, 3), "paths": paths})
    out["animations"] = anims
    # bounds in world space via node hierarchy (accessor min/max corners)
    nodes = g.get("nodes", [])
    scene = g.get("scenes", [{}])[g.get("scene", 0)] if g.get("scenes") else {"nodes": list(range(len(nodes)))}
    mn = [1e30] * 3
    mx = [-1e30] * 3

    def visit(i, parent):
        n = nodes[i]
        M = mat_mul(parent, node_matrix(n))
        if "mesh" in n:
            for p in meshes[n["mesh"]]["primitives"]:
                a = acc[p["attributes"]["POSITION"]]
                if "min" in a and "max" in a:
                    lo, hi = a["min"], a["max"]
                    for cx in (lo[0], hi[0]):
                        for cy in (lo[1], hi[1]):
                            for cz in (lo[2], hi[2]):
                                w = xform(M, [cx, cy, cz])
                                for k in range(3):
                                    mn[k] = min(mn[k], w[k])
                                    mx[k] = max(mx[k], w[k])
        for c in n.get("children", []):
            visit(c, M)

    I4 = [[1 if i == j else 0 for j in range(4)] for i in range(4)]
    for r in scene.get("nodes", []):
        visit(r, I4)
    if mn[0] < 1e29:
        out["bounds_min"] = [round(v, 3) for v in mn]
        out["bounds_max"] = [round(v, 3) for v in mx]
        out["size_xyz_m"] = [round(mx[k] - mn[k], 3) for k in range(3)]
    # sanity checks
    if binchunk is None and any("uri" not in b for b in g.get("buffers", [])):
        out["problems"].append("BIN chunk yok")
    for b in g.get("buffers", []):
        if binchunk is not None and "uri" not in b and b["byteLength"] > len(binchunk):
            out["problems"].append("Buffer uzunluğu BIN chunk'tan büyük (kesik)")
    for i, a in enumerate(acc):
        if "bufferView" in a:
            bv = bvs[a["bufferView"]]
            need = a.get("byteOffset", 0) + (a["count"] - 1) * max(bv.get("byteStride", 0), COMP_SIZE[a["componentType"]] * TYPE_N[a["type"]]) + COMP_SIZE[a["componentType"]] * TYPE_N[a["type"]]
            if need > bv["byteLength"]:
                out["problems"].append(f"Accessor {i} bufferView dışına taşıyor")
                break
    if "NORMAL" not in attrs:
        out["problems"].append("Normal verisi yok")
    if "TEXCOORD_0" not in attrs:
        out["problems"].append("UV yok")
    return out


if __name__ == "__main__":
    res = []
    for p in sorted(glob.glob(sys.argv[1] + "/**/*.glb", recursive=True)):
        try:
            res.append(inspect(p))
        except Exception as e:
            res.append({"file": p, "problems": [f"PARSE HATASI: {e}"]})
    json.dump(res, open(sys.argv[2], "w"), ensure_ascii=False, indent=1)
    for r in res:
        print("\n#####", r["file"], r.get("size_mb"), "MB | gen:", r.get("generator"))
        print(" meshes", r.get("meshes"), "prims", r.get("primitives"), "verts", r.get("vertices"), "tris", r.get("triangles"), "nodes", r.get("nodes"))
        print(" attrs", r.get("vertex_attributes"), "ext", r.get("extensionsUsed"), "req", r.get("extensionsRequired"))
        print(" size_m", r.get("size_xyz_m"), "min", r.get("bounds_min"))
        for m in r.get("materials", []):
            print("  MAT", m)
        for im in r.get("images", []):
            print("  IMG", im)
        for s in r.get("skins", []):
            print("  SKIN", s["name"], s["joints"], "joints:", s["joint_names_sample"][:70])
        for a in r.get("animations", []):
            print("  ANIM", a)
        if r.get("morph_targets"):
            print("  MORPH", r["morph_targets"])
        print(" node_names", r.get("node_names")[:15] if r.get("node_names") else None)
        print(" PROBLEMS:", r.get("problems"))

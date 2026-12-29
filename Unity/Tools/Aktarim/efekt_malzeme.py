#!/usr/bin/env python3
"""Efekt malzemelerini (Art/Web/Efekt/*.mat) yazar: her biri kendi gölgelendiricisi ve dokularıyla. Önce meta_uret.py çalışmış olmalı (GUID'ler .meta'dan okunur)."""
import os, re
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "SonCephe", "Art")
L = {"NamluAlevi": {}, "MermiIzi": {}, "DesenEfekti": {f"_A{i}": f"Web/Desen/Efekt_Atlas{i}.png" for i in range(4)}, "Duman": {"_BaseMap": "Web/Efekt/Sis_Bulut.png"},
     "Kelebek": {"_BaseMap": "Web/Desen/Kelebek.png"}, "Yangin": {}, "Bulaniklik": {}, "Serit": {}, "FuzeIzi": {}, "SandikIsigi": {}, "YardimDumani": {"_BaseMap": "Web/Efekt/Sis_Bulut.png"}}
def guid(y): return re.search(r"guid: (\w{32})", open(os.path.join(KOK, y + ".meta")).read()).group(1)
sablon = open(os.path.join(KOK, "Web/Malzeme/Silah_Desen.mat")).read()
for ad, doku in L.items():
    s = sablon.replace("m_Name: Silah_Desen", "m_Name: " + ad)
    s = re.sub(r"m_Shader: \{.*?\}", "m_Shader: {fileID: 4800000, guid: %s, type: 3}" % guid(f"Shaders/SC_{ad}.shader"), s)
    if doku:
        s = s.replace("    m_TexEnvs: []\n", "    m_TexEnvs:\n" + "".join("    - %s:\n        m_Texture: {fileID: 2800000, guid: %s, type: 3}\n        m_Scale: {x: 1, y: 1}\n        m_Offset: {x: 0, y: 0}\n" % (k, guid(v)) for k, v in doku.items()))
    s = re.sub(r"    m_Floats:\n(    - .*\n)+", "    m_Floats: []\n", s); s = re.sub(r"    m_Colors:\n(    - .*\n)+", "    m_Colors: []\n", s)
    s = s.replace("m_LightmapFlags: 4", "m_LightmapFlags: 0").replace("m_EnableInstancingVariants: 1", "m_EnableInstancingVariants: 0")
    open(os.path.join(KOK, "Web/Efekt", ad + ".mat"), "w").write(s)
s = sablon.replace("m_Name: Silah_Desen", "m_Name: SandikUzak"); s = re.sub(r"m_Shader: \{.*?\}", "m_Shader: {fileID: 4800000, guid: %s, type: 3}" % guid("Shaders/SC_WebLit.shader"), s)
s = s.replace("- _Metallic: 0\n", "- _Metallic: 0.15\n").replace("- _Smoothness: 0.5\n", "- _Smoothness: 0.28\n"); open(os.path.join(KOK, "Web/Efekt/SandikUzak.mat"), "w").write(s)   # sandik.js: köşe renkli, puruz .72, metal .15
h = s.replace("m_Name: SandikUzak", "m_Name: HedefDemir").replace("- _Metallic: 0.15\n", "- _Metallic: 0.2\n").replace("- _Smoothness: 0.28\n", "- _Smoothness: 0.4\n"); open(os.path.join(KOK, "Web/Efekt/HedefDemir.mat"), "w").write(h)   # egitimui.js: köşe renkli tahta, demir ve çelik
h = s.replace("m_Name: SandikUzak", "m_Name: HedefKagit").replace("- _Metallic: 0.15\n", "- _Metallic: 0\n").replace("- _Smoothness: 0.28\n", "- _Smoothness: 0.1\n"); t = "    - _BaseMap:\n        m_Texture: {fileID: 2800000, guid: %s, type: 3}\n        m_Scale: {x: 1, y: 1}\n        m_Offset: {x: 0, y: 0}\n" % guid("Web/Efekt/Hedef_Kagit.png")
h = h.replace("    m_TexEnvs: []\n", "    m_TexEnvs:\n" + t) if "m_TexEnvs: []" in h else re.sub(r"    m_TexEnvs:\n", "    m_TexEnvs:\n" + t, h, count=1); open(os.path.join(KOK, "Web/Efekt/HedefKagit.mat"), "w").write(h)
print(len(L) + 3, "malzeme")

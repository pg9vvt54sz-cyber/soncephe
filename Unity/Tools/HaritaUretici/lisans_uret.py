#!/usr/bin/env python3
"""Harita içeriğinin lisans dökümünü kit kayıtlarından üretir ve LISANSLAR.md'nin "## Harita" bölümünü yeniler.
Kullanım: python3 lisans_uret.py <ph/out> <LISANSLAR.md> [<LISANSLAR.md> ...]"""
import json, os, sys, re
out, hedefler = sys.argv[1], sys.argv[2:]
s = ["## Harita modelleri ve dokuları", "",
     "Haritadaki hazır modellerin tamamı CC0 (kamu malı) lisanslıdır; atıf zorunlu değildir, kaynaklar teşekkür için yazılmıştır.",
     "Modeller oyuna uyarlanmıştır: gerçek ölçü, tek doku atlası, ayrıntı düzeyleri, çarpışma kutuları.", ""]
for kit in sorted(os.listdir(out)):
    f = os.path.join(out, kit, f"kit_{kit}.json")
    if not os.path.exists(f): continue
    j = json.load(open(f, encoding="utf-8")); ms = j.get("models") or j.get("modeller") or []
    ms = list(ms.values()) if isinstance(ms, dict) else ms
    s += [f"### {kit} kiti ({len(ms)} model)", "", "| Oyundaki ad | Kaynak | Yapan | Lisans |", "|---|---|---|---|"]
    for m in ms:
        if not isinstance(m, dict): continue
        k = m.get("kaynak") if isinstance(m.get("kaynak"), dict) else {}
        url = k.get("url") or m.get("url") or ""
        if isinstance(url, list): url = " ".join(url)
        notes = m.get("notes") or ""
        ad = re.search(r'"([^"]+)"', notes)
        if not url:
            u = re.search(r"https?://\S+", notes)
            url = u.group(0).rstrip(";,)") if u else (f"https://polyhaven.com/a/{m['slug']}" if notes.startswith("Poly Haven") and ad and ad.group(1) == m.get("slug") and not re.match(r"(doga|sokak)_", m["slug"]) else "https://polyhaven.com/models" if "Poly Haven" in notes else "")
        yapan = m.get("author") or k.get("yazar") or k.get("author") or ""
        if not yapan:
            y = re.search(r"\(([^()]*?)\)\s*(?:,|\(|$|https)", notes) if "OpenGameArt" not in notes else re.search(r"-\s*(.+?)\s*\(CC0\)", notes)
            yapan = y.group(1) if y and "CC0" not in y.group(1) else ("Poly Haven" if "Poly Haven" in notes else "")
        s.append(f"| {m['name']} | {(ad.group(1) + ' · ') if ad else ''}{url} | {yapan} | {m.get('licence') or k.get('lisans') or 'CC0'} |")
    s.append("")
d = os.path.join(out, "Dokular", "dokular.json")
if os.path.exists(d):
    j = json.load(open(d, encoding="utf-8")); s += ["### Zemin ve duvar dokuları (Poly Haven, CC0)", "", "| Oyundaki ad | Kaynak | Yapan |", "|---|---|---|"]
    for ad, v in j["web"].items():
        for kay in v.get("kaynak", []): s.append(f"| {ad} | https://polyhaven.com/a/{kay} | {', '.join(v.get('yazar', {}).get(kay, []))} |")
    s.append("")
s += ["### Yapay zekâ ile üretilen modeller (Tripo AI, proje sahibinin hesabı)", "",
      "Harabe_Apt_1/2/3, Harabe_Ev_1, Tugla_Bina_1, Depo_Tripo_1, Su_Kulesi_1, Ucak_Enkaz_1, Tank_Enkaz_1, Kamyon_Enkaz_1, Otobus_Enkaz_1,",
      "Helikopter_Enkaz_1, Kum_Torbasi_Siper_1, Ucak_Parca_1, ZirhliArac, AskeriKamyon, NakliyeUcagi. Ayrıntı: Belgeler/KREDI_DEFTERI.md", ""]
blok = "\n".join(s)
for h in hedefler:
    t = open(h, encoding="utf-8").read() if os.path.exists(h) else "# Son Cephe: üçüncü taraf içerik ve lisanslar\n"
    i = t.find("## Harita modelleri ve dokuları")
    t = (t[:i] if i >= 0 else t.rstrip() + "\n\n") + blok
    open(h, "w", encoding="utf-8").write(t); print("yazıldı", h, len(blok))

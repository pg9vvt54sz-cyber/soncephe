using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Map;
using UnityEngine;
using static SonCephe.Map.SCJson;

namespace SonCephe.Tests
{
    /// <summary>
    /// Şehir v2 (tarayıcı oyunundan taşınan şehir) veri doğrulaması: JSON ayrıştırma, koordinat/yaw dönüşümü, sektör ataması,
    /// ev eşlemesi, kit kaydı, zemin splat'i, sayım. Kurulumdan önce de çalışır; motor çağrısı kullanmaz (dosya okuma + saf
    /// matematik), bu yüzden Unity dışında da koşturulabilir. Bileşen ve kurulum testleri: SehirV2BilesenTestleri.
    /// </summary>
    public class SehirV2Testleri
    {
        static SehirVerisi s_Veri;
        static SehirKitKayitlari s_Kayit;
        static SehirVerisi Veri => s_Veri ?? (s_Veri = SehirVerisi.Coz(File.ReadAllText(SCSehirKurucu.DuzenYolu)));
        static SehirKitKayitlari Kayit => s_Kayit ?? (s_Kayit = SehirKitKayitlari.Coz(File.ReadAllText(SCSehirKurucu.KitKaydi)));
        static List<SehirBinaTanimi> Binalar => SehirEvEsleme.Adaylar(File.ReadAllText(SCSehirKurucu.BinaKaydi));

        static void Yakin(Vector3 a, Vector3 b, float pay, string ne)
        {
            float d = Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Max(Mathf.Abs(a.y - b.y), Mathf.Abs(a.z - b.z)));
            Assert.LessOrEqual(d, pay, $"{ne}: ({a.x:F4}, {a.y:F4}, {a.z:F4}) != ({b.x:F4}, {b.y:F4}, {b.z:F4})");
        }

        // ------------------------------------------------------------------ JSON ayrıştırma
        [Test]
        public void Veri_HamJsonIleAyniSayilar()
        {
            var ham = O(Parse(File.ReadAllText(SCSehirKurucu.DuzenYolu)));
            var v = Veri;
            Assert.AreEqual(920f, v.dunya, 1e-3f, "dünya");
            Assert.AreEqual(4, v.plan.Length); Assert.IsTrue(v.plan.All(r => r.Length == 4), "plan 4x4");
            Assert.AreEqual(L(Get(ham, "yollar")).Count, v.yollar.Count, "yollar");
            Assert.AreEqual(L(Get(ham, "cizgi")).Count, v.cizgiler.Count, "cizgi");
            Assert.AreEqual(L(Get(ham, "kaldirim")).Count, v.kaldirimlar.Count, "kaldirim");
            Assert.AreEqual(L(Get(ham, "evler")).Count, v.evler.Count, "evler");
            Assert.AreEqual(L(Get(ham, "duvar")).Count, v.duvarlar.Count, "duvar");
            Assert.AreEqual(L(Get(ham, "ozel")).Count, v.ozel.Count, "ozel");
            Assert.AreEqual(L(Get(ham, "ates")).Count, v.ates.Count, "ates");
            Assert.AreEqual(L(Get(ham, "duman")).Count, v.duman.Count, "duman");
            Assert.AreEqual(L(Get(ham, "yanik")).Count, v.yanik.Count, "yanik");
            Assert.AreEqual(L(Get(ham, "boya")).Count, v.boya.Count, "boya");
            Assert.AreEqual(L(Get(ham, "lamba")).Count, v.lamba.Count, "lamba");
            Assert.AreEqual(L(Get(ham, "arac")).Count, v.arac.Count, "arac");
            var ornek = O(Get(ham, "ornek"));
            Assert.AreEqual(ornek.Count, v.ornek.Count, "ornek model sayısı");
            Assert.AreEqual(ornek.Values.Sum(l => L(l).Count), v.OrnekSayisi, "ornek sayısı");
            Assert.Greater(v.evler.Count, 400); Assert.Greater(v.OrnekSayisi, 5000); Assert.Greater(v.yollar.Count, 50);
        }

        [Test]
        public void Veri_AlanlarDogruOkunur()
        {
            var ham = O(Parse(File.ReadAllText(SCSehirKurucu.DuzenYolu)));
            var v = Veri;
            var e0 = O(L(Get(ham, "evler"))[0]);
            Assert.AreEqual(F(Get(e0, "x")), v.evler[0].x, 1e-4f); Assert.AreEqual(F(Get(e0, "z")), v.evler[0].z, 1e-4f);
            Assert.AreEqual(F(Get(e0, "w")), v.evler[0].w, 1e-4f); Assert.AreEqual(F(Get(e0, "d")), v.evler[0].d, 1e-4f);
            Assert.AreEqual(S(Get(e0, "style")), v.evler[0].style); Assert.AreEqual(I(Get(e0, "floors")), v.evler[0].floors);
            Assert.AreEqual(F(Get(e0, "yaw")), v.evler[0].yaw, 1e-5f);
            // örnek kaydı: [x, y, z, yaw, ölçek, renk, eğimX, eğimZ, ölçekY]
            foreach (var kv in O(Get(ham, "ornek")))
            {
                var h = L(L(kv.Value)[0]); var o = v.ornek[kv.Key][0];
                Assert.AreEqual(F(h[0]), o.x, 1e-4f); Assert.AreEqual(F(h[1]), o.y, 1e-4f); Assert.AreEqual(F(h[2]), o.z, 1e-4f);
                Assert.AreEqual(F(h[3]), o.yaw, 1e-5f); Assert.AreEqual(F(h[4]), o.olcek, 1e-5f); Assert.AreEqual(I(h[5]), o.renk);
                Assert.AreEqual(F(h[6]), o.egimX, 1e-5f); Assert.AreEqual(F(h[7]), o.egimZ, 1e-5f); Assert.AreEqual(F(h[8]), o.olcekY, 1e-5f);
            }
            Assert.IsTrue(v.evler.All(e => e.style == "ev" || e.style == "apartman" || e.style == "dukkan"), "ev türleri");
            Assert.IsTrue(v.evler.All(e => e.w > 3f && e.d > 3f && e.floors >= 1), "ev ölçüleri");
            Assert.IsTrue(v.yollar.All(y => y.d.Gen > 0f && y.d.Der > 0f), "yol dikdörtgenleri");
            Assert.AreEqual(new Color32(0x12, 0x34, 0x56, 255), SehirDonusum.Renk(0x123456));
        }

        // ------------------------------------------------------------------ koordinat / yaw dönüşümü
        [Test]
        public void Donusum_KonumZAynasi()
        {
            // three.js: +X doğu, +Z güney  →  Unity: +X doğu, +Z kuzey
            Yakin(SehirDonusum.Konum(12f, 3f, 40f), new Vector3(12f, 3f, -40f), 0f, "konum");
        }

        [Test]
        public void Donusum_BinaYawTablosu_KapiSokagaBakar()
        {
            // sehir.js YAW = { N: 0, S: π, W: π/2, E: −π/2 }; N = kapı kuzeye (three.js −Z = Unity +Z)
            var tablo = new (float yaw, Vector3 kapi, float derece)[]
            {
                (0f, new Vector3(0, 0, 1), 0f), ((float)Math.PI, new Vector3(0, 0, -1), 180f),
                ((float)(Math.PI / 2), new Vector3(-1, 0, 0), -90f), ((float)(-Math.PI / 2), new Vector3(1, 0, 0), 90f),
            };
            foreach (var t in tablo)
            {
                // bina varlıklarında giriş yerel +Z'dedir (_binalar.json)
                Yakin(SehirDonusum.Dondur(SehirDonusum.BinaDonus(t.yaw), new Vector3(0, 0, 1)), t.kapi, 1e-5f, "kapı yönü yaw=" + t.yaw);
                Yakin(new SehirEv { yaw = t.yaw }.KapiYonu, t.kapi, 1e-5f, "KapiYonu yaw=" + t.yaw);
                Assert.AreEqual(0f, Mathf.Abs(SehirDonusum.Norm(SehirDonusum.BinaYawDerece(t.yaw) - t.derece)), 1e-3f, "derece yaw=" + t.yaw);
            }
            // tarayıcıdaki kapı yönü: Ry(yaw)·(0,0,−1) = (−sin, 0, −cos) → Unity (−sin, 0, +cos)
            for (float yaw = -3f; yaw < 3f; yaw += 0.37f)
                Yakin(SehirDonusum.Dondur(SehirDonusum.BinaDonus(yaw), new Vector3(0, 0, 1)), new Vector3(-Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), 1e-5f, "bina yaw " + yaw);
        }

        /// <summary>three.js'in yaptığını matrislerle (çift duyarlık) yeniden hesaplar: dünya = T + Ry(yaw)·Rx(ex)·Rz(ez)·S·p.</summary>
        static Vector3 ThreeDunya(SehirOrnek o, double px, double py, double pz)
        {
            px *= o.olcek; py *= o.olcekY; pz *= o.olcek;
            double c = Math.Cos(o.egimZ), s = Math.Sin(o.egimZ);
            double x = c * px - s * py, y = s * px + c * py, z = pz;                 // Rz
            c = Math.Cos(o.egimX); s = Math.Sin(o.egimX);
            double y2 = c * y - s * z, z2 = s * y + c * z;                           // Rx
            c = Math.Cos(o.yaw); s = Math.Sin(o.yaw);
            double x3 = c * x + s * z2, z3 = -s * x + c * z2;                        // Ry
            return new Vector3((float)(o.x + x3), (float)(o.y + y2), (float)(o.z + z3));
        }

        [Test]
        public void Donusum_Ornek_MatrisHesabiIleAyni()
        {
            // Unity FBX yerel uzayı, web (glTF) yerel uzayının X aynasıdır: web (px,py,pz) ↔ Unity (−px,py,pz).
            // Beklenen Unity dünya noktası = three.js dünya noktasının Z aynası.
            var ornekler = new[]
            {
                new SehirOrnek { x = 10f, y = 0f, z = -20f, yaw = 0f, olcek = 1f, olcekY = 1f },
                new SehirOrnek { x = 10f, y = 0f, z = -20f, yaw = 1.5708f, olcek = 1f, olcekY = 1f },
                new SehirOrnek { x = -133.5f, y = 0.4f, z = 251.25f, yaw = 0.7f, egimZ = 0.12f, olcek = 1f, olcekY = 1f },
                new SehirOrnek { x = 300f, y = 1f, z = 77f, yaw = 4.73f, egimX = 0.1f, egimZ = -0.09f, olcek = 1.2f, olcekY = 0.9f },
                new SehirOrnek { x = -5f, y = 0f, z = 5f, yaw = -2.2f, egimX = -0.3f, egimZ = 0.25f, olcek = 0.85f, olcekY = 1.15f },
            };
            var noktalar = new[] { new Vector3(1f, 2f, 3f), new Vector3(-0.4f, 5.5f, 0.2f), new Vector3(0.05f, 1.57f, 0.08f), new Vector3(2f, 0f, 0f), new Vector3(0f, 0f, 2f) };
            foreach (var o in ornekler)
                foreach (var p in noktalar)   // p: web yerel
                {
                    var t = ThreeDunya(o, p.x, p.y, p.z);
                    var beklenen = new Vector3(t.x, t.y, -t.z);
                    Yakin(SehirDonusum.OrnekNokta(o, new Vector3(-p.x, p.y, p.z)), beklenen, 2e-4f, $"yaw {o.yaw} eğim ({o.egimX}, {o.egimZ}) nokta {p}");
                }
            // el hesabı: yaw 0'da web yerel +Z (güney) Unity dünyasında −Z'dir; Unity yerel +Z de −Z'ye bakar (180° dönüş)
            Yakin(SehirDonusum.Dondur(SehirDonusum.OrnekDonus(0f), new Vector3(0, 0, 1)), new Vector3(0, 0, -1), 1e-5f, "yaw 0");
            Yakin(SehirDonusum.Dondur(SehirDonusum.OrnekDonus(0f), new Vector3(1, 0, 0)), new Vector3(-1, 0, 0), 1e-5f, "yaw 0 X");
            // yaw π/2: web yerel +Z → three.js +X (doğu); Unity yerel +Z → Unity +X
            Yakin(SehirDonusum.Dondur(SehirDonusum.OrnekDonus((float)(Math.PI / 2)), new Vector3(0, 0, 1)), new Vector3(1, 0, 0), 1e-5f, "yaw 90");
            Assert.AreEqual(180f, SehirDonusum.OrnekYawDerece(0f), 1e-3f);
            Assert.AreEqual(90f, SehirDonusum.OrnekYawDerece((float)(Math.PI / 2)), 1e-3f);
            // eğimsiz örnekte dönüş, OrnekYawDerece kadar Y dönüşüdür
            for (float yaw = 0f; yaw < 6.3f; yaw += 0.41f)
            {
                double a = SehirDonusum.OrnekYawDerece(yaw) * Math.PI / 180.0;
                Yakin(SehirDonusum.Dondur(SehirDonusum.OrnekDonus(yaw), new Vector3(0, 0, 1)), new Vector3((float)Math.Sin(a), 0f, (float)Math.Cos(a)), 1e-4f, "yaw derece " + yaw);
            }
        }

        [Test]
        public void Donusum_AsimetrikModel_IsikNoktasiLambaVerisiyleAyni()
        {
            // PH_Projektor_Ayakli'nin ışık noktası eksen dışındadır (x = 0,05, z = 0,08): yön ya da ayna hatası burada görünür.
            // `lamba` listesini tarayıcı kendi dönüşümüyle üretmiştir; Unity dönüşümü aynı dünya noktasını (x, y, −z) vermelidir.
            var v = Veri; var k = Kayit;
            int denenen = 0;
            foreach (string ad in new[] { "PH_Projektor_Ayakli", "PH_Sokak_Lambasi_1" })
            {
                Assert.IsTrue(k.modeller.TryGetValue(ad, out var m) && m.isikVar, ad + " ışık kaydı");
                Assert.IsTrue(v.ornek.ContainsKey(ad), ad + " örnekleri");
                bool asimetrik = Mathf.Abs(m.isikPos.x) > 0.01f;
                foreach (var o in v.ornek[ad])
                {
                    if (o.egimX != 0f || o.egimZ != 0f) continue;   // tarayıcı lamba konumunda eğimi hesaba katmaz
                    var p = SehirDonusum.OrnekNokta(o, m.isikPos, m.webOlcek);
                    float en = float.MaxValue;
                    foreach (var l in v.lamba)
                        en = Mathf.Min(en, Mathf.Max(Mathf.Abs(l.x - p.x), Mathf.Max(Mathf.Abs(l.y - p.y), Mathf.Abs(-l.z - p.z))));
                    Assert.Less(en, 0.01f, $"{ad} ({o.x}, {o.z}) ışık noktası lamba listesinde yok (en yakın {en:F3} m)");
                    if (asimetrik)
                    {
                        // X işareti ters alınsaydı (ayna unutulsaydı) nokta ~10 cm kayardı: testin ayırt edici olduğunu gösterir
                        var ters = SehirDonusum.OrnekNokta(o, new Vector3(-m.isikPos.x, m.isikPos.y, m.isikPos.z), m.webOlcek);
                        float en2 = float.MaxValue;
                        foreach (var l in v.lamba)
                            en2 = Mathf.Min(en2, Mathf.Max(Mathf.Abs(l.x - ters.x), Mathf.Max(Mathf.Abs(l.y - ters.y), Mathf.Abs(-l.z - ters.z))));
                        Assert.Greater(en2, 0.05f, "asimetrik denetim ayırt etmiyor");
                        denenen++;
                    }
                }
            }
            Assert.Greater(denenen, 0, "asimetrik örnek bulunamadı");
        }

        // ------------------------------------------------------------------ sektör ataması
        [Test]
        public void Sektor_Atamasi()
        {
            const float D = 920f;
            Assert.AreEqual(8, SehirDonusum.SektorSayisi(D));
            Assert.AreEqual(new Vector2Int(0, 0), SehirDonusum.Sektor(-460f, -460f, D));
            Assert.AreEqual(new Vector2Int(7, 7), SehirDonusum.Sektor(459.9f, 459.9f, D));
            Assert.AreEqual(new Vector2Int(4, 4), SehirDonusum.Sektor(0f, 0f, D));
            Assert.AreEqual(new Vector2Int(3, 4), SehirDonusum.Sektor(-0.01f, 0f, D));
            Assert.AreEqual(new Vector2Int(1, 0), SehirDonusum.Sektor(-345f, -345.01f, D));
            Assert.AreEqual(new Vector2Int(1, 1), SehirDonusum.Sektor(-345f, -345f, D));
            // şehir dışı (çevre kuşağı) kenar sektöre alınır
            Assert.AreEqual(new Vector2Int(0, 7), SehirDonusum.Sektor(-900f, 900f, D));
            // j kuzeyden güneye artar: j = 0 Unity'de en kuzeydeki (+Z) sıradır
            Yakin(SehirDonusum.SektorMerkezi(0, 0, D), new Vector3(-402.5f, 0f, 402.5f), 1e-3f, "merkez 0,0");
            Yakin(SehirDonusum.SektorMerkezi(7, 7, D), new Vector3(402.5f, 0f, -402.5f), 1e-3f, "merkez 7,7");
            Yakin(SehirDonusum.SektorMerkezi(4, 3, D), new Vector3(57.5f, 0f, 57.5f), 1e-3f, "merkez 4,3");
        }

        [Test]
        public void Sektor_HerOrnekKendiSektorununIcinde()
        {
            var v = Veri; int n = SehirDonusum.SektorSayisi(v.dunya); float yari = SehirDonusum.SektorBoyu * 0.5f + 1e-3f;
            var dolu = new HashSet<Vector2Int>();
            void Denetle(float x, float z, string ne)
            {
                var s = SehirDonusum.Sektor(x, z, v.dunya);
                Assert.IsTrue(s.x >= 0 && s.x < n && s.y >= 0 && s.y < n, ne + " sektör aralık dışı");
                var c = SehirDonusum.SektorMerkezi(s.x, s.y, v.dunya); var p = SehirDonusum.Konum(x, 0f, z);
                bool kenarX = s.x == 0 || s.x == n - 1, kenarZ = s.y == 0 || s.y == n - 1;
                if (!kenarX || Mathf.Abs(x) <= v.dunya * 0.5f) Assert.LessOrEqual(Mathf.Abs(p.x - c.x), yari, ne + " x");
                if (!kenarZ || Mathf.Abs(z) <= v.dunya * 0.5f) Assert.LessOrEqual(Mathf.Abs(p.z - c.z), yari, ne + " z");
                dolu.Add(s);
            }
            foreach (var kv in v.ornek) foreach (var o in kv.Value) Denetle(o.x, o.z, kv.Key);
            foreach (var e in v.evler) Denetle(e.x, e.z, "ev");
            foreach (var l in v.lamba) Denetle(l.x, l.z, "lamba");
            Assert.AreEqual(n * n, dolu.Count, "boş sektör var");
            // sayım dağılımı da aynı atamayı kullanır
            Assert.AreEqual(v.OrnekSayisi, SehirSayim.SektorDagilimi(v).Values.Sum(), "sektör dağılımı toplamı");
        }

        // ------------------------------------------------------------------ evler
        [Test]
        public void Evler_ParsellerBirbirineVeYollaraTasmaz()
        {
            var v = Veri;
            var r = v.evler.Select(e => e.Parsel).ToArray();
            for (int i = 0; i < r.Length; i++)
            {
                for (int j = i + 1; j < r.Length; j++)
                    Assert.GreaterOrEqual(SehirDortgen.Aralik(r[i], r[j]), 0f, $"parsel {i} ile {j} çakışıyor");
                foreach (var y in v.yollar)
                    Assert.GreaterOrEqual(SehirDortgen.Aralik(r[i], y.d), 0f, $"parsel {i} yola taşıyor");
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(r[i].x0), Mathf.Abs(r[i].x1), Mathf.Abs(r[i].z0), Mathf.Abs(r[i].z1)), v.dunya * 0.5f, $"parsel {i} dünya dışında");
            }
        }

        [Test]
        public void Evler_SecilenBinalarBirbirineVeYollaraTasmaz()
        {
            var v = Veri; var binalar = Binalar;
            Assert.GreaterOrEqual(binalar.Count, 4, "aday bina");
            var sec = SehirEvEsleme.HepsiniSec(v, binalar);
            Assert.AreEqual(v.evler.Count, sec.Length);
            var r = new SehirDortgen[sec.Length];
            for (int i = 0; i < sec.Length; i++)
            {
                Assert.IsFalse(string.IsNullOrEmpty(sec[i].bina), $"ev {i} için bina seçilmedi");
                Assert.IsTrue(sec[i].sx >= 1f - SehirEvEsleme.OlcekPay - 1e-4f && sec[i].sx <= 1f + SehirEvEsleme.OlcekPay + 1e-4f, $"ev {i} sx {sec[i].sx}");
                Assert.IsTrue(sec[i].sz >= 1f - SehirEvEsleme.OlcekPay - 1e-4f && sec[i].sz <= 1f + SehirEvEsleme.OlcekPay + 1e-4f, $"ev {i} sz {sec[i].sz}");
                Assert.IsTrue(sec[i].sigdi, $"ev {i} ({v.evler[i].style} {v.evler[i].w}x{v.evler[i].d}) → {sec[i].bina} sığmadı (taşma {sec[i].tasma:F2} m)");
                r[i] = v.evler[i].Taban(sec[i].gen, sec[i].der);
            }
            for (int i = 0; i < r.Length; i++)
            {
                for (int j = i + 1; j < r.Length; j++)
                    Assert.GreaterOrEqual(SehirDortgen.Aralik(r[i], r[j]), 0f, $"bina {i} ({sec[i].bina}) ile {j} ({sec[j].bina}) çakışıyor");
                foreach (var y in v.yollar)
                    Assert.GreaterOrEqual(SehirDortgen.Aralik(r[i], y.d), 0f, $"bina {i} ({sec[i].bina}) yola taşıyor");
            }
            var ozet = SehirSayim.Evler(v, sec);
            Assert.AreEqual(v.evler.Count, ozet.esleme.Values.Sum());
            Assert.AreEqual(0, ozet.sigmayan);
        }

        [Test]
        public void Evler_KapiSokagaBakar()
        {
            // kapı yönünde, parselin önünde (≤ 14 m) bir yol ya da kaldırım olmalı
            var v = Veri; int yok = 0;
            foreach (var e in v.evler)
            {
                var k = e.KapiYonu;   // Unity; three.js'te z işareti ters
                bool var = false;
                for (float t = 0.5f; t <= 14f && !var; t += 0.5f)
                {
                    float px = e.x + k.x * (e.d * 0.5f + t), pz = e.z - k.z * (e.d * 0.5f + t);
                    foreach (var y in v.yollar) if (px >= y.d.x0 && px <= y.d.x1 && pz >= y.d.z0 && pz <= y.d.z1) { var = true; break; }
                }
                if (!var) yok++;
            }
            Assert.LessOrEqual(yok, v.evler.Count / 20, $"{yok} evin kapısı yola bakmıyor");
        }

        // ------------------------------------------------------------------ kit kaydı
        [Test]
        public void Kayit_HerOrnekAdininKarsiligiVar()
        {
            var v = Veri; var k = Kayit;
            var eksik = new List<string>();
            foreach (string ad in v.ornek.Keys)
            {
                if (!k.modeller.TryGetValue(ad, out var m)) { eksik.Add(ad + " (kayıt yok)"); continue; }
                if (!k.kitler.ContainsKey(m.kit) && m.tur == "kit") eksik.Add(ad + " (kit yok: " + m.kit + ")");
                switch (m.tur)
                {
                    case "kit":
                    case "tripo":
                        if (string.IsNullOrEmpty(m.fbx) || !File.Exists(SCSehirKurucu.ArtMap + "/" + m.fbx)) eksik.Add(ad + " (FBX yok: " + m.fbx + ")");
                        else if (new FileInfo(SCSehirKurucu.ArtMap + "/" + m.fbx).Length < 2048) eksik.Add(ad + " (FBX boş)");
                        break;
                    case "zip": break;          // Art/Models altından SCPrefabBuilder kurar
                    case "prosedurel": break;   // trafik levhaları: FBX yok, kurucu ağ üretir
                    default: eksik.Add(ad + " (tür: " + m.tur + ")"); break;
                }
                if (m.col != "box" && m.col != "capsule" && m.col != "mesh" && m.col != "none") eksik.Add(ad + " (col: " + m.col + ")");
                if (m.Boy.x <= 0f || m.Boy.y <= 0f || m.Boy.z <= 0f) eksik.Add(ad + " (sınır kutusu)");
                if (v.model.TryGetValue(ad, out var web) && m.tur == "kit" && web.col != m.col) eksik.Add(ad + $" (col web {web.col} != kayıt {m.col})");
            }
            Assert.IsEmpty(eksik, string.Join("; ", eksik));
            foreach (string ad in new[] { "P_Levha_Dur", "P_Levha_Hiz", "P_Levha_Park", "P_Levha_Yaya" })
                if (v.ornek.ContainsKey(ad)) Assert.AreEqual("prosedurel", k.modeller[ad].tur, ad);
        }

        [Test]
        public void Kayit_KitDokulariVeFotoSetleriYerinde()
        {
            var eksik = new List<string>();
            foreach (var kit in Kayit.kitler.Values)
            {
                if (kit.prosedurel) continue;
                foreach (string d in new[] { kit.baseColor, kit.normal, kit.ms })
                    if (string.IsNullOrEmpty(d) || !File.Exists($"{SCSehirKurucu.ArtMap}/{kit.klasor}/{d}")) eksik.Add(kit.ad + "/" + d);
            }
            var reg = O(Parse(File.ReadAllText(SCSehirKurucu.ArtMap + "/Textures/_map_materials.json")));
            int foto = 0;
            foreach (var kv in reg)
            {
                if (!kv.Key.StartsWith("Foto_")) continue;
                foto++;
                var e = O(kv.Value);
                foreach (string alan in new[] { "baseColor", "normal", "ms" })
                    if (!File.Exists(SCSehirKurucu.ArtMap + "/Textures/" + S(Get(e, alan)))) eksik.Add(kv.Key + "." + alan);
            }
            Assert.IsEmpty(eksik, string.Join("; ", eksik));
            Assert.GreaterOrEqual(foto, 20, "fotoğraf doku seti");
            foreach (string eski in new[] { "Asfalt", "Kaldirim", "Beton", "Cim", "Toprak" }) Assert.IsTrue(reg.ContainsKey(eski), "eski anahtar korunmalı: " + eski);
        }

        // ------------------------------------------------------------------ zemin / sayım
        [Test]
        public void Zemin_SplatSinirlardaVeBoyaIslenmis()
        {
            var v = Veri; const int N = 256;
            float G = SehirZemin.Kenar(v);
            Assert.AreEqual(1320f, G, 1e-3f);
            var s = SehirZemin.Splat(v, N);
            double tas = 0, yanik = 0;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    for (int k = 0; k < 3; k++) Assert.IsTrue(s[y, x, k] >= 0f && s[y, x, k] <= 1f, "splat 0..1");
                    SehirZemin.Agirliklar(s[y, x, 0], s[y, x, 1], s[y, x, 2], out float c, out float t, out float ts, out float yn);
                    Assert.AreEqual(1f, c + t + ts + yn, 1e-3f, "katman ağırlıkları toplamı");
                    Assert.IsTrue(c >= 0f && t >= 0f && ts >= 0f && yn >= 0f, "katman ağırlığı eksi");
                    tas += s[y, x, 1]; yanik += s[y, x, 2];
                }
            Assert.Greater(tas, 1.0, "taş döşeme hiç boyanmamış"); Assert.Greater(yanik, 1.0, "yanık hiç boyanmamış");
            // en büyük taş döşeme dikdörtgeninin ortası: satır Unity +Z (kuzey) yönünde artar
            var enBuyuk = v.boya.Where(b => b.dikdortgen && b.k == 1 && b.g >= 0.5f).OrderByDescending(b => b.d.Gen * b.d.Der).First();
            int px = (int)((enBuyuk.d.MerkezX + G * 0.5f) / G * N), py = (int)((-enBuyuk.d.MerkezZ + G * 0.5f) / G * N);
            Assert.Greater(s[py, px, 1], 0.3f, "taş döşeme splat'te yerinde değil (Z aynası?)");
            // mulberry32 (tohum 77) tarayıcıdaki ile aynı diziyi vermeli
            var r = SehirZemin.Tohumla(77);
            Assert.AreEqual(0.4256013557314873, r(), 1e-12); Assert.AreEqual(0.0422197578009218, r(), 1e-12); Assert.AreEqual(0.6960067297331989, r(), 1e-12);
        }

        [Test]
        public void Sayim_JsonGecerliVeTutarli()
        {
            var v = Veri; var k = Kayit;
            var sec = SehirEvEsleme.HepsiniSec(v, Binalar);
            var kok = O(Parse(SehirSayim.Json(v, k, sec, "test", new Dictionary<string, string> { ["ek"] = "{\"a\": 1}" })));
            Assert.IsNotNull(kok, "sayım JSON'u ayrışmıyor");
            Assert.IsNotNull(Get(kok, "ek"));
            // her model adı sayımda bir kez geçer, örnek toplamı veriyle aynıdır
            string metin = SehirSayim.Json(v, k, sec, "test");
            foreach (string ad in v.ornek.Keys) Assert.IsTrue(metin.Contains("\"" + ad + "\""), ad + " sayımda yok");
        }
    }
}

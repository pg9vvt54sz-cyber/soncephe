using System.Collections.Generic;

namespace Rehine
{
    public enum Gorev : byte { Nobet, Pencere, Cati, Devriye, Muhafiz }

    /// <summary>Maçtaki herkes: asker, terörist, rehine.</summary>
    public sealed class Kisi
    {
        public byte no, gorunus; public Tur tur; public Hal hal; public string ad = ""; public HareketDurum h;
        public float can = 100, kask, yelek, kanama, dogus, bekle, dolum, iyiles, etkilesim, atisIzi, tetik; public int etkiHedef = -1;
        public SilahNo silah; public readonly int[] mermi = new int[3], yedek = new int[3], bomba = new int[3]; public int ilkyardim, hak, oldurme, kurtardi;
        public Girdi son; public bool atesBasili, bombaBasili, binBasili, bagli = true; public uint sonGirdi, atisNo; public readonly Queue<Girdi> kuyruk = new Queue<Girdi>();
        public int ucus = -1, ucusSira;
        // yapay zekâ
        public Gorev gorev; public V3 yuva; public float yuvaYaw, algi, farkinda, gorduAn = -99, hedefYaw, hedefPitch, seri, nisanla, karar, sapma = 1, takildi, pus; public int hedef = -1, yolNo, yakaladi = -1; public V3 sonYer; public bool suphe, yolda; public float hizi = 1;
        public readonly List<V3> yol = new List<V3>(); public bool toplandi;
        // gecikme telafisi: son bir saniyenin yerleri
        public readonly V3[] iz = new V3[32]; public readonly float[] izYaw = new float[32]; public readonly Durus[] izDurus = new Durus[32];
        public bool Canli => hal != Hal.Olu && hal != Hal.Kurtuldu;
        public bool Vurulur => hal == Hal.Saglam || hal == Hal.Yarali || hal == Hal.Bagli;
        public bool Ayakta => hal == Hal.Saglam;
    }

    public struct Olay { public OlayTur tur; public byte kim, hedef; public V3 p, q; public byte a; }
    public struct Alan { public V3 p; public BombaTur tur; public float bitis; public byte atan; }
}

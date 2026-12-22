using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Proje yolları ve FBX dışa aktarma raporundaki (Art/Models/_export_report.json) ölçüler.</summary>
    public static class SCPaths
    {
        public const string Root = "Assets/SonCephe";
        public const string Models = Root + "/Art/Models";
        public const string Textures = Root + "/Art/Textures";
        public const string UI = Root + "/Art/UI";
        public const string Materials = Root + "/Materials";
        public const string Animation = Root + "/Animation";
        public const string Prefabs = Root + "/Prefabs";
        public const string Scenes = Root + "/Scenes";
        public const string Data = Root + "/Data";
        public const string Settings = Root + "/Settings";
        public const string TestScene = Scenes + "/Sahne_KarakterTest.unity";

        public static readonly string[] Humans = { "Erkek", "Askim", "Tererist", "Zombi" };
        public const string Dog = "Kopek";
        /// <summary>Bütün silahlar. İlk beşi özgün modeller; sonrakiler tür silahları (keskin nişancı, pompalı, ağır makineli, hafif makineli, tabanca).</summary>
        public static readonly string[] Weapons = { "AKM", "M416", "M16", "Bicak", "ElBombasi", "KSR29", "R870", "M60", "VZ61", "M1911" };
        public static readonly string[] Props = { "Araba", "PatlamisAraba", "Helikopter", "YikikBina", "Kask" };
        public static readonly string[] AnimatedModels = { "Erkek", "Zombi", "Kopek" };

        /// <summary>FBX "Scale Factor" değerleri: karakter gerçek boyuna (m) ölçeklenir.</summary>
        public static readonly Dictionary<string, float> GlobalScale = new Dictionary<string, float>
        {
            { "Erkek", 1.8387f }, { "Askim", 1.7179f }, { "Tererist", 1.8185f }, { "Zombi", 1.7615f }, { "Kopek", 1.0236f },
        };

        /// <summary>Silah noktaları (Unity uzayı, kabza orijin, +Z namlu).</summary>
        public struct WeaponPoints { public Vector3 fore, muzzle, mag, sight; }

        public static readonly Dictionary<string, WeaponPoints> WeaponPointTable = new Dictionary<string, WeaponPoints>
        {
            { "AKM", new WeaponPoints { fore = new Vector3(0f, 0.0792f, 0.2816f), muzzle = new Vector3(0f, 0.1056f, 0.5016f), mag = new Vector3(0f, 0.0044f, 0.1056f), sight = new Vector3(0f, 0.1452f, -0.044f) } },
            { "M416", new WeaponPoints { fore = new Vector3(0f, -0.0168f, 0.3108f), muzzle = new Vector3(0f, 0.0924f, 0.5208f), mag = new Vector3(0f, -0.0336f, 0.1764f), sight = new Vector3(0f, 0.21f, 0.1176f) } },
            { "M16", new WeaponPoints { fore = new Vector3(0f, 0.07f, 0.32f), muzzle = new Vector3(0f, 0.095f, 0.559f), mag = new Vector3(0f, -0.01f, 0.11f), sight = new Vector3(0f, 0.207f, -0.03f) } },
            { "Bicak", new WeaponPoints { fore = Vector3.zero, muzzle = new Vector3(0f, -0.009f, 0.225f), mag = Vector3.zero, sight = Vector3.zero } },
            { "ElBombasi", new WeaponPoints { fore = Vector3.zero, muzzle = new Vector3(0f, 0.05f, 0f), mag = Vector3.zero, sight = Vector3.zero } },
        };

        /// <summary>Kaynak dokulardaki malzeme değerleri (_materials.json): metalik ve pürüzlülük (harita yoksa).</summary>
        public static readonly Dictionary<string, Vector2> MaterialFactors = new Dictionary<string, Vector2>
        {
            { "Erkek", new Vector2(0f, 0.9f) }, { "Askim", new Vector2(0f, 0.5f) },
        };

        public static bool IsHuman(string n) => System.Array.IndexOf(Humans, n) >= 0;
        public static bool IsCharacter(string n) => IsHuman(n) || n == Dog;
        public static string ModelPath(string n) => Models + "/" + n + ".fbx";
        public static string MaterialPath(string n) => Materials + "/M_" + n + ".mat";
    }
}

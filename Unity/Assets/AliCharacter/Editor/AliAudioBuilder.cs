using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>AliSoundTable'daki dosyaları ses bankasına bağlar.</summary>
    public static class AliAudioBuilder
    {
        public static void Run(List<string> log)
        {
            var b = AliEd.LoadOrCreate<AliAudioBank>(AliEd.AudioBank); var e = new AliAudioBank.Entry[(int)AliSound.Count]; int clips = 0; var missing = new List<string>();
            for (int i = 0; i < e.Length; i++)
            {
                var t = AliSoundTable.All[i]; var l = new List<AudioClip>(); foreach (string f in t.Files) { string p = AliEd.AudioFolder + "/" + f + (t.Loop ? ".ogg" : ".mp3"); var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p); if (c == null) missing.Add(Path.GetFileName(p)); else l.Add(c); }
                clips += l.Count; e[i] = new AliAudioBank.Entry { name = ((AliSound)i).ToString(), clips = l.ToArray(), volume = t.Volume, range = t.Range, jitter = t.Jitter, loop = t.Loop };
            }
            b.entries = e; EditorUtility.SetDirty(b); log.Add($"Sesler: {clips} dosya, {e.Count(x => x.clips.Length > 0)} ses" + (missing.Count > 0 ? ", EKSİK: " + string.Join(", ", missing) : "."));
        }
    }
}

using UnityEngine;

namespace SonCephe.Character
{
    public enum CharacterKind { Erkek = 0, Askim = 1 }

    /// <summary>Karakterin kimliği: tür, Türkçe görünen ad, portre. Lobi ve HUD bu bilgiyi kullanır.</summary>
    public class CharacterIdentity : MonoBehaviour
    {
        public CharacterKind kind;
        public string displayName = "Asker";
        public Sprite portrait;

        public static string DefaultName(CharacterKind k)
        {
            switch (k)
            {
                case CharacterKind.Erkek: return "Asker";
                case CharacterKind.Askim: return "Aşkım";
                default: return k.ToString();
            }
        }
    }
}

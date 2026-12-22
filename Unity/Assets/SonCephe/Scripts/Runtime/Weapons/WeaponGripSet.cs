using System;
using UnityEngine;

namespace SonCephe.Weapons
{
    /// <summary>
    /// Bir elin silah üzerindeki yeri: bilek konumu (silah prefabı uzayı: kabza orijinde, +Z namlu, m) ve dönüşler.
    /// Dönüşler "dinlenme pozundan fark" olarak saklanır, böylece kemiklerin yerel eksenlerinden bağımsızdır:
    ///   el dünya dönüşü = silahDönüşü × rotation × elinDinlenmeDönüşü (karakter kökü uzayında).
    ///   parmak farkları üst kemiğe göre zincirlenir: kök = el × fingers[0], orta = kök × fingers[1], uç = orta × fingers[2].
    /// Parmak sırası: başparmak, işaret, orta, yüzük, serçe × (kök, orta, uç).
    /// </summary>
    [Serializable]
    public class HandGrip
    {
        public bool valid;
        public Vector3 wrist;
        public Quaternion rotation = Quaternion.identity;
        public Quaternion[] fingers = new Quaternion[0];
        [Tooltip("İşaret parmağı tetiğin dışında (ateş etmiyorken): kök, orta, uç.")]
        public Quaternion[] indexOffTrigger = new Quaternion[0];

        public bool HasFingers => fingers != null && fingers.Length >= WeaponGripSet.FingerCount;
    }

    [Serializable]
    public class CharacterGrip
    {
        public string character = "Erkek";
        public HandGrip right = new HandGrip();
        public HandGrip left = new HandGrip();
        [Tooltip("Sol elin şarjörü (fişek yuvasını, şerit kutusunu) kavradığı yer.")]
        public HandGrip magazine = new HandGrip();
    }

    /// <summary>
    /// Bir silahın her karakter için hesaplanmış el bağlantıları. Çözücü (Tools/Silah/tutus) elin avucunu ve parmak içlerini
    /// silah modelinin gerçek yüzeyine oturtur; editör aracı (SCGripBuilder) sonucu bu varlığa ve silah prefabındaki hedef noktalarına yazar.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Silah El Bağlantıları", fileName = "Kavrama")]
    public class WeaponGripSet : ScriptableObject
    {
        public const int FingerCount = 15;
        public string weaponId;
        public CharacterGrip[] characters = new CharacterGrip[0];

        /// <summary>Karakterin bağlantısı; yoksa ilk kayıt (vücut ölçüsü farklı olsa da eller silahta kalır).</summary>
        public CharacterGrip Find(string character)
        {
            if (characters == null || characters.Length == 0) return null;
            for (int i = 0; i < characters.Length; i++)
                if (characters[i] != null && characters[i].character == character) return characters[i];
            return characters[0];
        }

        public bool Has(string character)
        {
            if (characters == null) return false;
            for (int i = 0; i < characters.Length; i++)
                if (characters[i] != null && characters[i].character == character) return true;
            return false;
        }
    }
}

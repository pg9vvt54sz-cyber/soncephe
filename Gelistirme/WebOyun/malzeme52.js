// SON CEPHE – Çanakkale'de uçaktan atlarken yanında olanlar. Silah yoktur: oyuncu da botlar da silahını yerden alır (sunucu/malzeme52.js ile aynı).
export const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 };
// uçağa binerken elde kalacaklar (game.js birak): { slots, ammo, esya }
export const kitVer = (B, cnk) => ({ ...B, slots: [...B.slots], esya: { ...B.esya, ...(cnk ? KIT : null) } }); // kopya: yerden alınan silah başlangıç listesine karışmaz (canlanan yine silahsız atlar)

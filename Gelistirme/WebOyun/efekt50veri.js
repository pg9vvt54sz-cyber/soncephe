// SON CEPHE – desen, bomba, bıçak ve araç efektlerinin tablosu: her satır bir efekttir. Amblemler ve parça resimleri game-icons.net (CC BY 3.0) çizimlerinden, glif50.js'te.
// kod | ad | renkler (iç, kenar, ek) | amblem | parça | parça hareketi | amblem hareketi | yer işareti | isabet parçası | isabet hareketi | kutu gövdesi | kutu hareketi
// Kural (v51/t/efekt_ayri.mjs denetler): amblem, "parça + hareket" ve "kutu + kutu hareketi" hiçbir iki efektte aynı olamaz.
const SATIR = `
M416.1|Buz Diyarı|f0fcff 4ab8ff 1a5cff|buzul|snowflake-1|tipi|buy|kar|kristal|isn|buzkutle|solu
M416.2|Yıldız Süvarisi|fff2c0 8a5cff ff5ad0|astronaut-helmet|round-star|yor|gec|pus|round-star|sar|kapsul|yorunge
M416.3|Kızıl Samuray|ffe0a8 e01828 3a0a10|samurai-helmet|katana|cap|ikz|gun|cubuk|cap|davul|zipla
M416.4|Çöl Kartalı|fff0c0 d89a3c 6a4a24|eagle-head|two-feathers|kan|zum|pen|two-feathers|pat|kafes|sarkac
M416.5|Maskara|ffe27a e01a30 3a5cf0|maskara|konfeti|gosteri|pop|soy|iskambil|pat|soytari|yayli
AKM.5|Buz Diyarı|d4fffa 22d8d0 8a4aff|ejderpence|kirag|girdap|cars|gol|kirag|sar|buztaht|kutup
AKM.1|Zebani|ffd24a ff2a08 5a0000|devil-mask|flame|sut|cars|pnt|flame|sar|tabut|titre
AKM.2|Altın Kobra|fff0a0 e0a000 1c9a4c|cobra|scales|sar|sal|spi|fangs|cap|kup|kapak
AKM.3|Paslı Kıyamet|ffc08a b8581e 5a7a3a|gas-mask|hexagonal-nut|sek|tit|dis|hexagonal-nut|sek|fici|sarkac
AKM.4|Kuduz Kurt|ffe0d8 e02a2a 5a5a68|direwolf|claw-slashes|cap|zum|pen|claw-slashes|cap|kutuk|ters
M16.1|Deli Joker|ffffff b43cff 22ff7a|card-joker|card-ace-spades|yel|dev|dam|clubs|pat|hediye|kapak
M16.2|Arı Kovanı|fff07a ffaa00 6a4200|honeycomb|bee|kur|nab|alt|drop|sek|petek|don
M16.3|Retro Atari|8affd0 ff3ca0 3c78ff|joystick|kare|kup|gli|lab|kare|pat|pil|basamak
Groza.1|Hayalet Gemi|c8fff0 1ec8a0 0a5a70|drakkar|ghost|cek|dal|hlk|anchor|yag|hazine|dalga
Groza.2|Gece Baykuşu|ffe8a8 a07a4a 5a3a9a|owl|feather|dal|kat|cel|feather|sar|kafes|don
Groza.3|Rün Büyücüsü|f4c4ff 9a28ff 4a00c0|magic-portal|rune-stone|tac|spi|run|rune-stone|hal|kitap|sekiz
AUG.1|Kristal Mabet|ffffff 4affea ff6ad8|crystal-cluster|kristal|isn|pop|man|cut-diamond|isn|kaya|topac
AUG.2|Siber Akrep|c0ff6a 00e07a 006a48|scorpion|cubuk|zik|yir|alt|circuitry|hal|kapsul|saat
AUG.3|Orkide Perisi|ffe0fa ff6ac8 8ad04a|fairy|butterfly|kan|buy|man|butterfly|sar|lotus|petal
M249.1|Mamut Zırhı|fff0dc b88a5a 5ab4dc|mammoth|stone-block|pat|cars|cat|stone-block|sek|sandik|carp
M249.2|Fırtına Boğası|e6f6ff 7a96c0 ffd23c|bull|tornado|kas|gec|spi|power-lightning|yag|motor|titre
M249.3|Havai Fişek|ffe65a ff3c78 3cc8ff|firework-rocket|kiv|fis|kat|gun|kiv|isn|hediye|yay
Kar98.1|Kuzgun Tüyü|d2dcff 4a4a9a c41432|raven|crow-dive|kas|yir|cel|crow-dive|kur|mezar|sarkac
Kar98.2|Viking Çeliği|ffe8c0 d08c3c 5a88b0|viking-helmet|battle-axe|sal|ikz|run|battle-axe|cap|kalkan|carp
Kar98.3|Sonbahar Geyiği|ffd27a e0641e 9a3a0a|deer-head|maple-leaf|sar|buy|cel|maple-leaf|yag|kutuk|kapak
M24.1|Derin Köpekbalığı|d2faff 1e8cd2 0a3870|shark-jaws|bubbles|fis|dal|dal|shark-fin|yan|akvaryum|sekiz
M24.2|Firavun Laneti|ffe68c d29614 1c60d8|anubis|gold-scarab|kur|dev|lab|gold-scarab|hal|lahit|katman
M24.3|Ay Tutulması|fff0d2 ff7828 5a1a8c|eclipse-flare|moon|yor|spi|saa|moon|cap|kupa|cember
AWM.1|Göksel Grifon|ffffff ffd25a 5aa0ff|griffin-symbol|angel-wings|yay|zum|gun|angel-wings|yag|kalkan|yorunge
AWM.2|Kar Leoparı|ffffff a8bcd4 4a5a6e|saber-toothed-cat-head|paw|yan|gec|pen|paw|hal|buz|sekiz
AWM.3|Zaman Bükücü|eaffd6 d2a03c 3c8a78|clockwork|hourglass|cek|dev|saa|cog|isn|kasa|saat
AWM.4|Kızıl Örümcek|ffc4c4 e81428 5a0814|masked-spider|spider-alt|zin|sal|ag|spider-web|hal|kafes|yay
Uzi.1|Duvar Yazısı|ffffff 00e6c8 ff2896|spray|splash|pat|gli|sic|splash|hal|fici|topac
Uzi.2|Şeker Patlaması|fff0fa ff78b4 64dcff|spiral-lollipop|wrapped-sweet|sek|pop|spi|wrapped-sweet|pat|hediye|don
UMP.1|Zehirli Mantar|e6ff96 88d81e b42ee0|spotted-mushroom|mushroom|cic|nab|sic|par|sar|kup|nabiz
UMP.2|Buhar Çarkı|ffdc96 c07030 5aa0a0|gears|cog|kub|don|dis|cog|sek|motor|ters
R870.1|Kemik Kıran|fffae6 d0c4a0 981c1c|skull-crossed-bones|broken-bone|ice|cars|cat|broken-bone|pat|mezar|titre
R870.2|Kraken|c4fff4 1c98a4 6a2a98|octopus|kraken-tentacle|sut|dal|hlk|kraken-tentacle|isn|hazine|sarkac
M1911.1|Altın Şerif|fff5b4 e6aa1e a03c1c|western-hat|bullets|yil|dev|hed|bullets|isn|valiz|zipla
M1911.2|Yakuza Koi|ffffff ff5a30 2a78d0|double-fish|drop|hal|dal|dal|fish-scales|cap|akvaryum|dalga
Bicak.1|Vampir Dişi|ffc8d2 c40a2c 3a0a24|vampire-dracula|bat|kur|zum|sic|fangs|hal|tabut|kapak
Bicak.2|Ninja Gölgesi|dce6fa 5a688c e42430|ninja-head|shuriken|isn|gec|spi|shuriken|yan|valiz|isin
Bicak.3|Gül Dikeni|ffd2dc e61e46 1e8a38|rose|petal|cic|buy|cel|petal|yag|lotus|topac
Bicak.4|Timsah Çenesi|e6ffaa 6aa030 3a5a1c|croc-jaws|saber-tooth|ice|ikz|pen|saber-tooth|isn|kutuk|titre
Bicak.5|Gladyatör|fff0be d09a34 b41c1c|centurion-helmet|laurels|tac|cars|man|laurels|cap|kalkan|kapak
Bicak.6|Azrail|c4ffd4 4aa878 1a3a2c|grim-reaper|scythe|cap|tit|pnt|scythe|hal|mezar|isin
Bomba.1|Bal Kabağı|ffe66e ff7800 6a2490|pumpkin-lantern|candle-flame|yor|pop|kav|candle-flame|pat|fener|sarkac
Bomba.2|Nükleer|f4ff6a a0dc00 3c5a0a|radioactive|atom|hal|zum|hed|atom|isn|pil|nabiz
Bomba.3|Karpuz|ffc0c0 ff3a50 28b044|watermelon|drop|pat|yir|sic|drop|yag|fici|katman
Bomba.4|Disko|ffffff ff50ff 50f0ff|headphones|musical-notes|dna|nab|dam|musical-notes|sar|davul|don
Bomba.5|Ejder Yumurtası|ffd27a c83c1c 4a7a24|dinosaur-egg|fish-scales|ice|buy|cat|fish-scales|pat|yumurta|titre
a.Toros|Toros|fff0b0 ff7a1e ffc23c|car-wheel|car-wheel|sek|gec|las|car-wheel|sek|lastik|don
a.TorosAlev|Alevli Toros|ffe04a ff2a08 ff8a14|burning-meteor|fireball|yag|cars|kav|fireball|pat|lastik|titre
a.TorosBuz|Buzlu Toros|e4faff 3cb0ff ffffff|snowman|par|fis|pop|kar|snowflake-1|pat|buz|takla
a.TorosAy|Ay Yıldızlı Toros|ffffff f01428 ff5a6a|ayyildiz|ayyildiz|yil|don|pnt|ayyildiz|isn|sandik|yorunge
a.TorosGalaksi|Galaksi Toros|ff8cf4 5a3cff 7ad8ff|ringed-planet|falling-star|cek|spi|run|falling-star|yag|kapsul|cember
a.UstuAcikBuz|Gökyüzü|ffffff 58c8ff bfeaff|sun-cloud|fluffy-cloud|yan|kat|dal|fluffy-cloud|hal|valiz|dalga
a.Uaz|Bal Kavanozu|ffe66e ff8a14 fff0b0|car-wheel|drop|yag|gec|las|drop|sek|lastik|don
a.UazKabak|Cadı Kabağı|ffa03c 7a28e0 ff7a1e|pumpkin-lantern|bat|kur|pop|kav|candle-flame|pat|fener|titre
a.UazUzay|Roket|ffffff 2a6aff ff8a3c|ringed-planet|falling-star|cek|spi|run|falling-star|yag|kapsul|cember
a.Hatchback|Hız İbresi|a0c8ff 2448ff ffffff|speedometer|ok|ok|sal|las|ok|isn|motor|nabiz
a.HiperAraba|Jet|d4f8ff 1e88ff 7ae0ff|jet-fighter|cubuk|yan|gec|pus|cubuk|yan|kapsul|isin
a.HiperAltin|Külçe Altın|fff6b4 ffb000 ffd84a|gold-stack|two-coins|fis|dev|gun|two-coins|pat|hazine|kapak
a.HiperLav|Lav Akışı|ffc04c e82a00 ff6a1a|lava|fragmented-meteor|sek|buy|cat|fragmented-meteor|yag|kaya|titre
a.HiperNeon|Neon Robot|5cf4ff ff38d4 9a4aff|cyborg-face|ucgen|kub|gli|lab|ucgen|sar|pil|saat
a.UstuAcikGun|Gün Batımı|ffc05c ff4c9a b44aff|sunset|palm-tree|sut|kat|gun|palm-tree|pat|valiz|buyu
a.PembeCabrio|Kelebek Kraliçesi|fff0f8 ff5cb0 e8a488|butterfly|butterfly|yor|gli|hlk|butterfly|isn|sandik|buyu
a.SporAraba|Damalı Bayrak|ffffff ff1c1c 3a3a3a|checkered-flag|kare|yan|sal|dam|kare|cap|kupa|zipla
a.Taksi|Sarı Taksi|ffec7a ffb400 5a4a10|city-car|traffic-cone|sek|gec|dam|traffic-cone|pat|muhimmat|sarkac
a.TaksiKlasik|Silindir Şapka|fff6c8 ffc800 ffffff|top-hat|bow-tie|yor|dev|saa|bow-tie|cap|sandik|kapak
a.TaksiSpor|Trafik Işığı|ffe04a ff7a00 2ae05a|traffic-lights-ready-to-go|top|kup|tit|las|top|hal|muhimmat|basamak
a.TaksiLuks|Kutlama|ffffff e0a83c ffe6a8|champagne-cork|wine-glass|tac|pop|man|wine-glass|sar|kupa|buyu
a.Motosiklet|Yol Kaskı|d4ffaa 4ac84a f0ffd8|full-motorcycle-helmet|oak-leaf|yan|don|las|oak-leaf|pat|motor|sarkac
a.MotoSpor|Alev Pençesi|ffd8b0 ff2a1e ff9a4c|flame-claws|flame|cap|zum|kav|flame|cap|motor|topac
a.MotoKafe|Kahve Molası|ffe0b0 d8762e fff4dc|coffee-cup|coffee-beans|dal|nab|sic|coffee-beans|sek|fici|buyu
a.MotoKros|Çamur Tepesi|ecff7a 4ae01e a07a3c|mountains|splash|fis|buy|pen|splash|yag|kaya|zipla
a.ZirhliArac|Zırhlı Tabur|e8ffb4 78b43a c8d890|battle-tank|missile-swarm|ok|gec|hed|bullets|yag|muhimmat|carp
a.TankCol|Çöl Kervanı|ffeab4 e0a04a c89a5a|camel-head|palm-tree|yel|kat|pus|par|hal|piramit|topac
a.TankKutup|Kutup Ayısı|ffffff 6ac0ff d8f0ff|polar-bear|ice-cube|kup|cars|kar|ice-cube|sek|buz|carp
a.TankKizil|Yıkım Topu|ffc89a e0202a 7a1a20|wrecking-ball|brick-wall|pat|sal|cat|brick-wall|sek|kasa|carp
karbon|Karbon|dfe6ec 7a8896 3a444e|hexes|altigen|hal|don|alt|altigen|hal|muhimmat|don
orman|Orman|d8f0a0 5a9a3a 7a5a30|pine-tree|linden-leaf|dal|buy|cel|linden-leaf|pat|kutuk|sarkac
bayrak|Al Bayrak|ffffff e8142a ffb0b8|flying-flag|ayyildiz|sar|sal|pnt|ayyildiz|hal|sandik|nabiz
col|Çöl|ffe8b0 d8a860 a07840|cactus|par|kas|buy|dal|par|pat|piramit|don
gece|Gece|e0e4ff 5a62b0 2a2e60|night-sky|round-star|yag|kat|saa|round-star|hal|fener|don
neon|Neon|8afff0 ff38e0 5a5aff|ray-gun|halka|yor|gli|lab|halka|hal|pil|don
yildirim|Yıldırım|ffffff 6ab0ff fff06a|thunder-struck|power-lightning|zik|tit|cat|power-lightning|cap|kasa|titre
fatih|Fatih|fff2b0 e8a81c c01c2c|crown|imperial-crown|tac|don|man|kiv|yag|hazine|yorunge
buz|Buz|f0fcff 6accff 2a7ae0|frozen-orb|ice-spear|sut|pop|kar|ice-spear|isn|buz|ters
alev|Alev|fff0a0 ff6a10 e01a04|burning-tree|burning-embers|fis|buy|kav|burning-embers|sar|fener|titre
ejder|Ejder|ffd86a e8300c 2a8a3a|dragon-head|dragon-breath|isn|zum|run|scales|isn|yumurta|don
damask|Dalgalı Çelik|ffffff a8b4c0 586470|anvil|cubuk|isn|cars|dis|kiv|cap|kasa|don
pembe|Şeker Pembe|fff0f8 ff78b8 ffd05a|heart-wings|hearts|gul|nab|man|hearts|sar|hediye|kalp
safak|Şafak|fff0b0 ff7a5c 7a3cd0|sunrise|sun|yay|kat|gun|kiv|hal|lahit|buyu
kaplan|Kaplan|ffe0a0 ff8a1c 4a2408|tiger-head|claws|yel|zum|pen|claws|cap|kafes|titre
gumus|Gümüş|ffffff c0ccd8 6a88a8|jeweled-chalice|gem-chain|zin|dev|run|kiv|sar|kupa|don
zumrut|Zümrüt|d8ffe8 28e08a 0a7a48|emerald|emerald|cic|don|alt|emerald|isn|kaya|don
okyanus|Okyanus|e4fcff 30b8e0 1050a0|big-wave|wave-crest|yan|dal|dal|drop|fis|akvaryum|don
zehir|Zehir|ecffa0 8ae01e 3a7a0a|poison-bottle|goo-skull|sar|tit|sic|goo-skull|yag|fici|nabiz
cini|Çini|ffffff 3a9aff 1a48c0|porcelain-vase|lotus-flower|cic|don|man|lotus-flower|hal|kup|don
kiraz|Kiraz Dalı|fff0f6 ff9ac4 a04a6a|flower-twirl|flower-twirl|dal|spi|cel|flower-twirl|yag|lotus|don
yakut|Yakut|ffd8e0 ff2a54 980a30|cut-diamond|rupee|pat|pop|alt|rupee|isn|kaya|buyu
kuzey|Kuzey Işığı|d8ffe8 4affb0 6a5aff|polar-star|cubuk|yay|spi|pus|kiv|yan|fener|sekiz
mermer|Altın Damar|fffaf0 e8c078 9a8a70|greek-temple|ionic-column|sut|buy|lab|kiv|pat|lahit|don
galaksi|Galaksi|f4d0ff b46aff 4a3cff|galaxy|kiv|cek|spi|spi|round-star|cap|kapsul|don
lav|Lav Çatlağı|ffe07a ff5a14 a01a04|volcano|fragmented-meteor|fis|cars|cat|burning-embers|pat|kaya|carp
anka|Anka|fff0a0 ff8a1c e0205a|eagle-emblem|feathered-wing|kan|zum|kav|feather|yag|yumurta|buyu
altin|Altın|fff8c8 ffc42a c88a10|gold-bar|two-coins|yag|don|gun|two-coins|isn|hazine|don
Uzi.3|Uzaylı İstilası|f0ffd8 6cff2c a24aff|ufo|alien-stare|cek|zum|hlk|alien-stare|hal|ufo|dalga
UMP.3|Satranç Ustası|fffaf0 e0ac3c 2a2420|chess-knight|chess-pawn|kup|dev|dam|chess-pawn|sek|satranc|basamak
R870.3|Tiki Totemi|ffe28a ff7a1e 14c0a4|totem-mask|pineapple|dal|tit|sic|pineapple|pat|totem|zipla
M1911.3|Kâşif Haritası|fff2cc c07c34 1f7f9c|compass|treasure-map|yel|spi|pus|treasure-map|yan|kure|saat
M416.6|Kelebek Kraliçesi|fff0f8 ff5cb0 e8a488|butterfly|butterfly|yor|gli|hlk|butterfly|isn|sandik|buyu
`;
export const EFEKT = Object.fromEntries(SATIR.trim().split('\n').map(s => { const [id, ad, r, em, pc, h, e, z, ip, ih, k, a] = s.split('|'); return [id, { id, ad, c: r.split(' ').map(x => '#' + x), em, pc, h, e, z, ip, ih, k, a }]; }));
export const GLIFLER = [...new Set(Object.values(EFEKT).flatMap(e => [e.em, e.pc, e.ip]))]; // kullanılan bütün biçimler

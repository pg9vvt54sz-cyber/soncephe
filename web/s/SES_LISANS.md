# Sound licences (sesler_gercek)

Every file in this folder is made from **real recordings** in **The Free Firearm Sound Library**.
Recorded by **Ben Jaszczak, Brian Nelson, Kevin Heras and Matthew Nanney** (Still North Media; Kickstarter 2014).
Licence: **CC0 1.0 Universal (public domain dedication)**. No attribution is required. The credit below is optional, but it is good practice.

## Licence evidence (what was actually read)

1. **Mirror of the full library (the source of every file used here)**: https://github.com/buddingmonkey/FreeFirearmsSFXLibrary
   (commit `beb2f4041f3d6740fa0aeaf0e71159bd65a78c1b`). Its `LICENSE` file is the full CC0 1.0 Universal legal code. It says:
   > "CC0 1.0 Universal" … "reuse and redistribute as freely as possible in any form whatsoever
   > and for any purposes, including without limitation commercial purposes."

   Licence text: https://github.com/buddingmonkey/FreeFirearmsSFXLibrary/blob/main/LICENSE
   (canonical: https://creativecommons.org/publicdomain/zero/1.0/legalcode)
2. **Second, independent repo with cuts of the same library**: https://github.com/blkpanfa/sidekick-sounds
   (commit `a3feb1228cb2613effffb58afd052ba2a63cc147`). `README.md` says:
   > "**The Free Firearm Sound Library** — created and recorded by Ben Jaszczak, Brian Nelson, Kevin Heras and Matthew Nanney.
   > "Our team holds CC0 NO RIGHTS RESERVED for this library." — <https://opengameart.org/content/the-free-firearm-sound-library>"

   Its `LICENSE` says: "The sound files in this repository were dedicated to the public domain by their creators under CC0 1.0 Universal: The Free Firearm Sound Library — Ben Jaszczak, Brian Nelson, Kevin Heras, Matthew Nanney".
   Its `manifest.json` gives `"license": "CC0 1.0"` for every gun file.
3. **Third repo (Debian package of the same Still North Media libraries)**: https://github.com/PanderMusubi/sound-effects-library-weapons
   (commit `e58b20e350765ebc3e0c54e80cf6b285fb28e470`). `README.md` says:
   > "This package offers sound effects which were created by Still North Media and released into the public domain with a CC0 license."

   Licence link given there: https://creativecommons.org/publicdomain/zero/1.0/

Note: opengameart.org and stillnorthmedia.com are blocked from this machine, so I could not open the original OpenGameArt page myself.
The CC0 status rests on the three repositories above, which agree with each other.

## Files

All paths below are inside https://github.com/buddingmonkey/FreeFirearmsSFXLibrary. The descriptions come from the library's own `Master Sheet.xlsx` / `Prepared Master Sheet.csv`.

| Output file | Original file | Recording (library description) | Part used |
|---|---|---|---|
| `ates_m416.mp3`, `_2`, `_3` | `Prepared SFX/AR-15/D_32P.wav`, `D_29.wav` + `D_24P.wav` | AR-15/M4 (5.56x45): near shot + mid-distance shot. The library has no HK416; the AR-15/M4 fires the same cartridge from the same rifle family | three different shots (0.70 s, 5.64 s, 5.58 s), layered with the mid-distance take, equalised, 0.85 s |
| `uzak_m416.mp3` | `Prepared SFX/AR-15/D_24P.wav` | same rifle, mid distance | shot at 3.91 s, high end removed for distance |
| `ates_akm.mp3`, `_2`, `_3` | `Prepared SFX/AK-47/C_28P.wav` + `C_31P.wav` | AK-47 (7.62x39): near shot + mid-distance shot. The AKM is the modernised AK-47 and fires the same cartridge | three different shots (0.61 s, 3.26 s, 6.02 s), layered with the mid-distance take, equalised, 1.05 s |
| `uzak_akm.mp3` | `Prepared SFX/AK-47/C_31P.wav` | same rifle, mid distance | shot at 4.40 s, high end removed for distance |
| `ates_tabanca.mp3` | `Prepared SFX/Walther PPQ/X_39P.wav` | "Walther PPQ, handgun, pistol, semi automatic, striker, 9mm, gunshot, near distance" | shot at 6.440 s, 0.60 s long |
| `ates_pompali.mp3` | `Prepared SFX/Nova/O_21P.wav` | "Benelli, Nova, shotgun, pump action, 12 gauge, gunshot, near distance" | shot at 0.429 s, 0.90 s long |
| `ates_keskin.mp3` | `Prepared SFX/Tikka/W_29P.wav` | "Tikka Model T3, rifle, bolt action, .30-06, gunshot, near distance" | shot at 0.574 s, 1.20 s long |
| `sarjor_degistir.mp3` | `Master Tracks/AR-15/D_5.wav` + `D_4.wav` + `D_14.wav` | AR-15: "detach loaded mag" (1.15–1.85 s), "insert loaded mag" (0.88–1.55 s), "full rack loaded mag" (0.47–1.15 s) | the three placed at 0.00 / 0.80 / 1.55 s, 2.2 s in total |
| `bos_tetik.mp3` | `Master Tracks/AR-15/D_16.wav` | "AR-15, M4, … dry fire" | click at about 0.37 s, 0.28 s long |

Author of every file: Ben Jaszczak, Brian Nelson, Kevin Heras, Matthew Nanney (The Free Firearm Sound Library). Licence of every file: CC0 1.0 Universal.

## Processing (CC0 allows changes)

- Mixed down to mono and resampled to 44.1 kHz (the originals are 96/192 kHz, 24-bit stereo).
- High-pass filter at 35–80 Hz.
- Gunshots only: a +2/+3 dB bass shelf at about 150 Hz, then a lookahead peak limiter that takes the first crack down by 6–7 dB, so the body and tail are louder.
- Leading silence removed. Every gunshot starts within 0.3 ms.
- Short fade-out at the end, peak normalised to about −1 dBFS.
- Encoded with libmp3lame as MP3, 112 kbps CBR, mono, 44.1 kHz. The gapless (LAME) header is kept.

## Optional items not produced

`ucak_motor`, `kamyon_motor`, `zirhli_motor`, `helikopter_motor` and `patlama` are not included. In the sources this machine can reach, I found no recording that is both clearly real and has a licence I could verify.
The CC0 collections I found on GitHub (Robj1925/free-sfx-library, EternityForest/Free-SFX) hold only synthesised or retro explosions and engines.

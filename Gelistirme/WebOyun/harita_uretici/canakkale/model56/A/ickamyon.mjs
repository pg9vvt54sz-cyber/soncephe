import { STIL } from '../../v50/ic/stil.mjs'; import { yaz } from '../../v50/ic/ic49.mjs';
STIL.AskeriKamyon = { ...STIL.ZirhliArac }; const T = { tip: 'agir', kapali: 1, k: [[.46, 1.60, 1.10, 1], [-.46, 1.60, 1.10, -1]], ic: { hw: .90, yb: 1.98, yt: 2.66, z0: 1.93, zt: 1.70, zd: 1.60, za: .84, renk: 0x474d38, agir: 1 } }; yaz('AskeriKamyon', T);

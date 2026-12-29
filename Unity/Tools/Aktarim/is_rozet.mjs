// Rütbe rozetlerinin 3B modelleri → Art/Web/Esya/Rozet_*.glb. Elmas, Taç, As ve Fatih resimden kurulur (Arayuz/Rutbe/rozet4), modelleri kullanılmaz.
import { oyunAc } from './tarayici.mjs';
import { bagla, sayac, kaynakOzet, guncelMi, isBitti } from './yaz.mjs';
const { p, kapat } = await oyunAc({}), D = await bagla(p); let hata = 0;
await p.evaluate(async () => { window.RZ = await import('/__aktar/rozet.js'); const M = await import('/__aktar/dok.js'); window.DK = new M.Dokucu(); });
for (const ad of ['bronz', 'gumus', 'altin', 'platin', 'asusta', 'ashakim', 'kanat']) { const oz = kaynakOzet(['img/rutbe/rozet3b.bin', 'rozet3b.js'], ['sayfa/silah.js', 'sayfa/rozet.js']), n0 = D.length; if (guncelMi('rozet/' + ad, oz)) continue; try { console.log(await p.evaluate(a => RZ.rozet(a, DK), ad)); isBitti('rozet/' + ad, oz, D.slice(n0)); } catch (e) { hata++; console.log('HATA', ad, String(e.message).slice(0, 300)); } }
await kapat(); console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni, hata }));

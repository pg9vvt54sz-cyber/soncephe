// SON CEPHE – resim yükleme: bağlantı bir an takılırsa aynı resim iki kez daha denenir; yine açılmazsa anlaşılır bir hata verir (yükleme ekranı "Tekrar dene" der).
import * as THREE from './lib/three.module.js';
import { ktxAc, ktxDizi } from './ikili.js';
const Y = new THREE.TextureLoader(), bekle = ms => new Promise(r => setTimeout(r, ms));
// telefonda bu resimlerin ekran kartında sıkışık duran kopyası (.ktx2, v63/k/ktxyap.py) açılır: bellek ve okuma yükü dörtte bire iner. Açılmazsa bilinen webp.
const SIKI = /\/(z52_(toprak|okra|kaya|kirec)|agac)\.webp$|\/ada\/(bitki|mob|mob_n|c_(kaplama|kiremit|kirli|sac|tugla|yikik))\.webp$/; let ciz = null;
export function dokuKur(renderer, telefon) { ciz = telefon ? renderer : null; }
// (133) telefonda katmanlı doku: art arda dizilmiş KTX2 dosyaları tek dizi dokuda birleşir (yol: Uint32 sayı, boylar, KTX2…). Telefon değilse ya da açılamazsa null
export async function dokuDizi(yol) { if (!ciz) return null; try { const r = await fetch(yol); if (!r.ok) throw Error(r.status); return await ktxDizi(await r.arrayBuffer(), ciz); } catch (e) { console.warn('sıkışık katmanlar açılmadı', yol, e?.message); return null; } }
export async function dokuAl(yol) { if (ciz && SIKI.test(yol)) try { return await ktxAc(yol.replace('.webp', '.ktx2'), ciz); } catch (e) { console.warn('sıkışık doku açılmadı', yol, e?.message); }
 for (let i = 0; ; i++) { try { return await Y.loadAsync(yol); } catch { if (i > 1) throw Error('doku açılmadı: ' + yol); await bekle(400 * (i + 1)); } } }

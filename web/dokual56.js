// SON CEPHE – resim yükleme: bağlantı bir an takılırsa aynı resim iki kez daha denenir; yine açılmazsa anlaşılır bir hata verir (yükleme ekranı "Tekrar dene" der).
import * as THREE from './lib/three.module.js';
import { ktxAc } from './ikili.js';
const Y = new THREE.TextureLoader(), bekle = ms => new Promise(r => setTimeout(r, ms));
// telefonda bu resimlerin ekran kartında sıkışık duran kopyası (.ktx2, v63/k/ktxyap.py) açılır: bellek ve okuma yükü dörtte bire iner. Açılmazsa bilinen webp.
const SIKI = /\/(z52_(toprak|okra|kaya|kirec)|agac)\.webp$/; let ciz = null;
export function dokuKur(renderer, telefon) { ciz = telefon ? renderer : null; }
export async function dokuAl(yol) { if (ciz && SIKI.test(yol)) try { return await ktxAc(yol.replace('.webp', '.ktx2'), ciz); } catch (e) { console.warn('sıkışık doku açılmadı', yol, e?.message); }
 for (let i = 0; ; i++) { try { return await Y.loadAsync(yol); } catch { if (i > 1) throw Error('doku açılmadı: ' + yol); await bekle(400 * (i + 1)); } } }

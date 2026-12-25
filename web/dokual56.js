// SON CEPHE – resim yükleme: bağlantı bir an takılırsa aynı resim iki kez daha denenir; yine açılmazsa anlaşılır bir hata verir (yükleme ekranı "Tekrar dene" der).
import * as THREE from './lib/three.module.js';
const Y = new THREE.TextureLoader(), bekle = ms => new Promise(r => setTimeout(r, ms));
export async function dokuAl(yol) { for (let i = 0; ; i++) { try { return await Y.loadAsync(yol); } catch { if (i > 1) throw Error('doku açılmadı: ' + yol); await bekle(400 * (i + 1)); } } }

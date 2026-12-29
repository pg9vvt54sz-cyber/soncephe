// SON CEPHE – aktarım: hareketin duruş geçiş eğrileri. Web'in çömelme (aliKlip.js KLIP Comel/Kalk, 11. ek kanal) ve yatma (aliYatKlip.js, yükselme kanalı) kayıtlarından okunur → HareketVeri.cs
// Kullanım: node is_hareket.mjs
import fs from 'node:fs'; import path from 'node:path'; import { WEB, UNITY } from './tarayici.mjs';
const al = f => import(path.join(WEB, f)), coz = s => { const b = Buffer.from(s, 'base64'); return new Int16Array(b.buffer.slice(b.byteOffset, b.byteOffset + b.length)); };
const K = await al('aliKlip.js'), Y = await al('aliYatKlip.js'), NK = K.KEMIK.length, V = coz(K.VERI), W = coz(Y.YVERI), O = [];
const yaz = (ad, v, yorum) => O.push(`        /// <summary>${yorum}</summary>\n        public static readonly double[] ${ad} = { ${v.map(x => String(+x.toFixed(7))).join(', ')} };`);
for (const ad of ['Comel', 'Kalk']) { const [, o, n] = K.KLIP.find(k => k[0] === ad); yaz(ad, Array.from({ length: n }, (_, i) => V[(o + i) * K.KANAL + NK * 4 + 11] * 2 / K.OLCEK), `${ad} kaydında çömelme miktarı (0 ayakta – 1 çömelik), kare kare.`); }
for (const ad of ['YatCom', 'YatDik', 'KalkCom', 'KalkDik']) { const [, o, n] = Y.YKLIP.find(k => k[0] === ad); yaz(ad, Array.from({ length: n }, (_, i) => W[(o + i) * Y.YKANAL + NK * 4 + 3] / 16384), `${ad} kaydında yükselme (0 yerde – 1 kalkış duruşunda), kare kare.`); }
fs.writeFileSync(path.join(UNITY, 'Assets/SonCephe/Scripts/Runtime/Web/Hareket/HareketVeri.cs'), `namespace SonCephe.Web.Hareket\n{\n    /// <summary>Tools/Aktarim/is_hareket.mjs üretir (web/aliKlip.js, web/aliYatKlip.js). Elle değiştirilmez.</summary>\n    public static class HareketVeri\n    {\n${O.join('\n')}\n    }\n}\n`);
console.log(O.length + ' eğri');

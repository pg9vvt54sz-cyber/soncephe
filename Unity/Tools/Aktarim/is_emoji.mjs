// Yazışmadaki yüz ifadeleri: Noto Color Emoji (SIL OFL 1.1) yazı tipinden 64 px'lik tek atlas. Unity'nin yazı çizicisi renkli harf çizemediği için resim olarak gösterilir.
// Çıktı: Art/Web/Arayuz/Kart/emoji.png ve Runtime/Web/Arayuz/Ortak/EmojiVerisi.cs.  node Unity/Tools/Aktarim/is_emoji.mjs
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url'; import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright'), U = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../Assets/SonCephe'), B = 64, K = 16;
const L = [...new Set(('👍 😂 🔥 ❤ 😎 🎯 💪 🙏 😀 😃 😄 😁 😆 😅 🤣 😊 😇 🙂 🙃 😉 😌 😍 🥰 😘 😗 😙 😚 😋 😛 😝 😜 🤪 🤨 🧐 🤓 🤩 🥳 😏 😒 😞 😔 😟 😕 🙁 ☹ 😣 😖 😫 😩 🥺 😢 😭 😤 😠 😡 🤬 🤯 😳 🥵 🥶 😱 😨 😰 😥 😓 🤗 🤔 🤭 🤫 🤥 😶 😐 😑 😬 🙄 😯 😦 😧 😮 😲 🥱 😴 🤤 😪 😵 🤐 🥴 🤢 🤮 🤧 😷 🤒 🤕 🤑 🤠 😈 👿 👻 💀 ☠ 👽 🤖 🎃 😺 😸 😹 😻 😼 😽 🙀 😿 😾 '
  + '👋 🤚 ✋ 🖖 👌 🤏 ✌ 🤞 🤟 🤘 🤙 👈 👉 👆 👇 ☝ 👎 ✊ 👊 🤛 🤜 👏 🙌 👐 🤲 🤝 ✍ 🦾 👂 👃 👀 👁 🧠 🦷 👅 👄 💋 👶 🧒 👦 👧 🧑 👨 👩 👴 👵 👮 🕵 💂 👷 🤴 👸 🦸 🦹 🏃 💃 🕺 👫 👑 🎩 🧢 ⛑ 🎒 👓 🕶 '
  + '🧡 💛 💚 💙 💜 🖤 🤍 🤎 💔 ❣ 💕 💞 💓 💗 💖 💘 💝 💯 💢 💥 💫 💦 💨 💣 💬 💤 ✨ ⭐ 🌟 ⚡ ☀ 🌙 ☁ 🌧 ❄ 🌈 🌊 🌹 🌸 🌺 🌻 🌲 🌴 🍀 🐶 🐱 🐺 🦊 🐻 🐼 🦁 🐯 🐵 🙈 🙉 🙊 🐔 🦅 🦉 🐍 🐢 🐟 🦈 🐎 '
  + '🍎 🍉 🍕 🍔 🍟 🌭 🍗 🍿 🍩 🎂 🍫 🍬 ☕ 🍵 🥤 🍺 ⚽ 🏀 🏐 🎮 🕹 🎲 🎵 🎶 🎧 🎤 🏆 🥇 🥈 🥉 🏅 🎁 🎉 🎊 🎈 🔫 🔪 🗡 ⚔ 🛡 🏹 💊 🩹 🚑 🚗 🏎 🚙 🏍 🚁 ✈ 🚀 ⛵ 🏠 🏝 ⛰ 🗺 📍 📌 📷 📱 💻 🔋 🔦 💡 🔔 🔒 🔑 🔨 ⚙ 💰 💎 ⏰ ⏳ ✅ ❌ ❓ ❗ ⚠ 🚫 ⛔ 🆗 🔴 🟠 🟡 🟢 🔵 🟣 ⚫ ⚪ ⬆ ⬇ ⬅ ➡ 🔄 ➕ ➖ 🇹🇷 🏁 🚩 🏳 🏴').split(/\s+/).filter(Boolean))];
const b = await chromium.launch(), S = Math.ceil(L.length / K), p = await b.newPage({ viewport: { width: K * B, height: S * B } });
await p.setContent(`<style>body{margin:0;background:none;width:${K * B}px;display:grid;grid-template-columns:repeat(${K},${B}px)}i{font:normal 50px/${B}px "Noto Color Emoji";height:${B}px;text-align:center;overflow:hidden}</style>` + L.map(e => `<i>${e}${[...e].length === 1 ? '️' : ''}</i>`).join(''));
await p.evaluate(() => document.fonts.ready); await p.screenshot({ path: U + '/Art/Web/Arayuz/Kart/emoji.png', omitBackground: true }); await b.close();
fs.writeFileSync(U + '/Scripts/Runtime/Web/Arayuz/Ortak/EmojiVerisi.cs', `// Unity/Tools/Aktarim/is_emoji.mjs üretir; elle değiştirilmez.\nnamespace SonCephe.Web.Arayuz\n{\n    static class EmojiVerisi\n    {\n        public const int Kolon = ${K}, Satir = ${S};\n        /// <summary>Atlas sırasıyla kod noktaları (bayrak iki kod noktasıdır).</summary>\n        public const string Kod = "${L.map(e => [...e].map(c => c.codePointAt(0).toString(16)).join('-')).join(' ')}";\n    }\n}\n`);
console.log(L.length, 'ifade', (fs.statSync(U + '/Art/Web/Arayuz/Kart/emoji.png').size / 1024 | 0) + ' KB');

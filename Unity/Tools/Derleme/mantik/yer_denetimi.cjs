// Oyundaki hareket motorunun yürüyüş izlerini (GezginTesti, IZYAZ=iz.bin) sunucunun yaya kuralından geçirir (sunucu/mac.js durumAl): dürüst yürüyüş hiç reddedilmemeli, yoksa oyuncu geri çekilir.
// node yer_denetimi.cjs <sunucu klasörü> <harita> <iz.bin> [hat oynaması ms]
const [Y, hr, f, oy] = process.argv.slice(2), fs = require('fs'), DN = require(Y + '/denetim.js'), { haritaAl, araziHazir } = require(Y + '/harita.js'); const mac = require(Y + '/mac.js');
(async () => {
  await mac.hazir; await araziHazir; const H = haritaAl(hr); if (H.ad !== hr) { console.log(hr + ': sunucuda böyle bir harita yok (sunucusuz oynanır)'); process.exit(0); } const b = fs.readFileSync(f), J = +oy || 0, y2 = v => Math.round(v * 20) / 20; let q = 0, kisi = 0, orn = 0, red = 0; const N = {}, L = [];
  while (q < b.length) {
    const n = b.readInt32LE(q), k = b.readInt32LE(q + 4); q += 8; if (!k) continue; kisi++; const P = i => [b.readFloatLE(q + i * 12), b.readFloatLE(q + i * 12 + 4), b.readFloatLE(q + i * 12 + 8)], p0 = P(0), u = { x: p0[0], y: p0[1], z: p0[2], durum: 3, hak: 20, vh: -1 }; let son = 0, varis = 0;
    for (let i = 1; i < k; i++) {
      const a = P(i), x = y2(a[0]), y = y2(a[1]), z = y2(a[2]); varis = Math.max(varis + .5, i * 50 + Math.random() * J); const gec = Math.min(2, (varis - son) / 1000); son = varis; orn++;
      const dx = Math.hypot(x - u.x, z - u.z), yuk = y - u.y; u.hak = Math.min(20, u.hak + 10 * gec);
      const ne = dx > u.hak + 1.5 ? 'hız' : yuk > 4.2 ? 'yükselme' : DN.dikey(H, u, x, y, z, yuk, gec, false) ? 'dikey' : DN.siperden(H, u, x, y, z, varis) ? 'siper' : Math.abs(x) > H.X || Math.abs(z) > H.Z ? 'sınır' : H.sinir?.(x, z) > 1.5 ? 'kıyı' : '';
      if (ne) { red++; N[ne] = (N[ne] || 0) + 1; if (L.length < 12 && !(L.at(-1)?.n === n && i - L.at(-1).i < 40)) L.push({ n, i, ne, u: [u.x, u.y, u.z], yeni: [x, y, z], dx: +dx.toFixed(2), yuk: +yuk.toFixed(2) }); if (i * 50 - (u.duz || -1e9) > 400) { u.duz = i * 50; } u.x = x; u.y = y; u.z = z; /* oyuncu geri çekilmiş olurdu; iz sürdüğü için sunucu yerine alınır */ continue; }
      u.hak -= dx; u.x = x; u.y = y; u.z = z;
    }
    q += k * 12;
  }
  console.log(`${hr}: ${kisi} oyuncu, ${orn} konum (hat oynaması ${J} ms), reddedilen ${red}`, JSON.stringify(N)); for (const l of L) console.log('   ', JSON.stringify(l)); process.exit(red ? 1 : 0);
})();

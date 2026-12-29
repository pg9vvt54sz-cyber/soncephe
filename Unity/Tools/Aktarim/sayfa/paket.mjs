// harita verisi paketi (.bytes): 'SCH1', JSON boyu, JSON, hizalı diziler. JSON.dizi[ad] = [tür, konum, sayı]; C# karşılığı HaritaPaketi.cs. Node ve tarayıcı aynı dosyayı kullanır
export function paket(bilgi, diziler) {
  const TUR = { Float32Array: 'f4', Float64Array: 'f8', Int32Array: 'i4', Uint32Array: 'u4', Int16Array: 'i2', Uint16Array: 'u2', Uint8Array: 'u1', Int8Array: 's1' }, dizi = {}; let o = 0; const P = [];
  for (const [ad, a] of Object.entries(diziler)) { const h = a.BYTES_PER_ELEMENT === 8 ? 8 : 4; o = Math.ceil(o / h) * h; dizi[ad] = [TUR[a.constructor.name], o, a.length]; P.push([o, new Uint8Array(a.buffer, a.byteOffset, a.byteLength)]); o += a.byteLength; }
  const j = new TextEncoder().encode(JSON.stringify({ ...bilgi, dizi })), n = Math.ceil((j.length + 8) / 8) * 8 - 8, u = new Uint8Array(8 + n + o); u.fill(32, 8, 8 + n); u.set([83, 67, 72, 49]); new DataView(u.buffer).setUint32(4, n, true); u.set(j, 8); for (const [k, b] of P) u.set(b, 8 + n + k); return u; }

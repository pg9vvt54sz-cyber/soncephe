// LiveKit sunucu tarafı: kısa ömürlü oda jetonu + RoomService (Twirp) çağrıları. npm bağımlılığı yok.
// Hiçbir işlev çağırana hata fırlatmaz: token() → string|null, odaSil/cikar/sustur → true|false, saglik() → { ok, ... }
'use strict';
const crypto = require('crypto'), http = require('http'), https = require('https');
const b64 = o => Buffer.from(typeof o === 'string' ? o : JSON.stringify(o)).toString('base64url');
const GECERLI = /^[\w.:@-]{1,96}$/; // oda adı ve oyuncu kimliği
const SURE = 4000, ENCOK = 1 << 20;

function kur({ anahtar = process.env.LIVEKIT_KEY, gizli = process.env.LIVEKIT_SECRET, url = process.env.LIVEKIT_URL, ic = process.env.LIVEKIT_IC || 'http://127.0.0.1:7880' } = {}) {
  const acik = !!(anahtar && gizli);
  let sonHata = '';

  function imzala(video, ek, saniye) {
    const t = Math.floor(Date.now() / 1000);
    const g = b64({ alg: 'HS256', typ: 'JWT' }) + '.' + b64({ iss: anahtar, nbf: t, exp: t + saniye, ...ek, video });
    return g + '.' + crypto.createHmac('sha256', gizli).update(g).digest('base64url');
  }

  // Yalnız tek odaya, yalnız mikrofon yayınına izin veren jeton. saniye: 30..3600 (yalnız BAĞLANMA süresi; bağlı oturumu düşürmez)
  function token(kimlik, ad, oda, { yayin = true, saniye = 600 } = {}) {
    if (!acik) return null;
    kimlik = String(kimlik ?? ''); oda = String(oda ?? '');
    if (!GECERLI.test(kimlik) || !GECERLI.test(oda)) return null;
    saniye = Math.min(3600, Math.max(30, Math.floor(+saniye) || 600));
    return imzala({ roomJoin: true, room: oda, canPublish: !!yayin, canSubscribe: true, canPublishSources: ['microphone'], canPublishData: false, canUpdateOwnMetadata: false },
      { sub: kimlik, name: String(ad ?? '').slice(0, 32), jti: crypto.randomUUID() }, saniye);
  }

  function cagir(yontem, govde, video) {
    return new Promise(bitti => {
      if (!acik) return bitti({ ok: false, hata: 'kapali' });
      let bir = false; const son = r => { if (bir) return; bir = true; clearTimeout(saat); if (!r.ok) sonHata = yontem + ': ' + r.hata; bitti(r); };
      let q; const saat = setTimeout(() => { q?.destroy(); son({ ok: false, hata: 'zaman asimi' }); }, SURE);
      try {
        const u = new URL('/twirp/livekit.RoomService/' + yontem, ic), veri = Buffer.from(JSON.stringify(govde));
        q = (u.protocol === 'https:' ? https : http).request(u, { method: 'POST', headers: { 'Content-Type': 'application/json', 'Content-Length': veri.length, Authorization: 'Bearer ' + imzala(video, { sub: 'oyun-sunucusu' }, 60) } }, y => {
          const p = []; let n = 0;
          y.on('data', d => { n += d.length; if (n > ENCOK) { q.destroy(); son({ ok: false, hata: 'yanit cok buyuk' }); } else p.push(d); });
          y.on('error', e => son({ ok: false, hata: e.code || 'ag' }));
          y.on('end', () => { let j = null; try { j = JSON.parse(Buffer.concat(p).toString() || '{}'); } catch { /* düz metin yanıt */ } son(y.statusCode === 200 && j ? { ok: true, j } : { ok: false, kod: j?.code, hata: j?.code || 'http ' + y.statusCode }); });
        });
        q.on('error', e => son({ ok: false, hata: e.code || e.message }));
        q.end(veri);
      } catch (e) { son({ ok: false, hata: e.code || e.message }); }
    });
  }
  const yok = r => r.ok || r.kod === 'not_found'; // zaten yoksa istenen durum sağlanmıştır

  return {
    acik, url: url || '', token,
    get sonHata() { return sonHata; },
    // Odayı kapatır, içindekileri düşürür
    odaSil: async oda => yok(await cagir('DeleteRoom', { room: String(oda) }, { roomCreate: true })),
    // Oyuncuyu odadan çıkarır; eski jetonları da geçersiz olur (token_revocation). Yeniden girmesi için yeni token() gerekir
    cikar: async (oda, kimlik) => yok(await cagir('RemoveParticipant', { room: String(oda), identity: String(kimlik), revoke_token_ts: String(Math.floor(Date.now() / 1000) + 1) }, { roomAdmin: true, room: String(oda) })),
    // Yönetici susturması: yayın hakkını alır (istemci kendi açamaz); kapali=false geri verir
    sustur: async (oda, kimlik, kapali = true) => (await cagir('UpdateParticipant', { room: String(oda), identity: String(kimlik), permission: { can_subscribe: true, can_publish: !kapali, can_publish_data: false, can_publish_sources: ['MICROPHONE'], can_update_metadata: false } }, { roomAdmin: true, room: String(oda) })).ok,
    // { ok, oda, kisi, konusan, ms, hata }
    saglik: async () => { const t = Date.now(), r = await cagir('ListRooms', {}, { roomList: true }); const o = r.ok ? r.j.rooms || [] : []; const top = a => o.reduce((s, x) => s + (+x[a] || 0), 0); return { ok: r.ok, oda: o.length, kisi: top('num_participants') || top('numParticipants'), konusan: top('num_publishers') || top('numPublishers'), ms: Date.now() - t, ...(r.ok ? {} : { hata: r.hata }) }; }
  };
}
module.exports = { kur };

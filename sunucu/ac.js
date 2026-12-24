// SON CEPHE – kok.js'in açtığı oyun süreci. DEVRAL doluysa önce çalışan süreçten bağlantılar ve maçlar devralınır (devir.js), sonra sunucu açılır.
'use strict';
if (process.env.DEVRAL) { require('ws'); require('./mac.js'); require('./devir.js').iste(process.env.DEVRAL).then(d => { globalThis.__devir = d; require('./server.js'); }, e => { console.error('devralınamadı:', e.message); process.exit(7); }); } else require('./server.js');

// SON CEPHE – kendi sunucunuz (VPS) için ağ katmanı.
// Oyunun ağ kodu Claude artifact arayüzünü (window.claude.use: user, room, db) kullanır.
// Bu dosya aynı arayüzü sunucu/server.js'deki WebSocket'e bağlar. Claude içinde açıldığında hiçbir şey yapmaz.
(function () {
  'use strict';
  if (window.claude && window.claude.use) return;
  var CFG = window.SC_CONFIG || {};
  // iOS/Android uygulamasında (Capacitor) sayfa telefondan açılır: sunucu adresi config.js'den ya da oyundaki Arkadaşlar > Sunucu adresi alanından gelir.
  var inApp = !!window.Capacitor || location.protocol === 'capacitor:' || (location.hostname === 'localhost' && !location.port && location.protocol === 'https:');
  window.SC_APP = inApp;
  var saved = ''; try { saved = localStorage.getItem('sc_sunucu') || ''; } catch (e) {}
  var url = inApp ? (saved || CFG.server || '') : (CFG.server || (location.protocol === 'https:' ? 'wss://' : 'ws://') + location.host + '/ws');
  window.SC_SERVER = url;
  if (!/^wss?:\/\/[^/]/.test(url)) return; // sunucu adresi yoksa çevrimdışı mod
  var tok = null;
  try { tok = localStorage.getItem('sc_tok'); } catch (e) {}
  if (!tok || !/^[0-9a-f]{48}$/.test(tok)) { var a = crypto.getRandomValues(new Uint8Array(24)); tok = Array.prototype.map.call(a, function (x) { return x.toString(16).padStart(2, '0'); }).join(''); try { localStorage.setItem('sc_tok', tok); } catch (e) {} }
  var ws = null, myId = null, myPeer = null, connected = false, backoff = 1000, reqN = 0, subN = 0;
  var idWait = [], connFns = new Set(), rooms = new Map(), subs = new Map(), pend = new Map();
  function R(name) { var r = rooms.get(name); if (!r) { r = { name: name, pres: {}, peers: Object.freeze([]), fns: new Set(), active: name === '' }; rooms.set(name, r); } return r; }
  // MS ölçümü: saniyede bir küçük paket; sunucu aynısını geri yollar. Yanıt 8 sn gelmezse ölü bağlantı kapatılıp yeniden kurulur.
  var olcum = [], P = window.SC_PING = { ms: null, t: 0, bagli: false, yanit: false, giden: 0, alinan: 0 };
  function pingle() { if (!connected) return; P.giden++; send({ t: 'ping', c: performance.now() }); }
  setInterval(function () { if (connected && P.yanit && performance.now() - P.t > 8000 && !document.hidden) { P.t = performance.now(); try { ws.close(); } catch (e) {} return; } pingle(); }, 1000);
  document.addEventListener('visibilitychange', function () { if (!document.hidden) { P.t = performance.now(); if (!connected) hemen(); } });
  window.addEventListener('online', function () { if (!connected) hemen(); });
  function fark(e, q) { var y = Object.assign({}, e), yeni = {}; (q.x || []).forEach(function (k) { var i = k.indexOf('.'); if (i < 0) { delete y[k]; return; } var a = k.slice(0, i); if (!y[a]) return; if (!yeni[a]) { y[a] = Object.assign({}, y[a]); yeni[a] = 1; } delete y[a][k.slice(i + 1)]; });
    for (var k in q.d) { var i = k.indexOf('.'); if (i < 0) { y[k] = q.d[k]; if (q.d[k] && typeof q.d[k] === 'object') yeni[k] = 1; continue; } var a = k.slice(0, i); if (!yeni[a]) { y[a] = Object.assign({}, y[a]); yeni[a] = 1; } y[a][k.slice(i + 1)] = q.d[k]; } return Object.freeze(y); }
  // Zayıf internette durum paketleri kuyrukta birikmez: hat doluysa beklenir, boşalınca yalnız en son durum gider.
  var sonraki = 0; function durumGonder(r) { if (!connected) return; if (ws.bufferedAmount > 6000) { r.bekliyor = true; if (!sonraki) sonraki = setTimeout(function () { sonraki = 0; rooms.forEach(function (q) { if (q.bekliyor && q.active) { q.bekliyor = false; durumGonder(q); } }); }, 60); return; } send({ t: 'pres', room: r.name, data: r.pres }); }
  function send(o) { if (ws && ws.readyState === 1) ws.send(JSON.stringify(o)); }
  function open() {
    try { ws = new WebSocket(url); } catch (e) { return retry(); }
    ws.binaryType = 'arraybuffer';
    ws.onopen = function () { send({ t: 'hello', tok: tok, v: 2 }); };
    ws.onmessage = function (ev) {
      if (typeof ev.data !== 'string') { var q = new Uint8Array(ev.data); if (q.length > 8 && window.SC_SES.al) window.SC_SES.al(Array.prototype.map.call(q.subarray(0, 8), function (x) { return x.toString(16).padStart(2, '0'); }).join(''), q.slice(8)); return; }
      var m; try { m = JSON.parse(ev.data); } catch (e) { return; }
      if (m.t === 'welcome') {
        myId = m.id; myPeer = m.peer; connected = true; olcum = []; P.bagli = true; P.ms = null; P.t = performance.now(); pingle(); backoff = 1000; window.SC_ACCT = m.acct && typeof m.acct === 'object' ? m.acct : null; try { window.dispatchEvent(new CustomEvent('sc-acct', { detail: window.SC_ACCT })); } catch (e) {}
        idWait.splice(0).forEach(function (f) { f(myId); });
        rooms.forEach(function (r) { if (!r.active) return; if (r.name) send({ t: 'join', room: r.name }); if (Object.keys(r.pres).length) send({ t: 'pres', room: r.name, data: r.pres }); });
        subs.forEach(function (s, id) { send({ t: 'sub', id: id, coll: s.coll }); });
        connFns.forEach(function (f) { f(true); });
      } else if (m.t === 'peers') {
        var r = rooms.get(m.room); if (!r || !r.active) return; var now = Date.now(); if (m.room) window.SC_HAKEM = m.hk || {}; // sunucu hakemi: onaylanan kaldırmalar
        r.peers = Object.freeze((m.peers || []).map(function (p) { return Object.freeze({ peer: String(p.peer), by: p.by == null ? null : String(p.by), isMe: p.by === myId, sameTab: p.peer === myPeer, kind: 'viewer', guest: false, presence: Object.freeze(p.presence && typeof p.presence === 'object' ? p.presence : {}), updatedAt: now }); }));
        r.fns.forEach(function (f) { f({ peers: r.peers, joined: [], left: [], updated: [] }); });
      } else if (m.t === 'pd') { // yalnız değişen alanlar
        var o = rooms.get(m.room); if (!o || !o.active) return; if (m.room && 'hk' in m) window.SC_HAKEM = m.hk || {}; var git = m.git || [], ek = {}, simdi = Date.now(); (m.d || []).forEach(function (q) { ek[q.p] = q; });
        var L = o.peers.filter(function (p) { return git.indexOf(p.peer) < 0; }).map(function (p) { var q = ek[p.peer]; if (!q) return p; delete ek[p.peer]; return Object.freeze(Object.assign({}, p, { presence: fark(p.presence, q), updatedAt: simdi })); });
        for (var k in ek) L.push(Object.freeze({ peer: k, by: ek[k].by == null ? null : String(ek[k].by), isMe: ek[k].by === myId, sameTab: k === myPeer, kind: 'viewer', guest: false, presence: fark({}, ek[k]), updatedAt: simdi }));
        o.peers = Object.freeze(L); o.fns.forEach(function (f) { f({ peers: o.peers, joined: [], left: [], updated: [] }); });
      } else if (m.t === 'snap') {
        var s = subs.get(m.id); if (!s) return;
        var docs = (m.docs || []).map(function (d) { var data = Object.freeze(d.data || {}); return Object.freeze({ id: String(d.id), exists: true, data: function () { return data; }, metadata: { fromCache: false, hasPendingWrites: false } }); });
        s.next({ docs: docs, size: docs.length, empty: !docs.length, docChanges: function () { return []; }, metadata: { fromCache: false, hasPendingWrites: false } });
      } else if (m.t === 'pong') { // gerçek gidiş-dönüş süresi: son üç ölçümün ortancası
        var g = performance.now() - m.c; if (!(g >= 0 && g < 60000)) return; olcum.push(g); if (olcum.length > 3) olcum.shift(); P.ms = olcum.slice().sort(function (a, b) { return a - b; })[olcum.length >> 1]; P.t = performance.now(); P.yanit = true; P.alinan++; if (typeof m.s === 'number' && (P.enAz == null || g < P.enAz + 5)) { P.enAz = Math.min(P.enAz == null ? g : P.enAz, g); P.fark = Math.round(m.s + g / 2 - Date.now()); } // sunucu saati (gece/gündüz)
      } else if (m.t === 'ack') {
        var w = pend.get(m.id); if (!w) return; pend.delete(m.id); if (m.ok) w[0](m.data); else w[1]({ code: m.code || 'invalid_argument', message: m.msg || '' });
      }
    };
    ws.onclose = function () { if (connected) connFns.forEach(function (f) { f(false); }); connected = false; P.bagli = false; P.ms = null; retry(); };
    ws.onerror = function () {};
  }
  window.SC_SES = { al: null, gonder: function (u8) { if (connected && ws && ws.readyState === 1 && ws.bufferedAmount < 32768) ws.send(u8); } }; // takım sesi (ses.js)
  var bekle = 0;
  function retry() { clearTimeout(bekle); bekle = setTimeout(open, backoff * (0.8 + Math.random() * 0.4)); backoff = Math.min(backoff * 1.7, 15000); } // herkes aynı anda yüklenmesin
  function hemen() { if (ws && ws.readyState < 2) return; clearTimeout(bekle); backoff = 1000; open(); }
  function req(o) { return new Promise(function (res, rej) { if (!connected) return rej({ code: 'unavailable', message: 'bağlantı yok' }); var id = ++reqN; pend.set(id, [res, rej]); o.id = id; send(o); setTimeout(function () { if (pend.has(id)) { pend.delete(id); rej({ code: 'unavailable', message: 'zaman aşımı' }); } }, 10000); }); }
  function roomApi(r) {
    return {
      presence: function (patch) { var next = Object.assign({}, r.pres); for (var k in (patch || {})) { if (patch[k] === null) delete next[k]; else next[k] = patch[k]; } if (JSON.stringify(next).length > 4096) return Promise.reject({ code: 'invalid_argument', message: 'presence 4 KiB sınırını aşıyor' }); r.pres = next; durumGonder(r); return Promise.resolve(); },
      peers: function () { return r.peers; },
      onPeers: function (fn) { r.fns.add(fn); Promise.resolve().then(function () { if (r.fns.has(fn)) fn({ peers: r.peers, joined: r.peers, left: [], updated: [] }); }); return function () { r.fns.delete(fn); }; },
      onConnection: function (fn) { connFns.add(fn); Promise.resolve().then(function () { fn(connected); }); return function () { connFns.delete(fn); }; },
      connected: function () { return connected; },
      emit: function () { return Promise.reject({ code: 'not_permitted', message: 'emit bu sunucuda yok' }); },
      on: function () { return function () {}; }
    };
  }
  var lobby = R('');
  var room = Object.assign(roomApi(lobby), {
    join: function (name) {
      if (typeof name !== 'string' || !/^[a-z0-9][a-z0-9_.-]{0,47}$/.test(name)) return Promise.reject({ code: 'invalid_argument', message: 'oda adı' });
      var r = R(name); r.active = true; r.pres = {}; send({ t: 'join', room: name });
      return Promise.resolve(Object.assign(roomApi(r), { name: name, leave: function () { r.active = false; r.fns.clear(); r.pres = {}; r.peers = Object.freeze([]); send({ t: 'leave', room: name }); return Promise.resolve(); } }));
    },
    canSendToClaudeSession: function () { return Promise.resolve('off'); }
  });
  var user = {
    id: function () { return myId ? Promise.resolve(myId) : new Promise(function (res) { idWait.push(res); }); },
    me: function () { return user.id().then(function (id) { return { id: id }; }); },
    can: function () { return Promise.resolve(null); }, canEdit: function () { return Promise.resolve(false); }, isOwner: function () { return Promise.resolve(false); }
  };
  var db = {
    doc: function (path) { return { path: path, id: path.split('/').pop(),
      set: function (data) { return req({ t: 'set', path: path, data: data }); }, update: function (data) { return req({ t: 'set', path: path, data: data, merge: true }); },
      delete: function () { return req({ t: 'del', path: path }); }, get: function () { return Promise.resolve({ id: path.split('/').pop(), exists: false, data: function () {}, metadata: { fromCache: false, hasPendingWrites: false } }); } }; },
    collection: function (coll) { var q = { path: coll, limit: function () { return q; }, where: function () { return q; }, orderBy: function () { return q; },
      onSnapshot: function (next, err) { var id = ++subN; subs.set(id, { coll: coll, next: next, err: err }); send({ t: 'sub', id: id, coll: coll }); return function () { subs.delete(id); send({ t: 'unsub', id: id }); }; } }; return q; }
  };

  // hesap: kayıt / giriş / profil yedeği (sunucuda saklanır; uygulama silinse de kaybolmaz)
  window.SC_NET = {
    kayit: function (ad, sifre, prof) { return req({ t: 'kayit', ad: ad, sifre: sifre, prof: prof }).then(function (d) { window.SC_ACCT = { ad: d && d.ad || ad, prof: prof || null }; return window.SC_ACCT; }); },
    giris: function (ad, sifre) { return req({ t: 'giris', ad: ad, sifre: sifre }).then(function (d) { if (!d || !/^[0-9a-f]{48}$/.test(d.tok || '')) throw { code: 'internal', message: 'yanıt' }; try { localStorage.setItem('sc_tok', d.tok); if (d.prof) localStorage.setItem('sc_profil', JSON.stringify(d.prof)); } catch (e) {} return d; }); },
    psave: function (prof) { return req({ t: 'psave', prof: prof }); },
    sifre: function (sifre) { return req({ t: 'sifre', sifre: sifre }); },
    cikis: function () { try { localStorage.removeItem('sc_tok'); localStorage.removeItem('sc_profil'); } catch (e) {} }
  };
  var api = { user: user, room: room, db: db };
  window.SC_VPS = true;
  window.claude = Object.freeze({ use: function (name) { return Promise.resolve(api[name] || null); } });
  open();
})();

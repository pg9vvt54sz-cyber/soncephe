// SON CEPHE – kendi sunucunuz (VPS) için ağ katmanı.
// Oyunun ağ kodu Claude artifact arayüzünü (window.claude.use: user, room, db) kullanır.
// Bu dosya aynı arayüzü sunucu/server.js'deki WebSocket'e bağlar. Claude içinde açıldığında hiçbir şey yapmaz.
(function () {
  'use strict';
  if (window.claude && window.claude.use) return;
  var CFG = window.SC_CONFIG || {};
  // iOS/Android uygulamasında (Capacitor) sayfa telefondan açılır: sunucu adresi config.js'den ya da oyundaki Arkadaşlar > Sunucu adresi alanından gelir.
  var KB = window.SC_KABUK, inApp = !!window.Capacitor || !!KB || location.protocol === 'capacitor:' || (location.hostname === 'localhost' && !location.port && location.protocol === 'https:');
  window.SC_APP = inApp;
  var saved = ''; try { saved = localStorage.getItem('sc_sunucu') || ''; } catch (e) {}
  // Uygulamada adres sırası: oyuncunun yazdığı → açılış ekranının yanıt aldığı (acilis.js; IP ya da yedek adres) → uygulamaya gömülü olan
  var secili = ''; try { secili = sessionStorage.getItem('sc_secili') || ''; } catch (e) {}
  var url = inApp ? (saved || secili || CFG.server || '') : (CFG.server || (location.protocol === 'https:' ? 'wss://' : 'ws://') + location.host + '/ws');
  window.SC_SERVER = url;
  window.SC_VPS = true; // oyun kendi sunucusundan çalışır: giriş yapılmadan lobi açılmaz (kapi.js)
  var gecerli = /^wss?:\/\/[^/]/.test(url);
  // ---------------------------------------------------------------- oturum (giriş, kayıt, çıkış)
  // Tarayıcı: yenileme anahtarı HttpOnly çerezdedir, sayfa kodu okuyamaz. Uygulama: iOS Keychain / Android Keystore'da, Windows'ta DPAPI ile şifreli dosyada durur. Erişim anahtarı yalnız bellektedir.
  var API = gecerli ? url.replace(/^ws/, 'http').replace(/\/ws\/?$|\/$/, '') + '/api/' : null, et = null, etT = 0, K = { get: function (k) { try { return localStorage.getItem(k); } catch (e) { return null; } }, set: function (k, v) { try { localStorage.setItem(k, v); } catch (e) {} }, sil: function (k) { try { localStorage.removeItem(k); } catch (e) {} } };
  var native = function (m, a) { var C = window.Capacitor; return C && C.nativePromise ? C.nativePromise('SecureStoragePlugin', m, a) : Promise.reject(new Error('yok')); }, ytBellek = null;
  // Kasa bir an okunamazsa (telefon yeni açıldı, anahtar deposu meşgul) oyuncu hesaptan düşmüş sayılmaz: anahtar oradaysa yeniden denenir. Yazılan anahtar geri okunur; yazılamadıysa eskisi kullanılmaya devam eder (sunucu, yenisi kullanılana kadar eskisini kabul eder).
  var bekleMs = function (ms) { return new Promise(function (r) { setTimeout(r, ms); }); }, kasaOku = function () { return native('get', { key: 'sc_yt' }).then(function (r) { return r && r.value || null; }, function () { return null; }); };
  var KASA = KB && KB.kasa || {
    al: function () { var n = 0; return (function dene() { return kasaOku().then(function (v) { if (v) return v; return native('keys', {}).then(function (r) { return !!r && Array.isArray(r.value) && r.value.indexOf('sc_yt') >= 0; }, function () { return n < 1; }).then(function (var_) { return var_ && ++n < 6 ? bekleMs(250 * n).then(dene) : ytBellek; }); }); })(); },
    koy: function (v) { var n = 0; return (function dene() { return native('set', { key: 'sc_yt', value: v }).then(kasaOku, function () { return null; }).then(function (o) { if (o === v) { ytBellek = v; return; } if (++n < 4) return bekleMs(150 * n).then(dene); if (!ytBellek || !o) ytBellek = v; }); })(); },
    sil: function () { ytBellek = null; return native('remove', { key: 'sc_yt' }).catch(function () {}); } };
  function cagir(ad, b, sure) { var ac = new AbortController(), z = setTimeout(function () { ac.abort(); }, sure || 12000); if (!API) return Promise.reject({ ag: true, msj: 'Sunucu adresi yok' });
    return fetch(API + ad, b ? { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(Object.assign(inApp ? { uyg: 1 } : {}, b)), credentials: inApp ? 'omit' : 'same-origin', cache: 'no-store', signal: ac.signal } : { cache: 'no-store', credentials: 'omit', signal: ac.signal })
      .then(function (r) { return r.json().catch(function () { throw { ag: true, msj: 'Sunucu yanıt vermedi' }; }).then(function (j) { if (!r.ok) throw Object.assign({ kod: r.status, msj: 'Bir hata oldu' }, j, r.status >= 500 && !j.msj ? { ag: true } : {}); return j; }); }, function () { throw { ag: true, msj: 'Sunucuya ulaşılamadı' }; })
      .finally(function () { clearTimeout(z); }); }
  // Uygulama kanıtı (CihazKanit eklentisi): telefonun güvenli donanımındaki anahtar sunucunun tek kullanımlık sorusunu imzalar → sunucu/uygkanit.js. Alınamazsa istek kanıtsız gider.
  var kanitVar = !!(window.Capacitor && window.Capacitor.nativePromise && (window.Capacitor.PluginHeaders || []).some(function (p) { return p.name === 'CihazKanit'; }));
  function kanitli(ad, b) { if (!kanitVar) return cagir(ad, b); var sure = new Promise(function (r) { setTimeout(r, 6000); });
    return Promise.race([cagir('meydan', null, 5000).then(function (m) { return window.Capacitor.nativePromise('CihazKanit', 'kanit', { soru: m.n, veri: 'sc1|' + ad + '|' + m.n }).then(function (k) { return { n: m.n, k: k.k, i: k.i, z: k.z || [] }; }); }).catch(function (e) { console.warn('kanıt alınamadı', e && e.message || e); }), sure]).then(function (kn) { return cagir(ad, kn ? Object.assign({ kn: kn }, b) : b); }); }
  function oturum(j) { et = j.et; etT = Date.now(); HS.hesap = j.hesap; HS.yeni = !!j.yeni; K.set('sc_girdi', '1'); if (j.hesap && j.hesap.ad) K.set('sc_sonAd', j.hesap.ad); K.sil('sc_tok'); return (inApp && j.yt ? KASA.koy(j.yt) : Promise.resolve()).then(function () { return j.hesap; }); }
  var cihaz = (/iPhone|iPad|Android/.exec(navigator.userAgent) || [KB ? 'Windows' : 'Tarayıcı'])[0] + (inApp ? ' uygulama' : ''), yenT = null;
  var HS = window.SC_HS = { hesap: null, api: API, adres: url,
    durum: function () { return cagir('durum', null, 9000); },
    // Kasadaki anahtar yalnız "Çıkış Yap" ile silinir. (Önceden telefonun yerel kaydı kaybolunca kasa da siliniyor, güncellemeden sonra oyuncu hesaptan düşüyordu.)
    basla: function () { K.set('sc_kurulu', '1'); return HS.yenile().catch(function (e) { var eski = K.get('sc_tok'); if (e.kod !== 401 || !eski) throw e; return kanitli('gecis', { eski: eski, cihaz: cihaz }).then(oturum); }); },
    yenile: function () { if (yenT) return yenT; return yenT = (inApp ? KASA.al() : Promise.resolve('-')).then(function (yt) { if (!yt) throw { kod: 401, msj: '' }; return kanitli('yenile', inApp ? { yt: yt } : {}); }).then(oturum).finally(function () { yenT = null; }); },
    kayit: function (ad, sifre, sifre2, kosul, prof) { return kanitli('kayit', { ad: ad, sifre: sifre, sifre2: sifre2, kosul: kosul ? 1 : 0, cihaz: cihaz, prof: prof || undefined, eski: K.get('sc_tok') || undefined }).then(oturum); },
    giris: function (ad, sifre) { return kanitli('giris', { ad: ad, sifre: sifre, cihaz: cihaz }).then(oturum); },
    kurtar: function (ad, kod, yeni) { return kanitli('kurtar', { ad: ad, kod: kod, yeni: yeni, cihaz: cihaz }).then(oturum); },
    sifre: function (eski, yeni) { return taze().then(function () { return cagir('sifre', { et: et, sifre: eski, yeni: yeni }); }); },
    kod: function (sifre) { return taze().then(function () { return cagir('kod', { et: et, sifre: sifre }); }); },
    cikis: function () { return (inApp ? KASA.al() : Promise.resolve(null)).then(function (yt) { return cagir('cikis', { et: et, yt: yt || undefined }, 8000); }).then(function () { bitti = true; et = null; try { ws && ws.close(); } catch (e) {} return KASA.sil(); }).then(HS.temizle); },
    temizle: function () { try { Object.keys(localStorage).forEach(function (k) { if (k.indexOf('sc_') === 0 && ['sc_sunucu', 'sc_kurulu', 'sc_girdi', 'sc_sonAd'].indexOf(k) < 0) localStorage.removeItem(k); }); } catch (e) {} },
    baglan: function () { bitti = false; open(); return new Promise(function (res, rej) { var z = setTimeout(function () { rej({ ag: true, msj: 'Oyun sunucusuna bağlanılamadı' }); }, 12000); HS.ilk = function (e) { clearTimeout(z); e ? rej(e) : res(); }; }); },
    olay: function () {} }; // kapi.js: 'baska' | 'oturum' | 'surum'
  function taze() { return et && Date.now() - etT < 780000 ? Promise.resolve() : HS.yenile(); }
  var bitti = true, macDin = null, kisi = null;
  var ws = null, myId = null, myPeer = null, connected = false, backoff = 400, reqN = 0, subN = 0;
  var idWait = [], connFns = new Set(), rooms = new Map(), subs = new Map(), pend = new Map();
  function R(name) { var r = rooms.get(name); if (!r) { r = { name: name, pres: {}, peers: Object.freeze([]), fns: new Set(), active: name === '' }; rooms.set(name, r); } return r; }
  // MS ölçümü: saniyede bir küçük paket; sunucu aynısını geri yollar. Yanıt 8 sn gelmezse ölü bağlantı kapatılıp yeniden kurulur.
  var olcum = [], P = window.SC_PING = { ms: null, t: 0, bagli: false, yanit: false, giden: 0, alinan: 0 };
  function pingle() { if (!connected) return; if (ws && ws.isci) return; P.giden++; send({ t: 'ping', c: performance.now() }); }
  // Ayrı iş parçacığındaki bağlantı (ws-isci.js): WebSocket ile aynı arayüz. İş parçacığı açılamazsa bildiğimiz WebSocket kullanılır.
  var ISCI = null, isciNo = 0, isciBu = null; try { if (window.Worker && !/[?&]duzws/.test(location.search)) { ISCI = new Worker('ws-isci.js'); ISCI.onerror = function () { var b = isciBu; ISCI = null; isciBu = null; if (b && b.readyState < 2) b.kapan(); }; ISCI.onmessage = function (e) { var m = e.data, b = isciBu; if (m.k === 'p') { P.giden++; return; } if (!b || m.n !== b.n) return; if (m.k === 'm') { b.onmessage && b.onmessage({ data: m.d }); } else if (m.k === 'g') { sonGel = performance.now(); msYaz(m.g, m.s); } else if (m.k === 'b') b.bufferedAmount = m.v; else if (m.k === 'o') { b.readyState = 1; b.onopen && b.onopen(); } else if (m.k === 'k') b.kapan(); }; } } catch (e) { ISCI = null; }
  function IsciWs(u) { this.n = ++isciNo; this.isci = true; this.readyState = 0; this.bufferedAmount = 0; isciBu = this; ISCI.postMessage({ k: 'ac', n: this.n, u: u }); }
  IsciWs.prototype = { kapan: function () { if (this.readyState === 3) return; this.readyState = 3; this.onclose && this.onclose(); }, close: function () { if (this.readyState === 3) return; this.readyState = 3; if (ISCI) ISCI.postMessage({ k: 'kapat', n: this.n }); this.onclose && this.onclose(); }, send: function (d) { if (this.readyState !== 1 || !ISCI) return; if (typeof d !== 'string') { d = !d.buffer ? d : d.slice ? d.slice().buffer : d.buffer.slice(d.byteOffset, d.byteOffset + d.byteLength); } ISCI.postMessage({ k: 'g', n: this.n, d: d }); } };
  // son üç ölçümün ortancası + sunucu saati
  function msYaz(g, s) { if (!(g >= 0 && g < 60000)) return; olcum.push(g); if (olcum.length > 3) olcum.shift(); P.ms = olcum.slice().sort(function (a, b) { return a - b; })[olcum.length >> 1]; P.t = performance.now(); P.yanit = true; P.alinan++; if (typeof s === 'number' && (P.enAz == null || g < P.enAz + 5)) { P.enAz = Math.min(P.enAz == null ? g : P.enAz, g); P.fark = Math.round(s + g / 2 - Date.now()); } }
  // Ölü bağlantı: 16 sn boyunca sunucudan HİÇBİR paket gelmezse (yalnız yanıt değil, herhangi bir veri) hat bırakılıp hemen yenisi kurulur.
  var sonGel = 0, sonTik = performance.now(), OLU = 16000;
  setInterval(function () { var sm = performance.now(), dondu = sm - sonTik > 2500; sonTik = sm; if (dondu || document.hidden) sonGel = Math.max(sonGel, sm - OLU + 6000); // telefon uykudan döndü: yanıt için 6 sn daha
    if (connected && sm - sonGel > OLU) return kop(); pingle(); }, 1000);
  document.addEventListener('visibilitychange', function () { if (!document.hidden) { sonGel = Math.max(sonGel, performance.now() - OLU + 5000); if (connected) pingle(); else hemen(); } });
  window.addEventListener('pageshow', function () { if (!connected) hemen(); });
  window.addEventListener('online', function () { if (!connected) hemen(); });
  function fark(e, q) { var y = Object.assign({}, e), yeni = {}; (q.x || []).forEach(function (k) { var i = k.indexOf('.'); if (i < 0) { delete y[k]; return; } var a = k.slice(0, i); if (!y[a]) return; if (!yeni[a]) { y[a] = Object.assign({}, y[a]); yeni[a] = 1; } delete y[a][k.slice(i + 1)]; });
    for (var k in q.d) { var i = k.indexOf('.'); if (i < 0) { y[k] = q.d[k]; if (q.d[k] && typeof q.d[k] === 'object') yeni[k] = 1; continue; } var a = k.slice(0, i); if (!yeni[a]) { y[a] = Object.assign({}, y[a]); yeni[a] = 1; } y[a][k.slice(i + 1)] = q.d[k]; } return Object.freeze(y); }
  // Zayıf internette durum paketleri kuyrukta birikmez: hat doluysa beklenir, boşalınca yalnız en son durum gider.
  var sonraki = 0; function durumGonder(r) { if (!connected) return; if (ws.bufferedAmount > 6000) { r.bekliyor = true; if (!sonraki) sonraki = setTimeout(function () { sonraki = 0; rooms.forEach(function (q) { if (q.bekliyor && q.active) { q.bekliyor = false; durumGonder(q); } }); }, 60); return; } send({ t: 'pres', room: r.name, data: r.pres }); }
  function send(o) { if (ws && ws.readyState === 1) ws.send(JSON.stringify(o)); }
  function open() { if (bitti) return; taze().then(bagla, function (e) { if (e.kod === 401) { bitti = true; HS.ilk ? HS.ilk(e) : 0; HS.olay('oturum', e.msj); } else retry(); }); }
  function bagla() { if (bitti || ws && ws.readyState < 2) return; var bu;
    try { bu = ws = ISCI ? new IsciWs(url) : new WebSocket(url); } catch (e) { return retry(); }
    ws.binaryType = 'arraybuffer'; clearTimeout(kurT); kurT = setTimeout(function () { if (bu === ws && !connected) kop(); }, 12000); // kurulamayan ya da karşılanmayan bağlantıda takılıp kalma
    ws.onopen = function () { if (bu === ws) send({ t: 'hello', et: et, v: 8, kisi: kisi || undefined }); };
    ws.onmessage = function (ev) {
      if (bu !== ws) return; sonGel = performance.now(); if (typeof ev.data !== 'string') { var q = new Uint8Array(ev.data); if (q[0] === 2) { if (macDin) macDin.ikili(ev.data); } else if (q[0] === 1 && q.length > 10 && window.SC_SES.al) window.SC_SES.al(String.fromCharCode.apply(null, q.subarray(1, 10)), q.slice(10)); return; }
      var m; try { m = JSON.parse(ev.data); } catch (e) { return; }
      if (m.t === 'm') { if (macDin) macDin.olay(m); return; }
      if (m.t === 'rk') { if (window.SC_RK) window.SC_RK(m); return; }
      if (m.t === 'sl') { if (window.SC_SL) window.SC_SL(m); return; } // beğeni ya da hediye geldi (profil50.js)
      if (m.t === 'aj') { if (window.SC_AJ) window.SC_AJ(m); return; }
      if (m.t === 'oda') { if (window.SC_ODA) window.SC_ODA(m); return; } // özel odalar (odaui.js)
      if (m.t === 'uc') { if (window.SC_UC) window.SC_UC(m); return; } // UC talebi sonuçlandı ya da yöneticiye yeni talep geldi (uc.js)
      if (m.t === 'yon') { if (window.SC_YON) window.SC_YON(m); return; } // yönetici eşya gönderdi (yonetim.js)
      if (m.t === 'baska' || m.t === 'eski_surum') { bitti = true; HS.olay(m.t === 'baska' ? 'baska' : 'surum'); return; }
      if (m.t === 'oturum_yok') { etT = 0; return; } // bağlantı kapanır; open() anahtarı yeniler, yenilenemezse giriş ekranı açılır
      if (m.t === 'welcome') {
        myId = m.id; myPeer = m.peer; HS.mac = m.mac; if (HS.ilk) { setTimeout(HS.ilk, 0); HS.ilk = null; } connected = true; clearTimeout(kurT); olcum = []; P.bagli = true; P.ms = null; P.t = performance.now(); pingle(); backoff = 400; window.SC_ACCT = m.acct && typeof m.acct === 'object' ? m.acct : null; try { window.dispatchEvent(new CustomEvent('sc-acct', { detail: window.SC_ACCT })); } catch (e) {}
        idWait.splice(0).forEach(function (f) { f(myId); });
        rooms.forEach(function (r) { if (!r.active) return; if (r.name) send({ t: 'join', room: r.name }); if (Object.keys(r.pres).length) send({ t: 'pres', room: r.name, data: r.pres }); });
        subs.forEach(function (s, id) { send({ t: 'sub', id: id, coll: s.coll }); });
        connFns.forEach(function (f) { f(true); }); if (macDin) macDin.baglandi(m.mac);
      } else if (m.t === 'yz') { if (window.SC_YZ) window.SC_YZ(m);
      } else if (m.t === 'peers') {
        var r = rooms.get(m.room); if (!r || !r.active) return; var now = Date.now(); if (!m.room && m.say) window.SC_CEVRIM = m.say;
        r.peers = Object.freeze((m.peers || []).map(function (p) { return Object.freeze({ peer: String(p.peer), by: p.by == null ? null : String(p.by), isMe: p.by === myId, sameTab: p.peer === myPeer, kind: 'viewer', guest: false, presence: Object.freeze(p.presence && typeof p.presence === 'object' ? p.presence : {}), updatedAt: now }); }));
        r.fns.forEach(function (f) { f({ peers: r.peers, joined: [], left: [], updated: [] }); });
      } else if (m.t === 'pd') { // yalnız değişen alanlar
        var o = rooms.get(m.room); if (!o || !o.active) return; var git = m.git || [], ek = {}, simdi = Date.now(); (m.d || []).forEach(function (q) { ek[q.p] = q; });
        var L = o.peers.filter(function (p) { return git.indexOf(p.peer) < 0; }).map(function (p) { var q = ek[p.peer]; if (!q) return p; delete ek[p.peer]; return Object.freeze(Object.assign({}, p, { presence: fark(p.presence, q), updatedAt: simdi })); });
        for (var k in ek) L.push(Object.freeze({ peer: k, by: ek[k].by == null ? null : String(ek[k].by), isMe: ek[k].by === myId, sameTab: k === myPeer, kind: 'viewer', guest: false, presence: fark({}, ek[k]), updatedAt: simdi }));
        o.peers = Object.freeze(L); o.fns.forEach(function (f) { f({ peers: o.peers, joined: [], left: [], updated: [] }); });
      } else if (m.t === 'snap') {
        var s = subs.get(m.id); if (!s) return;
        var docs = (m.docs || []).map(function (d) { var data = Object.freeze(d.data || {}); return Object.freeze({ id: String(d.id), exists: true, data: function () { return data; }, metadata: { fromCache: false, hasPendingWrites: false } }); });
        s.next({ docs: docs, size: docs.length, empty: !docs.length, docChanges: function () { return []; }, metadata: { fromCache: false, hasPendingWrites: false } });
      } else if (m.t === 'pong') { // gerçek gidiş-dönüş süresi: son üç ölçümün ortancası
        msYaz(performance.now() - m.c, m.s);
      } else if (m.t === 'ack') {
        var w = pend.get(m.id); if (!w) return; pend.delete(m.id); if (m.ok) w[0](m.data); else w[1]({ code: m.code || 'invalid_argument', message: m.msg || '' });
      }
    };
    ws.onclose = function () { if (bu === ws) kop(); };
    ws.onerror = function () {};
  }
  // Hattı bırak ve yeniden bağlan. Mobil ağda close() olayı dakikalarca gelmeyebilir; bu yüzden beklenmez.
  var kurT = 0; function kop() { var e = ws, idi = connected; ws = null; clearTimeout(kurT); connected = false; P.bagli = false; P.ms = null; try { if (e) { e.onclose = e.onmessage = e.onopen = null; e.close(); } } catch (x) {}
    if (idi) connFns.forEach(function (f) { f(false); }); pend.forEach(function (q) { q[1]({ code: 'unavailable', message: 'bağlantı koptu' }); }); pend.clear(); if (idi && macDin) macDin.koptu(); retry(); }
  window.SC_SES = { al: null, gonder: function (u8) { if (connected && ws && ws.readyState === 1 && ws.bufferedAmount < 32768) { var b = new Uint8Array(u8.length + 1); b[0] = 1; b.set(u8, 1); ws.send(b); } } }; // takım sesi (ses.js)
  var bekle = 0;
  function retry() { clearTimeout(bekle); if (bitti) return; bekle = setTimeout(open, backoff * (0.8 + Math.random() * 0.4)); backoff = Math.min(backoff * 1.7, 6000); } // herkes aynı anda yüklenmesin
  function hemen() { if (bitti || ws && ws.readyState < 2) return; clearTimeout(bekle); backoff = 400; open(); }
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

  window.SC_NET = {
    psave: function (prof) { return req({ t: 'psave', prof: prof }); },
    ara: function (q) { return req({ t: 'ara', q: q }); },
    sl: function (o) { return req(Object.assign({ t: 'sl' }, o)); }, // profil salonu: beğeni, hediye, görünürlük, vitrin
    rk: function (o) { return req(Object.assign({ t: 'rk' }, o)); }, // rütbe, sezon, sıralama, çerçeve seçimi
    aj: function (o) { return req(Object.assign({ t: 'aj' }, o)); }, // ajanslar
    sans: function (o) { return req(Object.assign({ t: 'sa' }, o)); }, // şans sandığı: bakiye ve çekiliş sunucudadır
    bayrak: function (k) { return req({ t: 'bayrak', k: k }); }, // profilden seçilen bayrak: hesapta saklanır
    uc: function (o) { return req(Object.assign({ t: 'uc' }, o)); }, // UC paketleri: talep, onay, bonus (sunucu/uc.js)
    yon: function (o) { return req(Object.assign({ t: 'yon' }, o)); }, // ban ve eşya gönderme: yalnız yönetici hesapta, sunucu denetler
    bil: function (o) { return req(Object.assign({ t: 'bil' }, o)); }, // oyuncu bildirme, bildirim ve ban listesi (sunucu/bildir.js)
    oda: function (o) { return req(Object.assign({ t: 'oda' }, o)); }, // özel odalar
    ses: function () { return req({ t: 'ses' }); },
    yz: function (o) { return req(Object.assign({ t: 'yz' }, o)); }, // yazışma, engelleme, son oynananlar
    sikayet: function (gid, neden) { return req({ t: 'sikayet', gid: gid, neden: neden }); },
    olc: function (o) { send(Object.assign({ t: 'olc' }, o)); }, // akıcılık ölçümü (olcum.js)
    kisi: function (k) { kisi = k; send(Object.assign({ t: 'kisi' }, k)); },
    // maç: istek (ara/iptal/bagla/birak), olay gönderimi, konum paketi, dinleyici { olay, ikili, baglandi, koptu }
    mac: function (o) { return req(Object.assign({ t: 'mac' }, o)); }, m: function (o) { if (connected) send(Object.assign({ t: 'm' }, o)); }, konum: function (b) { if (connected && ws.bufferedAmount < 4000) { ws.send(b); return true; } return false; }, dinle: function (d) { macDin = d; }, bagli: function () { return connected; }
  };
  var api = { user: user, room: room, db: db };
  window.claude = Object.freeze({ use: function (name) { return Promise.resolve(api[name] || null); } });
})();

import { mikAl, sesOturum } from './izin.js';
// Sesli sohbet (kendi LiveKit sunucumuz). İki oda: "takim" (yalnız takım, hep bağlı) ve "mac" (bütün maç; herkesi duymak ya da herkese konuşmak için).
// Mikrofon YALNIZ mikAc() / basKonus(true) ile, yani oyuncunun dokunuşuyla açılır; mikKapa() izi gerçekten durdurur. Ses hiçbir yerde kaydedilmez.
const TAM_M = 5, KES_M = 60, GIR_M = 58, YAKIN_COK = 8, TUMU_COK = 24, ARALIK = 300, GIZLI_KAPA = 60000;
const KANAL = ['takim', 'yakin', 'tumu'];
const bekle = ms => new Promise(r => setTimeout(r, ms));
const sureli = (p, ms) => { let t; return Promise.race([Promise.resolve(p), new Promise((_, r) => { t = setTimeout(() => r(new Error('zaman aşımı')), ms); })]).finally(() => clearTimeout(t)); };
const kis = v => v < 0 || !(v > 0) ? 0 : v > 1 ? 1 : v;
// LiveKit istemcisi yalnız ilk bağlantıda iner. Başarısız modül indirmesi tarayıcıda kalıcı olabildiğinden yeniden denemede adres değişir.
let _lk = null, _lkNo = 0;
const lk = () => { if (!_lk) _lk = import('./lib/livekit-client.esm.mjs' + (_lkNo ? '?d=' + _lkNo : '')).then(L => { try { L.setLogLevel('silent'); } catch { /* */ } return L; }, e => { _lk = null; _lkNo++; throw e; }); return _lk; };
export const yakinDuzey = m => m <= TAM_M ? 1 : m >= KES_M ? 0 : ((KES_M - m) / (KES_M - TAM_M)) ** 2; // 5 m'ye kadar tam, 60 m'de sessiz

export class SesAg { // C: token(tur) → Promise<{url, token, oda}|null>, mesafe(kimlik) → m|null, durum(tur), ctx() → AudioContext
  constructor(C) {
    this.C = C; this._kanal = 'takim'; this._dinle = 'tumu'; this._mod = 'surekli'; this._hop = true; this._duzey = 1; this._mikDuzey = 1;
    this._sessiz = new Set(); this._engel = new Set(); this._hata = ''; this._kesik = false;
    const o = tur => ({ tur, iste: false, st: 'kapali', room: null, nesil: 0, deneme: 0, saat: 0, bag: null, konusan: new Set(), iz: new Map() }); // iz: yayın → { g, track }
    this.oda = { takim: o('takim'), mac: o('mac') };
    this._mikIste = false; this._bas = false; this._ham = null; this._yayin = null; this._graf = null; this._mikNo = 0;
  }
  static get destek() { return typeof RTCPeerConnection !== 'undefined' && !!navigator.mediaDevices?.getUserMedia; }

  // ---------------------------------------------------------------- durum
  get mik() { return !!this._ham && this._ham.readyState === 'live' && this._mikIste; } // mikrofon donanımı açık mı
  get konusabilir() { return this.mik && !this._susMu() && !!this._yayin && !this._kesik; } // şu an sesim gidiyor mu
  get mikKesik() { return this._mikIste && this._kesik; } // telefon araması vb. mikrofonu aldı
  get acik() { return this.oda.takim.st === 'bagli' || this.oda.mac.st === 'bagli'; }
  get hata() { return this._hata; }
  get secili() { return this._kanal; }
  get st() { const s = Object.values(this.oda).filter(o => this._gerek(o) || o.st === 'hata').map(o => o.st); for (const k of ['hata', 'yeniden', 'baglaniyor', 'bagli']) if (s.includes(k)) return k; return 'kapali'; }
  durumu(tur) { return this.oda[tur].st; }
  _bildir(n) { try { this.C.durum?.(n); } catch (e) { console.error(e); } }
  _st(o, st, hata) { const d = o.st !== st || (hata !== undefined && hata !== this._hata); o.st = st; if (hata !== undefined) this._hata = hata; if (d) this._bildir('baglanti'); }

  // ---------------------------------------------------------------- bağlantı
  _gerek(o) { return o.iste && (o.tur === 'takim' || this._kanal !== 'takim' || (this._hop && this._duzey > 0)); } // maç odası: konuşmak ya da duymak için bağlı kalır, abone olunmayan ses inmez
  _hedef() { return this.oda[this._kanal === 'takim' ? 'takim' : 'mac']; } // mikrofonun gideceği oda
  async bagla(tur) { const o = this.oda[tur]; if (!o) return false; this._dinleyici(true); o.iste = true; if (!this._gerek(o)) return true; return this._baglan(o); }
  async ayril(tur) { const o = this.oda[tur]; if (!o) return; o.iste = false; if (this._hedef() === o && !this._tut) this.mikKapa(); await this._kop(o); } // hedef oda kapanınca mikrofon da kapanır: ses başka odaya kaymaz
  // lobi ↔ maç geçişi: odalar değişirken açık mikrofon kapanıp yeniden izin istemesin (bu arada yayımlanmaz). Geçiş bitince gidecek oda yoksa kapanır.
  tut(b) { this._tut = !!b; if (!b && this._mikIste && !this._hedef().iste) this.mikKapa(); }
  async kapat() { this.mikKapa(); await Promise.all([this.ayril('takim'), this.ayril('mac')]); this._dinleyici(false); }
  kanal(k) {
    if (!KANAL.includes(k) || k === this._kanal) return; this._kanal = k;
    if (this._mikIste && !this._hedef().iste && !this._tut) this.mikKapa();
    this._macBag();
    this._mikUygula(); this._degerlendir(); this._bildir('kanal');
  }
  // hoparlör: 'tumu' maçtaki herkesi, 'takim' yalnız takım arkadaşlarını duyurur (takım arkadaşı herkese konuşsa da duyulur)
  dinle(k) { if ((k !== 'takim' && k !== 'tumu') || k === this._dinle) return; this._dinle = k; this._macBag(); this._degerlendir(); this._bildir('hoparlor'); }
  get dinlenen() { return this._dinle; }
  _macBag() { const m = this.oda.mac; if (this._gerek(m)) { if (!m.room && !m.bag && !m.saat) this._baglan(m); } else if (m.room || m.bag || m.saat) this._kop(m); }
  _baglan(o) { if (o.room && !o.bag) return Promise.resolve(true); if (o.bag) return o.bag; const b = this._baglanIs(o).finally(() => { if (o.bag === b) o.bag = null; }); return o.bag = b; }
  async _baglanIs(o) {
    const n = ++o.nesil; clearTimeout(o.saat); o.saat = 0; this._st(o, o.deneme ? 'yeniden' : 'baglaniyor'); let room = null;
    try {
      const [L, j] = await Promise.all([lk(), sureli(this.C.token(o.tur), 10000)]);
      if (n !== o.nesil) return false;
      if (!j?.token || !j.url) { o.iste = false; if (this._hedef() === o) this.mikKapa(); this._st(o, 'kapali', 'Sesli sohbet şu an kullanılamıyor.'); return false; }
      room = new L.Room({ singlePeerConnection: false, adaptiveStream: false, dynacast: false, stopLocalTrackOnUnpublish: false, webAudioMix: { audioContext: this._ctx() }, reconnectPolicy: new L.DefaultReconnectPolicy([0, 300, 1000, 2000, 4000, 6000]) });
      this._olaylar(o, room, n, L); o.room = room;
      await room.connect(j.url, j.token, { autoSubscribe: false, maxRetries: 1, websocketTimeout: 10000, peerConnectionTimeout: 15000 });
      if (n !== o.nesil) { room.disconnect(false).catch(() => {}); return false; }
      o.deneme = 0; o.bag = null; this._st(o, 'bagli', ''); this._degerlendir(); this._mikUygula(); return true;
    } catch (e) {
      room?.disconnect(false).catch(() => {}); if (n !== o.nesil) return false;
      o.room = null; o.bag = null; this._yeniden(o); return false;
    }
  }
  _yeniden(o) { // LiveKit'in kendi denemeleri bittiyse: yeni jetonla, artan aralıklarla sürekli dene
    if (!this._gerek(o)) return this._st(o, 'kapali'); clearTimeout(o.saat); const ms = Math.min(8000, 1000 * 2 ** o.deneme++) * (0.7 + Math.random() * 0.6);
    o.saat = setTimeout(() => { o.saat = 0; if (this._gerek(o)) this._baglan(o); }, ms); this._st(o, o.deneme > 4 ? 'hata' : 'yeniden', 'Ses sunucusuna ulaşılamıyor, yeniden deneniyor.');
  }
  async _kop(o) {
    o.nesil++; clearTimeout(o.saat); o.saat = 0; o.deneme = 0; o.bag = null; const r = o.room; o.room = null; this._birakOda(o); this._st(o, 'kapali');
    if (r) try { await r.disconnect(false); } catch { /* zaten kopuk */ }
  }
  _birakOda(o) { for (const pub of [...o.iz.keys()]) this._izBirak(o, pub); o.konusan.clear(); if (this._yayin?.o === o) { this._yayin.lt.stopMonitor?.(); this._yayin = null; } }
  _olaylar(o, room, n, L) {
    const E = L.RoomEvent, on = (e, f) => room.on(e, (...a) => { if (n === o.nesil) f(...a); }), deger = () => this._degerlendir();
    on(E.Reconnecting, () => this._st(o, 'yeniden')); on(E.SignalReconnecting, () => this._st(o, 'yeniden'));
    on(E.Reconnected, () => { this._st(o, 'bagli', ''); this._degerlendir(); this._mikUygula(); });
    on(E.Disconnected, neden => { if (o.bag) return; o.room = null; this._birakOda(o); const D = L.DisconnectReason;
      const son = neden === D.DUPLICATE_IDENTITY ? 'Sesli sohbet başka bir cihazda açıldı.' : neden === D.PARTICIPANT_REMOVED || neden === D.ROOM_DELETED ? '' : null;
      if (son === null) return this._yeniden(o); o.iste = false; if (this._hedef() === o) this.mikKapa(); this._st(o, son ? 'hata' : 'kapali', son); if (!son) this.C.odaSilindi?.(); });
    for (const e of [E.ParticipantConnected, E.ParticipantDisconnected, E.TrackPublished, E.TrackUnpublished, E.TrackMuted, E.TrackUnmuted]) on(e, deger);
    on(E.TrackSubscribed, (track, pub, p) => { if (track.kind !== 'audio') return; const c = this._ctx(), g = c.createGain(), el = document.createElement('audio'); g.gain.value = 0; el.muted = true; // iOS'ta <audio>.volume çalışmaz: ses düzeyi GainNode ile
      track.setWebAudioPlugins([g]); track.attach(el); o.iz.set(pub, { g, track, kim: p.identity }); this._degerlendir(); });
    on(E.TrackUnsubscribed, (t, pub) => this._izBirak(o, pub));
    on(E.ActiveSpeakersChanged, l => { o.konusan = new Set(l.map(p => p.identity)); this._bildir('konusan'); });
    on(E.ParticipantPermissionsChanged, (eski, p) => { if (p === room.localParticipant && p.permissions?.canPublish === false && this._yayin?.o === o) { this._hata = 'Mikrofonun yönetici tarafından kapatıldı.'; this.mikKapa(); } });
  }
  _izBirak(o, pub) { const z = o.iz.get(pub); if (!z) return; o.iz.delete(pub); try { z.track.detach().forEach(e => { e.srcObject = null; e.remove(); }); z.g.disconnect(); } catch { /* */ } }

  // ---------------------------------------------------------------- dinleme: kime abone olunacağı ve ses düzeyi
  _degerlendir() { if (this._dg) return; this._dg = true; queueMicrotask(() => { this._dg = false; this._degerIs(this.oda.takim); this._degerIs(this.oda.mac); }); if (this.oda.mac.room && !this._saat) this._saat = setInterval(() => { if (this.oda.mac.room) this._degerIs(this.oda.mac); else { clearInterval(this._saat); this._saat = 0; } }, ARALIK); }
  _degerIs(o) {
    if (!o.room || o.st !== 'bagli') return; const ist = new Map(), yakin = [], tumu = [], duy = this._hop && this._duzey > 0;
    const tum = []; for (const p of o.room.remoteParticipants.values()) for (const pub of p.audioTrackPublications.values()) {
      tum.push(pub); if (!duy || this._sessiz.has(p.identity) || this._engel.has(p.identity)) continue; const var_ = pub._sc === true;
      if (o.tur === 'takim') ist.set(pub, 1); else if (this._dinle !== 'tumu' && !this.C.takimda?.(p.identity)) continue;
      else if (pub.trackName === 'tumu') tumu.push({ pub, d: (pub.isMuted ? 2 : var_ ? 0 : 1) - (this.C.takimda?.(p.identity) ? 3 : 0) }); // takım arkadaşı her zaman önce
      else if (pub.trackName === 'yakin') { const m = this.C.mesafe(p.identity); if (typeof m === 'number' && m < (var_ ? KES_M : GIR_M)) yakin.push({ pub, m, d: (pub.isMuted ? 1000 : 0) + m - (var_ ? 3 : 0) }); }
    }
    for (const pub of [...o.iz.keys()]) if (!tum.includes(pub)) this._izBirak(o, pub);
    const s = (a, b) => a.d - b.d; yakin.sort(s).slice(0, YAKIN_COK).forEach(x => ist.set(x.pub, yakinDuzey(x.m))); tumu.sort(s).slice(0, TUMU_COK).forEach(x => ist.set(x.pub, 1)); // önce konuşanlar, sonra en yakınlar
    for (const pub of tum) { const al = ist.has(pub); if ((pub._sc === true) !== al) { pub._sc = al; pub.setSubscribed(al); if (!al) this._izBirak(o, pub); } // abone değilse sunucu göndermez (indirme yok)
      const z = al && o.iz.get(pub); if (z) { const v = ist.get(pub) * this._duzey * (this._kisi?.get(z.kim) ?? 1); if (z.v !== v) { z.v = v; z.g.gain.setTargetAtTime(v, z.g.context.currentTime, .06); } } }
  }
  hoparlor(b) { this._hop = !!b; this._macBag(); this._degerlendir(); this._bildir('hoparlor'); }
  get hoparlorAcik() { return this._hop; }
  duzey(v) { this._duzey = kis(+v); this._macBag(); this._degerlendir(); }
  kisiDuzey(kim, v) { (this._kisi ||= new Map()).set(String(kim), Math.min(2, Math.max(0, +v || 0))); this._degerlendir(); } // yalnız o oyuncunun sesi: 0-2 kat
  sessiz(kim, b = true) { this._sessiz[b ? 'add' : 'delete'](String(kim)); this._degerlendir(); this._bildir('sessiz'); }
  engelle(kim, b = true) { this._engel[b ? 'add' : 'delete'](String(kim)); this._degerlendir(); this._bildir('sessiz'); }
  sessizMi(kim) { return this._sessiz.has(String(kim)) || this._engel.has(String(kim)); }
  konusanlar() { const s = new Set(); for (const o of Object.values(this.oda)) { const ben = o.room?.localParticipant.identity; const duyulan = new Set([...o.iz.values()].map(z => z.kim)); for (const k of o.konusan) if (k === ben ? this.konusabilir : duyulan.has(k) && !this.sessizMi(k)) s.add(k); } return [...s]; }
  konusuyor(kim) { return this.konusanlar().includes(String(kim)); }

  // ---------------------------------------------------------------- mikrofon
  _susMu() { return this._gizli || (this._mod === 'bas' && !this._bas); }
  // Sürekli kip: mikrofonu açar. Bas-konuş kipi: donanımı açmaz; ilk basKonus(true) açar. Dönen: açıldı mı (ayrıntı: hata)
  async mikAc() { this._kilitAc(); if (this._mod === 'bas') return true; return this._mikAc(); }
  async _mikAc() { this._dinleyici(true); if (!SesAg.destek) { this._hata = 'Bu cihazda mikrofon kullanılamıyor (HTTPS gerekir).'; this._bildir('mik'); return false; }
    if (!this._hedef().iste) { this._hata = this._kanal === 'takim' ? 'Sesli konuşmak için bir takımda olmalısın.' : 'Bu kanal yalnız maçta çalışır.'; this._bildir('mik'); return false; }
    if (!this._mikIste) { this._mikIste = true; this._mikNo++; this._hata = ''; this._yd = 0; } await this._mikUygula(); return this.mik; }
  mikKapa() { this._mikIste = false; this._bas = false; clearTimeout(this._kesSaat); this._mikDur(); this._mikUygula(); this._bildir('mik'); }
  basKonus(b) { if (this._mod !== 'bas') return; b = !!b; if (b === this._bas) return; this._bas = b; if (b) { this._kilitAc(); if (!this._mikIste) { this._mikAc(); return; } } this._susHemen(); this._mikUygula(); this._bildir('mik'); }
  mod(m) { if ((m !== 'surekli' && m !== 'bas') || m === this._mod) return; this.mikKapa(); this._mod = m; this._bildir('mik'); } // kip değişince mikrofon kapanır: kendiliğinden açık kalmaz
  mikDuzey(v) { this._mikDuzey = kis(+v); if (this._graf) this._graf.g.gain.value = this._mikDuzey; else if (this._mikDuzey !== 1 && this._ham) this._mikUygula(); }
  _susHemen() { if (this._susMu() && this._yayin) this._yayin.iz.enabled = false; } // sunucuya bildirim beklenmeden ses hemen kesilir
  _mikDur() { this._kesik = false; if (this._ham) { this._ham.onended = this._ham.onmute = this._ham.onunmute = null; this._ham.stop(); this._ham = null; sesOturum(false); } if (this._graf) { try { this._graf.s.disconnect(); this._graf.g.disconnect(); this._graf.iz.stop(); } catch { /* */ } this._graf = null; } }
  _cikis() { // yayımlanacak iz: düzey 1 ise ham iz, değilse GainNode'dan geçen iz
    if (this._graf) return this._graf.iz; if (this._mikDuzey === 1) return this._ham;
    const c = this._ctx(), s = c.createMediaStreamSource(new MediaStream([this._ham])), g = c.createGain(), d = c.createMediaStreamDestination(); d.channelCount = 1; g.gain.value = this._mikDuzey; s.connect(g); g.connect(d); this._graf = { s, g, iz: d.stream.getAudioTracks()[0] }; return this._graf.iz;
  }
  // Tek sıra: istenen durumla gerçek durumu eşitler (izin penceresi, kanal değişimi, yeniden bağlanma üst üste gelse de)
  _mikUygula() { this._kirli = true; if (this._mikIs) return this._mikIs; return this._mikIs = (async () => { while (this._kirli) { this._kirli = false; try { await this._mikAdim(); } catch (e) { console.warn('ses: mikrofon', e?.message || e); if (this._mikIste && this._hedef().st === 'bagli' && (this._yd = (this._yd || 0) + 1) <= 3) { await bekle(700 * this._yd); this._kirli = true; if (this._yd === 2) { const o = this._hedef(); await this._kop(o); if (this._gerek(o)) this._baglan(o); } } } } this._mikIs = null; this._bildir('mik'); })(); }
  async _mikAdim() {
    if (!this._mikIste) { await this._yayinBirak(); return; }
    if (!this._ham || this._ham.readyState === 'ended' || this._yenile) { const no = this._mikNo; this._yenile = false; let iz;
      try { iz = (await mikAl({ echoCancellation: true, noiseSuppression: true, autoGainControl: true, channelCount: 1 })).getAudioTracks()[0]; }
      catch (e) { if (no !== this._mikNo || !this._mikIste) return; const izin = e?.name === 'NotAllowedError' || e?.name === 'SecurityError'; this._mikIste = this._bas = false; this._mikDur(); this._kirli = true; this._hata = izin ? 'Mikrofon izni verilmedi. Telefon ayarlarından izin ver.' : e?.name === 'NotFoundError' ? 'Mikrofon bulunamadı.' : 'Mikrofon açılamadı.'; return; }
      if (!this._mikIste || no !== this._mikNo) { iz.stop(); sesOturum(false); this._kirli = true; return; } // pencere açıkken vazgeçildi
      this._mikDur(); this._ham = iz; iz.onended = () => this._mikKesildi(); iz.onmute = () => { this._kesik = true; this._bildir('mik'); }; iz.onunmute = () => { this._kesik = false; this._bildir('mik'); };
      this._aygitlar().then(a => { this._ayg = a; }); this._bildir('mik'); }
    const o = this._hedef(), y = this._yayin, iz = this._cikis();
    if (y && (y.o !== o || y.room !== o.room || y.ad !== this._kanal)) await this._yayinBirak();
    if (!this._mikIste) { this._kirli = true; return; }
    if (this._yayin) { if (this._yayin.iz !== iz) { await sureli(this._yayin.lt.replaceTrack(iz, true), 5000); this._yayin.iz = iz; } }
    else if (o.room && o.st === 'bagli') { const L = await lk(), room = o.room, lt = new L.LocalAudioTrack(iz, undefined, true); if (this._susMu()) await lt.mute(); const yeni = { o, room, lt, iz, ad: this._kanal };
      await sureli(room.localParticipant.publishTrack(lt, { name: this._kanal, source: L.Track.Source.Microphone, audioPreset: { maxBitrate: 24000 }, dtx: true, red: this._kanal !== 'tumu', forceStereo: false, stopMicTrackOnMute: false }), 12000).catch(e => { if (o.room === room) room.localParticipant.unpublishTrack(lt, false).catch(() => {}); throw e; });
      if (o.room !== room) { this._kirli = true; return; } this._yayin = yeni; this._yd = 0; this._kirli = true; return; }
    if (this._yayin) { const sus = this._susMu(), lt = this._yayin.lt; if (lt.isMuted !== sus) await sureli(sus ? lt.mute() : lt.unmute(), 5000); else if (iz.enabled === sus) iz.enabled = !sus; }
  }
  async _yayinBirak() { const y = this._yayin; if (!y) return; this._yayin = null; if (y.room !== y.o.room) return; try { await sureli(y.room.localParticipant.unpublishTrack(y.lt, false), 5000); } catch { /* oda kapanıyor */ } }
  _mikKesildi() { this._kesik = true; this._bildir('mik'); clearTimeout(this._kesSaat); this._kesSaat = setTimeout(() => { if (this._mikIste && !this._gizli) { this._yenile = true; this._mikUygula(); } }, 600); } // arama bitti / kulaklık çıktı: oyuncu mikrofonu açık bırakmıştı → yeniden al
  async _aygitlar() { try { return (await navigator.mediaDevices.enumerateDevices()).filter(d => d.kind === 'audioinput').map(d => d.deviceId + '|' + d.groupId).sort().join(); } catch { return ''; } }

  // ---------------------------------------------------------------- ses bağlamı, arka plan, kulaklık
  _ctx() { let c = null; try { c = this.C.ctx?.(); } catch { /* */ } if (!c || c.state === 'closed') c = this._kendi && this._kendi.state !== 'closed' ? this._kendi : (this._kendi = new (window.AudioContext || window.webkitAudioContext)({ latencyHint: 'interactive' })); if (this._cx !== c) { this._cx = c; c.addEventListener?.('statechange', () => { if (c.state !== 'running' && c.state !== 'closed' && !this._gizli && this.acik) c.resume().catch(() => {}); }); } return c; }
  _kilitAc() { const od = Object.values(this.oda).filter(o => o.room && !o.bag); if (!od.length && !this._mikIste) return; const c = this._ctx(); if (c.state !== 'running') c.resume().catch(() => {}); else if (od.every(o => o.room.canPlaybackAudio) && this._kilit) return; this._kilit = true; for (const o of od) o.room.startAudio().catch(() => { this._kilit = false; }); } // iOS: ses çıkışı ancak dokunuşla açılır
  _gorunur() {
    this._gizli = document.visibilityState === 'hidden'; clearTimeout(this._gizSaat); if (this._gizli) this._bas = false; this._susHemen(); // arka planda mikrofon susturulur; 1 dk sonra tamamen kapanır
    if (this._gizli) { this._gizSaat = setTimeout(() => { if (this._gizli && this._mikIste) { this.mikKapa(); this.C.arkada?.(); } }, GIZLI_KAPA); this._mikUygula(); return; }
    if (this._cx && this._cx.state !== 'running' && this._cx.state !== 'closed') this._cx.resume().catch(() => {});
    if (this._mikIste) { if (!this._ham || this._ham.readyState === 'ended') this._yenile = true; else if (this._ham.muted) { clearTimeout(this._kesSaat); this._kesSaat = setTimeout(() => { if (this._mikIste && this._ham?.muted) { this._yenile = true; this._mikUygula(); } }, 1200); } this._mikUygula(); }
    this._hemen();
  }
  _hemen() { for (const o of Object.values(this.oda)) if (this._gerek(o) && !o.room && !o.bag) { o.deneme = 0; this._baglan(o); } }
  _dinleyici(ac) {
    if (ac === !!this._din) return; if (!ac) { this._din.forEach(f => f()); this._din = null; clearTimeout(this._gizSaat); clearInterval(this._saat); this._saat = 0; this._gizli = false; return; }
    const l = this._din = [], ekle = (h, e, f, s) => { if (!h?.addEventListener) return; h.addEventListener(e, f, s); l.push(() => h.removeEventListener(e, f, s)); };
    const dok = () => this._kilitAc(); for (const e of ['touchend', 'pointerup', 'click', 'keydown']) ekle(document, e, dok, { capture: true, passive: true });
    ekle(document, 'visibilitychange', () => this._gorunur()); ekle(window, 'pageshow', () => this._gorunur()); ekle(window, 'online', () => this._hemen()); ekle(window, 'blur', () => { if (this._bas) this.basKonus(false); }); // basılı tutarken pencere değişirse parmak kalkışı kaçar
    ekle(navigator.mediaDevices, 'devicechange', () => { clearTimeout(this._aygSaat); this._aygSaat = setTimeout(async () => { if (!this._mikIste || !this._ham || this._gizli) return; const a = await this._aygitlar(); if (a && this._ayg !== undefined && a !== this._ayg && this._mikIste) { this._ayg = a; this._yenile = true; this._mikUygula(); } }, 800); });
    this._gizli = document.visibilityState === 'hidden';
  }
}

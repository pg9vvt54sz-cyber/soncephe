// SON CEPHE – maç yöneticisi (ana işlem): eşleştirme burada, maç hesabı ayrı iş parçacıklarında (isci.js).
// Bir maç takılırsa ana işlem, diğer maçlar ve lobi etkilenmez: takılan işin yığını kaydedilir, yalnız o iş kesilir.
'use strict';
const { Worker } = require('worker_threads'), os = require('os'), path = require('path'), T = require('./tani.js'), U = require('./uzak.js'), IZ = require('./izle.js'), SON57 = require('./sonuc57.js');
const MOD = { tekli: 1, ikili: 2, manga: 4, tekli1: 1, ikili1: 2, manga1: 4, arena: 8, ambar: 4 }, CPU = os.availableParallelism?.() || os.cpus().length, ISCI = Math.max(1, +process.env.MAC_ISCI || Math.min(8, Math.max(2, CPU))), BOS_MS = 600000, TAKIL = +process.env.TAKIL_MS || 3000;

// Aynı anda en çok kaç maç: işlemci çekirdeği başına 14 (en az 6) ve belleğin elverdiği kadar. Ölçüm (v35, 4 çekirdek, 26 maç, 1.000 gerçek oyuncu + 1.600 bot): toplam işlemci %46, 1,0 GB. Elenip yeniden giren oyuncular az kişili maç bırakır; 7 iken sınır 300 oyuncuda, işlemci %20 iken doluyordu.
// Bu yalnız üst sınırdır; asıl karar gerçek yüke göre verilir (asiri, dolu). Dolunca oyuncu sıraya alınır, reddedilmez. Elle: MAC_SINIR=…
function macSiniri(cek = ISCI, mb = Math.min(os.totalmem(), process.constrainedMemory?.() || Infinity) / 1e6) { return Math.max(2, Math.min(Math.max(6, cek * 14), Math.floor((mb - 450) / 80))); }

// yalnız sınama için: işçi aynı parçacıkta çalışır (MAC_ICERIDE=1), maç nesnelerine testten erişilebilir
function iceride(s) { const { port1, port2 } = new (require('worker_threads').MessageChannel)(); globalThis.__isciIc = { parentPort: port2, workerData: { nabiz: s } }; require('./isci.js'); port1.threadId = 0; port1.terminate = () => port1.close(); return port1; }

class Isci {
  constructor(Y, uzak, kopru) { this.Y = Y; this.uzak = uzak || null; this.eski = !!kopru; this.no = ++Y.isciNo; this.mac = new Set(); this.gelen = []; this.bek = new Map(); this.rid = 0; this.o = null; this.takilma = []; this.bosT = Date.now(); this.sonV = -1; this.sonT = Date.now(); this.kisma = new Set(); const s = new SharedArrayBuffer(8); this.N = new Int32Array(s);
    this.w = kopru || (uzak ? new U.UzakIsci(uzak, this.N) : process.env.MAC_ICERIDE === '1' ? iceride(s) : new Worker(path.join(__dirname, 'isci.js'), { workerData: { nabiz: s, deneme: process.env.DONMA_DENEME === '1' }, resourceLimits: { maxOldGenerationSizeMb: 768 } })); this.tid = this.w.threadId;
    this.hazir = new Promise(r => { this._h = r; }); this.w.on('message', L => { try { Y.al(this, L); } catch (e) { console.error('yönetici', e); } }); this.w.on('error', e => console.error(new Date().toISOString(), 'maç işçisi', this.no, 'kapandı:', e?.message || e)); this.w.on('exit', k => Y.isciBitti(this, k)); }
  at(...q) { this.gelen.push(q); if (!this.z) this.z = setImmediate(() => { this.z = null; const L = this.gelen; this.gelen = []; try { this.w.postMessage(L); } catch { for (const q of L) try { this.w.postMessage([q]); } catch (e) { console.error('işçiye aktarılamayan ileti atlandı', String(q[0]).slice(0, 12), e.name); } } }); } // aynı anda gelen paketler tek seferde aktarılır
  sor(k, ...q) { return new Promise(r => { const i = ++this.rid, z = setTimeout(() => { this.bek.delete(i); r(0); }, 9000); this.bek.set(i, v => { clearTimeout(z); r(v); }); this.at(k, i, ...q); }); }
  get yuk() { return (this.o?.yuk || 0) / 100; }
}

class Yonetici {
  constructor(C) { this.C = C; if (process.env.MAC_ICERIDE === '1') globalThis.__yonetici = this; this.W = []; this.isciNo = 0; this.mac = new Map(); this.uye = new Map(); this.sira = []; this.cid = 0; this.bag = new Map(); this.sonId = 0; this.toplam = 0; this.takilma = 0; this.enCok = +process.env.MAC_SINIR || macSiniri(); this.zincir = Promise.resolve(); this.bakT = Date.now(); this.asiri = false; this.cpu = 0; this.cpuOku = IZ.islemci(); this.cpuT = 0; this.cpuN = 0; this.gec = 0; this.UZ = process.env.MAC_ICERIDE === '1' ? [] : U.adresler(process.env.MAC_UZAK); this.enCok += this.UZ.length * 7; this.isciAc(); for (const a of this.UZ) this.isciAc(a); this.zar = setInterval(() => this.bekci(), 500); }
  gunluk(t) { this.C.gunluk(t); }
  isciAc(uzak) { const w = new Isci(this, uzak); this.W.push(w); return w; }
  kimlik(c) { return { cid: c.cid ||= ++this.cid, gid: c.gid, gz: c.gz /* izlediği bildirilmez (izleyen121.js) */, kisi: c.kisi && { ...c.kisi, kp: c.hesap?.prof?.kp | 0 } /* kp: uçaktaki rütbe kartı */, ozel: this.C.ozelYetki?.(c.gid) || 0 }; } // ozel: 1 (bütün özel araçlar) ya da tek tek gönderilmiş araç adları

  // ---- işçiden gelenler
  al(w, L) { if (this.devir) { if (this.devir.isciden) this.devir.isciden(w, L); else { const H = L.filter(q => q[0] < 2), D = L.filter(q => q[0] > 1); if (D.length) this.devir.bek.push([w, D]); if (H.length) this.alIsle(w, H); } return; } this.alIsle(w, L); }
  alIsle(w, L) { for (const q of L) switch (q[0]) {
    case 0: for (const id of q[1]) { const c = this.bag.get(id); if (c?.ws.readyState === 1) { if (c.ws.bufferedAmount > 4 << 20) c.ws.terminate(); else c.ws.send(q[2]); } } break; // okumayan bağlantı belleği şişirmesin
    case 1: { const c = this.bag.get(q[1]); if (c?.ws.readyState !== 1) break; c.ws.send(q[2], { binary: true, compress: false }); const b = c.ws.bufferedAmount; if (b > 40000 || w.kisma.has(q[1])) { w.at('tampon', q[1], b); if (b > 40000) w.kisma.add(q[1]); else w.kisma.delete(q[1]); } break; }
    case 2: this.sonuc(q[1], q[2], q[3], q[4]); break;
    case 3: { const c = this.bag.get(q[1]); if (!c || (c.isci && c.isci !== w)) { if (q[2]) w.at('kopan', q[1]); break; } /* maç kurulurken kopan (ya da başka maça bağlanan) oyuncu: işçi onu bağlı sanıp maçı 45 dk açık tutmasın */ if (q[2]) { c.isci = w; c.mac = q[2]; c.birim = { tk: q[2].tk }; if (c.gitti) this.kopan(c); } else { c.mac = c.birim = c.isci = null; this.bag.delete(q[1]); w.kisma.delete(q[1]); } break; }
    case 4: this.C.basladi?.(q[1], q[2]); break;
    case 5: this.mac.delete(q[1]); w.mac.delete(q[1]); if (!w.mac.size) w.bosT = Date.now(); this.C.macBitti?.(q[1], q[2]); break;
    case 6: { const e = this.uye.get(q[1]); if (q[2]) this.uye.set(q[1], { w, ...q[2], t: e?.id === q[2].id && e.faz === q[2].faz && e.t || Date.now() }); else if (e?.w === w) this.uye.delete(q[1]); this.C.durumDegisti?.(q[1]); break; } // t: savaşın başladığı an (arkadaş listesindeki "7 dk'dır maçta")
    case 7: w.o = q[1]; break;
    case 8: this.gunluk(q[1]); break;
    case 9: w.bek.get(q[1])?.(q[2]); w.bek.delete(q[1]); break;
    case 11: { const c = this.bag.get(q[1]); if (c?.sey === w && c.sNo === q[2]) { c.sey = null; if (!c.isci) this.bag.delete(q[1]); } break; } // izleme bitti
    case 12: { const v = SON57.ileti(q[2], g => this.C.rutbeNo?.(g, q[3])); for (const id of q[1]) { const c = this.bag.get(id); if (c?.ws.readyState === 1) c.ws.send(v); } break; } // takımın maç sonu sayıları
    case 10: w.acik = true; w._h(); break; } }
  sonuc(gid, cid, s, ek) { const p = this.C.sonucYaz(gid, s), c = this.bag.get(cid); if (c?.ws.readyState === 1) c.ws.send(JSON.stringify({ t: 'm', k: 'son', ...s, ...ek, prof: p ? { matches: p.matches, wins: p.wins, deaths: p.deaths, kills: p.kills, dmg: p.dmg, time: p.time, best: p.best, kp: p.kp, kpEn: p.kpEn, kn: p.kn, enk: p.enk, cv: p.cv, level: p.level, xp: p.xp, history: p.history, sv: p.sv } : null })); }

  // ---- oyuncudan gelenler
  konum(c, raw, now) { c.isci?.at('b', c.cid, new Uint8Array(raw), now); }
  mesaj(c, m, now) { (c.isci || c.sey)?.at('m', c.cid, m, now, m.k === 'bin' || m.k === 'agor' ? [this.C.ozelYetki?.(c.gid) || 0] : undefined); }
  takimi(c) { const L = []; for (const o of this.bag.values()) if (o.mac && o.mac.id === c.mac.id && o.birim.tk === c.birim.tk) L.push(o); return L; }

  // ---- eşleştirme: parti asla bölünmez; aynı türdeki en kalabalık uygun maça girer, yoksa yeni maç açılır
  gir(P, mod, doldur, hr = 'canakkale') { if (hr === 'arena' || hr === 'ambar') mod = hr; else if (mod === 'arena' || mod === 'ambar') return false; if (typeof mod !== 'string' || !Object.hasOwn(MOD, mod) || !P.length || P.length > MOD[mod]) return false; P = P.filter(c => !c.mac); if (!P.length) return false; for (const c of P) { this.cik(c); this.seyBirak(c); } const s = { P, mod, doldur: !!doldur, hr }; for (const c of P) c.giris = s; this.zincir = this.zincir.then(() => this.yerlestir(s)).catch(e => console.error('eşleştirme', e)); return true; }
  get yerel() { return this.W.reduce((a, w) => a + (w.uzak || w.eski ? 0 : 1), 0); }
  uygun() { return this.W.filter(q => !q.bozuk && !q.eski && (q.uzak ? q.acik : !this.asiri)); } // makine aşırı yüklüyken yeni maç yalnız ikinci sunuculara verilir
  get dolu() { if (this.mac.size >= this.enCok) return true; if (!this.mac.size || (!this.asiri && this.yerel < ISCI)) return false; return this.uygun().every(w => w.yuk > .6); }
  // gerçek yük: 5 sn'lik işlemci ölçümü iki kez üst üste %80'i aşarsa ya da ana işlem gecikirse yeni maç açılmaz (oyuncu sırada bekler, süren maçlar bozulmaz); %68'in altında yeniden açılır
  yukBak(n, g) { this.gec += (Math.max(0, g) - this.gec) * .1; if (n - this.cpuT < 5000) return; this.cpuT = n; this.cpu = this.cpuOku(); this.cpuN = this.cpu > .8 && this.mac.size >= CPU ? this.cpuN + 1 : 0; /* az maç varken yükün nedeni oyun değildir (derleme, yedek…): kimse bekletilmez */ const y = this.asiri ? this.cpu > .68 || this.gec > 60 : this.cpuN > 1 || this.gec > 120; if (y !== this.asiri) { this.asiri = y; this.gunluk(y ? `AŞIRI YÜK: işlemci %${Math.round(this.cpu * 100)}, gecikme ${Math.round(this.gec)} ms; yeni maçlar sıraya alınıyor` : 'yük normale döndü'); } }
  // sunucunun maç yeri %40'tan sonra doldukça yeni maç 2 katına kadar uzun bekler: az kişili çok sayıda maç yerine daha dolu maçlar açılır
  get bekKat() { return Math.round((1 + Math.max(0, Math.min(1, (this.mac.size / this.enCok - .4) / .4))) * 20) / 20; }
  async yerlestir(s) { const canli = () => s.P = s.P.filter(c => c.ws.readyState === 1 && !c.mac && !c.gitti && c.giris === s); if (!canli().length) return true;
    const dene = async (w, id) => { const L = s.P.map(c => this.kimlik(c)); s.P.forEach(c => this.bag.set(c.cid, c)); const r = await w.sor('gir', L, s.mod, s.doldur, s.hr, id, id || (this.sonId = Math.max(Date.now(), this.sonId + 1)), id ? 1 : this.bekKat); if (r) { if (!this.mac.has(r)) { this.mac.set(r, { w, mod: s.mod, hr: s.hr, n: 0 }); w.mac.add(r); this.toplam++; } this.mac.get(r).n += L.length; for (const c of s.P) if (c.giris === s) c.giris = null; return true; } for (const c of s.P) if (!c.mac) this.bag.delete(c.cid); return false; };
    for (const [id, m] of [...this.mac].filter(([, m]) => !m.ozel && m.mod === s.mod && m.hr === s.hr).sort((a, b) => b[1].n - a[1].n)) { if (await dene(m.w, id)) return true; if (!canli().length) return true; }
    if (this.dolu) { if (!this.sira.includes(s)) this.sira.push(s); this.siraSoyle(); return false; }
    for (let i = 0; i < 2; i++) { const Q = this.uygun(); let w = (Q.length ? Q : this.W.filter(q => !q.bozuk && !q.eski)).sort((a, b) => a.mac.size - b.mac.size || a.yuk - b.yuk)[0]; if (!w || (w.mac.size && !this.asiri && this.yerel < ISCI)) w = this.isciAc(); await Promise.race([w.hazir, new Promise(r => setTimeout(r, 15000))]); if (!canli().length) return true; if (await dene(w, 0)) return true; }
    for (const c of s.P) { c.giris = null; if (c.ws.readyState === 1) c.ws.send('{"t":"m","k":"bitti"}'); } return true; }
  // oda maçı: takımları belli, dışarıya kapalı. G: [[takım no, [bağlantı…]]…]. Dönen: maç no, 0 (kurulamadı), -1 (sunucu dolu)
  odaAc(G, mod, hr, ayar) { return this.zincir = this.zincir.then(() => this.odaKur(G, mod, hr, ayar)).catch(e => { console.error('oda maçı', e); return 0; }); }
  async odaKur(G, mod, hr, ayar) { G = G.map(([t, L]) => [t, L.filter(c => c.ws.readyState === 1 && !c.mac && !c.gitti)]).filter(([, L]) => L.length); const T = G.flatMap(([, L]) => L); if (!T.length) return 0; if (this.dolu) return -1; for (const c of T) this.cik(c);
    const Q = this.uygun(); let w = (Q.length ? Q : this.W.filter(q => !q.bozuk && !q.eski)).sort((a, b) => a.mac.size - b.mac.size || a.yuk - b.yuk)[0]; if (!w || (w.mac.size && !this.asiri && this.yerel < ISCI)) w = this.isciAc(); await Promise.race([w.hazir, new Promise(r => setTimeout(r, 15000))]);
    const id = this.sonId = Math.max(Date.now(), this.sonId + 1); for (const c of T) this.bag.set(c.cid ||= ++this.cid, c); const r = await w.sor('oda', G.map(([t, L]) => [t, L.map(c => this.kimlik(c))]), mod, hr, id, ayar); if (!r) { for (const c of T) if (!c.mac) this.bag.delete(c.cid); return 0; } this.mac.set(r, { w, mod, hr, n: T.length, ozel: 1 }); w.mac.add(r); this.toplam++; return r; }
  async siraBak() { if (this.devir || this.siraB || !this.sira.length) return; this.siraB = true; try { while (this.sira.length) { const s = this.sira[0]; let ok = false; await (this.zincir = this.zincir.then(async () => { ok = await this.yerlestir(s); }).catch(() => {})); if (!ok) break; this.sira = this.sira.filter(q => q !== s); this.siraSoyle(); } } finally { this.siraB = false; } }
  siraSoyle() { this.sira.forEach((s, i) => { for (const c of s.P) if (c.ws.readyState === 1 && c._sy !== i + 1) { c._sy = i + 1; c.ws.send(JSON.stringify({ t: 'm', k: 'sira', yer: i + 1 })); } }); }
  cik(c) { c.giris = null; c._sy = 0; for (const s of this.sira) s.P = s.P.filter(q => q !== c); this.sira = this.sira.filter(s => s.P.length); }
  // arkadaşın maçını izleme: 0 maç yok, 1 tamam, 2 henüz bekleme alanında
  async seyret(c, gid) { const s = this.uye.get(gid); if (!s || c.mac) return 0; this.cik(c); await this.seyBirak(c); this.bag.set(c.cid ||= ++this.cid, c); c.sey = s.w; const n = c.sNo = (c.sNo || 0) + 1, r = await s.w.sor('seyret', this.kimlik(c), gid, n); if (r !== 1 && c.sey === s.w && c.sNo === n) { c.sey = null; if (!c.isci) this.bag.delete(c.cid); } return r; }
  async seyBirak(c) { if (!c.sey) return; c.sey.at('m', c.cid, { k: 'ayril' }, Date.now()); c.sey = null; }
  kopan(c) { this.cik(c); if (c.sey) { c.sey.at('kopan', c.cid, false); c.sey = null; } if (c.isci) c.isci.at('kopan', c.cid, !!c.yumusak); c.mac = c.birim = c.isci = null; if (c.cid) this.bag.delete(c.cid); }

  // ---- süren maça dönme / bırakma
  bul(gid) { const s = this.uye.get(gid); return s ? { id: s.id, mod: s.mod, hr: s.hr, faz: s.faz, t: s.t } : null; }
  async bagla(c, birak) { const s = this.uye.get(c.gid); if (!s || c.mac) return false; this.seyBirak(c); this.cik(c); const k = this.kimlik(c); this.bag.set(c.cid, c); const r = await s.w.sor('bagla', k, birak ? 1 : 0); if (!r && !c.mac) this.bag.delete(c.cid); return !!r; }
  async terk(gid) { const s = this.uye.get(gid); if (s) await s.w.sor('terk', gid); }

  // ---- bekçi: nabzı duran işçi
  bekci() { const n = Date.now(), gec = n - this.bakT > 1500; this.yukBak(n, n - this.bakT - 500); this.bakT = n; for (const w of [...this.W]) { if (w.eski) continue; /* eski süreçteki işçiyi o süreç izler */ const v = Atomics.load(w.N, 0); if (gec || v !== w.sonV || !w.acik) { w.sonV = v; w.sonT = n; if (w.acik && !w.uzak && !w.mac.size && !w.kurtar && this.yerel > 1 && n - w.bosT > BOS_MS) { w.bozuk = true; w.w.terminate(); } continue; } if (n - w.sonT > TAKIL && !w.kurtar) this.kurtar(w, n - w.sonT).catch(e => { console.error('kurtarma', e); w.w.terminate(); }); } if (!this.devir) this.siraBak(); }
  async kurtar(w, sure) { w.kurtar = true; if (w.uzak) { this.gunluk(`ikinci sunucu ${w.uzak} yanıt vermiyor: bağlantı yenileniyor`); return w.w.terminate(); } this.takilma++; const n = Date.now(); w.takilma = w.takilma.filter(t => n - t < 60000); w.takilma.push(n); let K = null, R = { yigin: [] };
    try { K = await T.isciAc(w.tid); if (!K.var()) throw new Error('işçi oturumu açılamadı'); R = await T.incele(K); } catch (e) { console.error('tanı', e.message); }
    const f = T.yaz(this.C.veri, 'mac', { yer: 'maç işçisi ' + w.no, maclar: [...w.mac], takiliMs: sure, kacinci: w.takilma.length, ...R }); this.gunluk(`MAÇ İŞÇİSİ ${w.no} TAKILDI ${sure} ms: ${T.ozetle(R)} → ${f}`);
    if (K?.var() && w.takilma.length < 4) { await T.kes(K); K.kapat(); await new Promise(r => setTimeout(r, 1200)); if (Atomics.load(w.N, 0) !== w.sonV) { w.kurtar = false; w.sonT = Date.now(); return; } } else K?.kapat();
    this.gunluk(`maç işçisi ${w.no} düzelmedi: yalnız o işçi kapatılıyor`); w.bozuk = true; w.w.terminate(); }
  isciBitti(w) { if (this.devir?.isciBitti) { w.bozuk = true; this.W = this.W.filter(q => q !== w); return this.devir.isciBitti(w); } w.bozuk = true; if (w.uzak && !this.kapali) { if (w.acik) this.gunluk(`ikinci sunucu ${w.uzak} koptu`); else if (!this.uzT || Date.now() - this.uzT > 600000) { this.uzT = Date.now(); this.gunluk(`ikinci sunucuya bağlanılamadı ${w.uzak}: ${w.w.hata || ''}`); } setTimeout(() => { if (!this.kapali) this.isciAc(w.uzak); }, 5000).unref(); } this.W = this.W.filter(q => q !== w); w._h(); for (const f of w.bek.values()) f(0); w.bek.clear(); for (const id of w.mac) { this.mac.delete(id); this.C.macBitti?.(id, []); this.gunluk(`maç ${id} kapandı: işçi durdu`); } for (const [g, s] of this.uye) if (s.w === w) this.uye.delete(g);
    for (const [id, c] of this.bag) if (c.isci === w || c.sey === w) { c.sey = null; this.bag.delete(id); c.mac = c.birim = c.isci = null; if (c.ws.readyState === 1) c.ws.send('{"t":"m","k":"bitti"}'); } if (!this.kapali && !this.yerel) setTimeout(() => { if (!this.yerel) this.isciAc(); }, 500); }
  // ---- kesintisiz güncelleme (devir.js)
  devirDurum() { return { cid: this.cid, sonId: this.sonId, W: this.W.filter(w => !w.bozuk && w.mac.size).map(w => ({ no: w.no, o: w.o })), mac: [...this.mac].map(([id, m]) => [id, { no: m.w.no, mod: m.mod, hr: m.hr, n: m.n }]), uye: [...this.uye].map(([g, s]) => [g, { no: s.w.no, id: s.id, mod: s.mod, hr: s.hr, faz: s.faz, t: s.t }]), sira: this.sira.map(s => ({ P: s.P.map(c => c.peer), mod: s.mod, doldur: s.doldur, hr: s.hr })) }; }
  // D: eski sürecin durumu, K: köprü, bul(peer) → bağlantı. Eski maçlara yeni oyuncu alınmaz; içindekiler oynamayı sürdürür, kopan geri dönebilir
  devral(D, K, KopruIsci, bul) { this.cid = Math.max(this.cid, D.cid); this.sonId = Math.max(this.sonId, D.sonId); const N = new Map(); for (const e of D.W) { const w = new Isci(this, null, new KopruIsci(K, e.no)); w.o = e.o; w.acik = true; w._h(); this.W.push(w); N.set(e.no, w); } for (const [id, m] of D.mac) { const w = N.get(m.no); if (w) { this.mac.set(id, { w, mod: m.mod, hr: m.hr, n: m.n, ozel: 1 }); w.mac.add(id); } } for (const [g, s] of D.uye) { const w = N.get(s.no); if (w) this.uye.set(g, { w, id: s.id, mod: s.mod, hr: s.hr, faz: s.faz, t: s.t }); } for (const s of D.sira) { const P = s.P.map(bul).filter(Boolean); if (P.length) this.gir(P, s.mod, s.doldur, s.hr); } return N; }
  kapat() { this.kapali = true; for (const w of this.W) if (w.uzak) w.w.terminate(); clearInterval(this.zar); }
  ozet() { const L = this.W.map(w => w.o).filter(Boolean); return { mac: this.mac.size, enCok: this.enCok, asiri: this.asiri, cpu: Math.round(this.cpu * 100), cekirdek: CPU, sirada: this.sira.length, oyuncu: L.reduce((a, o) => a + o.oyuncu, 0), yuk: Math.max(0, ...L.map(o => o.yuk)), enUzunMs: Math.max(0, ...L.map(o => o.enUzunMs)), takilma: this.takilma, isci: this.W.map(w => ({ no: w.no, ...(w.uzak ? { uzak: w.acik ? 1 : 0 } : {}), ...(w.eski ? { eski: 1 } : {}), mac: w.mac.size, yuk: w.o?.yuk || 0, bellekMB: w.o?.bellekMB || 0 })), L: L.flatMap(o => o.L) }; }
}
module.exports = { Yonetici, macSiniri };

import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'kademe.js') as g:
    g.r("const cerGecer = (c, p) => {","// Yöneticinin gönderdiği eşyalar (yonet.js): p.hk yalnız sunucuda yazılır, telefondan gelen değer yok sayılır (hesap.js › profBirlestir)\nconst hak = (p, h, ad) => Array.isArray(p?.hk) && p.hk.includes(h + '.' + ad), HARFI = new Map([[DESEN, 'd'], [KASA, 'k'], [BICAK, 'b'], [ELDIVEN, 'e']]);\nconst cerGecer = (c, p) => {")
    g.r("(s === undefined ? enGrup(p) >= CERCEVE[ad][1].g :","(s === undefined ? enGrup(p) >= CERCEVE[ad][1].g || hak(p, 'c', ad) :")
    g.r("Object.hasOwn(T, ad) && acik(T[ad][1], p, oz);","Object.hasOwn(T, ad) && (acik(T[ad][1], p, oz) || hak(p, HARFI.get(T), ad));")
    g.r("GUN, acik, temizle,","GUN, acik, hak, temizle,")
with F(V+'hesap.js') as g:
    g.r("y.cv = Array.isArray(e.cv) ? e.cv : []; return y; }","y.cv = Array.isArray(e.cv) ? e.cv : []; y.hk = Array.isArray(e.hk) ? e.hk : []; return y; } // hk: yöneticinin gönderdiği eşyalar (yonet.js)")
    g.r("y.kp = y.kpEn = y.kn = y.enk = 0; y.cv = [];","y.kp = y.kpEn = y.kn = y.enk = 0; y.cv = []; y.hk = [];")
    g.r("return o ? { a, sid: v.s } : null; }","return o && !this.banBak(a) ? { a, sid: v.s } : null; }\n  // ---- süreli kapatma (yonet.js yazar): süre dolunca hesap kendiliğinden açılır\n  banBak(a) { const b = a?.ban; if (!b) return null; if (b.bit > Date.now()) return b; delete a.ban; this.kirli.add(a); return null; }\n  banYanit(a, kod) { const b = this.banBak(a); return b ? [kod, { hata: 'ban', bit: b.bit, neden: b.neden, msj: `Hesabın ${new Date(b.bit).toLocaleString('tr-TR', { timeZone: 'Europe/Istanbul', dateStyle: 'long', timeStyle: 'short' })} tarihine kadar kapatıldı. Neden: ${b.neden}` }] : null; }")
    g.r("this.sayac.delete(h + ip); if (eskiSalt) this.kirli.add(a); return [200,","this.sayac.delete(h + ip); if (eskiSalt) this.kirli.add(a); const ban = this.banYanit(a, 403); if (ban) return ban; return [200,")
    g.r("    const y = rast(32); o.oh = h;","    const ban = this.banYanit(a, 401); if (ban) return ban; // 401: eski uygulamalar da giriş ekranını bu yazıyla açar. Oturum silinmez, süre bitince kaldığı yerden girilir\n    const y = rast(32); o.oh = h;")
    g.r("this.eski.get(sha(b.eski)) : null; if (!a) return [401, { hata: 'oturum', msj: 'Giriş yapman gerekiyor' }];","this.eski.get(sha(b.eski)) : null; if (!a) return [401, { hata: 'oturum', msj: 'Giriş yapman gerekiyor' }]; const ban = this.banYanit(a, 401); if (ban) return ban;")
    g.r("    a.kurtar = null; a.hash = await parolaYaz(pw);","    const ban = this.banYanit(a, 403); if (ban) return ban; a.kurtar = null; a.hash = await parolaYaz(pw);")
with F(V+'sosyal.js') as g:
    g.r("this.oz = k(y.ozel); } }","this.oz = k(y.ozel); this.yon = k(y.yonetici); } }")
    g.r("  ozelMi(g) { this.yetkiOku(); return !!this.oz?.has(g); }","  yonetici(g) { this.yetkiOku(); return !!this.yon?.has(g); } // ban ve eşya gönderme (yonet.js)\n  ozelVer(g) { try { let v = {}; try { v = JSON.parse(fs.readFileSync(this.yf, 'utf8')) || {}; } catch (e) { if (e.code !== 'ENOENT') throw e; } if (!Array.isArray(v.ozel)) { v.ozel = []; v.ozelIlk ||= []; } if (!v.ozel.includes(g)) v.ozel.push(g); const t = this.yf + '.tmp'; fs.writeFileSync(t, JSON.stringify(v), { mode: 0o640 }); fs.renameSync(t, this.yf); this.gorT = 0; return true; } catch (e) { console.error('yetki.json yazılamadı', e.message); return false; } }\n  ozelMi(g) { this.yetkiOku(); return !!this.oz?.has(g); }")
with F(V+'yonetici.js') as g:
    g.r("ozel: this.C.ozelYetki?.(c.gid) ? 1 : 0 }; }","ozel: this.C.ozelYetki?.(c.gid) || 0 }; } // ozel: 1 (bütün özel araçlar) ya da tek tek gönderilmiş araç adları")
    g.r("this.C.gorYetki?.(c.gid) ? 1 : 0, this.C.ozelYetki?.(c.gid) ? 1 : 0]","this.C.gorYetki?.(c.gid) ? 1 : 0, this.C.ozelYetki?.(c.gid) || 0]")
with F(V+'mac.js') as g:
    g.r("(OZEL_ARAC.has(g) && this.S.C.ozelYetki?.(u.gid)))) return;","(OZEL_ARAC.has(g) && (oz => oz === 1 || (Array.isArray(oz) && oz.includes(g)))(this.S.C.ozelYetki?.(u.gid))))) return;")
    g.r("// yalnız yetki.json'daki hesap açınca: 50 metre içindeki","// yalnız yetki.json'daki hesap açınca: 75 metre içindeki")
    g.r("if (d <= 50) L.push([d, o]); }","if (d <= 75) L.push([d, o]); }")
with F(V+'server.js') as g:
    g.r("{ Rank } = require('./rank.js');","{ Rank } = require('./rank.js'), { Yonetim } = require('./yonet.js');")
    g.r("ozelYetki: g => SOS.ozelMi(g), basladi","ozelYetki: g => SOS.ozelMi(g) ? 1 : (L => L.length ? L : 0)((H.gid.get(g)?.prof?.hk || []).filter(k => k.startsWith('a.')).map(k => k.slice(2))), basladi")
    g.r("// Ana işlem bekçisi (bekci.js)","// yönetim: ban verilince oyuncu maçtan ayrılmış sayılır ve bağlantısı kapanır; yeniden bağlanamaz (hesap.js › bak, yenile)\nconst YON = new Yonetim(DATA, { H, SOS, acik, send, gunluk, macta: g => !!(acik.get(g)?.mac || M.bul(g)), at: g => { const c = acik.get(g); if (c) M.cik(c); M.terk(g); setTimeout(() => { if (H.banBak(H.gid.get(g))) M.terk(g); }, 2500).unref(); if (c) { c.cikti = true; send(c, { t: 'oturum_yok' }); c.ws.close(4003); } } });\n// Ana işlem bekçisi (bekci.js)")
    g.r("(ad === 'yenile' && k === 401))","(ad === 'yenile' && k === 401 && g.hata !== 'ban'))")
    g.r("...(SOS.ozelMi(q.a.gid) ? { ozel: 1 } : {}) }","...(SOS.ozelMi(q.a.gid) ? { ozel: 1 } : {}), ...(SOS.yonetici(q.a.gid) ? { yon: 1 } : {}) }")
    g.r("      case 'kisi': { kisiTemiz(m, c); return; }","      case 'yon': return YON.mesaj(c, m, ack); // ban ve eşya gönderme → yonet.js (yetki orada denetlenir)\n      case 'kisi': { kisiTemiz(m, c); return; }")
with F(V+'yetki.js') as g:
    g.r("// Kurulum betiği için","//   node yetki.js yonetici ver Ali   oyun içinden ban ve eşya gönderme yetkisi (geri: yonetici al Ali)\n// Kurulum betiği için")
    g.r("//   node yetki.js ozelilk Ali Esma","//   node yetki.js yoneticiilk Ali  yönetici yetkisi hiç yazılmadıysa verir\n//   node yetki.js ozelilk Ali Esma")
    g.r("// SON CEPHE – hesap yetkileri. Yalnız sunucunun sahibi, sunucuda çalıştırır:","// SON CEPHE – hesap yetkileri. Yalnız sunucunun sahibi, sunucuda çalıştırır:")
    g.r("listele('Özel hesaplar:', v.ozel); process.exit(0); }","listele('Özel hesaplar:', v.ozel); listele('Yöneticiler:', v.yonetici); process.exit(0); }\nif (is === 'yoneticiilk') { const a = !Array.isArray(v.yonetici) && kim && bul(kim); if (a) { v.yonetici = [a.gid]; yaz(v); console.log(`${a.ad} (${a.gid}) yönetici yapıldı`); } process.exit(0); }\nif (is === 'yonetici') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }\n  v.yonetici = (v.yonetici || []).filter(g => g !== a.gid); if (ne === 'ver') v.yonetici.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} artık yönetici değil` : `${a.ad} (${a.gid}) yönetici yapıldı`); process.exit(0); }")
    g.r("iki listeyi de gösterir","bütün listeleri gösterir"); g.r("node yetki.js ozel ver|al <ad ya da ID>'","node yetki.js ozel|yonetici ver|al <ad ya da ID>'")
R='/home/user/soncephe/'
with F(R+'kurulum.sh') as g:
    g.r("# özel araçlar ve desenler: yalnız bu adlarla","# oyun içi yönetim (ban, eşya gönderme): yalnız bir kez ve yalnız bu adla kayıtlı hesap varsa. Geri almak: node sunucu/yetki.js yonetici al Ali\n(cd \"$TARGET/sunucu\" && node yetki.js yoneticiilk Ali) || true\n# özel araçlar ve desenler: yalnız bu adlarla")

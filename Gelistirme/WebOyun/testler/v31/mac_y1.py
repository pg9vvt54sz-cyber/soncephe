import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'arena.js') as g:
    g.r("// Akış: bekle (oyuncu toplama) → [ don (8 sn donma + satın alma) → oyna (1:45) → ara (tur sonu) ]… → son. 7 tur alan kazanır, 6. turdan sonra taraf ve para sıfırlanır.",
"""// Akış: bekle (oyuncu toplama) → [ don (8 sn donma + satın alma) → oyna (1:45) → ara (tur sonu) ]… → son. 7 tur alan hemen kazanır.
// Maçın toplam süresi SURE'dir (5 dakika; ilk turun başından işler, tur aralarında da durmaz). Süre bitince turu çok olan kazanır; eşitse yarım kalan turda ayakta kalanı çok olan, o da eşitse berabere (galip = -1).
// Taraflar maçın yarısında (ya da 6. turdan sonra) değişir.""")
    g.r("KAZAN = 7, YARI = 6,","KAZAN = 7, YARI = 6, SURE = Math.max(5, +process.env.ARENA_SURE || 300), SON_TUR = SN.don + 12 / HIZ, /* bundan az süre kaldıysa yeni tur açılmaz */")
    g.r("this.tur = 0; this.sav = 0;","this.tur = 0; this.sav = 0; this.macT = 0; this.yari = false;")
    g.r("  get kalan() { return Math.max(0, (this.bitT - Date.now()) / 1000); }\n","  get kalan() { return Math.max(0, (this.bitT - Date.now()) / 1000); }\n  get macKalan() { return this.macT ? Math.max(0, SURE - (Date.now() - this.macT) / 1000) : SURE; } // maç saati\n")
    g.r("Math.max(...this.skor) < KAZAN - 2 &&","Math.max(...this.skor) < KAZAN - 2 && this.macKalan > Math.min(75, SURE / 4) && this.galip == null &&")
    g.r("turBas() { this.tur++; if (this.tur === YARI + 1) { this.sav = 1;","turBas() { this.tur++; this.macT ||= Date.now(); if (this.yari) { this.yari = false; this.sav = 1;")
    g.r("mo: mvp?.turOl || 0, od: [kz ? od : PARA.galip, kz ? PARA.galip : od], bit: bit ? 1 : 0, yari: this.tur === YARI && !bit ? 1 : 0 });","mo: mvp?.turOl || 0, od: [kz ? od : PARA.galip, kz ? PARA.galip : od], bit: bit ? 1 : 0, yari: this.yari ? 1 : 0 });")
    g.r("const bit = this.skor[kz] >= KAZAN; if (bit) this.galip = kz; this.herkes(","const kal = this.macKalan - SN.ara, sure = this.skor[kz] < KAZAN && kal < SON_TUR; if (sure) return this.sureDoldu(mvp); const bit = this.skor[kz] >= KAZAN; if (bit) this.galip = kz; else if (!this.sav && (this.tur === YARI || kal <= SURE / 2)) this.yari = true; this.herkes(")
    g.r("  macSon() {","""  // maç saati doldu (ya da yeni tura süre yetmiyor): sonuç eldeki turlara göre belirlenir
  sureDoldu(mvp) { const [a, b] = this.skor, sa = this.afaz === 'oyna' ? this.sag(0) : 0, sb = this.afaz === 'oyna' ? this.sag(1) : 0, yarim = a === b && sa !== sb && !mvp; this.galip = a !== b ? (a > b ? 0 : 1) : yarim ? (sa > sb ? 0 : 1) : -1;
    this.herkes({ k: 'ars', kz: this.galip, n: this.galip < 0 ? 'berabere' : yarim ? 'sureSag' : 'sure', sk: this.skor, mvp: mvp ? mvp.i : -1, mo: mvp?.turOl || 0, od: [0, 0], bit: 1, yari: 0 }); this.faza('ara', SN.ara); this.tabloYay(); }
  macSon() {""")
    g.r("    if (this.afaz === 'oyna') { this.botlar(dt); this.bak(); }","    if (this.macT && this.galip == null && this.macKalan <= 0 && (this.afaz === 'oyna' || this.afaz === 'don' || this.afaz === 'ara')) this.sureDoldu();\n    if (this.afaz === 'oyna') { this.botlar(dt); this.bak(); }")
    g.r("f: this.afaz, kal: y1(this.kalan),","f: this.afaz, kal: y1(this.kalan), mk: y1(this.macKalan), ms: SURE,")
    g.r("const s = { won: !!won, place: won ? 1 : 2,","const ber = !won && this.galip === -1 && !u.terk && (!!u.conn || u.turda * 2 >= this.tur), s = { won: !!won, ber: ber ? 1 : undefined, place: won ? 1 : 2,")
    g.r("(won ? 140 : 0) + this.tur * 6)","(won ? 140 : ber ? 60 : 0) + this.tur * 6)")

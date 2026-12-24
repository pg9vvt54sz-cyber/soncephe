import sys; W=sys.argv[1]
exec(open('/tmp/claude-0/s/063057783081/scratchpad/v51/t/yama1.py').read().split("aralik('game.js'")[0])
aralik('durbunray.js','  M416: { y: .2890','  R870: {','''  // sürüm 50 modelleri: köken kutunun ortası (ölçüm: v51/t/ray_olc.py). mray: ray modelin kendi parçasıdır, ayrıca ray çizilmez
  M416: { y: .1024, z0: -.092, z1: .204, yb: .095, zc: .032, sabit: 1, mray: 1, goz: [.1270, -.118, .1270, .245, .20], kat: [[[-.152, .1062], [-.084, .1062], [-.084, .15], [-.152, .15]], [[.196, .1062], [.28, .1062], [.28, .15], [.196, .15]]], kapak: [[-.146, -.092, .1010, .1090, .0095], [.204, .262, .1010, .1090, .0095]] },
  M16: { y: .1345, z0: -.192, z1: -.074, yb: .124, zc: -.130, gb: .0096, goz: [.1385, -.205, .1300, .300, .22] }, // taşıma kolunun üstüne ray ayağı
  AKM: { y: .1228, z0: -.180, z1: .012, yb: .115, zc: -.082, sabit: 1, mray: 1, goz: [.1290, .035, .1265, .400, .27] },
  M249: { y: .0896, z0: -.165, z1: .046, yb: .080, zc: -.066, sabit: 1, mray: 1, goz: [.0975, -.200, .1100, .380, .20], kat: [[[.047, .1000], [.092, .1000], [.120, .0780], [.215, .0780], [.215, .16], [.047, .16]]], kapak: [[.075, .185, .0700, .0815, .0100]] }, // dürbün takılınca taşıma kolu yatar
  Uzi: { y: .1129, z0: -.096, z1: .086, yb: .105, zc: -.012, sabit: 1, mray: 1, goz: [.1180, -.125, .1180, .100, .26] },
  UMP: { y: .1317, z0: -.028, z1: .128, yb: .122, zc: .052, sabit: 1, mray: 1, goz: [.1400, -.055, .1420, .285, .24] },
  Kar98: { y: .0827, z0: -.026, z1: .156, yb: .075, zc: .046, sabit: 1, mray: 1, goz: [.0915, -.010, .0905, .530, .30] },
  M24: { y: .0905, z0: -.168, z1: .046, yb: .068, zc: -.062, gb: .0074, goz: [.0850, -.040, .0835, .505, .30] }, // modelde ray yok: gövdeye oturan tek parça dürbün ayağı
''')
aralik('durbunray.js','  M60: { y: .3235','  M1911: {','')
aralik('durbunray.js','  VZ61: { y: .0945','  AWM: {','''  AUG: { y: .1141, z0: .014, z1: .196, yb: .105, zc: .086, sabit: 1, mray: 1, goz: [.1370, -.025, .1370, .220, .22], kat: [[[-.060, .1168], [.012, .1168], [.012, .155], [-.060, .155]], [[.192, .1168], [.252, .1168], [.252, .155], [.192, .155]]], kapak: [[-.054, -.006, .1120, .1195, .0090], [.198, .243, .1120, .1195, .0090]] },
  Groza: { y: .1784, z0: .068, z1: .182, yb: .168, zc: .106, sabit: 1, mray: 1, goz: [.1830, -.015, .1830, .190, .22] },
''')
yama('durbun.js',[("if (R.sabit) koy(rayAgi(ad), 'Drb_Ray', true);","if (R.sabit && !R.mray) koy(rayAgi(ad), 'Drb_Ray', true);")])
yama('durbuncanta.js',[
 ("// Refleks nişangâh ('kirmizi') her silahta takılıdır. 3x/4x/6x taarruz tüfeklerine ve keskin nişancılara, 8x yalnız keskin nişancıya; tabanca ve pompalıya yalnız küçük nişangâh takılır.",
  "// Refleks nişangâh ('kirmizi') her silahta takılıdır. 3x/4x/6x taarruz tüfekleri, UMP, M249 ve keskin nişancılara, 8x yalnız keskin nişancıya; Uzi, pompalı ve tabancaya yalnız lazer nişangâh (refleks, holo) takılır. 2x kalktı, ağdaki yeri durur."),
 ("const TAARRUZ = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'KSR29', 'AWM'], KISIT = { x2: ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M60', 'VZ61', 'KSR29', 'AWM'], x3: TAARRUZ, x4: TAARRUZ, x6: TAARRUZ, x8: ['KSR29', 'AWM'], yan: ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M60', 'VZ61', 'KSR29', 'AWM', 'R870'] };",
  "const NISANCI = ['Kar98', 'M24', 'AWM'], TAARRUZ = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'UMP', ...NISANCI], KISIT = { x2: [], x3: TAARRUZ, x4: TAARRUZ, x6: TAARRUZ, x8: NISANCI, yan: TAARRUZ }, yeniD = k => k === 'x2' ? 'x3' : k; // eski kayıttaki 2x, 3x olur"),
 ("KISIT[k] === TAARRUZ ? `${C.SCOPES[k][2]} taarruz ve keskin nişancı tüfeklerine takılır` : 'Bu silaha takılmaz'","KISIT[k] === TAARRUZ ? `${C.SILAH[g]?.ad || g} silahına yalnız lazer nişangâh takılır` : 'Bu silaha takılmaz'"),
 ("yukle(p, d, t, c) { p.scopes = (Array.isArray(d) ? d : []).filter(","yukle(p, d, t, c) { t = yeniKayit(t); c = yeniD(c); p.scopes = (Array.isArray(d) ? d : []).map(yeniD).filter("),
 ("const a = t[g]?.a; if (a && a !== 'kirmizi' && uyar(g, a)) T(p, g).a = a; if (t[g]?.y) T(p, g).y = 1; }","const a = yeniD(t[g]?.a); if (a && a !== 'kirmizi') { if (uyar(g, a)) T(p, g).a = a; else if (durbunMu(a)) p.scopes.push(a); } if (t[g]?.y) { if (uyar(g, 'yan')) T(p, g).y = 1; else p.scopes.push('yan'); } }"),
]); basa('durbuncanta.js',"import { yeniKayit } from './silahlar.js';")

# sürüm 50 silah listesi: istemci. Kullanım: yama1.py <site klasörü>/
import sys
W=sys.argv[1]
def yama(ad,L):
    s=open(W+ad).read()
    for a,b in L:
        n=s.count(a); assert n==1,(ad,n,a[:90]); s=s.replace(a,b)
    open(W+ad,'w').write(s); print(ad,len(L))
def aralik(ad,bas,son,yeni):
    s=open(W+ad).read(); assert s.count(bas)==1,(ad,bas[:60],s.count(bas)); i=s.index(bas); j=s.index(son,i); s=s[:i]+yeni+s[j:]; open(W+ad,'w').write(s); print(ad,'aralık')
def basa(ad,yeni):
    s=open(W+ad).read(); i=s.index('import ') if 'import ' in s else s.index('\n')+1; open(W+ad,'w').write(s[:i]+yeni+'\n'+s[i:])
aralik('game.js','const GUNS = { M416: {','// YOK: elde silah yok','')
yama('game.js',[
 ("const SILAH = KV.SILAH, UZUN = ['M416', 'AKM', 'M16', 'VZ61', 'R870', 'M60', 'KSR29', 'AUG', 'Groza', 'AWM'];","const SILAH = KV.SILAH;"),
 ("import { uzuvKur } from './uzuv.js';","import { GUNS, GUN_ID, UZUN, ALEV_BOY, KURMA_SN, SARJOR, yeniAd } from './silahlar.js'; import { uzuvKur } from './uzuv.js';"),
 ("'AKM', 'M1911', 'M16', 'VZ61', 'R870', 'M60', 'KSR29', 'AUG', 'Groza', 'AWM', 'Bicak', 'ElBombasi', 'Harabe_Apt_3'","'M1911', ...UZUN.filter(g => g !== 'M416'), 'Bicak', 'ElBombasi', 'Harabe_Apt_3'"),
 ("const LOBI_KORU = ['M1911', 'M16', 'VZ61', 'R870', 'M60', 'KSR29', 'AUG', 'Groza', 'AWM', 'AKM', 'Bicak',","const LOBI_KORU = ['M1911', ...UZUN.filter(g => g !== 'M416'), 'Bicak',"),
 ("const ALEV_BOY = { R870: 1.5, KSR29: 1.45, AWM: 1.6, M60: 1.25, AKM: 1.12, Groza: 1.1, M1911: .72, VZ61: .75 }, _md = new V3();","const _md = new V3();"),
 ("const GUN_ID = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM']; // ağda silah numarası\n",""),
 ("this.gun = r0 < 0.5 ? 'AKM' : r0 < 0.68 ? 'VZ61' : r0 < 0.82 ? 'R870' : r0 < 0.93 ? 'M16' : 'M60';","this.gun = r0 < .36 ? 'AKM' : r0 < .5 ? 'Uzi' : r0 < .64 ? 'UMP' : r0 < .76 ? 'R870' : r0 < .9 ? 'M16' : 'M249';"),
 ("rig.du = DR.ANA.indexOf(botDurbun(units.bots.length)) + 1;","rig.du = DR.ANA.indexOf(botDurbun(units.bots.length, this.gun)) + 1;"),
 ("...(botDurbun(no) ? [[botDurbun(no), 1]] : [])","...(botDurbun(no, this.gun) ? [[botDurbun(no, this.gun), 1]] : [])"),
 ("const KURMA_SN = { R870: .3, KSR29: .5, AWM: .5 }, KOVAN","const KOVAN"),
 ("(g === 'M60' ? 0.5 : 2)","(g === 'M249' ? 0.5 : 2)"),
 ("const SARJOR = { M1911: 'tabanca', KSR29: 'keskin', AWM: 'keskin', R870: 'pompali', M60: 'makineli' }; function","function"),
 ("l.kind !== 'w_KSR29' && l.m.position.z","l.kind !== 'w_Kar98' && l.kind !== 'w_M24' && l.m.position.z"),
 ("if (!UZUN.includes(prof.weapon)) prof.weapon = 'M416';","prof.weapon = yeniAd(prof.weapon); prof.weapon2 = yeniAd(prof.weapon2); /* kalkan silahı seçmiş oyuncu karşılığını alır */ if (!UZUN.includes(prof.weapon)) prof.weapon = 'M416';"),
 ("const SC_KEYS = ['demir', 'kirmizi', 'holo', 'yan', 'x2', 'x3',","const SC_KEYS = ['demir', 'kirmizi', 'holo', 'yan', 'x3',"),
 (" x2: ['2x dürbün', 0x1e2a33],",""),
 ("x2: ['2x dürbün', 2, '2x'], ",""),
 ("n = keskinHasar(by.gun, n, this.hp);","n = keskinHasar(by.gun, n, this.hp, this.sonKf);"),
 ("dd = keskinHasar(gun, dd, 999); hitU.sonKf = head;","dd = keskinHasar(gun, dd, 999, head); hitU.sonKf = head;"),
])
yama('isabet.js',[
 ("AWM tek mermi, KSR-29 can doluyken asla tek değil, her zaman iki mermi","AWM tek mermi; Kar98 ve M24 kafadan tek, gövdeye her zaman iki mermi"),
 ("export const keskinHasar = (g, n, hp) => g === 'AWM' ? Math.max(n, hp) : g === 'KSR29' ? Math.max(50, Math.min(99, n)) : n;","export const keskinHasar = (g, n, hp, kafa) => g === 'AWM' || (kafa && KESKIN.includes(g)) ? Math.max(n, hp) : KESKIN.includes(g) ? Math.max(50, Math.min(99, n)) : n;"),
 ("g === 'AWM' || g === 'KSR29' ? 999 : n * .6;","g === 'AWM' || KESKIN.includes(g) ? 999 : n * .6;"),
]); basa('isabet.js',"import { KESKIN } from './silahlar.js';")
yama('ganimet.js',[
 ("'m_M416', 'm_M416', 'm_AKM', 'm_AKM', 'm_KSR29', 'm_VZ61', 'm_R870', 'm_M1911', 'nade', 'sis', 'armor', 'helmet2', 'helmet3', 'x2', 'x3',","'m_M416', 'm_M416', 'm_AKM', 'm_AKM', 'm_Uzi', 'm_UMP', 'm_R870', 'nade', 'sis', 'armor', 'helmet2', 'helmet3', 'x3',"),
 ("{ M416: 60, AKM: 60, KSR29: 15, VZ61: 40, R870: 14, M1911: 30 }","{ M416: 60, AKM: 60, AWM: 15, Uzi: 60, UMP: 50, R870: 14, M1911: 30 }"),
 ("const SILAHLAR = ['M416', 'M416', 'M416', 'AKM', 'AKM', 'AKM', 'M16', 'M16', 'VZ61', 'VZ61', 'R870', 'R870', 'KSR29', 'M60', 'M1911', 'M1911'];",
  "const SILAHLAR = ['M416', 'M416', 'M416', 'M416', 'AKM', 'AKM', 'AKM', 'AKM', 'M16', 'M16', 'M16', 'Uzi', 'Uzi', 'Uzi', 'UMP', 'UMP', 'UMP', 'R870', 'R870', 'Kar98', 'Kar98', 'M24', 'M249', 'AUG', 'Groza', 'M1911', 'M1911']; // Groza, AUG, M24 ve M249 seyrek; AWM yalnız yardım sandığında"),
 ("b < .38 ? 'holo' : b < .56 ? 'yan' : b < .78 ? 'x2' : 'x3'","b < .38 ? 'holo' : b < .56 ? 'yan' : b < .86 ? 'x3' : 'x4'"),
 ("L.filter(l => l.kind === 'w_KSR29')","L.filter(l => l.kind === 'w_Kar98' || l.kind === 'w_M24')"),
 ("export const botDurbun = no => { const r = tohumla(no * 7919 + 13)(); return r < .62 ? null : r < .78 ? 'holo' : r < .87 ? 'x2' : r < .94 ? 'x3' : 'x4'; };",
  "export const DURBUNSUZ = ['Uzi', 'R870', 'M1911']; // yalnız küçük nişangâh takılır (durbuncanta.js ile aynı)\nexport const botDurbun = (no, silah) => { const r = tohumla(no * 7919 + 13)(); return r < .62 ? null : r < .78 || DURBUNSUZ.includes(silah) ? 'holo' : r < .93 ? 'x3' : 'x4'; };"),
 ("const MERMI_TUR = { M16: 'M416', M60: 'AKM', AUG: 'M416', Groza: 'AKM', AWM: 'KSR29' },","const MERMI_TUR = { M16: 'M416', AUG: 'M416', M249: 'M416', Groza: 'AKM', Kar98: 'AKM', M24: 'AKM', M1911: 'UMP' },"),
 ("EKLER = [...Object.keys(EK_YUVA), 'x2', 'x3', 'x4', 'x4', 'x6', 'x8'];","EKLER = [...Object.keys(EK_YUVA), 'x3', 'x3', 'x4', 'x4', 'x6', 'x8'];"),
 ("const MERMI = { R870: [8, 22], KSR29: [10, 24], M60: [50, 110], M1911: [14, 35] };","const MERMI = { R870: [8, 22], Kar98: [10, 30], M24: [10, 30], AWM: [5, 15], M249: [50, 110], M1911: [14, 35] };"),
 ("[['x2', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]","[['x3', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]"),
])
yama('sandik.js',[
 ("const MERMI = { R870: [8, 22], KSR29: [10, 24], M60: [50, 110], M1911: [14, 35] };","const MERMI = { R870: [8, 22], Kar98: [10, 30], M24: [10, 30], AWM: [5, 15], M249: [50, 110], M1911: [14, 35] };"),
 ("[['x2', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]","[['x3', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]"),
])
yama('giris.js',[("['M416', 'AKM', 'M16', 'KSR29', 'R870', 'M60', 'VZ61'].forEach((s, i) => { const x = -9 + i * 3,","['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'R870', 'Kar98', 'M24'].forEach((s, i) => { const x = -13 + i * 2.6,")])
yama('otoal.js',[("YEDEK = { KSR29: 30, R870: 30, M1911: 60 }; // öbür silahlarda yedek 130","YEDEK = { AWM: 30, R870: 30 }; // öbür kalibrelerde yedek 130")])
yama('arenaui.js',[
 ("const MAL = { VZ61: [0, 'Hafif makineli', 'VZ-61'], R870:","const MAL = { Uzi: [0, 'Hafif makineli'], UMP: [0, 'Hafif makineli', 'UMP45'], R870:"),
 ("M60: [2, 'Makineli'], KSR29: [2, 'Keskin nişancı'] };","M249: [2, 'Makineli'], Kar98: [2, 'Keskin nişancı', 'Kar98k'], M24: [2, 'Keskin nişancı'] };"),
 ("TOP = { M1911: 35, VZ61: 120, R870: 32,","TOP = { M1911: 35, Uzi: 125, UMP: 120, R870: 32,"),
 ("M60: 200, KSR29: 25, AWM: 10 };","M249: 200, Kar98: 30, M24: 30, AWM: 10 };"),
])
yama('ambarplan.js',[
 ("const MASA_S = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'VZ61', 'R870', 'M60', 'KSR29'], MASA_E = ['armor3', 'helmet3', 'm_M416', 'm_AKM', 'm_KSR29', 'm_VZ61', 'm_R870', 'nade', 'sis', 'holo', 'x2', 'x3', 'x4', 'x6', 'x8'];",
  "const MASA_S = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'R870', 'Kar98', 'M24'], MASA_E = ['armor3', 'helmet3', 'm_M416', 'm_AKM', 'm_Uzi', 'm_UMP', 'm_R870', 'nade', 'sis', 'holo', 'x3', 'x4', 'x6', 'x8'];"),
 ("2.5 + (i - 5) * 1.75","2.25 + (i - 5) * 1.17"),
])
yama('bellek.js',[("|M16|VZ61|R870|M60|KSR29|AUG|Groza|AWM|","|M16|R870|AUG|Groza|AWM|M249|Uzi|UMP|Kar98|M24|")])
yama('sesler.js',[
 ("'ates_keskin', 'ates_keskin_2', 'ates_pompali'","'ates_kar98', 'ates_kar98_2', 'ates_m24', 'ates_m24_2', 'ates_pompali'"),
 ("'ates_makineli', 'ates_makineli_2', 'ates_makineli_3', 'ates_vz61', 'ates_vz61_2', 'ates_vz61_3',","'ates_m249', 'ates_m249_2', 'ates_m249_3', 'ates_uzi', 'ates_uzi_2', 'ates_uzi_3', 'ates_ump', 'ates_ump_2', 'ates_ump_3',"),
 ("'ates_awm_2', 'bos_tetik',","'ates_awm_2', 'kafa_tik', 'bos_tetik',"),
])
yama('canta.js',[
 ("VZ61: ['namlu', 'sarjor'], KSR29: ['namlu', 'sarjor'], AUG:","Uzi: ['namlu', 'sarjor'], UMP: ['namlu', 'kabza', 'sarjor'], Kar98: ['namlu'], M24: ['namlu'], AUG:"),
 ("R870: [], M60: [] };","R870: [], M249: [] };"),
 ("M60: '7.62 mm', KSR29: '.300 Magnum', AUG: '5.56 mm',","M249: '5.56 mm', Kar98: '7.62 mm', M24: '7.62 mm', AUG: '5.56 mm',"),
 ("VZ61: '7.65 mm', R870: '12 kalibre', M1911: '.45 ACP' };","Uzi: '9 mm', UMP: '.45 ACP', R870: '12 kalibre', M1911: '.45 ACP' };"),
 (".300 kırmızı, 7.65 sarı,",".300 kırmızı, 9 mm sarı,"),
 ("'7.65 mm': ['#f3c431'],","'9 mm': ['#f3c431'],"),
 ("'7.65 mm': '765',","'9 mm': '9',"),
 ("export function mermiKur(v) {","export function mermiKur(v) { v = yeniKayit(v);"),
 ("const MERMI_AG = { R870: 0.5, KSR29: 0.5, AWM: 0.5, M60: 0.3 };","const MERMI_AG = { R870: .5, AWM: .5 };"),
 ("x2: ['2x dürbün', 5, 'ek_x2', ''], ",""),
]); basa('canta.js',"import { yeniKayit } from './silahlar.js';")
yama('esya3d.js',[
 ("'7.65 mm': { t: 9, o: 8.5, b: 8.5, L: 17.3, om: 17, c: 7.9, T: 25, kut: 1 }","'9 mm': { t: 9.96, o: 9.93, b: 9.65, L: 19.15, om: 18.8, c: 9.01, T: 29.7, kut: 1 }"),
 ("7.65 sarı, .45 mavi","9 mm sarı, .45 mavi"),("'7.65 mm': ['#d6a21d', '#9c7110']","'9 mm': ['#d6a21d', '#9c7110']"),("'7.65 mm': ['7.65', 'mm']","'9 mm': ['9', 'mm']"),
])

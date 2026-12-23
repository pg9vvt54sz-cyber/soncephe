// Sayfanın uygulamayla konuşabildiği tek yer. Node, dosya sistemi ve genel IPC sayfaya açılmaz; ana süreç her isteğin kökenini de denetler.
const { contextBridge: B, ipcRenderer: I } = require('electron');
if (location.protocol === 'soncephe:' && location.hostname === 'oyun') B.exposeInMainWorld('SC_KABUK', {
  tur: 'windows', surum: (process.argv.find(a => a.startsWith('--sc-surum=')) || '').slice(11),
  acilis: (tam, ilerle, onay, atla) => { const f = (_, o) => ilerle({ inen: +o.inen, toplam: +o.toplam, asama: String(o.asama || '') }), s = async (_, o) => { let v = true; try { v = !onay || await onay({ yeni: String(o.yeni), eski: String(o.eski), boy: +o.boy, kalan: +o.kalan }); } catch {} I.invoke('onay', !!v); };
    I.on('ilerle', f); I.on('onay', s); return I.invoke('acilis', !!tam, !!atla).finally(() => { I.removeListener('ilerle', f); I.removeListener('onay', s); }); },
  bildir: ne => I.invoke('bildir', String(ne)), yenidenAc: onar => I.invoke('yeniden', !!onar),
  kasa: { al: () => I.invoke('kasa', 'al'), koy: v => I.invoke('kasa', 'koy', String(v)), sil: () => I.invoke('kasa', 'sil') },
  pencere: { durum: () => I.invoke('pencere'), ayarla: o => I.invoke('pencere', { tam: o.tam, kenarsiz: o.kenarsiz, vsync: o.vsync, coz: o.coz, w: o.w, h: o.h }), yenidenBaslat: () => I.invoke('baslat'), macta: v => I.invoke('macta', !!v), cik: () => I.invoke('cik') } });

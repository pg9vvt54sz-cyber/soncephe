// Sayfanın uygulamayla konuşabildiği tek yer. Node, dosya sistemi ve genel IPC sayfaya açılmaz; ana süreç her isteğin kökenini de denetler.
const { contextBridge: B, ipcRenderer: I } = require('electron');
if (location.protocol === 'soncephe:' && location.hostname === 'oyun') B.exposeInMainWorld('SC_KABUK', {
  tur: 'windows', surum: (process.argv.find(a => a.startsWith('--sc-surum=')) || '').slice(11),
  acilis: (tam, ilerle) => { const f = (_, o) => ilerle({ inen: +o.inen, toplam: +o.toplam }); I.on('ilerle', f); return I.invoke('acilis', !!tam).finally(() => I.removeListener('ilerle', f)); },
  bildir: ne => I.invoke('bildir', String(ne)), yenidenAc: onar => I.invoke('yeniden', !!onar),
  kasa: { al: () => I.invoke('kasa', 'al'), koy: v => I.invoke('kasa', 'koy', String(v)), sil: () => I.invoke('kasa', 'sil') },
  pencere: { durum: () => I.invoke('pencere'), ayarla: o => I.invoke('pencere', { tam: o.tam, coz: o.coz, w: o.w, h: o.h }), macta: v => I.invoke('macta', !!v), cik: () => I.invoke('cik') } });

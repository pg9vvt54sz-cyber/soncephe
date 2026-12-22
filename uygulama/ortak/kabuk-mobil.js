// Android / iPhone kabuğu: oyun sayfasının uygulamayla konuştuğu küçük arayüz (hazirla.sh bunu config.js'nin sonuna ekler).
(function () {
  if (!window.Capacitor || window.SC_KABUK) return; var g = null, al = function () { return g || (g = import('/acilis/capacitor.js').then(function (m) { return m.kur(); })); };
  window.SC_KABUK = { tur: 'mobil', surum: window.SC_CONFIG.uygulama || '',
    bildir: function (ne) { if (location.pathname.indexOf('/o/') !== 0) return Promise.resolve(false); return al().then(function (x) { return x.bildir(ne); }).then(function (geri) { if (geri) location.replace('/index.html'); return geri; }).catch(function (e) { console.warn(e); return false; }); },
    yenidenAc: function (onar) { location.replace('/index.html' + (onar ? '?onar=1' : '')); } };
})();

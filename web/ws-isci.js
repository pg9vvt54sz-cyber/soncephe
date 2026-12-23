// SON CEPHE – sunucu bağlantısı ayrı iş parçacığında: oyun bir kareyi çizerken gelen paketler beklemez, MS ölçümüne kare süresi karışmaz.
var ws = null, no = 0, zam = 0, ba = 0;
function yan(m, t) { postMessage(m, t || []); }
function olc() { if (!ws) return; if (ws.readyState === 1) { ws.send('{"t":"ping","c":' + (performance.timeOrigin + performance.now()) + '}'); yan({ k: 'p' }); } }
setInterval(function () { olc(); }, 1000);
function dolu() { zam = 0; if (!ws) return; if (ws.bufferedAmount !== ba) { ba = ws.bufferedAmount; yan({ k: 'b', n: no, v: ba }); } if (ba > 0) zam = setTimeout(dolu, 40); }
onmessage = function (e) {
  var m = e.data;
  if (m.k === 'ac') { no = m.n; ba = 0; var bu; try { bu = ws = new WebSocket(m.u); } catch (x) { return yan({ k: 'k', n: m.n }); } var n = m.n; bu.binaryType = 'arraybuffer';
    bu.onopen = function () { if (bu === ws) yan({ k: 'o', n: n }); };
    bu.onmessage = function (ev) { if (bu !== ws) return; var d = ev.data; if (typeof d === 'string') { if (d.lastIndexOf('{"t":"pong"', 0) === 0) { try { var q = JSON.parse(d), g = performance.timeOrigin + performance.now() - q.c; yan({ k: 'g', n: n, g: g, s: q.s }); } catch (x) {} return; } yan({ k: 'm', n: n, d: d }); } else yan({ k: 'm', n: n, d: d }, [d]); };
    bu.onclose = function () { if (bu === ws) { ws = null; yan({ k: 'k', n: n }); } }; bu.onerror = function () {}; return; }
  if (m.n !== no || !ws) return;
  if (m.k === 'g') { if (ws.readyState === 1) { ws.send(m.d); if (!zam && ws.bufferedAmount) dolu(); } }
  else if (m.k === 'kapat') { var w = ws; ws = null; w.onclose = null; try { w.close(); } catch (x) {} }
  else if (m.k === 'olc') olc();
};

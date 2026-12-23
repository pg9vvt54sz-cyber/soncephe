const T = require('../../v31/t/lobi_ortak.cjs'); const S = T.S; module.exports = { ...T, S, G: S + 'v34/g/', WEB: S + 'v26/w_v34i',
  sunucu: (port, ad, env = {}) => T.sunucu(port, S + 'v34/log/veri_' + ad, { WEB_DIR: S + 'v26/w_v34i', ...env }),
  cek: async (p, f, ms = 700) => { await p.evaluate(() => window.__ciz?.(4)); await p.waitForTimeout(ms); await p.screenshot({ path: S + 'v34/g/' + f + '.jpg', type: 'jpeg', quality: 80 }); } };

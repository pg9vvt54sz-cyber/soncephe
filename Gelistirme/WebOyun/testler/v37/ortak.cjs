const T = require('../../v31/t/lobi_ortak.cjs'); const S = T.S, WD = process.env.WD || S + 'v26/w_v36a'; module.exports = { ...T, S, G: S + 'v37/g/', WEB: WD,
  sunucu: (port, ad, env = {}) => T.sunucu(port, S + 'v37/log/veri_' + ad, { WEB_DIR: WD, ...env }),
  cek: async (p, f, ms = 700) => { await p.evaluate(() => window.__ciz?.(4)); await p.waitForTimeout(ms); await p.screenshot({ path: S + 'v37/g/' + f + '.jpg', type: 'jpeg', quality: 85 }); } };

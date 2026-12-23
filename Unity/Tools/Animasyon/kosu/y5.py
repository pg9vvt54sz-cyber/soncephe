import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'game.js') as g:
    g.r("  p.hiz = (p.hiz || 0) + (hedefHiz - (p.hiz || 0)) *","  const hiz0 = p.hiz || 0; p.hiz = hiz0 + (hedefHiz - (p.hiz || 0)) *")
    g.x("const l = Math.hypot(mx, my); if (istek) {","mx = p.yon.x; my = p.yon.y; }","""const l = Math.hypot(mx, my); if (istek) { // yön açıyla döner; tam tersine basınca önce frenler, sonra döner (eskiden ileri koşarken geriye basınca yön hiç değişmiyordu)
      const h = Math.atan2(mx, my), y0 = Math.atan2(p.yon.x, p.yon.y), da = Math.atan2(Math.sin(h - y0), Math.cos(h - y0)); if (Math.abs(da) > 2.2 && hiz0 > 1.2) p.hiz = hiz0 * Math.exp(-dt * 20); else { const y = hiz0 < 0.6 || Math.abs(da) > 2.2 || !(p.yon.x || p.yon.y) ? h : y0 + da * (1 - Math.exp(-dt * 16)); p.yon.x = Math.sin(y); p.yon.y = Math.cos(y); } } """)

p='site/game.js'; s=open(p).read()
def R(a,b,n=1):
    global s
    c=s.count(a); assert c==n,(c,a[:90]); s=s.replace(a,b)
net=open('parts/net.js').read()
R("function clearLobby() {", net.lstrip('\n')+"\nfunction clearLobby() {")
# panel: tür etiketi sıfırla
R("function panel(html, cls = '') { $('pbox').className = 'box ' + cls;","function panel(html, cls = '') { $('pbox').dataset.k = ''; $('pbox').className = 'box ' + cls;")
# arkadaş butonları
a=s.index("$('addFr').onclick = () => panel("); b=s.index("\n",a)
s=s[:a]+"$('addFr').onclick = openFriends;"+s[b:]
R("for (const b of document.querySelectorAll('.fslot')) b.onclick = () => $('addFr').click();","for (const b of document.querySelectorAll('.fslot')) b.onclick = openFriends;")
# başlat: takım lideri
R("$('startBtn').onclick = () => { initAudio(); startMatch()",
  "$('startBtn').onclick = (auto) => { initAudio(); if (state !== 'lobby') return;\n  if (NET.sq && auto !== true) { if (!isLeader()) { toast('Maçı takım lideri başlatır. Hazırsın.'); return; } const yaw = rand(0, 6.28), x = rand(-150, 150), z = rand(-150, 150); NET.spawn = { x, z, y: yaw }; sqPres({ go: { t: Date.now(), x, z, y: yaw } }); }\n  startMatch()")
# doğuş noktası takımda ortak
R("  const sx = rand(-150, 150), sz = rand(-150, 150); player.pos.set(sx, location.hash === '#test' ? 0.5 : 190, sz); player.yaw = rand(0, 6.28);",
  "  const sp = NET.spawn, si = NET.sq ? sqMembers().map(m => m.gid).sort().indexOf(NET.gid) : 0; NET.spawn = null;\n  const sx = sp ? sp.x + si * 3 : rand(-150, 150), sz = sp ? sp.z + si * 2 : rand(-150, 150); player.pos.set(sx, location.hash === '#test' ? 0.5 : 190, sz); player.yaw = sp ? sp.y : rand(0, 6.28);")
R("  $('tName').textContent = prof.name;\n","  $('tName').textContent = prof.name; clearMates(); NET.shots = 0; pubNow();\n")
# maç döngüsü
R("  updateZombies(dt);\n  updateDog(dt);","  updateZombies(dt);\n  updateDog(dt); netTick(dt);")
R("      dir = aimAssist(origin, dir); shoot(p, origin, dir, p.gun, sm, mz);","      dir = aimAssist(origin, dir); shoot(p, origin, dir, p.gun, sm, mz); NET.shots++;")
# lobiye dönüş
R("  state = 'lobby'; specOn = false; canvas.onclick = null;","  state = 'lobby'; specOn = false; canvas.onclick = null; clearMates(); NET.sqRoom?.presence({ g: null, go: null }).catch(() => {}); setTimeout(pubNow, 50);")
# mini harita: takım arkadaşları
R("  if (dog) { g.fillStyle = '#e8b23a';","  for (const o of NET.mates.values()) { const mp = o.rig.root.position; g.fillStyle = '#3aa8ff'; g.strokeStyle = '#fff'; g.lineWidth = 1.5; g.beginPath(); g.arc(tx(mp.x), tz(mp.z), 4.5, 0, 7); g.fill(); g.stroke(); }\n  if (dog) { g.fillStyle = '#e8b23a';")
# lobi: arkadaşlar + karaktere dokununca hareket
R("  setLobbyChar();\n  hemi.intensity = 1.25;","  setLobbyChar(); lobbyMates();\n  hemi.intensity = 1.25;")
R("  l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); l.dog.mixer.update(dt);",
  "  l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) o.rig.mixer.update(dt);\n  if (l.emoteT > 0) { l.emoteT -= dt; if (l.emoteT <= 0) l.rig.play('Rifle_Hold', 0.4); l.smokeT -= dt; if (l.smokeT <= 0) { l.smokeT = 0.45; } updateFx(dt); return; }")
R("  const down = (x) => { lobby.drag = x; lobby.idle = 0; }, move = (x) => { if (lobby?.drag != null) { lobby.rot += (x - lobby.drag) * 0.012; lobby.drag = x; } }, up = () => { if (lobby) lobby.drag = null; };",
  "  const down = (x) => { lobby.drag = x; lobby.dragSum = 0; lobby.idle = 0; }, move = (x) => { if (lobby?.drag != null) { lobby.rot += (x - lobby.drag) * 0.012; lobby.dragSum += Math.abs(x - lobby.drag); lobby.drag = x; } }, up = () => { if (lobby && lobby.drag != null && lobby.dragSum < 6 && !(lobby.emoteT > 0)) { const e = ['Reload_Rifle', 'Idle', 'Fire_Rifle'][Math.random() * 3 | 0]; lobby.rig.play(e, 0.25, 1, e !== 'Idle'); lobby.emoteT = e === 'Fire_Rifle' ? 1.2 : 2.6; } if (lobby) lobby.drag = null; };")
# mod kartı
a=s.index("$('modeCard').onclick = () => panel("); b=s.index("\n",a)
s=s[:a]+"""$('modeCard').onclick = () => panel(`<h2>OYUN MODU <button class="x">KAPAT</button></h2><div class="grid"><div class="tile ${NET.sq ? '' : 'sel'}"><b>Tek kişilik</b>Teröristlere ve gece zombilerine karşı</div><div class="tile ${NET.sq ? 'sel' : ''}"><b>Takım (en fazla 4)</b>ARKADAŞLAR'dan arkadaşını davet et; lider başlatınca birlikte aynı noktaya inersiniz</div></div><p><small>Takım kurmak için sol alttaki ARKADAŞLAR bölümünü kullan.</small></p><div class="row"><button class="gold" id="goFr">ARKADAŞLAR</button></div>`) || ($('goFr').onclick = openFriends);"""+s[b:]
# ayar: nişan yardımı
R("${TGL('autoPick', 'Otomatik eşya toplama')}","${TGL('aimAssist', 'Nişan yardımı', 'Nişangâha çok yakın düşmana mermiyi hafifçe yönlendirir')}${TGL('autoPick', 'Otomatik eşya toplama')}")
R("hideHelmet: false, autoPick: true,","hideHelmet: false, aimAssist: true, autoPick: true,")
# başlangıç: çevrim içi bağlan
R("  resize(); bindTouch(); refreshProfile(); applySettings();","  resize(); bindTouch(); refreshProfile(); applySettings(); netInit().catch(() => { NET.st = 'yok'; netUi(); });")
open(p,'w').write(s); print('ok')

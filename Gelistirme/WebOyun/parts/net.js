
// ------------------------------------------------------------------ çevrim içi: arkadaşlar ve takım
// Gerçek bağlantı: Claude artifact altyapısı. room = oyunu şu an açık olan oyuncular (anlık), db = kalıcı oyuncu kayıtları.
// Sahte oyuncu yok: listede yalnızca bu oyunu gerçekten açmış kişiler görünür.
const GID_RE = /^\d{9}$/, SQ_RE = /^[a-z0-9]{8}$/;
function gidOf(uid) { let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
const FR = Object.assign({ list: {}, out: {}, red: {} }, store.get('arkadas', {})); // gid -> { n: ad }
const saveFr = () => store.set('arkadas', FR);
const NET = { st: 'bekle', conn: false, uid: null, gid: null, room: null, db: null, pres: new Map(), docs: new Map(), sq: null, sqRoom: null, sqPeers: [], inv: new Set(), ignInv: new Set(), dbOk: true, dbBusy: false, lastDb: '', mates: new Map(), seenGo: 0, spawn: null, goSent: null, shots: 0, tickT: 0, toastFor: '' };
const cleanName = v => String(v ?? '').replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, '').trim().slice(0, 16) || 'Oyuncu';
const gids = (a, n) => Array.isArray(a) ? a.filter(x => typeof x === 'string' && GID_RE.test(x)).slice(0, n) : [];
function cleanPub(o, uid) { // başkasından gelen veri: doğrula, sadeleştir (güvenilmez)
  if (!o || typeof o !== 'object' || !GID_RE.test(o.gid || '')) return null; if (uid && gidOf(uid) !== o.gid) return null; // ID kimliğe bağlı: taklit edilemez
  return { gid: o.gid, n: cleanName(o.n), lv: clamp(Math.floor(+o.lv) || 1, 1, 999), fr: gids(o.fr, 60), rd: gids(o.rd, 60), inv: gids(o.inv, 8), sq: SQ_RE.test(o.sq || '') ? o.sq : null, st: o.st === 'mac' ? 'mac' : 'lobi', ok: !!uid }; }
function known(g) { return NET.pres.get(g) || NET.docs.get(g) || null; }
function allKnown() { const m = new Map(NET.docs); for (const [g, v] of NET.pres) m.set(g, v); return [...m.values()]; }
function myPub() { return { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, fr: Object.keys(FR.list).concat(Object.keys(FR.out)).slice(0, 60), rd: Object.keys(FR.red).slice(-60), inv: [...NET.inv].slice(0, 8), sq: NET.sq?.code || null, st: state === 'game' ? 'mac' : 'lobi' }; }
async function pubNow() {
  if (NET.st !== 'bagli') return; const p = myPub(); NET.room.presence({ sc: p }).catch(() => {});
  if (!NET.db || !NET.dbOk || NET.dbBusy) return; const { st, ...keep } = p; const k = JSON.stringify(keep); if (k === NET.lastDb) return;
  NET.dbBusy = true; NET.lastDb = k;
  try { await NET.db.doc('oyuncular/' + NET.uid).set({ ...keep, t: Date.now() }); } catch (e) { if (e?.code === 'invalid_argument' || e?.code === 'not_granted' || e?.code === 'revoked') NET.dbOk = false; }
  NET.dbBusy = false; const { st: _s, ...k2 } = myPub(); if (JSON.stringify(k2) !== NET.lastDb) pubNow(); }
async function netInit() {
  if (!window.claude?.use) { NET.st = 'yok'; netUi(); return; }
  NET.st = 'baglaniyor'; netUi();
  const tm = setTimeout(() => { if (NET.st === 'baglaniyor') { NET.st = 'yavas'; netUi(); } }, 12000);
  const [user, room, db] = await Promise.all(['user', 'room', 'db'].map(n => window.claude.use(n).catch(() => null)));
  clearTimeout(tm); NET.room = room; NET.db = db;
  const uid = user ? await user.id().catch(() => null) : null;
  if (!uid || !room) { NET.st = 'yok'; netUi(); return; }
  NET.uid = uid; NET.gid = gidOf(uid); prof.id = NET.gid; saveProf(); refreshProfile(); NET.st = 'bagli';
  room.onConnection(c => { NET.conn = c; netUi(); });
  room.onPeers(ch => readPeers(ch.peers), () => { NET.st = 'yok'; NET.pres.clear(); netUi(); });
  if (db) { let first = true; const lt = setTimeout(() => { if (first) netUi(); }, 10000);
    try { db.collection('oyuncular').limit(500).onSnapshot(s => { first = false; clearTimeout(lt); NET.docs.clear(); for (const d of s.docs) { const v = cleanPub(d.data(), d.id); if (v && v.gid !== NET.gid) NET.docs.set(v.gid, v); } netChanged(); }, () => { clearTimeout(lt); }); } catch {} }
  pubNow(); netUi();
}
function readPeers(peers) { NET.pres = new Map(); NET.online = 0;
  for (const p of peers) { if (p.kind !== 'viewer') continue; NET.online++; if (p.isMe) continue; const v = cleanPub(p.presence?.sc, p.by); if (v && v.gid !== NET.gid) NET.pres.set(v.gid, { ...v, online: true }); }
  netChanged(); }
function netChanged() {
  let dirty = false; const me = NET.gid;
  for (const v of allKnown()) { const g = v.gid;
    if (FR.out[g] && v.fr.includes(me)) { FR.list[g] = { n: v.n }; delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini kabul etti`); }
    else if (FR.out[g] && v.rd.includes(me)) { delete FR.out[g]; dirty = true; toast(`${v.n} arkadaşlık isteğini reddetti`); }
    if (FR.list[g] && FR.list[g].n !== v.n) { FR.list[g].n = v.n; dirty = true; } }
  if (dirty) { saveFr(); pubNow(); }
  checkInvite(); netUi(); }
function incoming() { const me = NET.gid; return allKnown().filter(v => v.fr.includes(me) && !FR.list[v.gid] && !FR.red[v.gid] && !FR.out[v.gid]); }
function sendReq(g) { const v = known(g); if (!v || g === NET.gid) return; if (v.fr.includes(NET.gid)) { FR.list[g] = { n: v.n }; toast(`${v.n} artık arkadaşın`); } else { FR.out[g] = { n: v.n }; toast(`İstek gönderildi: ${v.n}`); } delete FR.red[g]; saveFr(); pubNow(); netUi(); }
function acceptReq(g) { const v = known(g); FR.list[g] = { n: v ? v.n : 'Oyuncu' }; delete FR.red[g]; saveFr(); pubNow(); toast(`${FR.list[g].n} arkadaş listene eklendi`); netUi(); }
function rejectReq(g) { FR.red[g] = { n: known(g)?.n || '' }; saveFr(); pubNow(); netUi(); }
function removeFr(g) { delete FR.list[g]; delete FR.out[g]; NET.inv.delete(g); saveFr(); pubNow(); netUi(); }
// takım (kombi): davet, katılma, ortak maç başlatma
function makeCode() { const a = 'abcdefghijkmnpqrstuvwxyz23456789', r = crypto.getRandomValues(new Uint8Array(8)); let s = ''; for (const x of r) s += a[x % a.length]; return s; }
async function inviteFr(g) { if (NET.st !== 'bagli') return; const v = NET.pres.get(g); if (!v) { toast('Arkadaşın şu an çevrim içi değil'); return; }
  if (!NET.sq) await joinSquad(makeCode(), NET.gid); if (sqMembers().length >= 4) { toast('Takım dolu (4 kişi)'); return; }
  NET.inv.add(g); pubNow(); toast(`Davet gönderildi: ${v.n}`); netUi(); }
function checkInvite() { const me = NET.gid; let inv = null;
  for (const v of NET.pres.values()) if (FR.list[v.gid] && v.inv.includes(me) && v.sq && v.sq !== NET.sq?.code && !NET.ignInv.has(v.gid + ':' + v.sq)) { inv = v; break; }
  const t = $('invToast'), key = inv ? inv.gid + ':' + inv.sq : '';
  if (key === NET.toastFor) return; NET.toastFor = key;
  if (!inv) { t.classList.remove('on'); return; }
  t.querySelector('b').textContent = inv.n; t.classList.add('on'); play('esya_al', null, 0.6);
  $('invYes').onclick = () => { t.classList.remove('on'); NET.toastFor = ''; joinSquad(inv.sq, inv.gid); };
  $('invNo').onclick = () => { NET.ignInv.add(key); t.classList.remove('on'); NET.toastFor = ''; }; }
async function joinSquad(code, leader) {
  if (NET.sq?.code === code) return; await leaveSquad(true);
  NET.sq = { code, leader }; NET.seenGo = Date.now();
  try { const r = await NET.room.join('takim-' + code); if (NET.sq?.code !== code) { r.leave(); return; } NET.sqRoom = r;
    r.onPeers(ch => sqRead(ch.peers), () => { leaveSquad(); toast('Takım bağlantısı koptu'); }); sqPres(); if (leader !== NET.gid) toast('Takıma katıldın'); }
  catch (e) { NET.sq = null; toast('Takıma katılınamadı'); }
  pubNow(); netUi(); lobbyMates(); }
async function leaveSquad(silent) { const r = NET.sqRoom; NET.sqRoom = null; NET.sq = null; NET.inv.clear(); NET.sqPeers = []; clearMates(); if (r) { try { await r.leave(); } catch {} }
  if (!silent) { pubNow(); netUi(); lobbyMates(); } }
function sqPres(extra = {}) { if (!NET.sqRoom) return; NET.sqRoom.presence({ u: { gid: NET.gid, n: cleanName(prof.name), lv: prof.level, ch: prof.char === 'Askim' ? 'Askim' : 'Erkek', w: prof.weapon === 'AKM' ? 'AKM' : 'M416' }, ...extra }).catch(() => {}); }
function sqRead(peers) { const out = [];
  for (const p of peers) { if (p.kind !== 'viewer' || p.isMe) continue; const u = p.presence?.u; if (!u || !GID_RE.test(u.gid || '') || (p.by && gidOf(p.by) !== u.gid) || u.gid === NET.gid) continue;
    const go = p.presence.go, g = p.presence.g;
    out.push({ peer: p.peer, gid: u.gid, n: cleanName(u.n), lv: clamp(Math.floor(+u.lv) || 1, 1, 999), ch: u.ch === 'Askim' ? 'Askim' : 'Erkek', w: u.w === 'AKM' ? 'AKM' : 'M416',
      go: go && Number.isFinite(go.t) && Number.isFinite(go.x) && Number.isFinite(go.z) && Number.isFinite(go.y) ? { t: go.t, x: clamp(go.x, -HALF, HALF), z: clamp(go.z, -HALF, HALF), y: go.y } : null,
      g: g && [g.x, g.y, g.z, g.r, g.p, g.h, g.s].every(Number.isFinite) ? g : null }); }
  NET.sqPeers = out.slice(0, 3);
  // lider ayrıldıysa liderlik en küçük ID'ye geçer
  if (NET.sq && NET.sq.leader !== NET.gid && !out.some(m => m.gid === NET.sq.leader)) NET.sq.leader = [NET.gid, ...out.map(m => m.gid)].sort()[0];
  const L = out.find(m => m.gid === NET.sq?.leader);
  if (L?.go && L.go.t > NET.seenGo && state === 'lobby' && Date.now() - L.go.t < 30000) { NET.seenGo = L.go.t; NET.spawn = L.go; toast('Lider maçı başlattı'); $('startBtn').onclick(true); }
  netUi(); lobbyMates(); }
function sqMembers() { return NET.sq ? [{ gid: NET.gid, n: cleanName(prof.name), lv: prof.level, me: true }, ...NET.sqPeers] : []; }
const isLeader = () => !NET.sq || NET.sq.leader === NET.gid;
// maç içi: konum yayını ve takım arkadaşlarının çizimi
const MATE_ANIM = new Set(['Rifle_Hold', 'Fire_Rifle', 'Run_F', 'Walk_F', 'Rifle_Sprint', 'Crouch_Idle', 'Crouch_Walk_F', 'Prone_Idle', 'Prone_Crawl_F', 'Reload_Rifle', 'Freefall', 'Parachute', 'Jump_Air', 'Death_Forward', 'Knife_Attack', 'Grenade_Throw', 'Vehicle_Driver', 'Idle']);
const ANIM_ID = [...MATE_ANIM];
function netTick(dt) { if (!NET.sqRoom || !player) return; NET.tickT -= dt;
  if (NET.tickT <= 0) { NET.tickT = 0.1; const p = player, r2 = v => Math.round(v * 100) / 100;
    NET.sqRoom.presence({ g: { x: r2(p.pos.x), y: r2(p.pos.y), z: r2(p.pos.z), r: r2(p.yaw), p: r2(p.pitch), h: Math.round(p.hp), s: NET.shots, a: Math.max(0, ANIM_ID.indexOf(p.rig.curName)), k: p.kills, gn: p.gun === 'AKM' ? 1 : 0, al: p.alive ? 1 : 0 } }).catch(() => {}); }
  const seen = new Set();
  for (const m of NET.sqPeers) { if (!m.g) continue; seen.add(m.peer); let o = NET.mates.get(m.peer);
    if (!o) { const rig = new Rig(m.ch, CLIPS); rig.attachWeapon(m.w); scene.add(rig.root); rig.root.position.set(m.g.x, m.g.y, m.g.z); o = { rig, s: m.g.s, tag: nameTag(m.n), dead: false }; rig.root.add(o.tag); NET.mates.set(m.peer, o); }
    o.m = m; const rp = o.rig.root.position; rp.lerp(new V3(m.g.x, m.g.y, m.g.z), Math.min(1, dt * 10)); o.rig.root.rotation.y = m.g.r + Math.PI;
    const an = ANIM_ID[clamp(m.g.a | 0, 0, ANIM_ID.length - 1)];
    if (!m.g.al) { if (!o.dead) { o.dead = true; o.rig.play('Death_Forward', 0.15, 1, true); feed(`${m.n} etkisiz hale getirildi`); } }
    else { o.dead = false; o.rig.play(an, 0.2); }
    if (m.g.s !== o.s) { o.s = m.g.s; const mz = o.rig.muzzleWorld(new V3()); muzzle(mz); const d = new V3(Math.sin(m.g.r) * Math.cos(m.g.p), Math.sin(m.g.p), Math.cos(m.g.r) * Math.cos(m.g.p)).normalize(); tracer(mz, mz.clone().addScaledVector(d, 70)); play(m.g.gn ? 'ates_akm' : 'ates_m416', mz, 0.8, rand(0.95, 1.05), 260); }
    o.rig.mixer.update(dt); }
  for (const [k, o] of NET.mates) if (!seen.has(k)) { scene.remove(o.rig.root); NET.mates.delete(k); }
  mateRows(); }
function clearMates() { for (const o of NET.mates.values()) scene.remove(o.rig.root); NET.mates.clear(); mateRows(); }
function nameTag(text) { const c = document.createElement('canvas'); c.width = 256; c.height = 64; const g = c.getContext('2d'); g.font = '700 30px Oswald, sans-serif'; g.textAlign = 'center'; g.lineWidth = 6; g.strokeStyle = 'rgba(0,0,0,.75)'; g.strokeText(text, 128, 42); g.fillStyle = '#8fd0ff'; g.fillText(text, 128, 42);
  const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: new THREE.CanvasTexture(c), depthTest: false, transparent: true })); s.scale.set(1.6, 0.4, 1); s.position.y = 2.25; s.renderOrder = 10; return s; }
function mateRows() { const box = $('mates'); if (!box) return; const list = [...NET.mates.values()].map(o => o.m).filter(Boolean);
  if (box.childElementCount !== list.length) { box.textContent = ''; list.forEach((m, i) => { const r = document.createElement('div'); r.className = 'trow'; r.innerHTML = `<i class="tn">${i + 2}</i><b></b><span></span><div class="thb"><i></i></div>`; box.append(r); }); }
  list.forEach((m, i) => { const r = box.children[i]; r.querySelector('b').textContent = m.n; r.querySelector('span').textContent = m.g.al ? 'Hayatta' : 'Etkisiz'; r.querySelector('.thb i').style.width = clamp(m.g.h, 0, 100) + '%'; }); }
// lobi: takım arkadaşları yuvalarda ve 3B olarak karakterin yanında
const MATE_SPOT = [[-1.2, -0.55, 0.35], [1.75, -0.8, -0.35], [-2.25, -1.05, 0.5]];
function lobbyMates() { slotsUi(); if (!lobby) return; lobby.mates ||= new Map(); const want = new Map(NET.sqPeers.map(m => [m.peer, m]));
  for (const [k, o] of lobby.mates) if (!want.has(k)) { lobby.group.remove(o.root); lobby.mates.delete(k); }
  let i = 0; for (const [k, m] of want) { let o = lobby.mates.get(k); if (!o) { const r = new Rig(m.ch, clipsFrom('Erkek')); r.attachWeapon(m.w); r.attachHelmet(); r.play(i % 2 ? 'Idle' : 'Rifle_Hold'); r.root.add(nameTag(m.n)); lobby.group.add(r.root); o = { root: r.root, rig: r }; lobby.mates.set(k, o); }
    const [x, z, ry] = MATE_SPOT[i++ % 3]; o.root.position.set(x, 0, z); o.root.rotation.y = ry; } }
function slotsUi() { const s = document.querySelectorAll('.fslot'), mem = NET.sqPeers;
  s.forEach((b, i) => { const m = mem[i]; b.classList.toggle('full', !!m); b.querySelector('.fn')?.remove();
    if (m) { const d = document.createElement('div'); d.className = 'fn'; d.innerHTML = '<b></b><small></small>'; d.querySelector('b').textContent = m.n; d.querySelector('small').textContent = (m.gid === NET.sq?.leader ? '★ Lider · ' : '') + 'Sv.' + m.lv; b.append(d); } });
  const n = incoming().length + (NET.toastFor ? 1 : 0); $('frBadge').textContent = n || ''; $('frBadge').style.display = n ? 'grid' : 'none';
  $('onl').textContent = NET.st === 'bagli' ? `ÇEVRİM İÇİ · ${Math.max(1, NET.online || 1)}` : NET.st === 'baglaniyor' || NET.st === 'yavas' ? 'BAĞLANIYOR…' : 'ÇEVRİMDIŞI MOD'; $('onl').classList.toggle('off', NET.st !== 'bagli');
  if (NET.sq) { $('modeName').textContent = `Takım (${sqMembers().length}/4)`; $('startBtn').firstChild.textContent = isLeader() ? 'BAŞLAT ' : 'HAZIR '; } else { $('modeName').textContent = 'Tek kişilik'; $('startBtn').firstChild.textContent = 'BAŞLAT '; } }
let toastT = 0;
function toast(t) { const e = $('toast'); e.textContent = t; e.classList.add('on'); clearTimeout(toastT); toastT = setTimeout(() => e.classList.remove('on'), 2800); }
// ARKADAŞLAR paneli
function frStatus(g) { const v = NET.pres.get(g); return v ? (v.st === 'mac' ? ['Maçta', 'mac'] : ['Lobide', 'on']) : ['Çevrim dışı', 'off']; }
function netUi() { if (state === 'lobby' || state === 'load') slotsUi(); if ($('pbox').dataset.k === 'fr' && $('panel').classList.contains('on')) frLists(); }
function openFriends() {
  panel(`<h2>ARKADAŞLAR <button class="x">KAPAT</button></h2>
  <div class="myid"><div><small>OYUNCU ID'N</small><b id="myGid"></b></div><button id="cpId">KOPYALA</button><span id="netSt"></span></div>
  <div class="srch"><input id="frIn" inputmode="numeric" maxlength="9" placeholder="Arkadaşının 9 haneli oyuncu ID'si" autocomplete="off"><button id="frGo" class="gold">ARA</button></div>
  <div id="frRes"></div><div id="frLists"></div>`, 'wide fr'); $('pbox').dataset.k = 'fr';
  $('frIn').addEventListener('input', e => { e.target.value = e.target.value.replace(/\D/g, '').slice(0, 9); });
  $('frIn').addEventListener('keydown', e => { if (e.key === 'Enter') frSearch(); }); $('frGo').onclick = frSearch;
  $('cpId').onclick = () => { navigator.clipboard?.writeText(prof.id).then(() => toast('ID kopyalandı'), () => toast('Kopyalanamadı: ' + prof.id)); };
  frLists(); }
function frSearch() { const id = $('frIn').value.trim(), out = $('frRes'); out.textContent = '';
  if (!GID_RE.test(id)) { out.innerHTML = '<p class="warn2">9 haneli bir oyuncu ID\'si gir.</p>'; return; }
  if (id === NET.gid || id === prof.id) { out.innerHTML = '<p class="warn2">Bu senin ID\'n.</p>'; return; }
  if (NET.st !== 'bagli') { out.innerHTML = '<p class="warn2">Arama için çevrim içi bağlantı gerekiyor. Bu görünümde bağlantı yok.</p>'; return; }
  const v = known(id); if (!v) { out.innerHTML = '<p class="warn2">Bu ID ile oyuncu bulunamadı. Arkadaşının oyunu açmış olması gerekir.</p>'; return; }
  out.innerHTML = frCard(v, 'srch'); bindFr(out); }
function frCard(v, kind) { const [st, cls] = frStatus(v.gid), g = v.gid; let btn = '';
  if (kind === 'in') btn = `<button class="gold" data-ac="${g}">KABUL ET</button><button data-rj="${g}">REDDET</button>`;
  else if (kind === 'out') btn = `<span class="mut">İstek gönderildi</span><button data-rm="${g}">İPTAL</button>`;
  else if (kind === 'fr') btn = (NET.sqPeers.some(m => m.gid === g) ? '<span class="mut">Takımda</span>' : cls === 'on' ? `<button class="gold" data-iv="${g}">${NET.inv.has(g) ? 'DAVET EDİLDİ' : 'TAKIMA DAVET ET'}</button>` : '') + `<button data-rm="${g}" title="Arkadaşlıktan çıkar">SİL</button>`;
  else btn = FR.list[g] ? '<span class="mut">Arkadaşın</span>' : FR.out[g] ? '<span class="mut">İstek gönderildi</span>' : `<button class="gold" data-rq="${g}">ARKADAŞ EKLE</button>`;
  return `<div class="frc"><div class="av">${esc(v.n.slice(0, 1).toUpperCase())}</div><div class="fi"><b>${esc(v.n)}</b><small>ID ${g} · Sv.${v.lv} · <em class="${cls}">● ${st}</em></small></div><div class="fb">${btn}</div></div>`; }
function bindFr(root) {
  for (const b of root.querySelectorAll('[data-rq]')) b.onclick = () => { sendReq(b.dataset.rq); frSearch(); };
  for (const b of root.querySelectorAll('[data-ac]')) b.onclick = () => acceptReq(b.dataset.ac);
  for (const b of root.querySelectorAll('[data-rj]')) b.onclick = () => rejectReq(b.dataset.rj);
  for (const b of root.querySelectorAll('[data-rm]')) b.onclick = () => removeFr(b.dataset.rm);
  for (const b of root.querySelectorAll('[data-iv]')) b.onclick = () => inviteFr(b.dataset.iv);
  root.querySelector('#sqLeave')?.addEventListener('click', () => leaveSquad()); }
function frLists() { const L = $('frLists'); if (!L) return; $('myGid').textContent = prof.id;
  $('netSt').textContent = NET.st === 'bagli' ? (NET.conn ? '● Bağlı' : '● Yeniden bağlanıyor…') : NET.st === 'baglaniyor' ? 'Bağlanıyor…' : NET.st === 'yavas' ? 'Bağlantı gecikiyor…' : '● Çevrimdışı'; $('netSt').className = NET.st === 'bagli' ? 'ok' : 'no';
  const sec = (t, a) => `<h3>${t}</h3>${a || '<p class="mut">—</p>'}`;
  const inc = incoming(), frs = Object.keys(FR.list).map(g => known(g) || { gid: g, n: cleanName(FR.list[g].n), lv: 1 }).sort((a, b) => (NET.pres.has(b.gid) - NET.pres.has(a.gid))), outs = Object.keys(FR.out).map(g => known(g) || { gid: g, n: cleanName(FR.out[g].n), lv: 1 });
  let h = '';
  if (NET.sq) h += `<h3>TAKIM (${sqMembers().length}/4) <button id="sqLeave">TAKIMDAN AYRIL</button></h3><div class="sqm">${sqMembers().map(m => `<span class="${m.me ? 'me' : ''}">${m.gid === NET.sq.leader ? '★ ' : ''}${esc(m.n)}${m.me ? ' (sen)' : ''}</span>`).join('')}</div><p class="mut">${isLeader() ? 'Lider sensin: BAŞLAT\'a basınca bütün takım aynı noktadan maça girer.' : 'Maçı takım lideri başlatır.'}</p>`;
  if (inc.length) h += sec(`GELEN İSTEKLER (${inc.length})`, inc.map(v => frCard(v, 'in')).join(''));
  h += sec(`ARKADAŞLARIM (${frs.length})`, frs.map(v => frCard(v, 'fr')).join(''));
  if (outs.length) h += sec('GÖNDERİLEN İSTEKLER', outs.map(v => frCard(v, 'out')).join(''));
  h += `<p class="note">${NET.st === 'bagli' ? 'Arkadaşın bu oyunu açtığında ID\'si ile bulunur. Oyunu ona Claude\'daki <b>Paylaş</b> menüsünden göndermen gerekir. İstekler ve davetler ikiniz de oyundayken anında görünür.' : 'Çevrim içi özellikler bu görünümde kullanılamıyor (oturum açık değil veya bağlantı izni yok). Arkadaş ekleme ve takım, oyun Claude içinde açıldığında çalışır.'}${NET.sq ? ' Takımda düşmanlar ve zombiler her cihazda ayrı hesaplanır; takım arkadaşlarının konumu, canı ve atışları canlı paylaşılır.' : ''}</p>`;
  L.innerHTML = h; bindFr(L); }

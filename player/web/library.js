// Library tab of Pixelboss: presets, playlists and timelines, the same as the Library on
// droid.polydisco.com. Everything is kept in the player (library.json), so it works offline; with the
// library password the player shares it with the website. A timeline's song is played by the player
// itself: the page decodes the audio file once and sends it to the player as WAV.
(() => {
'use strict';
const $ = id => document.getElementById(id);
const E = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text != null) e.textContent = text; return e; };
const num = (v, lo, hi, def) => { v = parseFloat(v); return isFinite(v) ? Math.max(lo, Math.min(hi, v)) : def; };
const fmtT = s => { s = Math.max(0, s); return Math.floor(s / 60) + ':' + String(Math.floor(s % 60)).padStart(2, '0'); };
const clone = o => JSON.parse(JSON.stringify(o));
const LIB = { presets: [], playlists: [], shows: [] };
let META = { tracks: [], songs: [], name: '', key: false, write: null, pending: 0 }, rev = -1, loading = false, first = true;
let SHADERS = new Set(), S = null;                            // shader names of this player, last status
let section = 'presets', sel = null, fUser = '', fFam = '';
try { section = localStorage.getItem('droid_lib_section') || 'presets'; } catch (e) {}
let FAV = new Set(); try { FAV = new Set(JSON.parse(localStorage.getItem('droid_lib_fav') || '[]')); } catch (e) {}
const byId = id => LIB.presets.find(p => p.id === id);
const me = () => META.name || '';

function say(msg, err) { const s = $('lbStatus'); s.textContent = msg || ''; s.classList.toggle('err', !!err); }
function armed(btn) {                                          // destructive buttons need a second tap
  if (btn.dataset.armed === '1') { btn.dataset.armed = ''; btn.textContent = btn.dataset.label; return true; }
  btn.dataset.label = btn.textContent; btn.dataset.armed = '1'; btn.textContent = 'Really delete?';
  setTimeout(() => { if (btn.dataset.armed === '1') { btn.dataset.armed = ''; btn.textContent = btn.dataset.label; } }, 3000);
  return false;
}
function download(name, obj) {
  const a = E('a'); a.href = URL.createObjectURL(new Blob([JSON.stringify(obj, null, 2)], { type: 'application/json' }));
  a.download = name; document.body.appendChild(a); a.click(); a.remove(); setTimeout(() => URL.revokeObjectURL(a.href), 5000);
}
const fileSafe = s => String(s).replace(/[^A-Za-z0-9 _-]/g, '').trim().replace(/\s+/g, '_') || 'droid';
async function cmd(c) {                                        // a command to the player; throws with its error
  let j = null;
  try { const r = await fetch('/api', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(c) }); j = await r.json(); }
  catch (e) { throw new Error('the player does not answer'); }
  if (!j || !j.ok) throw new Error(j && j.error ? j.error : 'failed');
  return j;
}

// ---------- the library from the player ----------
async function loadLib() {
  if (loading) return; loading = true;
  try {
    const j = await (await fetch('/api/library', { cache: 'no-store' })).json();
    for (const k in LIB) LIB[k] = Array.isArray(j[k]) ? j[k] : [];
    META = j; rev = j.rev;
    if (first) { first = false; adoptRunningShow(); }
    renderAll();
  } catch (e) { say('The library could not be read from the player.', true); }
  finally { loading = false; }
}
function needName() {
  if (me()) return true;
  say('Enter your name first, so the others see who saved it.', true); $('lbName').focus(); return false;
}
async function put(kind, item, look) {
  if (!needName()) return null;
  if (!item.by) item.by = me();
  try {
    const j = await cmd({ cmd: 'lib_put', kind, item, look: !!look });
    const k = LIB[kind].findIndex(i => i.id === j.item.id);
    if (k >= 0) LIB[kind][k] = j.item; else LIB[kind].push(j.item);
    return j.item;
  } catch (e) { say('Saving failed (' + e.message + ').', true); return null; }
}
async function del(kind, id) {
  try { await cmd({ cmd: 'lib_delete', kind, id }); LIB[kind] = LIB[kind].filter(i => i.id !== id); return true; }
  catch (e) { say('Deleting failed (' + e.message + ').', true); return false; }
}
function loadPreset(p, fade) {
  if (!p) return;
  if (!SHADERS.has(p.fam)) { say(`This player has no shader “${p.fam}”.`, true); return; }
  cmd({ cmd: 'lib_preset_load', id: p.id, fade }).catch(e => say(e.message, true));
}
const sortedPresets = () => LIB.presets.slice().sort((a, b) => (a.by || '').localeCompare(b.by || '') || a.name.localeCompare(b.name));
function presetOptions(selEl) {
  const cur = selEl.value; selEl.innerHTML = '';
  let og = null, u = null;
  for (const p of sortedPresets()) {
    if ((p.by || '?') !== u) { u = p.by || '?'; og = E('optgroup'); og.label = u; selEl.appendChild(og); }
    const o = E('option', '', p.name + ' · ' + p.fam + (SHADERS.has(p.fam) ? '' : ' (missing)')); o.value = p.id; og.appendChild(o);
  }
  if (!LIB.presets.length) { const o = E('option', '', 'No presets yet'); o.value = ''; selEl.appendChild(o); }
  if (cur && byId(cur)) selEl.value = cur;
}

// ---------- head: sync, password, name ----------
function renderHead() {
  $('lbCount').textContent = `${LIB.presets.length} presets · ${LIB.playlists.length} playlists · ${LIB.shows.length} timelines`;
  $('lbLogin').classList.toggle('hide', !!META.key && META.write !== false);
  $('lbLock').classList.toggle('hide', !META.key);
  if (document.activeElement !== $('lbName')) $('lbName').value = me();
}
function headInfo(L) {
  const parts = [];
  if (L.synced) parts.push('Synced with the website ' + new Date(L.synced * 1000).toLocaleString());
  else parts.push('Not synced with the website yet');
  if (L.pending) parts.push(L.pending + (L.pending === 1 ? ' change waits' : ' changes wait') + ' for upload');
  if (!L.key) parts.push('locked: changes stay on this player until you unlock with the library password');
  else if (L.write === true) parts.push('unlocked, changes are shared');
  else if (L.write == null) parts.push('password not checked yet (offline?)');
  const info = $('libInfo');
  info.textContent = (L.error ? L.error + ' · ' : '') + parts.join(' · ');
  info.style.color = L.error ? 'var(--bad)' : '';
}
$('lbLogin').addEventListener('submit', async ev => {
  ev.preventDefault();
  const pw = $('lbPw').value; if (!pw) return;
  try { await cmd({ cmd: 'lib_unlock', password: pw }); $('lbPw').value = ''; say('Checking the password with the website…'); }
  catch (e) { say(e.message, true); }
});
$('lbLock').onclick = () => cmd({ cmd: 'lib_lock' }).then(() => say('Locked. Changes stay on this player.')).catch(e => say(e.message, true));
$('lbName').onchange = () => { META.name = $('lbName').value.replace(/[<>]/g, '').trim().slice(0, 20); cmd({ cmd: 'lib_name', name: META.name }).catch(() => {}); renderPresets(); };
$('libSync').onclick = () => cmd({ cmd: 'library_sync' }).catch(e => say(e.message, true));
$('seqImportBtn').onclick = () => $('seqFile').click();
$('seqFile').onchange = async () => {
  for (const f of $('seqFile').files) {
    let data; try { data = JSON.parse(await f.text()); } catch (e) { say(f.name + ': not a JSON file', true); continue; }
    try { await cmd({ cmd: 'seq_import', data }); say('Imported ' + f.name + '. It is under Quick play.'); } catch (e) { say(f.name + ': ' + e.message, true); }
  }
  $('seqFile').value = '';
};
$('seqBpm').onclick = () => S && cmd({ cmd: 'seq_use_bpm', value: !S.seq.use_bpm });
$('seqStop').onclick = () => { if (S && S.show && S.show.playing) cmd({ cmd: 'show_pause' }); else cmd({ cmd: 'seq_stop' }); };

// ---------- presets ----------
function renderPresets() {
  const users = [...new Set(LIB.presets.map(p => p.by || '?'))].sort((a, b) => (b === me()) - (a === me()) || a.localeCompare(b));
  if (fUser && fUser !== '★' && !users.includes(fUser)) fUser = '';
  const ub = $('lbUsers'); ub.innerHTML = '';
  for (const [v, label] of [['', 'All'], ['★', '★ Favourites'], ...users.map(u => [u, u])]) {
    const b = E('button', v === fUser ? 'on' : '', label); b.onclick = () => { fUser = v; renderPresets(); }; ub.appendChild(b);
  }
  const fams = [...new Set(LIB.presets.map(p => p.fam))].sort();
  if (fFam && !fams.includes(fFam)) fFam = '';
  const fs = $('lbFam'); fs.innerHTML = '';
  for (const [v, label] of [['', 'All shaders'], ...fams.map(f => [f, f])]) { const o = E('option', '', label); o.value = v; fs.appendChild(o); }
  fs.value = fFam; fs.parentNode.classList.toggle('hide', fams.length < 2);
  const list = $('lbList'); list.innerHTML = '';
  const shown = sortedPresets().filter(p => (!fFam || p.fam === fFam) && (!fUser || (fUser === '★' ? FAV.has(p.id) : (p.by || '?') === fUser)));
  let u = null;
  for (const p of shown.sort((a, b) => ((b.by || '?') === me()) - ((a.by || '?') === me()))) {
    if ((p.by || '?') !== u) { u = p.by || '?'; list.appendChild(E('div', 'lbgroup', u)); }
    const row = E('div', 'lbrow'), b = E('button', 'lbitem' + (p.id === sel ? ' on' : '')), f = E('button', 'lbfav' + (FAV.has(p.id) ? ' on' : ''), '★');
    b.appendChild(E('b', '', p.name));
    b.appendChild(E('span', '', p.fam + (SHADERS.has(p.fam) ? '' : ' · missing') + (String(p.id).startsWith('loc') ? ' · not uploaded' : '')));
    b.onclick = () => { sel = p.id; loadPreset(p, 0.5); renderPresets(); };
    f.title = 'Favourite (on this device)';
    f.onclick = () => { FAV.has(p.id) ? FAV.delete(p.id) : FAV.add(p.id); try { localStorage.setItem('droid_lib_fav', JSON.stringify([...FAV])); } catch (e) {} renderPresets(); };
    row.appendChild(b); row.appendChild(f); list.appendChild(row);
  }
  if (!shown.length) list.appendChild(E('div', 'small', LIB.presets.length ? 'No presets match this filter.' : 'No presets yet. Set up a look under Shader, then save it here.'));
  const p = byId(sel);
  $('lbSel').classList.toggle('hide', !p);
  if (p && document.activeElement !== $('lbSelName')) $('lbSelName').value = p.name;
}
$('lbFam').onchange = () => { fFam = $('lbFam').value; renderPresets(); };
$('lbSave').onclick = async () => {
  const fam = S ? S.current : '';
  let name = $('lbNewName').value.trim();
  if (!name) { let n = 1; while (LIB.presets.some(p => p.name === fam + ' ' + n)) n++; name = fam + ' ' + n; }
  const item = await put('presets', { name, by: me() }, true);
  if (item) { sel = item.id; $('lbNewName').value = ''; say(`Saved “${item.name}”.`); renderAll(); }
};
$('lbRename').onclick = async () => {
  const p = byId(sel), name = $('lbSelName').value.trim(); if (!p || !name) return;
  if (await put('presets', { ...p, name })) { say('Renamed.'); renderAll(); }
};
$('lbUpdate').onclick = async () => {
  const p = byId(sel); if (!p) return;
  if (await put('presets', { ...p }, true)) { say(`Updated “${p.name}” with the current look.`); renderAll(); }
};
$('lbDup').onclick = async () => {
  const p = byId(sel); if (!p) return;
  const c = clone(p); delete c.id; delete c.created; c.by = me(); c.name = (p.name + ' copy').slice(0, 60);
  const item = await put('presets', c); if (item) { sel = item.id; say(`Saved “${item.name}”.`); renderAll(); }
};
$('lbKeep').onclick = () => { const p = byId(sel); if (p) cmd({ cmd: 'lib_preset_keep', id: p.id }).then(() => say(`“${p.name}” is now also under Presets (Auto cycle, MIDI).`)).catch(e => say(e.message, true)); };
$('lbDel').onclick = async () => {
  const p = byId(sel); if (!p || !armed($('lbDel'))) return;
  if (await del('presets', p.id)) { sel = null; say(`Deleted “${p.name}”.`); renderAll(); }
};

// ---------- playlists ----------
let PL = null, plLiveT = null;
function normPl(p) {
  p.name = String(p.name || 'Playlist').slice(0, 60); p.bpm = num(p.bpm, 40, 240, 124); p.fade = num(p.fade, 0, 16, 2);
  p.items = (Array.isArray(p.items) ? p.items : []).filter(i => i && typeof i.preset === 'string').map(i => ({ preset: i.preset, beats: num(i.beats, 1, 4096, 32) }));
  return p;
}
const plLive = () => !!(S && S.seq && S.seq.id === 'live-pl');
// the player skips entries whose preset is gone: its position counts only the others
const plUsable = () => PL.items.map((it, k) => byId(it.preset) ? k : -1).filter(k => k >= 0);
const plRow = pos => plUsable()[pos] ?? -1;
const plPos = k => Math.max(0, plUsable().filter(i => i < k).length);
function plOpen(id) {
  const src = LIB.playlists.find(p => p.id === id);
  PL = normPl(src ? clone(src) : { name: 'Playlist ' + (LIB.playlists.length + 1), bpm: 124, fade: 2, items: [] });
  renderPlaylist();
}
function plTotal() {
  const b = PL.items.reduce((s, i) => s + i.beats, 0);
  return PL.items.length ? `${PL.items.length} entries · ${b} beats · ${fmtT(b * 60 / PL.bpm)}` : '';
}
function plEdited() {                                           // while it plays, the player gets the new version
  if (!plLive()) { $('plInfo').textContent = plTotal(); return; }
  clearTimeout(plLiveT);
  plLiveT = setTimeout(() => { if (plLive() && plUsable().length) cmd({ cmd: 'seq_play_live', playlist: PL, at: Math.min(S.seq.pos, plUsable().length - 1) }).catch(() => {}); }, 300);
}
function plItems() {
  const host = $('plItems'); host.innerHTML = '';
  PL.items.forEach((it, k) => {
    const p = byId(it.preset), row = E('div', 'plrow'), b = E('button', 'lbitem'), n = E('input');
    row.dataset.k = k;
    row.appendChild(E('i', '', k + 1));
    b.appendChild(E('b', '', p ? p.name : '(deleted preset)')); b.appendChild(E('span', '', p ? p.fam : ''));
    b.onclick = () => { if (plLive() && p) cmd({ cmd: 'seq_play_live', playlist: PL, at: plPos(k) }).catch(e => say(e.message, true)); else if (p) loadPreset(p, 0.5); };
    n.type = 'number'; n.min = 1; n.max = 4096; n.step = 1; n.value = it.beats; n.title = 'Beats';
    n.onchange = () => { it.beats = num(n.value, 1, 4096, it.beats); n.value = it.beats; plEdited(); };
    row.appendChild(b); row.appendChild(n);
    for (const [label, fn, off, tip] of [['▲', () => { PL.items.splice(k - 1, 0, PL.items.splice(k, 1)[0]); }, k === 0, 'Move up'],
      ['▼', () => { PL.items.splice(k + 1, 0, PL.items.splice(k, 1)[0]); }, k === PL.items.length - 1, 'Move down'],
      ['✕', () => { PL.items.splice(k, 1); }, false, 'Remove']]) {
      const x = E('button', '', label); x.disabled = off; x.title = tip;
      x.onclick = () => { fn(); plItems(); plEdited(); };
      row.appendChild(x);
    }
    host.appendChild(row);
  });
  if (!PL.items.length) host.appendChild(E('div', 'small', 'Empty. Choose a preset below and add it.'));
  if (!plLive()) $('plInfo').textContent = plTotal();
  plMark();
}
function plMark() {
  const on = plLive() ? plRow(S.seq.pos) : -1;
  document.querySelectorAll('#plItems .plrow').forEach(r => r.classList.toggle('cur', +r.dataset.k === on));
  $('plPlay').textContent = plLive() ? 'Stop' : 'Play';
  if (plLive()) {
    const it = PL.items[on], p = it && byId(it.preset);
    $('plInfo').textContent = `${on + 1}/${PL.items.length} · ${p ? p.name : '?'}` + (S.seq.left != null ? ` · next in ${Math.max(0, Math.ceil(S.seq.left))} beats` : '');
  }
}
function renderPlaylist() {
  if (!PL) { PL = normPl({ name: 'Playlist 1', items: [] }); if (LIB.playlists.length) PL = normPl(clone(LIB.playlists[0])); }
  else if (PL.id && !LIB.playlists.some(p => p.id === PL.id)) {        // deleted elsewhere, or got its real id
    const moved = LIB.playlists.find(p => p.name === PL.name && p.by === PL.by && String(PL.id).startsWith('loc'));
    if (moved) PL.id = moved.id; else delete PL.id;
  }
  const s = $('plSel'); s.innerHTML = '';
  for (const p of LIB.playlists) { const o = E('option', '', p.name + (p.by ? ' · ' + p.by : '')); o.value = p.id; s.appendChild(o); }
  const o = E('option', '', PL.id ? '＋ New playlist' : '＋ New playlist (not saved yet)'); o.value = ''; s.appendChild(o);
  s.value = PL.id && LIB.playlists.some(p => p.id === PL.id) ? PL.id : '';
  for (const [id, k] of [['plName', 'name'], ['plBpm', 'bpm'], ['plFade', 'fade']]) if (document.activeElement !== $(id)) $(id).value = PL[k];
  presetOptions($('plAddSel'));
  $('plDel').classList.toggle('hide', !PL.id); $('plDup').classList.toggle('hide', !PL.id);
  plItems();
}
$('plSel').onchange = () => plOpen($('plSel').value);
$('plName').oninput = () => { PL.name = $('plName').value.slice(0, 60); };
$('plBpm').onchange = () => { PL.bpm = num($('plBpm').value, 40, 240, PL.bpm); $('plBpm').value = PL.bpm; plEdited(); };
$('plFade').onchange = () => { PL.fade = num($('plFade').value, 0, 16, PL.fade); $('plFade').value = PL.fade; plEdited(); };
$('plAdd').onclick = () => {
  const id = $('plAddSel').value; if (!byId(id)) return;
  PL.items.push({ preset: id, beats: PL.items.length ? PL.items[PL.items.length - 1].beats : 32 }); plItems(); plEdited();
};
$('plPlay').onclick = () => {
  if (plLive()) { cmd({ cmd: 'seq_stop' }); return; }
  if (!plUsable().length) { say('Add presets to the playlist first.', true); return; }
  cmd({ cmd: 'seq_play_live', playlist: PL, at: 0 }).catch(e => say(e.message, true));
};
async function plSave(copy) {
  const item = clone(PL); item.name = (item.name || '').trim() || 'Playlist';
  if (copy) { delete item.id; delete item.created; item.by = me(); item.name = (item.name + ' copy').slice(0, 60); }
  const saved = await put('playlists', item);
  if (saved) { PL = normPl(clone(saved)); say(`Saved playlist “${saved.name}”.`); renderAll(); }
}
$('plSave').onclick = () => plSave(false);
$('plDup').onclick = () => plSave(true);
$('plDel').onclick = async () => {
  if (!PL.id || !armed($('plDel'))) return;
  const name = PL.name; if (await del('playlists', PL.id)) { PL = null; say(`Deleted playlist “${name}”.`); renderAll(); }
};
const presetOut = p => ({ shader: p.fam, map: p.map, values: p.vals && !Array.isArray(p.vals) ? p.vals : {} });
$('plExport').onclick = () => {
  const items = PL.items.map(i => [i, byId(i.preset)]).filter(x => x[1]);
  if (!items.length) { say('Nothing to export yet.', true); return; }
  const presets = {}; for (const [, p] of items) presets[p.name] = presetOut(p);
  download('droid-playlist-' + fileSafe(PL.name) + '.json', {
    format: 'droid-playlist', version: 1, name: PL.name, bpm: PL.bpm, fade_beats: PL.fade,
    items: items.map(([i, p]) => ({ preset: p.name, beats: i.beats })), presets,
  });
  say('Playlist exported.');
};

// ---------- timeline: presets as blocks along a song ----------
// A timeline holds the song, its tempo (BPM + time of the first beat) and blocks. Each block starts at a beat
// and runs until the next one starts. The player runs the clock (the song's position): this page only draws it.
let SH = null, taps = [], ptr = null, pushT = null;
const tl = { vs: 0, pps: 14, sel: -1, clock: 0, stamp: 0, playing: false, seekUntil: 0, peaksKey: '', peaks: null, env: null, peaksDur: 0, busy: false, upload: '' };
const RUL = 20;
function normShow(s) {
  s.name = String(s.name || 'Timeline').slice(0, 60); s.bpm = num(s.bpm, 40, 240, 124); s.offset = num(s.offset, -10, 600, 0);
  s.fade = num(s.fade, 0, 10, 1); s.snap = [0, 1, 4].includes(+s.snap) ? +s.snap : 4; s.dur = num(s.dur, 5, 7200, 240);
  s.blocks = (Array.isArray(s.blocks) ? s.blocks : []).filter(b => b && typeof b.preset === 'string' && isFinite(b.start)).map(b => ({ preset: b.preset, start: +b.start })).sort((a, b) => a.start - b.start);
  if (!s.track || typeof s.track !== 'object' || Array.isArray(s.track)) s.track = null;
  return s;
}
const timeAt = beat => SH.offset + beat * 60 / SH.bpm;
const beatAt = t => (t - SH.offset) * SH.bpm / 60;
const unit = () => SH.snap || 0.25;
function snapBeat(b) { let r = SH.snap ? Math.round(b / SH.snap) * SH.snap : Math.round(b * 100) / 100; const lo = beatAt(0); while (r < lo - 1e-6) r += unit(); return r; }
function blockAt(beat) { let k = -1; for (let i = 0; i < SH.blocks.length; i++) if (SH.blocks[i].start <= beat + 1e-6) k = i; return k; }
const songKey = t => !t ? '' : t.file ? 'f:' + t.file : t.local ? 'l:' + t.local : '';
const songHere = k => !!k && META.songs.some(x => x.key === k);
const bound = () => !!(S && S.show && SH && (S.show.id || null) === (SH.id || null));   // the player runs this timeline
function tlDurNow() {
  const k = songKey(SH.track);
  if (k && tl.peaksKey === k && tl.peaksDur) return tl.peaksDur;
  if (bound() && S.show.song_ready) return S.show.dur;
  return SH.dur;
}
function clockNow() { return tl.playing && performance.now() > tl.seekUntil ? Math.min(tlDurNow(), tl.clock + (performance.now() - tl.stamp) / 1000) : tl.clock; }
function adoptRunningShow() {                                   // the page opens on the timeline the player is running
  if (S && S.show && S.show.id) { const src = LIB.shows.find(p => p.id === S.show.id); if (src) { SH = normShow(clone(src)); tl.clock = S.show.t; } }
}
function pushShow(now) {                                        // the player gets the edited timeline
  clearTimeout(pushT);
  const go = () => cmd({ cmd: bound() ? 'show_set' : 'show_open', show: SH, keep: true }).catch(e => say(e.message, true));
  if (now) return go();
  pushT = setTimeout(go, 150);
}
function tlOpen(id) {
  const src = LIB.shows.find(p => p.id === id);
  SH = normShow(src ? clone(src) : { name: 'Timeline ' + (LIB.shows.length + 1), blocks: [] });
  Object.assign(tl, { vs: 0, sel: -1, clock: 0, playing: false });
  cmd({ cmd: 'show_open', show: SH }).catch(() => {});
  renderShow(); loadPeaks(songKey(SH.track));
}
function renderShow() {
  if (!SH) { SH = normShow(LIB.shows.length ? clone(LIB.shows[0]) : { name: 'Timeline 1', blocks: [] }); loadPeaks(songKey(SH.track)); }
  else if (SH.id && !LIB.shows.some(p => p.id === SH.id)) {
    const moved = LIB.shows.find(p => p.name === SH.name && p.by === SH.by && String(SH.id).startsWith('loc'));
    if (moved) { SH.id = moved.id; pushShow(); } else delete SH.id;
  }
  const s = $('tlSel'); s.innerHTML = '';
  for (const p of LIB.shows) { const o = E('option', '', p.name + (p.by ? ' · ' + p.by : '')); o.value = p.id; s.appendChild(o); }
  const o = E('option', '', SH.id ? '＋ New timeline' : '＋ New timeline (not saved yet)'); o.value = ''; s.appendChild(o);
  s.value = SH.id && LIB.shows.some(p => p.id === SH.id) ? SH.id : '';
  // songs: the website's private tracks, songs loaded on this player, a new file
  const ts = $('tlTrack'); ts.innerHTML = '';
  const add = (v, label) => { const q = E('option', '', label); q.value = v; ts.appendChild(q); return q; };
  add('', 'No song (clock only)');
  const have = new Set();
  for (const t of META.tracks || []) { const k = 'f:' + t.file; have.add(k); add(k, (songHere(k) ? '' : '⤓ ') + t.title + (t.artist ? ' – ' + t.artist : '')); }
  for (const x of META.songs || []) if (!have.has(x.key)) { have.add(x.key); add(x.key, x.title); }
  const k = songKey(SH.track);
  if (k && !have.has(k)) add(k, (k.startsWith('f:') ? '🔒 ' + (SH.track.title || SH.track.file) + ' (unlock the library to get it)' : 'Load again: ' + SH.track.local));
  add('local', 'Load audio file…');
  ts.value = k;
  for (const [id, key] of [['tlName', 'name'], ['tlBpm', 'bpm'], ['tlOff', 'offset'], ['tlFade', 'fade'], ['tlDur', 'dur']]) if (document.activeElement !== $(id)) $(id).value = key === 'offset' ? +SH.offset.toFixed(3) : SH[key];
  $('tlSnap').value = SH.snap; $('tlDurL').classList.toggle('hide', songHere(k));
  presetOptions($('tlPreset'));
  $('tlDel').classList.toggle('hide', !SH.id); $('tlDup').classList.toggle('hide', !SH.id);
  $('tlDetect').disabled = !(tl.env && tl.peaksKey === k);
  songInfo(); tlBlockInfo();
}
function songInfo() {
  const k = songKey(SH.track), box = $('tlSong');
  if (tl.upload) { box.textContent = tl.upload; return; }
  if (!k) { box.textContent = 'No song: the timeline runs on its own clock. Choose a song to time the blocks to it.'; return; }
  if (!songHere(k)) { box.textContent = k.startsWith('f:') ? 'This song is not on the player yet. Choose it in the list to fetch it (needs the library password and internet).' : `“${SH.track.local}” is not on this player yet: choose “Load again” and pick the file.`; return; }
  const sh = bound() ? S.show : null;
  box.textContent = sh && sh.song_error ? sh.song_error : sh && sh.song_loading ? 'Loading the song…' : 'The player plays this song on its audio output.';
}
function tlBlockInfo() {
  const b = SH.blocks[tl.sel], info = $('tlBlock'); $('tlBlockBtns').classList.toggle('hide', !b);
  if (!b) { info.textContent = SH.blocks.length ? 'Tap a block to select it.' : 'No blocks yet. Move the playhead, choose a preset and insert it.'; return; }
  const p = byId(b.preset), next = SH.blocks[tl.sel + 1], endBeat = next ? next.start : beatAt(tlDurNow()), len = endBeat - b.start;
  info.textContent = `Block ${tl.sel + 1}: ${p ? p.name : '(deleted preset)'} · bar ${Math.floor(b.start / 4) + 1} · ${fmtT(timeAt(b.start))} → ${fmtT(timeAt(endBeat))} · ${+len.toFixed(2)} beats`;
  const L = $('tlLen'); L.disabled = !next; if (document.activeElement !== L) L.value = +len.toFixed(2);
}
function tlSeek(t) {
  t = Math.max(0, Math.min(tlDurNow(), t)); tl.clock = t; tl.stamp = performance.now(); tl.seekUntil = performance.now() + 400;
  if (!bound()) cmd({ cmd: 'show_open', show: SH }).then(() => cmd({ cmd: 'show_seek', t })).catch(() => {});
  else cmd({ cmd: 'show_seek', t }).catch(() => {});
}
$('tlPlay').onclick = () => {
  if (bound() && S.show.playing) { tl.playing = false; cmd({ cmd: 'show_pause' }); return; }
  const k = songKey(SH.track);
  if (k && !songHere(k)) { say('The song is not on the player yet (see above). The timeline plays on its own clock.'); }
  tl.stamp = performance.now(); tl.playing = true;
  cmd({ cmd: 'show_play', show: SH }).catch(e => say(e.message, true));
};
$('tlStart').onclick = () => { tlSeek(0); tl.vs = 0; };
function tlZoom(f) { const c = $('tlCanvas'), mid = tl.vs + c.clientWidth / tl.pps / 2; tl.pps = Math.max(1.5, Math.min(240, tl.pps * f)); tl.vs = Math.max(0, mid - c.clientWidth / tl.pps / 2); }
$('tlZoomIn').onclick = () => tlZoom(1.6);
$('tlZoomOut').onclick = () => tlZoom(1 / 1.6);
$('tlSel').onchange = () => tlOpen($('tlSel').value);
$('tlName').oninput = () => { SH.name = $('tlName').value.slice(0, 60); };
$('tlBpm').onchange = () => { SH.bpm = num($('tlBpm').value, 40, 240, SH.bpm); $('tlBpm').value = SH.bpm; tlBlockInfo(); pushShow(); };
$('tlOff').onchange = () => { SH.offset = num($('tlOff').value, -10, 600, SH.offset); $('tlOff').value = +SH.offset.toFixed(3); tlBlockInfo(); pushShow(); };
$('tlFade').onchange = () => { SH.fade = num($('tlFade').value, 0, 10, SH.fade); $('tlFade').value = SH.fade; pushShow(); };
$('tlDur').onchange = () => { SH.dur = num($('tlDur').value, 5, 7200, SH.dur); $('tlDur').value = SH.dur; pushShow(); };
$('tlSnap').onchange = () => { SH.snap = +$('tlSnap').value; };
$('tlOffSet').onclick = () => {                                // puts a bar line under the playhead; bar 1 stays at the start of the song
  SH.offset = +(clockNow() % (240 / SH.bpm)).toFixed(3); renderShow(); pushShow(); say(`Bar lines moved: bar 1 starts at ${SH.offset.toFixed(2)} s.`);
};
$('tlTap').onclick = () => {
  const n = performance.now(); taps = taps.filter(t => n - t < 2500).concat(n);
  if (taps.length < 3) { say('Keep tapping on the beat…'); return; }
  const iv = []; for (let i = 1; i < taps.length; i++) iv.push(taps[i] - taps[i - 1]); iv.sort((a, b) => a - b);
  SH.bpm = num(Math.round(60000 / iv[iv.length >> 1] * 10) / 10, 40, 240, SH.bpm); $('tlBpm').value = SH.bpm; say(`Tapped ${SH.bpm} BPM.`); tlBlockInfo(); pushShow();
};
$('tlTrack').onchange = async () => {
  const v = $('tlTrack').value;
  if (v === 'local' || (v.startsWith('l:') && !songHere(v))) { $('tlFile').click(); renderShow(); return; }
  if (v.startsWith('f:')) {
    const file = v.slice(2), t = (META.tracks || []).find(q => q.file === file);
    SH.track = { file, title: t ? t.title : file, artist: t ? t.artist : '' };
  } else if (v.startsWith('l:')) SH.track = { local: v.slice(2) };
  else SH.track = null;
  tl.clock = 0; renderShow(); pushShow(true);
  const k = songKey(SH.track);
  if (k.startsWith('f:') && !songHere(k)) await fetchTrack(SH.track);
  loadPeaks(k);
};
$('tlFile').onchange = async () => {
  const f = $('tlFile').files[0]; if (!f) return; $('tlFile').value = '';
  const name = f.name.slice(0, 80);
  SH.track = { local: name }; tl.clock = 0; renderShow(); pushShow(true);
  try { await sendSong(await f.arrayBuffer(), 'l:' + name, name.replace(/\.[^.]+$/, '')); }
  catch (e) { tl.upload = ''; say('The audio file could not be used (' + e.message + ').', true); }
  renderShow(); loadPeaks('l:' + name);
};
async function fetchTrack(track) {
  try {
    tl.upload = 'Fetching “' + track.title + '” from the website…'; songInfo();
    const r = await fetch('/api/track?file=' + encodeURIComponent(track.file));
    if (!r.ok) { let m = ''; try { m = (await r.json()).error; } catch (e) {} throw new Error(m || 'HTTP ' + r.status); }
    await sendSong(await r.arrayBuffer(), 'f:' + track.file, track.title + (track.artist ? ' – ' + track.artist : ''));
  } catch (e) { tl.upload = ''; say('The song could not be fetched (' + e.message + ').', true); }
  renderShow();
}
// decode here (the browser reads mp3, m4a, wav ...), send to the player as 16-bit WAV
async function sendSong(data, key, title) {
  tl.upload = 'Decoding the song…'; songInfo();
  const AC = window.AudioContext || window.webkitAudioContext, ac = new AC();
  let buf;
  try { buf = await new Promise((res, rej) => { const pr = ac.decodeAudioData(data, res, rej); if (pr && pr.catch) pr.catch(rej); }); }
  finally { try { ac.close(); } catch (e) {} }
  const ch = Math.min(2, buf.numberOfChannels), n = buf.length, sr = buf.sampleRate;
  const wav = new ArrayBuffer(44 + n * ch * 2), v = new DataView(wav);
  const str = (o, s) => { for (let i = 0; i < s.length; i++) v.setUint8(o + i, s.charCodeAt(i)); };
  str(0, 'RIFF'); v.setUint32(4, 36 + n * ch * 2, true); str(8, 'WAVE'); str(12, 'fmt '); v.setUint32(16, 16, true);
  v.setUint16(20, 1, true); v.setUint16(22, ch, true); v.setUint32(24, sr, true); v.setUint32(28, sr * ch * 2, true);
  v.setUint16(32, ch * 2, true); v.setUint16(34, 16, true); str(36, 'data'); v.setUint32(40, n * ch * 2, true);
  const out = new Int16Array(wav, 44), chans = []; for (let c = 0; c < ch; c++) chans.push(buf.getChannelData(c));
  for (let i = 0, o = 0; i < n; i++) for (let c = 0; c < ch; c++) { const x = chans[c][i]; out[o++] = x < -1 ? -32768 : x > 1 ? 32767 : x * 32767; }
  tl.upload = `Sending the song to the player (${(wav.byteLength / 1048576).toFixed(0)} MB)…`; songInfo();
  const r = await fetch('/api/song_upload?key=' + encodeURIComponent(key) + '&title=' + encodeURIComponent(title), { method: 'POST', body: wav });
  let j = null; try { j = await r.json(); } catch (e) {}
  tl.upload = '';
  if (!r.ok || !j || !j.ok) throw new Error(j && j.error ? j.error : 'HTTP ' + r.status);
  META.songs = (META.songs || []).filter(x => x.key !== key).concat({ key, title, seconds: j.seconds });
  say(`The song is on the player now (${fmtT(j.seconds)}).`);
}
// waveform + tempo: the player keeps 100 peaks per second and an onset envelope of every song
async function loadPeaks(k) {
  if (!k || tl.peaksKey === k || !songHere(k)) return;
  tl.peaksKey = k; tl.peaks = null; tl.env = null; tl.peaksDur = 0; tl.busy = true;
  try {
    const j = await (await fetch('/api/song_peaks?key=' + encodeURIComponent(k))).json();
    if (tl.peaksKey !== k || !j.peaks) return;
    tl.peaks = Float32Array.from(j.peaks); tl.env = Float32Array.from(j.env); tl.peaksDur = j.seconds;
  } catch (e) { if (tl.peaksKey === k) tl.peaksKey = ''; }
  finally { tl.busy = false; if (SH) renderShow(); }
}
function detectBpm(env, fps) {
  const n = env.length; if (n < fps * 8) return null;
  let best = -1, bl = 0;
  for (let lag = Math.round(fps * 60 / 180); lag <= Math.round(fps * 60 / 70); lag++) {
    let s = 0; for (let i = lag; i < n; i++) s += env[i] * env[i - lag];
    s /= (n - lag); if (s > best) { best = s; bl = lag; }
  }
  const B = 48, bins = new Float32Array(B);
  const fold = c => { const P = 60 * fps / c; bins.fill(0); for (let i = 0; i < n; i++) if (env[i] > 0) { const f = i / P; bins[((f - Math.floor(f)) * B) | 0] += env[i]; } let m = 0, mi = 0; for (let k = 0; k < B; k++) if (bins[k] > m) { m = bins[k]; mi = k; } return [m, mi]; };
  const c0 = 60 * fps / bl; let top = -1, bpm = c0;
  for (let c = c0 - 3; c <= c0 + 3; c += 0.01) { const m = fold(c)[0]; if (m > top) { top = m; bpm = c; } }
  bpm = Math.round(bpm * 100) / 100; if (Math.abs(bpm - Math.round(bpm)) < 0.06) bpm = Math.round(bpm);
  return { bpm, offset: (fold(bpm)[1] + 0.5) / B * 60 / bpm };
}
$('tlDetect').onclick = () => {
  const r = tl.env && detectBpm(tl.env, 100);
  if (!r) { say('The tempo could not be detected. Tap it or type the BPM.', true); return; }
  SH.bpm = num(r.bpm, 40, 240, SH.bpm); SH.offset = +r.offset.toFixed(3); renderShow(); pushShow();
  say(`Detected ${SH.bpm} BPM. Check the grid against the waveform; “First beat = playhead” moves bar 1.`);
};
$('tlVol').oninput = () => { $('tlVolV').textContent = Math.round($('tlVol').value * 100) + ' %'; cmd({ cmd: 'song_volume', value: +$('tlVol').value }).catch(() => {}); };

// blocks
$('tlInsert').onclick = () => {
  const id = $('tlPreset').value; if (!byId(id)) { say('Save a preset first.', true); return; }
  const beat = snapBeat(beatAt(clockNow())), k = SH.blocks.findIndex(b => Math.abs(b.start - beat) < 1e-4);
  if (k >= 0) SH.blocks[k].preset = id; else { SH.blocks.push({ preset: id, start: beat }); SH.blocks.sort((a, b) => a.start - b.start); }
  tl.sel = SH.blocks.findIndex(b => Math.abs(b.start - beat) < 1e-4); tlBlockInfo(); pushShow();
};
$('tlChange').onclick = () => { const b = SH.blocks[tl.sel], id = $('tlPreset').value; if (b && byId(id)) { b.preset = id; tlBlockInfo(); pushShow(); } };
$('tlRemove').onclick = () => { if (SH.blocks[tl.sel]) { SH.blocks.splice(tl.sel, 1); tl.sel = -1; tlBlockInfo(); pushShow(); } };
$('tlLen').onchange = () => {                                  // new length: everything after this block moves along
  const b = SH.blocks[tl.sel], next = SH.blocks[tl.sel + 1]; if (!b || !next) return;
  const d = b.start + num($('tlLen').value, 0.25, 4096, next.start - b.start) - next.start;
  for (let i = tl.sel + 1; i < SH.blocks.length; i++) SH.blocks[i].start += d;
  tlBlockInfo(); pushShow();
};
async function tlSave(copy) {
  const item = clone(SH); item.name = (item.name || '').trim() || 'Timeline'; item.dur = Math.round(tlDurNow() * 100) / 100;
  if (copy) { delete item.id; delete item.created; item.by = me(); item.name = (item.name + ' copy').slice(0, 60); }
  const saved = await put('shows', item);
  if (saved) { SH = normShow(clone(saved)); pushShow(true); say(`Saved timeline “${saved.name}”.`); renderAll(); }
}
$('tlSave').onclick = () => tlSave(false);
$('tlDup').onclick = () => tlSave(true);
$('tlDel').onclick = async () => {
  if (!SH.id || !armed($('tlDel'))) return;
  const name = SH.name; if (await del('shows', SH.id)) { cmd({ cmd: 'show_close' }).catch(() => {}); SH = null; say(`Deleted timeline “${name}”.`); renderAll(); }
};
$('tlExport').onclick = () => {
  const cues = SH.blocks.map(b => [b, byId(b.preset)]).filter(x => x[1]);
  if (!cues.length) { say('Nothing to export yet.', true); return; }
  download('droid-show-' + fileSafe(SH.name) + '.json', {
    format: 'droid-show', version: 1, name: SH.name, track: SH.track, bpm: SH.bpm, first_beat: SH.offset, duration: +tlDurNow().toFixed(2), fade: SH.fade,
    cues: cues.map(([b, p]) => ({ time: +timeAt(b.start).toFixed(3), beat: b.start, preset: p.name, ...presetOut(p) })),
  });
  say('Timeline exported.');
};

// canvas
const tlc = $('tlCanvas');
const hue = id => { let h = 0; for (let i = 0; i < id.length; i++) h = (h * 31 + id.charCodeAt(i)) % 360; return h; };
function tlDraw() {
  const d = Math.min(devicePixelRatio || 1, 2), w = tlc.clientWidth, h = tlc.clientHeight; if (!w || !h) return;
  if (tlc.width !== Math.round(w * d) || tlc.height !== Math.round(h * d)) { tlc.width = Math.round(w * d); tlc.height = Math.round(h * d); }
  const x = tlc.getContext('2d'); x.setTransform(d, 0, 0, d, 0, 0); x.clearRect(0, 0, w, h);
  const T = window.DroidTheme ? DroidTheme.rgb() : { text: '230,232,241', dim: '138,145,171', accent: '147,164,255', warm: '255,184,107', line: '38,44,66', deep: '8,10,16', mono: 'ui-monospace, Menlo, Consolas, monospace', sans: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif' };
  const D = tlDurNow(), X = t => (t - tl.vs) * tl.pps, t1 = tl.vs + w / tl.pps, clock = clockNow();
  x.font = `500 12px ${T.sans}`; x.textBaseline = 'middle';
  const on = bound() ? S.show.idx : -1;
  SH.blocks.forEach((b, i) => {
    const a = timeAt(b.start), e = i + 1 < SH.blocks.length ? timeAt(SH.blocks[i + 1].start) : D; if (e < tl.vs || a > t1) return;
    const xa = Math.max(-2, X(a)), xe = Math.min(w + 2, X(e)), p = byId(b.preset), hu = hue(b.preset);
    x.fillStyle = `hsla(${hu},65%,58%,${i === tl.sel ? 0.42 : i === on ? 0.32 : 0.22})`; x.fillRect(xa, RUL, xe - xa, h - RUL);
    x.fillStyle = `hsl(${hu},70%,66%)`; x.fillRect(xa, RUL, xe - xa, 3);
    if (i === tl.sel) { x.strokeStyle = `rgb(${T.text})`; x.lineWidth = 1.5; x.strokeRect(xa + 0.75, RUL + 0.75, xe - xa - 1.5, h - RUL - 1.5); }
    x.save(); x.beginPath(); x.rect(xa, RUL, xe - xa, h - RUL); x.clip();
    x.fillStyle = `rgb(${T.text})`; x.fillText(p ? p.name : '(deleted)', xa + 6, RUL + 14);
    if (p) { x.fillStyle = `rgb(${T.dim})`; x.fillText(p.fam, xa + 6, RUL + 29); }
    x.restore();
  });
  const mid = RUL + (h - RUL) * 0.62, amp = (h - RUL) * 0.34, k = songKey(SH.track);
  if (tl.peaks && tl.peaksKey === k) {
    x.fillStyle = `rgba(${T.accent},.55)`;
    for (let px = 0; px < w; px++) {
      const a = Math.floor((tl.vs + px / tl.pps) * 100), e = Math.max(a + 1, Math.floor((tl.vs + (px + 1) / tl.pps) * 100)); if (a < 0) continue; if (a >= tl.peaks.length) break;
      let m = 0; for (let q = a; q < e && q < tl.peaks.length; q++) if (tl.peaks[q] > m) m = tl.peaks[q];
      x.fillRect(px, mid - m * amp, 1, Math.max(1, m * amp * 2));
    }
  } else if (tl.busy) { x.fillStyle = `rgb(${T.dim})`; x.fillText('Loading waveform…', 8, mid); }
  const spb = 60 / SH.bpm, bpx = spb * tl.pps; let barStep = 1; while (bpx * 4 * barStep < 34) barStep *= 2;
  const b0 = Math.floor(beatAt(tl.vs)), b1 = Math.ceil(beatAt(Math.min(t1, D)));
  x.fillStyle = `rgb(${T.dim})`; x.font = `11px ${T.mono}`;
  for (let b = Math.max(b0, Math.ceil(beatAt(0))); b <= b1; b++) {
    const bar = b % 4 === 0, gx = Math.round(X(timeAt(b))) + 0.5;
    if (!bar && bpx < 7) continue;
    if (bar && (b / 4) % barStep !== 0) continue;
    x.strokeStyle = bar ? `rgba(${T.dim},.5)` : `rgba(${T.dim},.16)`; x.lineWidth = 1;
    x.beginPath(); x.moveTo(gx, bar ? 0 : RUL); x.lineTo(gx, h); x.stroke();
    if (bar) x.fillText(b / 4 + 1, gx + 3, RUL / 2);
  }
  if (X(D) < w) { x.fillStyle = `rgba(${T.deep},.75)`; x.fillRect(X(D), 0, w - X(D), h); }
  x.strokeStyle = `rgb(${T.line})`; x.beginPath(); x.moveTo(0, RUL + 0.5); x.lineTo(w, RUL + 0.5); x.stroke();
  const ph = Math.round(X(clock)) + 0.5;
  x.strokeStyle = `rgb(${T.warm})`; x.lineWidth = 2; x.beginPath(); x.moveTo(ph, 0); x.lineTo(ph, h); x.stroke();
  x.fillStyle = `rgb(${T.warm})`; x.beginPath(); x.moveTo(ph - 5, 0); x.lineTo(ph + 5, 0); x.lineTo(ph, 7); x.fill();
}
tlc.addEventListener('pointerdown', e => {
  const r = tlc.getBoundingClientRect(), mx = e.clientX - r.left, my = e.clientY - r.top; let edge = -1, bestD = e.pointerType === 'touch' ? 16 : 8;
  if (my > RUL) SH.blocks.forEach((b, i) => { const dd = Math.abs((timeAt(b.start) - tl.vs) * tl.pps - mx); if (dd < bestD) { bestD = dd; edge = i; } });
  ptr = { x: e.clientX, mx, vs: tl.vs, edge, moved: false };
  if (edge >= 0) tl.sel = edge;
  try { tlc.setPointerCapture(e.pointerId); } catch (err) {}
  e.preventDefault();
});
tlc.addEventListener('pointermove', e => {
  if (!ptr) return;
  const dx = e.clientX - ptr.x; if (Math.abs(dx) > 4) ptr.moved = true; if (!ptr.moved) return;
  if (ptr.edge >= 0) {
    const b = SH.blocks[ptr.edge], prev = SH.blocks[ptr.edge - 1], next = SH.blocks[ptr.edge + 1], u = unit();
    let s = snapBeat(beatAt(tl.vs + (ptr.mx + dx) / tl.pps));
    if (prev) s = Math.max(s, prev.start + u); if (next) s = Math.min(s, next.start - u);
    s = Math.min(s, beatAt(tlDurNow()) - u);
    if ((!prev || s > prev.start) && (!next || s < next.start)) b.start = s;
    tlBlockInfo();
  } else tl.vs = Math.max(0, Math.min(Math.max(0, tlDurNow() - tlc.clientWidth / tl.pps * 0.5), ptr.vs - dx / tl.pps));
});
const tlUp = e => {
  if (!ptr) return;
  if (!ptr.moved && e.type === 'pointerup') { tlSeek(tl.vs + ptr.mx / tl.pps); tl.sel = blockAt(beatAt(tl.clock)); tlBlockInfo(); }
  else if (ptr.edge >= 0) pushShow();
  ptr = null;
};
tlc.addEventListener('pointerup', tlUp); tlc.addEventListener('pointercancel', tlUp);
function tlFrame() {
  requestAnimationFrame(tlFrame);
  if (section !== 'timeline' || !SH || $('lbTimeline').offsetParent === null) return;
  const clock = clockNow(), w = tlc.clientWidth / tl.pps;
  if (tl.playing && !ptr && (clock > tl.vs + w * 0.85 || clock < tl.vs)) tl.vs = Math.max(0, clock - w * 0.15);
  const beat = beatAt(clock);
  $('tlPos').textContent = `${fmtT(clock)} / ${fmtT(tlDurNow())} · bar ${beat >= 0 ? Math.floor(beat / 4) + 1 + '.' + (Math.floor(beat % 4) + 1) : '–'}`;
  tlDraw();
}
requestAnimationFrame(tlFrame);

// ---------- quick play: everything that can run ----------
const beatsTxt = b => (Math.round(b * 4) / 4) + (b === 1 ? ' beat' : ' beats');
function renderAllSeqs(s) {
  const sig = JSON.stringify([s.seqs, s.seq.id, s.seq.pos, s.show && [s.show.id, s.show.playing], [...SHADERS], (META.songs || []).length]);
  if ($('seqs').dataset.sig === sig) return;
  $('seqs').dataset.sig = sig; $('seqs').innerHTML = '';
  if (!s.seqs.length) $('seqs').append(E('div', 'small', 'Nothing yet. Make a playlist or a timeline, or import a file exported on the website.'));
  for (const q of s.seqs) {
    const total = q.items.reduce((a, i) => a + i.beats, 0), isShow = q.kind === 'show';
    const running = isShow ? !!(s.show && s.show.playing && 'lib-sh-' + s.show.id === q.id) : q.id === s.seq.id;
    const raw = isShow && q.source === 'library' ? LIB.shows.find(x => 'lib-sh-' + x.id === q.id) : null;
    const song = raw && songKey(raw.track);
    const meta = [isShow ? 'timeline' : 'playlist', q.by, q.items.length + ' entries', q.bpm + ' BPM', fmtT(total * 60 / q.bpm),
      song ? (songHere(song) ? 'with song' : 'song not on this player') : '', q.source === 'file' ? 'from file' : ''].filter(Boolean).join(' · ');
    const name = E('span', 'n'); name.style.whiteSpace = 'normal';
    name.append(E('b', '', (running ? '▶ ' : '') + q.name), E('br'), E('span', 'small', meta));
    const play = E('button', running ? 'on' : '', running ? 'Restart' : 'Play');
    play.onclick = () => cmd({ cmd: 'seq_play', id: q.id }).catch(e => say(e.message, true));
    const box = E('div', 'item'); box.style.flexWrap = 'wrap'; box.append(name, play);
    if (raw) { const ed = E('button', '', 'Edit'); ed.onclick = () => { setSection('timeline'); tlOpen(raw.id); }; box.append(ed); }
    else if (q.source === 'library' && !isShow) { const ed = E('button', '', 'Edit'); ed.onclick = () => { setSection('playlists'); plOpen(q.id.replace(/^lib-pl-/, '')); }; box.append(ed); }
    if (q.source === 'file') { const x = E('button', 'warn', '✕'); x.onclick = () => { if (confirm('Remove "' + q.name + '" from the player?')) cmd({ cmd: 'seq_delete', id: q.id }); }; box.append(x); }
    const ol = E('ol', 'small'); ol.style.cssText = 'flex-basis:100%;margin:4px 0 0 18px;padding:0';
    q.items.forEach((it, k) => {
      const li = E('li', '', it.name + ' · ' + beatsTxt(it.beats) + (SHADERS.has(it.shader) ? '' : ' · missing shader ' + it.shader + ', skipped'));
      li.style.cursor = isShow ? '' : 'pointer'; if (!isShow && q.id === s.seq.id && k === s.seq.pos) li.style.fontWeight = 'bold';
      if (!isShow) li.onclick = () => cmd({ cmd: 'seq_play', id: q.id, at: k });
      ol.append(li);
    });
    box.append(ol);
    $('seqs').append(box);
  }
}

// ---------- view ----------
function renderAll() { renderHead(); renderPresets(); renderPlaylist(); renderShow(); }
function setSection(s) {
  section = s;
  try { localStorage.setItem('droid_lib_section', s); } catch (e) {}
  document.querySelectorAll('#lbTabs button').forEach(b => b.classList.toggle('on', b.dataset.s === s));
  $('lbPresets').classList.toggle('hide', s !== 'presets'); $('lbPlaylists').classList.toggle('hide', s !== 'playlists');
  $('lbTimeline').classList.toggle('hide', s !== 'timeline'); $('lbAll').classList.toggle('hide', s !== 'all');
}
document.querySelectorAll('#lbTabs button').forEach(b => b.onclick = () => setSection(b.dataset.s));
setSection(['presets', 'playlists', 'timeline', 'all'].includes(section) ? section : 'presets');

window.LIB_UI = {
  info(j) { SHADERS = new Set(j.shaders.map(x => x.name)); if (rev >= 0) renderAll(); },
  status(s) {
    S = s;
    const L = s.library;
    if (L.rev !== rev) loadLib();
    else if (META.write !== L.write || META.key !== L.key || META.pending !== L.pending) { META.write = L.write; META.key = L.key; META.pending = L.pending; renderHead(); }
    headInfo(L);
    $('libSync').disabled = L.busy; $('libSync').textContent = L.busy ? 'Syncing…' : 'Sync library';
    $('seqBpm').classList.toggle('on', !!s.seq.use_bpm);
    // what is running: a playlist or a timeline
    const run = s.seq.id === 'live-pl' ? s.seq_live : s.seqs.find(x => x.id === s.seq.id), sh = s.show && s.show.playing ? s.show : null;
    $('seqNow').hidden = !run && !sh;
    $('seqNext').classList.toggle('hide', !run);
    if (sh) $('seqNowTxt').textContent = '▶ ' + (sh.name || 'Timeline') + ' · ' + fmtT(sh.t) + ' / ' + fmtT(sh.dur);
    else if (run) {
      const it = run.items[s.seq.pos];
      $('seqNowTxt').textContent = '▶ ' + run.name + (it ? ' · ' + (s.seq.pos + 1) + '/' + run.items.length + ' ' + it.name : '')
        + (s.seq.left != null ? ' · next in ' + Math.max(0, Math.ceil(s.seq.left)) + ' beats' : '');
    }
    if (PL) plMark();
    // timeline: the player's clock
    if (SH && bound()) {
      if (performance.now() > tl.seekUntil) { tl.clock = s.show.t; tl.stamp = performance.now(); tl.playing = s.show.playing; }
      if (document.activeElement !== $('tlVol')) { $('tlVol').value = s.show.volume; $('tlVolV').textContent = Math.round(s.show.volume * 100) + ' %'; }
    } else if (SH) tl.playing = false;
    if (SH) { const label = tl.playing ? 'Pause' : 'Play'; if ($('tlPlay').textContent !== label) $('tlPlay').textContent = label; songInfo(); }
    renderAllSeqs(s);
  },
};
})();

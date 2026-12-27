// Two helpers for the controls: the card that explains one, and (at the end) typing a value by a click on its number.
// The card that explains a control: rest the mouse on a control for a moment, or press long on its name (touch).
// One sentence, what the control needs, and small live pictures: lowest and highest value, or every option of a menu.
// Shared by Pixelboss and the preview page (tools/build.py copies it to web/). The texts are in shaders/help.txt.
//   ControlTip({ root, row: '.ctl', control(row) -> {name, label, type, min, max, values, labels, value} | null,
//                idle(name), off(), shots(name) -> [Uint8Array rgb per LED] | null, stop(), leds: [x,y,z,...], view() -> [yaw, pitch] })
(function () {
  const WAIT = 750, AGAIN = 250, PRESS = 500, SIZE = 84;
  let HELP = {};
  const loaded = fetch('help.json').then(r => r.json()).then(j => { HELP = j; }).catch(() => {});
  const css = document.createElement('style');
  css.textContent = `
.ctip { position: fixed; z-index: 60; width: max-content; max-width: min(312px, calc(100vw - 16px)); padding: 10px 12px; pointer-events: none;
  background: var(--panel2, #161b2a); color: var(--text, var(--fg, #e6e8f1)); border: 1px solid var(--accent, #93a4ff); border-radius: var(--r, 8px);
  box-shadow: 0 6px 24px rgba(0,0,0,.6); font-size: 13px; line-height: 1.4; opacity: 0; transition: opacity .12s; }
.ctip.on { opacity: 1; }
.ctip p { margin: 0; } .ctip p + p { margin-top: 5px; }
.ctip .need { color: var(--dim, #8a91ab); } .ctip .need.now { color: var(--warm, #ffb86b); }
.ctip .pics { display: flex; flex-wrap: wrap; gap: 6px; margin-top: 8px; }
.ctip .pics:empty { display: none; }
.ctip figure { margin: 0; width: ${SIZE}px; text-align: center; font-size: 11px; line-height: 1.25; color: var(--dim, #8a91ab); }
.ctip figure.cur { color: var(--accent, #93a4ff); }
.ctip canvas { display: block; width: ${SIZE}px; height: ${SIZE}px; margin-bottom: 2px; }
@media (prefers-reduced-motion: reduce) { .ctip { transition: none; } }`;
  document.head.append(css);
  const num = v => String(+(+v).toFixed(2));

  window.ControlHelp = {
    loaded,
    text: (shader, name) => (HELP[shader] || {})[name],            // [sentence, needs], or null for a control without a function
    dead: (shader, name) => (HELP[shader] || {})[name] === null,
  };

  window.ControlTip = function (o) {
    const box = document.createElement('div'); box.className = 'ctip'; box.setAttribute('role', 'tooltip');
    let row = null, timer = 0, open = null, shutAt = -1e9, loop = 0, held = false;

    function close() {
      clearTimeout(timer); clearInterval(loop); timer = loop = 0;
      if (open) { open = null; shutAt = performance.now(); box.classList.remove('on'); box.remove(); o.stop && o.stop(); }
    }
    function mini(cv, rgb) {
      const L = o.leds(), n = L.length / 3, c = cv.getContext('2d'), W = cv.width, R = W * 0.44, [yaw, pitch] = o.view();
      const cy = Math.cos(yaw), sy = Math.sin(yaw), cp = Math.cos(pitch), sp = Math.sin(pitch), s = R * (n > 1500 ? 0.055 : 0.07);
      c.clearRect(0, 0, W, W);
      for (let i = 0; i < n; i++) {
        const x = L[i*3], y = L[i*3+1], z = L[i*3+2], y1 = sy * x + cy * y, y2 = cp * y1 - sp * z;
        if (y2 > -0.02) continue;                                  // the far side
        const r = rgb[i*3], g = rgb[i*3+1], b = rgb[i*3+2];
        c.fillStyle = r + g + b < 24 ? 'rgba(120,130,130,.16)' : `rgb(${r},${g},${b})`;
        c.fillRect(W / 2 + (cy * x - sy * y) * R - s / 2, W / 2 - (sp * y1 + cp * z) * R - s / 2, s, s);
      }
    }
    function place() {
      const r = row.getBoundingClientRect(), b = box.getBoundingClientRect(), H = innerHeight;
      const y = r.bottom + 6 + b.height <= H - 8 ? r.bottom + 6 : r.top - 6 - b.height >= 8 ? r.top - 6 - b.height : Math.max(8, H - 8 - b.height);
      box.style.top = y + 'px';
      box.style.left = Math.max(8, Math.min(r.left, innerWidth - 8 - b.width)) + 'px';
    }
    function show() {
      timer = 0;
      if (!row || !row.isConnected || (o.off && o.off())) return;
      const d = o.control(row); if (!d) return;
      const [text, need] = ControlHelp.text(d.shader, d.name) || ['', ''];
      const idle = !!(o.idle && o.idle(d.name));
      const caps = d.type === 'float' || (d.type === 'int' && !d.values) ? ['◀ ' + num(d.min), num(d.max) + ' ▶'] : d.type === 'bool' ? ['Off', 'On']
        : d.values && d.values.length <= 12 ? d.values.map((v, i) => (d.labels || [])[i] || String(v)) : [];
      if (!text && !idle && !caps.length) return;
      box.innerHTML = '';
      const p = (t, c) => { const e = document.createElement('p'); e.textContent = t; if (c) e.className = c; box.append(e); };
      if (text) p(text);
      if (need) p('Needs: ' + need, 'need' + (idle ? ' now' : '')); else if (idle) p('Changes nothing with the present settings.', 'need now');
      const pics = document.createElement('div'); pics.className = 'pics'; box.append(pics);
      document.body.append(box); open = d.name; place();
      requestAnimationFrame(() => box.classList.add('on'));
      let cvs = null, busy = false;
      const step = async () => {
        if (busy || open !== d.name) return;
        busy = true;
        try {
          const s = await o.shots(d.name);
          if (!s || open !== d.name || s.length !== caps.length) return;
          if (!cvs) {
            cvs = caps.map((t, i) => {
              const f = document.createElement('figure'), c = document.createElement('canvas'), k = Math.min(devicePixelRatio || 1, 2);
              c.width = c.height = Math.round(SIZE * k); f.append(c, t);
              const now = d.type === 'bool' ? i === (d.value ? 1 : 0) : d.values && String(d.values[i]) === String(d.value);
              if (now) f.className = 'cur';
              pics.append(f); return c;
            });
            place();
          }
          s.forEach((rgb, i) => mini(cvs[i], rgb));
        } catch (e) {} finally { busy = false; }
      };
      if (caps.length && !idle) { step(); loop = setInterval(step, 110); }
    }
    const at = e => { const r = e.target.closest && e.target.closest(o.row); return r && o.root.contains(r) ? r : null; };
    const arm = ms => { clearTimeout(timer); timer = setTimeout(show, ms); };
    o.root.addEventListener('pointermove', e => {
      if (e.pointerType === 'touch') return;
      const r = at(e);
      if (r !== row) { close(); row = r; }
      if (row && !open && !e.buttons) arm(performance.now() - shutAt < 600 ? AGAIN : WAIT);
    });
    o.root.addEventListener('pointerleave', e => { if (e.pointerType !== 'touch') { close(); row = null; } });
    // touch: hold the control's name; the slider itself stays free for dragging
    let px = 0, py = 0;
    addEventListener('pointerdown', e => {
      close(); held = false;
      const r = e.pointerType === 'touch' && e.target.tagName === 'LABEL' ? at(e) : null;
      if (r) { row = r; px = e.clientX; py = e.clientY; arm(PRESS); held = true; }
    }, true);
    addEventListener('pointermove', e => { if (held && timer && Math.hypot(e.clientX - px, e.clientY - py) > 8) { clearTimeout(timer); timer = 0; } }, true);
    addEventListener('pointerup', e => { if (e.pointerType === 'touch' && timer) { clearTimeout(timer); timer = 0; } }, true);
    addEventListener('pointercancel', () => { if (timer) { clearTimeout(timer); timer = 0; } }, true);
    o.root.addEventListener('contextmenu', e => { if (held && e.target.tagName === 'LABEL') e.preventDefault(); });
    o.root.addEventListener('click', e => { if (held && open && e.target.tagName === 'LABEL') e.preventDefault(); }, true);
    for (const ev of ['scroll', 'wheel', 'keydown', 'resize', 'blur']) addEventListener(ev, close, { capture: true, passive: true });
    return { close };
  };
})();

// ---------- a text field for shaders that show text ----------
// The text lives in ordinary float inputs mat_txt0, mat_txt1, ... (three characters each), so presets and the library store it
// like any other value. tools/make_ticker.py has the same list of characters: keep them the same.
(function () {
  const EXTRA = 'ÄÖÜäöüß€♥★→←●◆éèêàçñåøÅØÉ°¿¡';
  const SAME = { '❤': '♥', '♡': '♥', '⭐': '★', '☆': '★', '➡': '→', '⬅': '←', '•': '●', '“': '"', '”': '"', '„': '"', '‘': "'", '’': "'", '‚': "'", '´': "'", '–': '-', '—': '-', '…': '...', '\u00a0': ' ', '\n': ' ', ẞ: 'SS' };
  const num = ch => { const c = ch.charCodeAt(0); if (c >= 32 && c <= 126) return c - 31; const k = EXTRA.indexOf(ch); return k < 0 ? 0 : 96 + k; };
  const plain = t => { let o = ''; for (let ch of t.normalize('NFC').replace(/<3/g, '♥').replace(/->/g, '→').replace(/<-/g, '←')) { ch = SAME[ch] || ch; if (ch.length === 1 && !num(ch)) ch = ch.normalize('NFD')[0]; for (const q of ch) if (num(q)) o += q; } return o; };
  const pack = (t, words) => { const c = [...plain(t)].slice(0, words * 3).map(num), o = []; for (let i = 0; i < words; i++) o.push((c[3*i] || 0) + 128 * (c[3*i+1] || 0) + 16384 * (c[3*i+2] || 0)); return o; };
  const unpack = v => { let o = ''; for (const p of v) for (const d of [1, 128, 16384]) { const c = Math.floor(Math.round(p) / d) % 128; if (!c) return o; o += c < 96 ? String.fromCharCode(c + 31) : EXTRA[c - 96] || ''; } return o; };
  const css = document.createElement('style');
  css.textContent = `.txtrow { grid-template-columns: 1fr !important; gap: 4px !important; }
.txtrow input { width: 100%; min-width: 0; box-sizing: border-box; height: 34px; padding: 0 8px; font: inherit; font-size: 16px; color: var(--text, var(--fg, #dfeed5)); background: var(--bg, #0b0d14); border: 1px solid var(--accent, #75b54b); border-radius: 0; }`;   // below 16px iOS zooms the page
  document.head.append(css);
  const is = n => /^mat_txt\d+$/.test(n);
  // names: the inputs in order; get(name) -> value; set({name: value, ...}); cls: class of a row on this page
  function field({ names, get, set, cls }) {
    const row = document.createElement('div'), lab = document.createElement('label'), box = document.createElement('input');
    row.className = cls + ' txtrow'; lab.htmlFor = box.id = 'tickerText'; lab.textContent = 'Your text (up to ' + names.length * 3 + ' characters)';
    box.type = 'text'; box.autocomplete = 'off'; box.spellcheck = false; box.maxLength = names.length * 3; box.placeholder = 'Type here';
    lab.title = 'Also: <3 = ♥, -> = →, and ★ ● ◆ ä ö ü ß é €';
    row.append(lab, box);
    const now = () => names.map(n => +get(n) || 0);
    let edited = -1e9;
    const show = () => { const t = unpack(now()); if (plain(box.value) !== t) box.value = t; };
    box.addEventListener('input', () => { edited = performance.now(); const old = now(); const neu = {}; pack(box.value, names.length).forEach((v, i) => { neu[names[i]] = v; }); if (names.some((n, i) => neu[n] !== old[i])) set(neu); });
    box.addEventListener('keydown', e => { e.stopPropagation(); if (e.key === 'Enter' && !e.isComposing) box.blur(); });      // Space is Boost, letters steer the games
    show();
    const timer = setInterval(() => { if (!row.isConnected) return clearInterval(timer); if (document.activeElement !== box && performance.now() - edited > 1500) show(); }, 300);
    return row;
  }
  window.ControlText = { is, field, pack, unpack };
})();

// ---------- type a value: click the number next to a slider ----------
// Enter or a click elsewhere takes it, Esc leaves it as it was. Comma or point, limited to the slider's range.
// Works for every slider that has its number right behind it (.val in Pixelboss, output on the website).
(function () {
  const NUM = '.ctl input[type=range] + .val, .row input[type=range] + .val, .row input[type=range] + output';
  const css = document.createElement('style');
  css.textContent = `
:is(.ctl, .row) input[type=range] + :is(.val, output) { cursor: text; padding: 5px 0; }
:is(.ctl, .row) input[type=range] + :is(.val, output):hover { color: var(--accent, #93a4ff); text-decoration: underline dotted; text-underline-offset: 3px; }
input.numin { flex: none !important; width: 52px !important; min-width: 0 !important; height: 24px !important; margin: 0 !important; padding: 0 3px !important; justify-self: end; box-sizing: border-box;
  font-size: 12px !important; text-align: right; font-variant-numeric: tabular-nums; }
@media (pointer: coarse) { input.numin { font-size: 16px !important; height: 28px !important; } }   /* below 16px iOS zooms the page */`;
  document.head.append(css);

  document.addEventListener('pointerover', e => {
    const n = e.target.closest && e.target.closest(NUM);
    if (n && !n.title) n.title = 'Click to type a value';
  });
  document.addEventListener('click', e => {
    const out = e.target.closest && e.target.closest(NUM);
    if (!out) return;
    e.preventDefault();
    const r = out.previousElementSibling;
    if (r.disabled) return;
    const min = +r.min, max = +r.max, pct = out.textContent.includes('%') ? 100 : 1, was = String(parseFloat(out.textContent));
    const box = document.createElement('input');
    box.type = 'text'; box.className = 'numin'; box.autocomplete = 'off'; box.value = was;
    box.inputMode = min < 0 ? 'text' : 'decimal';                  // the phone's number pad has no minus
    box.setAttribute('aria-label', 'Value, ' + min * pct + ' to ' + max * pct);
    const shown = out.style.display;
    out.style.display = 'none'; out.after(box); box.focus(); box.select();
    let open = true;
    const close = take => {
      if (!open) return;
      open = false;
      const t = box.value.trim().replace(',', '.').replace(/\s*%$/, '');
      box.remove(); out.style.display = shown;
      if (!take || !r.isConnected || t === '' || t === was || !isFinite(+t)) return;
      let v = Math.min(max, Math.max(min, +t / pct));
      const step = r.getAttribute('step');
      if (+step >= 1 && Number.isInteger(+step)) v = Math.round(v);
      r.step = 'any'; r.value = v;                                 // exactly this value, not the slider's nearest step
      r.dispatchEvent(new Event('input', { bubbles: true }));
      if (step === null) r.removeAttribute('step'); else r.setAttribute('step', step);
    };
    box.addEventListener('keydown', k => {
      k.stopPropagation();                                         // Space is Boost, letters steer the games
      if (k.key === 'Enter') close(true); else if (k.key === 'Escape') close(false);
    });
    box.addEventListener('blur', () => close(true));
  });
})();

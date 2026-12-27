/* Tags, search, favourites and sorting above the shader buttons. Used by Pixelboss and droid.polydisco.com
   (web/tags.js is a copy made by tools/build.py). The tags are in shaders/tags.txt -> tags.json.

   ShaderTags.mount({ bar, list, sel, name, current, sorts, favKey, sortKey })
     bar      empty element for the tag buttons        list   element that holds the shader buttons
     sel      selector of a shader button in list      name   button -> shader name
     current  () -> name of the shader that is on      sorts  [[id, label], ...]: 'list' = as the page made it, 'new', 'az'
   Call refresh() after the page has rebuilt its buttons, mark() when another shader is on. */
window.ShaderTags = (() => {
  let O = null, T = { tags: [], shaders: {}, newest: [] }, btns = [], kids = [], shown = '';
  const on = new Set();
  let fav = new Set(), onlyFav = false, q = '', sort = '';
  const E = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text != null) e.textContent = text; return e; };
  const load = (k, d) => { try { return JSON.parse(localStorage.getItem(k)) ?? d; } catch (e) { return d; } };
  const save = (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} };
  const tagsOf = n => T.shaders[n] || [];

  document.head.appendChild(E('style', '', `
    .shtags { margin-bottom: 10px; }
    .shtags .r { display: flex; flex-wrap: wrap; gap: 6px; align-items: center; margin-bottom: 6px; }
    .shtags button { padding: 5px 9px; font-size: 13px; min-height: 30px; }
    .shtags button small { font-size: 11px; opacity: .65; margin-left: 5px; }
    .shtags button:disabled { opacity: .35; cursor: default; }
    .shtags input[type=search] { flex: 1 1 110px; min-width: 0; font: inherit; font-size: 13px; color: inherit; background: var(--panel2, var(--bg)); border: 1px solid var(--line); border-radius: 4px; padding: 5px 8px; min-height: 30px; }
    .shtags select { flex: 0 1 auto; width: auto; font-size: 13px; padding: 4px 6px; min-height: 30px; }
    .shtags .none { font-size: 13px; margin: 4px 0; }
    html[data-theme="40c3"] .shtags input[type=search], html[data-theme="40c3"] .shtags select { border-radius: 0; }
    .shfav::before { content: '★ '; font-size: .8em; }
    [data-shhide] { display: none !important; }`));

  // does a shader match, with one more tag tried out (for the numbers on the buttons)
  function match(n, extra) {
    if ((onlyFav || extra === '★') && !fav.has(n)) return false;
    const t = tagsOf(n);
    for (const x of on) if (!t.includes(x)) return false;
    if (extra && extra !== '★' && !t.includes(extra)) return false;
    return !q || n.toLowerCase().includes(q) || t.some(x => x.toLowerCase().startsWith(q));
  }
  const active = () => on.size > 0 || onlyFav || q !== '';

  function button(label, count, pressed, title, click) {
    const b = E('button', pressed ? 'on' : '', label);
    b.type = 'button'; b.title = title; b.setAttribute('aria-pressed', String(pressed));
    if (count != null) { b.appendChild(E('small', '', count)); b.disabled = !count && !pressed; }
    b.onclick = click; return b;
  }

  function mark() {
    if (!O || !O.star) return;
    const n = O.current(), f = fav.has(n), ok = btns.some(b => O.name(b) === n);
    O.star.disabled = !ok; O.star.textContent = f ? '★ Favourite' : '☆ Favourite';
    O.star.title = !ok ? 'Favourites work with the shaders in this list' : (f ? 'Take ' + n + ' out of' : 'Add ' + n + ' to') + ' the favourites (kept in this browser)';
  }

  function draw() {
    if (!O) return;
    const names = btns.map(O.name), num = x => names.filter(n => match(n, x)).length;
    const had = O.row.contains(document.activeElement) ? document.activeElement.dataset.k : null;
    O.row.textContent = '';
    const add = (k, b) => { b.dataset.k = k; O.row.appendChild(b); };
    add('★', button('★ Favourites', num('★'), onlyFav, 'Only your favourites (kept in this browser)', () => { onlyFav = !onlyFav; draw(); }));
    for (const [t, about] of T.tags) add(t, button(t, num(t), on.has(t), about, () => { on.has(t) ? on.delete(t) : on.add(t); draw(); }));
    if (active()) add('×', button('Clear', null, false, 'Show all shaders again', () => { on.clear(); onlyFav = false; q = ''; O.find.value = ''; draw(); }));
    if (had) { const b = [...O.row.children].find(x => x.dataset.k === had); if (b) b.focus(); }

    // order: 'list' puts back what the page made, with its empty places (pads of the MIDI controller)
    let order = kids;
    if (sort === 'az') order = btns.slice().sort((a, b) => O.name(a).localeCompare(O.name(b)));
    if (sort === 'new') { const at = n => { const i = T.newest.indexOf(n); return i < 0 ? 1e6 : i; }; order = btns.slice().sort((a, b) => at(O.name(a)) - at(O.name(b))); }
    const sig = sort + '|' + order.map(k => btns.includes(k) ? O.name(k) : '').join('|');
    if (sig !== shown) { shown = sig; for (const k of order) O.list.appendChild(k); }
    let left = 0;
    for (const k of kids) {
      const n = btns.includes(k) ? O.name(k) : null, ok = n == null ? !active() && sort === 'list' : match(n);
      k.toggleAttribute('data-shhide', !ok);
      if (n != null) { k.classList.toggle('shfav', fav.has(n)); if (ok) left++; }
    }
    O.none.hidden = left > 0 || !btns.length;
    mark();
  }

  function refresh() {
    if (!O) return;
    kids = [...O.list.children]; btns = kids.filter(k => k.matches(O.sel)); shown = '';
    draw();
  }

  function mount(o) {
    O = o; fav = new Set(load(o.favKey, [])); sort = load(o.sortKey, '');
    if (!o.sorts.some(s => s[0] === sort)) sort = o.sorts[0][0];
    o.bar.classList.add('shtags'); o.bar.textContent = '';
    o.row = E('div', 'r'); o.row.setAttribute('role', 'group'); o.row.setAttribute('aria-label', 'Filter shaders by tag');
    const r2 = E('div', 'r');
    o.find = E('input'); o.find.type = 'search'; o.find.placeholder = 'Search'; o.find.setAttribute('aria-label', 'Search shaders');
    o.find.oninput = () => { q = o.find.value.trim().toLowerCase(); draw(); };
    const s = E('select'); s.setAttribute('aria-label', 'Sort shaders');
    for (const [v, label] of o.sorts) { const x = E('option', '', label); x.value = v; s.appendChild(x); }
    s.value = sort; s.onchange = () => { sort = s.value; save(o.sortKey, sort); draw(); };
    o.star = E('button'); o.star.type = 'button';
    o.star.onclick = () => { const n = o.current(); if (!n) return; fav.has(n) ? fav.delete(n) : fav.add(n); save(o.favKey, [...fav]); draw(); };
    o.none = E('p', 'none', 'No shader matches.'); o.none.hidden = true;
    r2.append(o.find, s, o.star); o.bar.append(o.row, r2, o.none);
    refresh();
    fetch('tags.json').then(r => r.json()).then(j => { T = j; draw(); }).catch(() => {});
  }
  return { mount, refresh, mark };
})();

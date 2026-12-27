// Look of the control pages: "40c3" (the 40C3 Chaos Communication Congress style guide) or "classic".
// Loaded in <head> of every page, before anything is drawn, so the page never flashes in the other look.
// The choice is kept per browser (localStorage 'droid_theme'); the default is 40c3.
(function () {
  const KEY = 'droid_theme', THEMES = ['40c3', 'classic'], DEF = '40c3';
  let cur = DEF, cache = null;
  try { const t = localStorage.getItem(KEY); if (THEMES.includes(t)) cur = t; } catch (e) {}
  const root = document.documentElement;
  root.dataset.theme = cur;

  function apply() {
    root.dataset.theme = cur; cache = null;
    const m = document.querySelector('meta[name=theme-color]');
    if (m) m.setAttribute('content', cur === '40c3' ? '#010300' : '#0b0d14');
    dispatchEvent(new CustomEvent('droidtheme', { detail: cur }));
  }
  // canvas drawing reads its colours from the CSS variables --rgb-* ("r,g,b"), so both looks live in theme.css only
  function rgb() {
    if (cache) return cache;
    const cs = getComputedStyle(root), o = {};
    for (const n of ['text', 'dim', 'accent', 'warm', 'line', 'deep', 'stage', 'edge', 'unlit', 'label'])
      o[n] = (cs.getPropertyValue('--rgb-' + n) || '').trim() || '128,128,128';
    o.mono = (cs.getPropertyValue('--mono') || '').trim() || 'ui-monospace, Menlo, Consolas, monospace';
    o.sans = (cs.getPropertyValue('--sans') || '').trim() || 'sans-serif';
    return (cache = o);
  }
  window.DroidTheme = {
    THEMES,
    get: () => cur,
    set: t => { if (!THEMES.includes(t)) return; cur = t; try { localStorage.setItem(KEY, t); } catch (e) {} apply(); },
    toggle: () => window.DroidTheme.set(cur === '40c3' ? 'classic' : '40c3'),
    rgb,
    c: (n, a) => `rgba(${rgb()[n]},${a == null ? 1 : a})`,
  };
  addEventListener('storage', e => { if (e.key === KEY && THEMES.includes(e.newValue)) { cur = e.newValue; apply(); } });   // other windows follow
  addEventListener('DOMContentLoaded', apply);
})();

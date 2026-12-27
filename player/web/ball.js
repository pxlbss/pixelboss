// The ball, drawn from the player's LED output: shared by the control page preview and the viewer (/view).
// Same look as Droid_Sphere_Shader.html. Usage:
//   const ball = DroidBall(canvas, { storageKey: 'droid_view' });
//   ball.setInfo(info);  ball.status = status;  ball.start();
(function () {
  const VIEW_DEF = { led: 1.0, glow: 0.5, glowSize: 1.6, unlit: 0.55, edges: true };
  const LOOKS = {
    sharp: { led: 1.3, glow: 0, glowSize: 1, unlit: 0.4, edges: true },
    diffuse: { led: 0.6, glow: 0.55, glowSize: 2.6, unlit: 0.1, edges: false },
  };

  // colours come from the page's look (theme.js / theme.css); classic values if theme.js is missing
  const CLASSIC = { text: '230,232,241', warm: '255,184,107', deep: '8,10,16', stage: '11,13,22', edge: '120,130,170', unlit: '40,44,60', label: '235,238,250', mono: 'ui-monospace, Menlo, Consolas, monospace' };
  const pal = () => (window.DroidTheme ? window.DroidTheme.rgb() : CLASSIC);

  function DroidBall(cv, opt) {
    opt = opt || {};
    const sctx = cv.getContext('2d');
    const key = opt.storageKey || 'droid_view';
    const B = {
      cv, VIEW_DEF, LOOKS, VIEW: Object.assign({}, VIEW_DEF),
      yaw: 0.6, pitch: 0.25, auto: true, autoSpeed: 0.003, zoom: 1,
      colors: [], status: null,                 // status: the player's /api/status (Duo distance, solo panel)
      labels: () => false,                      // return true to draw the panel names
      onTap: null,                              // called with the panel name under a click (no drag)
    };
    let LEDP = null, PAN = null, PANELS = [], drag = null, DRAWN = [], NL = 30 * 64, NPAN = 30, TOP = 1.0;
    try { Object.assign(B.VIEW, JSON.parse(localStorage.getItem(key) || '{}')); } catch (e) {}
    B.saveView = () => { try { localStorage.setItem(key, JSON.stringify(B.VIEW)); } catch (e) {} };
    B.look = name => { Object.assign(B.VIEW, name === 'reset' ? VIEW_DEF : LOOKS[name]); B.saveView(); };

    B.setInfo = info => {
      LEDP = new Float32Array(info.flat || info.pos);
      PAN = info.pan ? new Float32Array(info.pan) : null;
      PANELS = info.panels || [];
      NL = LEDP.length / 3; NPAN = PANELS.length || 30; TOP = info.body && info.body.id !== 'droid' ? info.body.top : 1.0;
    };

    // ---------- turning by drag, start/stop by double-click, picking a panel by click ----------
    cv.onpointerdown = e => { drag = [e.clientX, e.clientY, B.yaw, B.pitch]; cv.setPointerCapture(e.pointerId); };
    cv.onpointermove = e => {
      if (!drag) return;
      B.yaw = drag[2] + (e.clientX - drag[0]) * 0.01;
      B.pitch = Math.max(-1.4, Math.min(1.4, drag[3] + (e.clientY - drag[1]) * 0.01));
      B.auto = false;
    };
    cv.onpointerup = e => {
      const moved = drag ? Math.hypot(e.clientX - drag[0], e.clientY - drag[1]) : 99;
      drag = null;
      if (moved < 6 && B.onTap) { const n = pick(e); if (n) B.onTap(n); }
    };
    cv.ondblclick = () => B.auto = !B.auto;

    function pick(e) {
      const r = cv.getBoundingClientRect(), k = cv.width / r.width;
      const mx = (e.clientX - r.left) * k, my = (e.clientY - r.top) * k;
      let best = null;
      for (const b of DRAWN) for (let p = 0; p < NPAN; p++) {
        const c = panelCentre(p), d = proj(c[0], c[1], c[2]); if (d[2] < 0.15) continue;
        const q = proj(c[0] + b.off[0], c[1] + b.off[1], c[2] + b.off[2]);
        const dist = Math.hypot(b.cx + q[0] * b.R - mx, b.cy + q[1] * b.R - my);
        if (dist < b.R * 0.4 && (!best || dist < best[0])) best = [dist, p];
      }
      return best ? PANELS[best[1]] : null;
    }

    function resize() {
      const r = cv.getBoundingClientRect(), d = Math.min(devicePixelRatio || 1, 2);
      const w = Math.round(r.width * d), h = Math.round(r.height * d);
      if (w && (cv.width !== w || cv.height !== h)) { cv.width = w; cv.height = h; }
    }
    addEventListener('resize', resize);
    if (window.ResizeObserver) new ResizeObserver(resize).observe(cv);

    function proj(x, y, z) {   // rotate around the vertical axis (z), then tilt
      const cy = Math.cos(B.yaw), sy = Math.sin(B.yaw), cp = Math.cos(B.pitch), sp = Math.sin(B.pitch);
      const x1 = cy * x - sy * y, y1 = sy * x + cy * y;
      const y2 = cp * y1 - sp * z, z2 = sp * y1 + cp * z;
      return [x1, -z2, -y2];                                   // screen x, screen y, depth (positive = front)
    }
    function panelCentre(p) {
      let x = 0, y = 0, z = 0;
      for (let k = 0; k < 4; k++) { x += PAN[p*12+k*3]; y += PAN[p*12+k*3+1]; z += PAN[p*12+k*3+2]; }
      return [x / 4, y / 4, z / 4];
    }
    function drawLabels(off, R, cx, cy) {
      const solo = B.status && B.status.solo;
      if (!PAN || !B.labels()) return;
      sctx.globalCompositeOperation = 'source-over';
      sctx.textAlign = 'center'; sctx.textBaseline = 'middle';
      const T = pal();
      sctx.font = `700 ${Math.round(R * 0.085)}px ${T.mono}`;
      sctx.lineWidth = Math.max(2, R * 0.018); sctx.lineJoin = 'round';
      for (let p = 0; p < NPAN; p++) {
        const c = panelCentre(p), d = proj(c[0], c[1], c[2])[2]; if (d < 0.15) continue;
        const q = proj(c[0] + off[0], c[1] + off[1], c[2] + off[2]), n = PANELS[p];
        const x = cx + q[0] * R, y = cy + q[1] * R, a = Math.min(1, 0.35 + d);
        sctx.strokeStyle = `rgba(${T.deep},${0.85 * a})`; sctx.strokeText(n, x, y);
        sctx.fillStyle = n === solo ? `rgb(${T.warm})` : `rgba(${T.label},${a})`; sctx.fillText(n, x, y);
      }
    }
    function drawBall(buf, off, R, cx, cy, occlude) {
      const V = B.VIEW, T = pal(), UNLIT = 'rgba(' + T.unlit + ',';
      DRAWN.push({ off, R, cx, cy });
      const P = (x, y, z) => proj(x + off[0], y + off[1], z + off[2]);
      sctx.globalCompositeOperation = 'source-over';
      if (occlude) {                                           // the near body hides what is behind it
        const c0 = P(0, 0, 0), gr = sctx.createRadialGradient(cx + c0[0] * R, cy + c0[1] * R, 0, cx + c0[0] * R, cy + c0[1] * R, R * 1.2);
        gr.addColorStop(0, `rgba(${T.stage},.94)`); gr.addColorStop(0.9, `rgba(${T.stage},.94)`); gr.addColorStop(1, `rgba(${T.stage},0)`);
        sctx.fillStyle = gr; sctx.beginPath(); sctx.arc(cx + c0[0] * R, cy + c0[1] * R, R * 1.2, 0, 6.283); sctx.fill();
      }
      const top = P(0, 0, TOP);                                // hanging cable
      sctx.strokeStyle = `rgba(${T.edge},.4)`; sctx.lineWidth = Math.max(1, R * 0.012);
      sctx.beginPath(); sctx.moveTo(cx + top[0] * R, cy + top[1] * R); sctx.lineTo(cx + top[0] * R, 0); sctx.stroke();
      if (V.edges && PAN) {                                    // panel edges (front only)
        sctx.lineWidth = Math.max(1, R * 0.004); sctx.strokeStyle = `rgba(${T.edge},.28)`;
        for (let p = 0; p < NPAN; p++) {
          const k4 = [0, 1, 2, 3], c = k4.map(k => P(PAN[p*12+k*3], PAN[p*12+k*3+1], PAN[p*12+k*3+2]));
          if (k4.reduce((s_, k) => s_ + proj(PAN[p*12+k*3], PAN[p*12+k*3+1], PAN[p*12+k*3+2])[2], 0) < 0) continue;
          sctx.beginPath(); c.forEach((q, i) => i ? sctx.lineTo(cx + q[0] * R, cy + q[1] * R) : sctx.moveTo(cx + q[0] * R, cy + q[1] * R)); sctx.closePath(); sctx.stroke();
        }
      }
      sctx.globalCompositeOperation = 'screen';                // LEDs
      const dot = R * 0.022;
      for (let i = 0; i < NL; i++) {
        const lx = LEDP[i*3], ly = LEDP[i*3+1], lz = LEDP[i*3+2];
        const face = proj(lx, ly, lz)[2]; if (face < 0.02) continue;
        const q = P(lx, ly, lz);
        const r = buf[i*3], gg = buf[i*3+1], b = buf[i*3+2], lum = (r + gg + b) / 765;
        const x = cx + q[0] * R, y = cy + q[1] * R, f = 0.45 + 0.55 * face;
        if (V.unlit > 0) { sctx.fillStyle = UNLIT + (V.unlit * f) + ')'; sctx.fillRect(x - dot * 0.6, y - dot * 0.6, dot * 1.2, dot * 1.2); }
        if (lum < 0.02) continue;
        if (V.glow > 0) { sctx.fillStyle = `rgba(${r},${gg},${b},${0.5 * V.glow * f / V.glowSize})`; sctx.beginPath(); sctx.arc(x, y, dot * V.glowSize * (1.0 + 1.2 * lum), 0, 6.283); sctx.fill(); }
        sctx.fillStyle = `rgba(${r},${gg},${b},${f})`; sctx.beginPath(); sctx.arc(x, y, dot * 0.55 * V.led, 0, 6.283); sctx.fill();
      }
      drawLabels(off, R, cx, cy);
    }

    function draw() {
      requestAnimationFrame(draw);
      resize();
      const W = cv.width, H = cv.height, colors = B.colors;
      sctx.globalCompositeOperation = 'source-over'; sctx.clearRect(0, 0, W, H);
      DRAWN = [];
      if (!LEDP || !colors.length) return;
      if (B.auto && !drag) B.yaw += B.autoSpeed;
      if (colors.length < 2) { const R = Math.min(W, H) * 0.4 * B.zoom; drawBall(colors[0], [0, 0, 0], R, W / 2, H / 2 + R * 0.06); return; }
      const v = (B.status && B.status.values) || {};
      const D = v.mat_duo_dist || 3, a = (v.mat_duo_angle || 0) * Math.PI / 180, ax = [Math.cos(a), Math.sin(a), 0];
      const R = Math.min(W * 0.92 / (D + 2.2), H * 0.36) * B.zoom, cx = W / 2, cy = H / 2 + R * 0.12;
      const balls = [['A', -1, colors[0]], ['B', 1, colors[1]]].map(([name, sg, buf]) => ({ name, buf, off: ax.map(x => x * sg * D / 2) }));
      balls.sort((p, q) => proj(...p.off)[2] - proj(...q.off)[2]);      // the far body first
      balls.forEach((b, k) => drawBall(b.buf, b.off, R, cx, cy, k > 0));
      sctx.globalCompositeOperation = 'source-over';
      const T = pal(); sctx.fillStyle = `rgba(${T.label},.55)`; sctx.font = `${Math.round(R * 0.13)}px ${T.mono}`; sctx.textAlign = 'center';
      for (const b of balls) { const q = proj(b.off[0], b.off[1], b.off[2] - 1.32); sctx.fillText('Sphere ' + b.name, cx + q[0] * R, cy + q[1] * R); }
    }

    function pullFrame() {                                     // the LED colours the player sends, ~20 times a second
      fetch('/api/frame').then(r => r.arrayBuffer()).then(b => {
        const c = [], u = new Uint8Array(b);
        for (let o = 0; o + NL * 3 <= u.length; o += NL * 3) c.push(u.subarray(o, o + NL * 3));
        B.colors = c;
      }).catch(() => {}).finally(() => setTimeout(pullFrame, document.hidden ? 1000 : 50));
    }

    B.start = () => { pullFrame(); draw(); };
    B.toggleFull = (el) => {
      el = el || cv;
      const fs = document.fullscreenElement || document.webkitFullscreenElement;
      if (fs) (document.exitFullscreen || document.webkitExitFullscreen).call(document);
      else (el.requestFullscreen || el.webkitRequestFullscreen).call(el);
    };
    return B;
  }
  window.DroidBall = DroidBall;
})();

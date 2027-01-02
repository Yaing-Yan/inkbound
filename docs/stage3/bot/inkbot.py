#!/usr/bin/env python3
"""自动游玩：读取游戏状态桥（window.__inkState），瞄准最近敌人、躲弹、走位。"""
import base64, json, os, socket, subprocess, sys, time, shutil, math

PORT = 2897
PROFILE = '/tmp/ink-ffprof-bot'
URL = 'http://127.0.0.1:8765/InkBound/Builds/WebGL/index.html'
PREFS = """
user_pref("webgl.force-enabled", true);
user_pref("gfx.webrender.all", true);
user_pref("gfx.webrender.software", true);
user_pref("browser.shell.checkDefaultBrowser", false);
user_pref("browser.startup.homepage_override.mstone", "ignore");
user_pref("layout.css.devPixelsPerPx", "1.0");
user_pref("marionette.port", %d);
""" % PORT


class M:
    def __init__(self):
        self.s = socket.create_connection(('127.0.0.1', PORT), timeout=60)
        self.b = b''; self.i = 0; self._recv()

    def _recv(self):
        while b':' not in self.b:
            c = self.s.recv(65536)
            if not c: raise RuntimeError('closed')
            self.b += c
        k = self.b.index(b':'); n = int(self.b[:k]); self.b = self.b[k+1:]
        while len(self.b) < n:
            c = self.s.recv(65536)
            if not c: raise RuntimeError('closed')
            self.b += c
        m = self.b[:n]; self.b = self.b[n:]
        return json.loads(m.decode())

    def cmd(self, name, p=None):
        self.i += 1
        d = json.dumps([0, self.i, name, p or {}]).encode()
        self.s.sendall(str(len(d)).encode() + b':' + d)
        while True:
            m = self._recv()
            if m[0] == 1 and m[1] == self.i:
                if m[2] is not None: raise RuntimeError('%s: %s' % (name, m[2]))
                return m[3]

    def shot(self, path):
        r = self.cmd('WebDriver:TakeScreenshot', {'full': False})
        with open(path, 'wb') as f:
            f.write(base64.b64decode(r.get('value') if isinstance(r, dict) else r))

    def script(self, js):
        return self.cmd('WebDriver:ExecuteScript', {'script': js, 'args': []}).get('value')

    def move(self, x, y):
        self.cmd('WebDriver:PerformActions', {'actions': [{
            'type': 'pointer', 'id': 'mouse', 'parameters': {'pointerType': 'mouse'},
            'actions': [{'type': 'pointerMove', 'duration': 0, 'x': int(x), 'y': int(y)}]}]})

    def down(self):
        self.cmd('WebDriver:PerformActions', {'actions': [{
            'type': 'pointer', 'id': 'mouse', 'parameters': {'pointerType': 'mouse'},
            'actions': [{'type': 'pointerDown', 'button': 0}]}]})

    def up(self):
        self.cmd('WebDriver:PerformActions', {'actions': [{
            'type': 'pointer', 'id': 'mouse', 'parameters': {'pointerType': 'mouse'},
            'actions': [{'type': 'pointerUp', 'button': 0}]}]})

    def key(self, k, down):
        self.cmd('WebDriver:PerformActions', {'actions': [{
            'type': 'key', 'id': 'kbd', 'actions': [{'type': 'keyDown' if down else 'keyUp', 'value': k}]}]})

    def click(self, x, y):
        self.cmd('WebDriver:PerformActions', {'actions': [{
            'type': 'pointer', 'id': 'mouse', 'parameters': {'pointerType': 'mouse'},
            'actions': [
                {'type': 'pointerMove', 'duration': 0, 'x': int(x), 'y': int(y)},
                {'type': 'pointerDown', 'button': 0},
                {'type': 'pause', 'duration': 60},
                {'type': 'pointerUp', 'button': 0},
            ]}]})


def parse(s):
    parts = s.split('|')
    px, py, hp = parts[0].split(',')[:3]
    enemies = []
    if len(parts) > 1 and parts[1]:
        for it in parts[1].split(';'):
            x, y, r, t = it.split(',')
            enemies.append((float(x), float(y), float(r), t))
    eb = []
    if len(parts) > 2 and parts[2]:
        for it in parts[2].split(';'):
            x, y, vx, vy = it.split(',')
            eb.append((float(x), float(y), float(vx), float(vy)))
    cs = cox = coy = 0.0
    if len(parts) > 3 and parts[3]:
        a, b, c = parts[3].split(',')
        cs, cox, coy = float(a) / 1000.0, float(b), float(c)
    return float(px), float(py), float(hp), enemies, eb, cs, cox, coy


shutil.rmtree(PROFILE, ignore_errors=True)
os.makedirs(PROFILE, exist_ok=True)
open(os.path.join(PROFILE, 'user.js'), 'w').write(PREFS)
env = dict(os.environ); env['LIBGL_ALWAYS_SOFTWARE'] = '1'
ff = subprocess.Popen(['firefox', '--marionette', '--no-remote', '--profile', PROFILE,
                       '--width', '1280', '--height', '800', 'about:blank'],
                      env=env, stdout=open('/tmp/ff-bot.log', 'w'), stderr=subprocess.STDOUT)
held = set()
try:
    m = None
    for _ in range(60):
        try:
            m = M(); break
        except Exception:
            time.sleep(1)
    m.cmd('WebDriver:NewSession', {'capabilities': {}})
    m.cmd('WebDriver:Navigate', {'url': URL})
    time.sleep(28)
    info = m.script("return {w: innerWidth, h: innerHeight};")
    w, h = info['w'], info['h']
    LW = 720.0 * w / h
    M0 = 36 if min(LW, 720) >= 620 else 18
    if LW >= 880:
        widths = [200, 128, 128, 150, 118]
        total = sum(widths) + 12 * 4
        sc = (LW - 2 * M0) / total if total > LW - 2 * M0 else 1
        total *= sc
        x0 = (LW - total) / 2
        y = 720 - M0 - 56 - 44
        m.click((x0 + 100 * sc) * w / LW, (y + 28) * h / 720)
    else:
        rows = 4
        rowH = min(54, max(36, (720 * 0.44) / rows - 9))
        gap2 = rowH * 0.22
        total2 = rows * rowH + (rows - 1) * gap2
        y2 = 720 - M0 - total2 - 22
        m.click(LW / 2 * w / LW, (y2 + rowH / 2) * h / 720)
    time.sleep(4.5)
    m.script("window.__inkBot = true;")
    m.down()
    t0 = time.time()
    shots = 0
    burst = False
    while time.time() - t0 < 200:
        st = m.script("return window.__inkState || '';")
        if not st:
            time.sleep(0.1)
            continue
        px, py, hp, enemies, eb, cs, cox, coy = parse(st)
        # ---- 瞄准：最近的 Boss 优先，否则最近敌人 ----
        target = None
        best = 1e9
        for (ex, ey, er, et) in enemies:
            d = math.hypot(ex - px, ey - py)
            if et in ('boss', 'shot', 'dragon'):
                d -= 400
            if d < best:
                best, target = d, (ex, ey)
        if target is not None:
            sx = (target[0] * cs + cox) * w / LW
            sy = (target[1] * cs + coy) * h / 720
            m.move(sx, sy)
        # ---- 躲弹 / 走位 ----
        vx = vy = 0.0
        danger = None
        for (bx, by, bvx, bvy) in eb:
            rx, ry = px - bx, py - by
            d = math.hypot(rx, ry)
            if d < 1e-3:
                continue
            closing = (bvx * rx + bvy * ry) / d
            if d < 150 and closing > 0:
                # 垂直于弹道逃离
                nx, ny = -bvy, bvx
                ln = math.hypot(nx, ny) or 1
                nx, ny = nx / ln, ny / ln
                if nx * rx + ny * ry < 0:
                    nx, ny = -nx, -ny
                wgt = (150 - d) / 150
                vx += nx * wgt
                vy += ny * wgt
                danger = 1
        if danger is None and enemies:
            for (ex, ey, er, et) in enemies:
                d = math.hypot(ex - px, ey - py)
                if d < er + 110:
                    vx += (px - ex) / max(d, 1)
                    vy += (py - ey) / max(d, 1)
        if danger is None and abs(vx) < 0.01 and abs(vy) < 0.01:
            vx = 640 - px
            vy = 360 - py
        keys = set()
        if vx > 0.15: keys.add('d')
        if vx < -0.15: keys.add('a')
        if vy > 0.15: keys.add('s')
        if vy < -0.15: keys.add('w')
        for k in list(held):
            if k not in keys:
                m.key(k, False); held.discard(k)
        for k in keys:
            if k not in held:
                m.key(k, True); held.add(k)
        # 技能卡：轮询按 Z/X/V
        if int(time.time() - t0) % 3 == 0:
            m.key('z', True); m.key('z', False)
        if not burst and any(t in ('boss', 'shot', 'dragon') for (_, _, _, t) in enemies):
            burst = True
            for k in range(14):
                m.shot('/tmp/intro-%02d.png' % k)
                time.sleep(0.12)
            print('intro burst', flush=True)
        time.sleep(0.03)
        if time.time() - t0 > shots * 4 + 2:
            shots += 1
            m.shot('/tmp/bot-%02d.png' % shots)
            print('shot', shots, round(time.time() - t0, 1), 'hp', hp, 'en', len(enemies), flush=True)
    m.up()
    print('done')
finally:
    for k in list(held):
        try: m.key(k, False)
        except Exception: pass
    ff.terminate()
    try: ff.wait(timeout=10)
    except Exception: ff.kill()

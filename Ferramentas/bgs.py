import math, random
from PIL import Image, ImageDraw
def hexc(h, a=255): return tuple(int(h[i:i+2], 16) for i in (1, 3, 5)) + (a,)
def grad(w, h, top, bot):
    im = Image.new('RGBA', (w, h)); t, b = hexc(top), hexc(bot)
    steps = 12   # faixas (visual pixel-art)
    for y in range(h):
        k = math.floor(y / h * steps) / (steps - 1)
        im.paste(tuple(int(t[i] + (b[i] - t[i]) * k) for i in range(3)) + (255,), (0, y, w, y + 1))
    return im
def cloud(d, x, y, s, col):
    for (dx, dy, r) in [(0, 0, 6), (8, -3, 8), (17, 0, 6), (9, 3, 6)]:
        d.ellipse([x + dx*s - r*s, y + dy*s - r*s, x + dx*s + r*s, y + dy*s + r*s], fill=col)
def castle(d, x0, base, col, scale=1.0, flag=None):
    s = scale
    def tower(x, w, h, cap=True):
        d.rectangle([x, base - h, x + w, base], fill=col)
        for i in range(int(w // 4) + 1):
            if i % 2 == 0: d.rectangle([x + i * 4, base - h - 4, x + i * 4 + 3, base - h], fill=col)
        if cap:
            d.polygon([(x - 2, base - h), (x + w / 2, base - h - w * 1.2), (x + w + 2, base - h)], fill=col)
            if flag:
                fx = x + w / 2
                d.line([(fx, base - h - w * 1.2), (fx, base - h - w * 1.2 - 10)], fill=col)
                d.polygon([(fx, base - h - w * 1.2 - 10), (fx + 8, base - h - w * 1.2 - 7), (fx, base - h - w * 1.2 - 4)], fill=flag)
    tower(x0, 18 * s, 70 * s)
    d.rectangle([x0 + 18 * s, base - 40 * s, x0 + 100 * s, base], fill=col)
    for i in range(int(82 * s // 6)):
        if i % 2 == 0: d.rectangle([x0 + 18 * s + i * 6, base - 40 * s - 5, x0 + 18 * s + i * 6 + 4, base - 40 * s], fill=col)
    tower(x0 + 45 * s, 22 * s, 95 * s)
    tower(x0 + 100 * s, 18 * s, 70 * s)
    # janelas acesas
    return
def tileable_hills(d, w, h, base, amp, period_mult, col, seed):
    rnd = random.Random(seed); ph = rnd.random() * 6.28
    for x in range(w):
        y = base - amp * (0.6 * math.sin(2 * math.pi * x / w * period_mult + ph) + 0.4 * math.sin(2 * math.pi * x / w * (period_mult * 2) + ph * 2))
        d.line([(x, int(y)), (x, h)], fill=col)

def jardim():
    far = grad(480, 270, '#5fb4f0', '#d6f0ff')
    d = ImageDraw.Draw(far)
    d.ellipse([380, 30, 420, 70], fill=hexc('#fff3b0'))
    rnd = random.Random(3)
    for i in range(6):
        cloud(d, rnd.randint(0, 460), rnd.randint(20, 120), rnd.choice([1, 1.4]), hexc('#ffffff'))
    tileable_hills(d, 480, 270, 215, 18, 2, hexc('#9fc8e8'), 1)
    mid = Image.new('RGBA', (320, 180), (0, 0, 0, 0)); d = ImageDraw.Draw(mid)
    castle(d, 90, 150, hexc('#7d8bc4'), 1.0, flag=hexc('#e04a5a'))
    tileable_hills(d, 320, 180, 150, 10, 2, hexc('#5aa65a'), 2)
    tileable_hills(d, 320, 180, 168, 6, 4, hexc('#3d8a44'), 5)
    return far, mid

def window(d, x, y, w, h, frame, glass, glass2=None):
    d.rectangle([x - 3, y, x + w + 3, y + h + 3], fill=frame)
    d.ellipse([x - 3, y - w / 2 - 3, x + w + 3, y + w / 2 + 3], fill=frame)
    d.rectangle([x, y, x + w, y + h], fill=glass)
    d.ellipse([x, y - w / 2, x + w, y + w / 2], fill=glass)
    if glass2:
        d.line([(x + w / 2, y - w / 2), (x + w / 2, y + h)], fill=frame, width=2)
        d.line([(x, y + h / 2), (x + w, y + h / 2)], fill=frame, width=2)

def stone_wall(im, base, mortar, rnd_seed, bw=24, bh=12, jitter=10):
    d = ImageDraw.Draw(im); rnd = random.Random(rnd_seed); w, h = im.size
    for row in range(h // bh + 1):
        off = bw // 2 if row % 2 else 0
        for col in range(-1, w // bw + 2):
            x = col * bw + off; y = row * bh
            c = hexc(base); j = rnd.randint(-jitter, jitter)
            c = tuple(max(0, min(255, c[i] + j)) for i in range(3)) + (255,)
            d.rectangle([x, y, x + bw - 2, y + bh - 2], fill=c)
    return im

def salao():
    far = Image.new('RGBA', (480, 270), hexc('#2a2438')); stone_wall(far, '#3a3350', '#221c30', 4)
    d = ImageDraw.Draw(far)
    for x in (60, 220, 380):
        window(d, x, 60, 44, 110, hexc('#1a1626'), hexc('#3e5aa8'), True)
        d.ellipse([x + 26, 75, x + 38, 87], fill=hexc('#e6ecff'))
    r, g, b, a = far.split(); far = Image.merge('RGBA', [c.point(lambda v: int(v * 0.6)) for c in (r, g, b)] + [a])
    mid = Image.new('RGBA', (320, 180), (0, 0, 0, 0)); d = ImageDraw.Draw(mid)
    for x in (40, 200):
        d.rectangle([x, 0, x + 26, 180], fill=hexc('#1c1828'))
        d.rectangle([x - 4, 0, x + 30, 8], fill=hexc('#1c1828'))
        d.rectangle([x - 4, 168, x + 30, 180], fill=hexc('#1c1828'))
        d.rectangle([x + 34, 20, x + 58, 80], fill=hexc('#8a1e2e'))
        d.polygon([(x + 34, 80), (x + 46, 92), (x + 58, 80)], fill=hexc('#8a1e2e'))
        d.rectangle([x + 42, 40, x + 50, 56], fill=hexc('#d9a83a'))
    return far, mid

def masmorra():
    far = Image.new('RGBA', (480, 270), hexc('#14111c')); stone_wall(far, '#1f1b2a', '#0e0c14', 7, jitter=6)
    d = ImageDraw.Draw(far)
    for x in (80, 300):
        d.rectangle([x, 70, x + 40, 110], fill=hexc('#0a0910'))
        for i in range(5): d.line([(x + 4 + i * 8, 70), (x + 4 + i * 8, 110)], fill=hexc('#3a3646'), width=2)
    mid = Image.new('RGBA', (320, 180), (0, 0, 0, 0)); d = ImageDraw.Draw(mid)
    for x in (0, 160):
        d.rectangle([x, 0, x + 20, 180], fill=hexc('#0c0a12'))
        d.rectangle([x + 140, 0, x + 160, 180], fill=hexc('#0c0a12'))
        d.pieslice([x + 10, -40, x + 150, 100], 0, 180, fill=hexc('#0c0a12'))
        d.pieslice([x + 22, -28, x + 138, 88], 0, 180, fill=(0, 0, 0, 0))
        for k in range(8):
            yy = 20 + k * 8
            d.ellipse([x + 70, yy, x + 76, yy + 7], outline=hexc('#2a2733'))
    return far, mid

def torre():
    far = grad(480, 270, '#0b0d2a', '#2d2b62')
    d = ImageDraw.Draw(far); rnd = random.Random(9)
    for i in range(120):
        x, y = rnd.randint(0, 479), rnd.randint(0, 269)
        c = rnd.choice(['#ffffff', '#c9d4ff', '#fff2b8'])
        d.point((x, y), fill=hexc(c))
        if rnd.random() < 0.1: d.point((x + 1, y), fill=hexc(c))
    d.ellipse([360, 40, 420, 100], fill=hexc('#f4f1d6')); d.ellipse([372, 50, 392, 66], fill=hexc('#dcd7b4'))
    mid = Image.new('RGBA', (256, 256), hexc('#2a1a18'))
    stone_wall(mid, '#4a2e2a', '#2a1a18', 11, bw=32, bh=16, jitter=8)
    r, g, b, a = mid.split()
    mid = Image.merge('RGBA', [c.point(lambda v: int(v * 0.62)) for c in (r, g, b)] + [a])
    d = ImageDraw.Draw(mid)
    for (x, y) in ((40, 60), (168, 188)):
        d.rectangle([x - 4, y - 4, x + 36, y + 68], fill=hexc('#2a1a18'))
        d.ellipse([x - 4, y - 24, x + 36, y + 16], fill=hexc('#2a1a18'))
        d.rectangle([x, y, x + 32, y + 64], fill=(0, 0, 0, 0))
        d.ellipse([x, y - 20, x + 32, y + 12], fill=(0, 0, 0, 0))
    return far, mid

def menu_bg():
    far, _ = jardim()
    d = ImageDraw.Draw(far)
    castle(d, 150, 250, hexc('#6a6fa8'), 1.8, flag=hexc('#e04a5a'))
    tileable_hills(d, 480, 270, 255, 8, 3, hexc('#4c9a50'), 8)
    return far

ALL = {}
for name, fn in [('jardim', jardim), ('salao', salao), ('masmorra', masmorra), ('torre', torre)]:
    f, m = fn(); ALL[f'fundo_{name}_longe'] = f; ALL[f'fundo_{name}_meio'] = m
ALL['fundo_menu'] = menu_bg()
if __name__ == '__main__':
    W = 480; y = 0
    out = Image.new('RGBA', (W * 2 + 10, 270 * 5 + 40), (255, 0, 255, 255))
    for i, n in enumerate(['jardim', 'salao', 'masmorra', 'torre']):
        f = ALL[f'fundo_{n}_longe'].copy(); m = ALL[f'fundo_{n}_meio']
        for k in range(0, 480, m.width):
            for j in ([270 - m.height] if n != 'torre' else range(0, 270, m.height)):
                f.alpha_composite(m, (k, j))
        out.paste(f, ((i % 2) * (W + 10), (i // 2) * 280))
    out.paste(ALL['fundo_menu'], (0, 560))
    out.save('prev_bg.png')

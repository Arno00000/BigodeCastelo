import os
RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
import os, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = RAIZ
ART = f'{ROOT}/Assets/Art'
def sp(folder, name): return Image.open(f'{ART}/{folder}/{name}.png').convert('RGBA')
def load(path):
    lines = open(path, encoding='utf-8').read().splitlines()
    meta = {}; i = 0
    while lines[i] != 'mapa:':
        k, v = lines[i].split('=', 1); meta[k] = v; i += 1
    return meta, [l for l in lines[i+1:] if l.strip()]
BG = {'jardim': (143, 211, 255), 'salao': (30, 26, 42), 'masmorra': (14, 12, 20), 'torre': (18, 20, 51)}
def render(path, out, scale=2):
    meta, g = load(path); t = meta['tema']
    H, W = len(g), len(g[0])
    im = Image.new('RGBA', (W * 16, H * 16), BG[t] + (255,))
    far = sp('Fundos', f'fundo_{t}_longe'); mid = sp('Fundos', f'fundo_{t}_meio')
    for x in range(0, W * 16, far.width):
        for y in range(0, H * 16, far.height): im.alpha_composite(far, (x, max(0, H*16 - far.height) if t != 'torre' else y))
    if t != 'torre':
        for x in range(0, W * 16, mid.width): im.alpha_composite(mid, (x, H * 16 - 24 - mid.height))
    else:
        for x in range(0, W * 16, mid.width):
            for y in range(0, H * 16, mid.height): im.alpha_composite(mid, (x, y))
    top = sp('Cenario', f'tile_{t}_topo'); fill = sp('Cenario', f'tile_{t}_terra'); clim = sp('Cenario', f'escalavel_{t}')
    objs = {'^': sp('Cenario', 'espinhos'), 'r': sp('Ratos', 'rato_correndo_0'), 'f': sp('Itens', 'peixe_0'), 'm': sp('Itens', 'leite'),
            's': sp('Inimigos', 'aranha_andando_0'), 'b': sp('Inimigos', 'morcego_voando_0'), 'P': sp('Gato', 'gato_parado_0'), '=': sp('Cenario', 'tabua'), 'H': clim}
    tall = {'k': sp('Cenario', 'estandarte_aceso_0'), 'D': sp('Cenario', 'porta_trancada')}
    rei = sp('Ratos', 'reirato_correndo_0').resize((22, 22), Image.NEAREST)
    plat = sp('Cenario', 'plataforma_movel')
    d = ImageDraw.Draw(im)
    for y in range(H):
        for x in range(W):
            c = g[y][x]; px, py = x * 16, y * 16
            if c == '#': im.alpha_composite(fill if (y > 0 and g[y-1][x] == '#') else top, (px, py))
            elif c in objs: im.alpha_composite(objs[c], (px, py))
            elif c in tall: im.alpha_composite(tall[c], (px, py - 16))
            elif c == 'R': im.alpha_composite(rei, (px - 3, py - 6))
            elif c in 'MV':
                im.alpha_composite(plat, (px, py))
                if c == 'M': d.line([(px + 8, py + 10), (px + 4 * 16 + 40, py + 10)], fill=(255, 220, 90, 255), width=1)
                else: d.line([(px + 24, py + 12), (px + 24, py - 5 * 16)], fill=(255, 220, 90, 255), width=1)
            elif c.isdigit():
                d.ellipse([px + 3, py + 3, px + 13, py + 13], fill=(255, 214, 64, 255)); d.text((px + 5, py + 2), c, fill=(0, 0, 0, 255))
    im = im.resize((im.width * scale, im.height * scale), Image.NEAREST)
    im.save(out)
    return meta, (W, H)
if __name__ == '__main__':
    os.makedirs(f'{ROOT}/Docs/Mapas', exist_ok=True)
    for i in range(1, 5):
        meta, size = render(f'{ROOT}/Assets/Resources/Fases/Fase{i}.txt', f'{ROOT}/Docs/Mapas/fase{i}_mapa.png')
        print(i, meta['nome'], size)

from PIL import Image
PAL = {
 '.': None,
 'k': (34, 24, 40, 255),     # contorno
 'o': (242, 140, 48, 255),   # laranja
 'd': (196, 92, 30, 255),    # listras
 'w': (255, 242, 222, 255),  # branco
 'p': (247, 150, 170, 255),  # rosa
 'g': (120, 214, 80, 255),   # olho verde
 'e': (20, 20, 30, 255),     # pupila
 'G': (110, 110, 128, 255),  # cinza rato
 'L': (160, 160, 178, 255),  # cinza claro
 'D': (70, 70, 88, 255),     # cinza escuro
 'y': (255, 214, 64, 255),   # amarelo/ouro
 'Y': (214, 160, 30, 255),   # ouro escuro
 'r': (214, 48, 64, 255),    # vermelho
 'R': (140, 24, 44, 255),    # vermelho escuro
 'b': (64, 140, 230, 255),   # azul
 'B': (36, 80, 160, 255),    # azul escuro
 'c': (120, 220, 255, 255),  # ciano claro
 'P': (120, 64, 160, 255),   # roxo
 'Q': (70, 36, 100, 255),    # roxo escuro
 'n': (130, 84, 50, 255),    # marrom madeira
 'N': (86, 52, 30, 255),     # marrom escuro
 'h': (176, 120, 72, 255),   # madeira clara
 's': (200, 200, 210, 255),  # prata
 'S': (130, 132, 148, 255),  # prata escura
 'v': (80, 170, 70, 255),    # verde folha
 'V': (40, 110, 50, 255),    # verde escuro
 'q': (40, 30, 50, 255),     # quase preto
 'W': (255, 255, 255, 255),
 'm': (236, 236, 244, 255),  # leite
 'f': (255, 150, 60, 255),   # fogo
 'F': (255, 230, 120, 255),  # fogo claro
}
def img(rows, pal=PAL):
    h = len(rows); w = max(len(r) for r in rows)
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    for y, r in enumerate(rows):
        for x, ch in enumerate(r):
            c = pal.get(ch)
            if c: im.putpixel((x, y), c)
    return im
def grid(text):
    rows = [r for r in text.strip('\n').split('\n')]
    return [r.split('|')[0].rstrip() if '|' in r else r for r in rows]
def sheet(images, scale=6, cols=8, bg=(90, 120, 150, 255)):
    w = max(i.width for i in images); h = max(i.height for i in images)
    rows = (len(images) + cols - 1) // cols
    out = Image.new('RGBA', ((w + 2) * cols * scale, (h + 2) * rows * scale), bg)
    for n, im in enumerate(images):
        x = (n % cols) * (w + 2) * scale + scale; y = (n // cols) * (h + 2) * scale + scale
        out.alpha_composite(im.resize((im.width * scale, im.height * scale), Image.NEAREST), (x, y))
    return out

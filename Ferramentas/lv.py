# Level authoring helpers (scratch). Grid y=0 is the TOP row.
class L:
    def __init__(s, w, h):
        s.w, s.h = w, h
        s.g = [['.' for _ in range(w)] for _ in range(h)]
        s.meta = {}
        s.hints = {}
    def put(s, x, y, c):
        assert 0 <= x < s.w and 0 <= y < s.h, (x, y, c)
        s.g[y][x] = c
    def rect(s, x0, x1, y0, y1, c='#'):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                s.put(x, y, c)
    def ground(s, x0, x1, top, c='#'):
        s.rect(x0, x1, top, s.h - 1, c)
    def clear(s, x0, x1, y0, y1):
        s.rect(x0, x1, y0, y1, '.')
    def row(s, x0, y, txt):
        for i, ch in enumerate(txt):
            if ch != ' ':
                s.put(x0 + i, y, ch)
    def col(s, x, y0, y1, c='H'):
        for y in range(y0, y1 + 1):
            s.put(x, y, c)
    def border(s):
        s.rect(0, 0, 0, s.h - 1); s.rect(s.w - 1, s.w - 1, 0, s.h - 1)
    def text(s):
        return '\n'.join(''.join(r) for r in s.g)
    def save(s, path):
        out = []
        for k, v in s.meta.items():
            out.append(f'{k}={v}')
        for k in sorted(s.hints):
            out.append(f'dica{k}={s.hints[k]}')
        out.append('mapa:')
        out.append(s.text())
        open(path, 'w', encoding='utf-8').write('\n'.join(out) + '\n')

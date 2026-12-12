from px import *
# Bigode - gato laranja, olhando para a direita. 16x16; pés na linha 15.
HEAD = [
"................",
"................",
"................",
"..........k...k.",
".........kpk.kpk",
".........koookok",
"........kooooook",
"........koegoegk",
"........kooowpwk",
".........kowwwk.",
]
def body(legs, tail):
    rows = [list(r) for r in HEAD] + [list('.' * 16) for _ in range(6)]
    # tronco
    b = [
    "..kddooooodok...",
    ".kooooooooook...",
    ".koowwwoooook...",
    "..kkkkkkkkkk....",
    ]
    for i, r in enumerate(b):
        for x, ch in enumerate(r):
            if ch != '.': rows[10 + i][x] = ch
    for (x, y, ch) in tail + legs:
        rows[y][x] = ch
    return [''.join(r) for r in rows]

TAIL_UP = [(0,6,'k'),(1,6,'k'),(0,7,'k'),(1,7,'o'),(2,7,'k'),(0,8,'k'),(1,8,'d'),(2,8,'k'),(1,9,'k'),(2,9,'o'),(3,9,'k'),(2,10,'k')]
TAIL_MID = [(0,7,'k'),(1,7,'k'),(0,8,'k'),(1,8,'o'),(2,8,'k'),(1,9,'k'),(2,9,'d'),(3,9,'k'),(2,10,'k')]
TAIL_RUN = [(0,9,'k'),(1,9,'k'),(2,9,'k'),(0,10,'k'),(1,10,'o'),(2,10,'d'),(1,11,'k'),(2,11,'k')]
def leg(x, y0, length, paw='w'):
    out = []
    for i in range(length - 1):
        out += [(x, y0 + i, 'o'), (x + 1, y0 + i, 'o')]
    out += [(x, y0 + length - 1, paw), (x + 1, y0 + length - 1, paw)]
    return out
def outline(rows):
    """adiciona contorno escuro em volta dos pixels opacos coloridos (exceto já-contorno)"""
    h, w = len(rows), len(rows[0]); g = [list(r) for r in rows]
    for y in range(h):
        for x in range(w):
            if rows[y][x] == '.':
                for dx, dy in ((1,0),(-1,0),(0,1),(0,-1)):
                    xx, yy = x+dx, y+dy
                    if 0 <= xx < w and 0 <= yy < h and rows[yy][xx] not in '.k':
                        g[y][x] = 'k'; break
    return [''.join(r) for r in g]
STAND = leg(3,13,3) + leg(9,13,3)
idle0 = outline(body(STAND, TAIL_UP))
idle1 = outline(body(STAND, TAIL_MID))
# piscar
idle2 = [r for r in idle0]; idle2[7] = idle2[7][:9] + 'oookookk'[0:0] + idle2[7][9:]
idle2 = [list(r) for r in idle0]
for x in (10, 11, 13, 14):
    idle2[7][x] = 'k'
idle2 = [''.join(r) for r in idle2]
W0 = leg(2,13,3) + leg(10,13,3)
W1 = leg(3,13,3) + leg(9,13,2) 
W2 = leg(4,13,3) + leg(8,13,3)
W3 = leg(3,13,2) + leg(9,13,3)
walk = [outline(body(W0, TAIL_UP)), outline(body(W1, TAIL_MID)), outline(body(W2, TAIL_UP)), outline(body(W3, TAIL_MID))]

def shift_rows(rows, dy):
    blank = '.' * 16
    if dy > 0: return [blank] * dy + rows[:-dy]
    return rows[-dy:] + [blank] * (-dy)

# corrida: corpo esticado e mais baixo
def run_frame(legs, up):
    rows = body([], TAIL_RUN)
    rows = shift_rows(rows, 1 if not up else 0)
    g = [list(r) for r in rows]
    for i in range(12, 16):
        for x in range(16): g[i][x] = '.' if i > (11 if not up else 12) + 0 and g[i][x] in 'w' else g[i][x]
    for (x, y, ch) in legs: g[y][x] = ch
    return outline([''.join(r) for r in g])
R0 = [(1,14,'o'),(0,14,'w'),(2,13,'o'),(12,13,'o'),(13,14,'o'),(14,14,'w')]
R1 = [(5,14,'o'),(5,15,'w'),(9,14,'o'),(9,15,'w')]
R2 = [(3,14,'o'),(2,15,'w'),(11,14,'o'),(12,15,'w')]
R3 = [(6,14,'o'),(7,15,'w'),(8,14,'o'),(8,15,'w')]
run = [run_frame(R0, True), run_frame(R1, False), run_frame(R2, True), run_frame(R3, False)]
jump = outline(body(leg(2,13,2) + leg(10,13,3), TAIL_RUN))
fall = outline(shift_rows(body(leg(3,13,3) + leg(9,13,3), TAIL_UP), -1))
hurt_rows = [list(r) for r in idle0]
for x in (10, 11, 13, 14): hurt_rows[7][x] = 'k'
hurt_rows[6][11] = 'k'; hurt_rows[6][13] = 'k'
hurt = [''.join(r) for r in hurt_rows]

# escalando: gato de costas
CLIMB0 = grid("""
................
................
....k......k....
...kpk....kpk...
...koookkoook...
...kodoooodok...
...koooooooook..
....kodddddok...
..kkooooooookk..
.kwkkoooooookwk.
..kkoooddoooo.k.
....kooooook....
...kwk.kkkkwk...
...kk.....kk....
..........kok...
...........kk...
""")
CLIMB1 = grid("""
................
................
....k......k....
...kpk....kpk...
...koookkoook...
...kodoooodok...
..koooooooook...
...kodddddok....
..kkoooooooookk.
.kwk.ooooooookwk
.k..oooddooookk.
....koooooook...
...kwkkkkk.kwk..
...kk.....kk....
...kok..........
...kk...........
""")
climb = [CLIMB0, CLIMB1]

FRAMES = {
 'gato_parado': [idle0, idle1, idle0, idle2],
 'gato_andando': walk,
 'gato_correndo': run,
 'gato_pulando': [jump],
 'gato_caindo': [fall],
 'gato_escalando': climb,
 'gato_dano': [hurt],
}
if __name__ == '__main__':
    ims = [img(f) for k in FRAMES for f in FRAMES[k]]
    sheet(ims, 8, 8).save('prev_gato.png')
    print(len(ims))

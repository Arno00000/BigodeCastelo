# Approximate platformer reachability checker that mirrors PlayerController physics.
import sys, math
from collections import deque
WALK, RUN = 4.5, 8.0
JUMP_V = 14.8
G_UP, G_DOWN, MAX_FALL = 34.3, 49.0, 18.0
CUT = 0.5
W, Hh = 0.75, 0.7       # player collider
DT = 1/120
COYOTE = 0.1

def load(path):
    lines = open(path, encoding='utf-8').read().splitlines()
    meta = {}; i = 0
    while lines[i] != 'mapa:':
        k, v = lines[i].split('=', 1); meta[k] = v; i += 1
    grid = [l for l in lines[i+1:] if l.strip()]
    return meta, grid

class Level:
    def __init__(s, grid):
        s.g = grid; s.h = len(grid); s.w = len(grid[0])
        assert all(len(r) == s.w for r in grid), 'ragged rows'
        s.extra = []   # extra solid rects (moving platform placements): (x0,y0,x1,y1, oneway)
    def ch(s, cx, row):
        if cx < 0 or cx >= s.w or row < 0: return '#'
        if row >= s.h: return '.'
        return s.g[row][cx]
    def ywor(s, row):   # bottom y of a row
        return s.h - row - 1
    def solid_boxes(s, x0, y0, x1, y1):
        """yield (bx0,by0,bx1,by1,oneway) overlapping region"""
        for cx in range(int(math.floor(x0)), int(math.floor(x1)) + 1):
            for wy in range(int(math.floor(y0)), int(math.floor(y1)) + 1):
                row = s.h - 1 - wy
                c = s.ch(cx, row)
                if c == '#': yield (cx, wy, cx+1, wy+1, False)
                elif c == '=': yield (cx, wy, cx+1, wy+1, True)
        for b in s.extra:
            if b[0] < x1 and b[2] > x0 and b[1] < y1 and b[3] > y0: yield b
    def hazard(s, x0, y0, x1, y1):
        for cx in range(int(math.floor(x0)), int(math.floor(x1)) + 1):
            for wy in range(int(math.floor(y0)), int(math.floor(y1)) + 1):
                if s.ch(cx, s.h-1-wy) == '^':
                    if x0 < cx+0.9 and x1 > cx+0.1 and y0 < wy+0.45 and y1 > wy: return True
        return False

def overlap(a0,a1,b0,b1): return a0 < b1 and a1 > b0

def simulate(L, x, y, vx, vy, hold_time, maxt=3.0, record=None):
    """x = center x, y = feet y. Returns (x, y) landing or None. hold_time: seconds jump held (None = no jump)."""
    t = 0.0; held = hold_time is not None and hold_time > 0; cut_done = False
    while t < maxt:
        if held and t >= hold_time:
            held = False
            if vy > 0 and not cut_done: vy *= CUT; cut_done = True
        g = G_UP if (vy > 0 and (held or cut_done)) else G_DOWN
        if vy > 0 and not held and not cut_done: g = G_UP
        vy -= g * DT
        vy = max(vy, -MAX_FALL)
        # x move
        nx = x + vx * DT
        for b in L.solid_boxes(nx - W/2, y+0.001, nx + W/2, y + Hh-0.001):
            if b[4]: continue
            if overlap(nx - W/2, nx + W/2, b[0], b[2]) and overlap(y+0.001, y+Hh-0.001, b[1], b[3]):
                nx = (b[0] - W/2 - 1e-4) if vx > 0 else (b[2] + W/2 + 1e-4); vx = 0
        x = nx
        ny = y + vy * DT
        landed = False
        for b in L.solid_boxes(x - W/2 + 0.001, ny, x + W/2 - 0.001, ny + Hh):
            if not (overlap(x - W/2+0.001, x + W/2-0.001, b[0], b[2]) and overlap(ny, ny+Hh, b[1], b[3])): continue
            if vy <= 0 and y >= b[3] - 1e-3:
                ny = b[3]; vy = 0; landed = True
            elif not b[4] and vy > 0:
                ny = b[1] - Hh - 1e-4; vy = 0; held = False; cut_done = True
        y = ny
        if record is not None: record.add((int(math.floor(x)), L.h-1-int(math.floor(y+0.35))))
        if L.hazard(x-W/2, y, x+W/2, y+Hh): return None
        if y < -2: return None
        if landed: return (x, y)
        t += DT
    return None

def node_of(L, x, y):
    return (int(math.floor(x)), L.h - 1 - int(round(y)))   # (col, standing row)

def check(path, allow_run=True, verbose=True):
    meta, grid = load(path)
    L = Level(grid)
    speeds = [WALK, RUN] if allow_run else [WALK]
    # moving platforms -> placements
    plats = []
    for row in range(L.h):
        for cx in range(L.w):
            c = grid[row][cx]
            if c in 'MV':
                yb = L.ywor(row)
                pl = []
                for k in range(0, 6 if c=='V' else 5):
                    if c == 'M': pl.append((cx + k, yb, cx + k + 3, yb + 1, False))
                    else: pl.append((cx, yb + k, cx + 3, yb + k + 1, False))
                plats.append(pl)
    start = None; targets = {}
    for row in range(L.h):
        for cx in range(L.w):
            c = grid[row][cx]
            if c == 'P': start = (cx, row)
            if c in 'rRDkfm': targets[(cx, row)] = c
    visited = set(); cells_touched = set()
    q = deque()
    def add(n):
        if n not in visited:
            visited.add(n); q.append(n)
    add(start)
    def on_ladder(cx, row): return L.ch(cx, row) == 'H'
    def ground_at(cx, row):
        below = L.ch(cx, row+1)
        if below in '#=': return True
        yb = L.ywor(row)
        for pl in plats:
            for b in pl:
                if b[0] <= cx < b[2] and abs(b[3] - yb) < 1e-6: return True
        return False
    while q:
        cx, row = q.popleft()
        x = cx + 0.5; y = L.ywor(row)
        cells_touched.add((cx, row))
        # walking
        for d in (-1, 1):
            nx = cx + d; c2 = L.ch(nx, row)
            if c2 not in '#' and L.ch(nx, row) != '^':
                if ground_at(nx, row): add((nx, row))
        # riding a platform: any placement of the same platform
        yb = L.ywor(row)
        for pl in plats:
            if any(b[0] <= cx < b[2] and abs(b[3]-yb) < 1e-6 for b in pl):
                for b in pl:
                    for px in range(int(b[0]), int(b[2])):
                        add((px, L.h - 1 - int(b[3])))
        # ladders: whole contiguous run
        if on_ladder(cx, row) or on_ladder(cx, row-1):
            r0 = row if on_ladder(cx,row) else row-1
            top = r0
            while on_ladder(cx, top-1): top -= 1
            bot = r0
            while on_ladder(cx, bot+1): bot += 1
            for rr in range(top, bot+1): cells_touched.add((cx, rr))
            # exits from each ladder cell + top clamp
            starts = [(cx+0.5, L.ywor(rr)) for rr in range(top, bot+1)]
            starts.append((cx+0.5, L.h - top - 0.35 - 0.35))   # center clamped at top edge
            for sx, sy in starts:
                for d in (-1, 1):
                    for sp in speeds:
                        for hold in (None, 0.25):
                            res = simulate(L, sx, sy, d*sp, JUMP_V if hold else 0, hold, record=cells_touched)
                            if res: add(node_of(L, *res))
            if ground_at(cx, bot): add((cx, bot))
        # jumps / falls from here, also from edge positions
        near = [b for pl in plats for b in pl if abs(b[0]-x) < 12 and abs(b[1]-y) < 12]
        cur = [b for b in near if b[0] <= cx < b[2] and abs(b[3]-yb) < 1e-6]
        configs = [[]] + [[b] for b in near if b not in cur]
        if cur: configs = [[cur[0]] + c for c in configs]
        for extra in configs:
            L.extra = extra
            for ox in (0.0, -0.3, 0.3):
                for d in (-1, 0, 1):
                    for sp in (speeds if d else [0]):
                        for hold in (0.05, 0.12, 0.25, 0.5):
                            res = simulate(L, x+ox, y+0.001, d*sp, JUMP_V, hold, record=cells_touched)
                            if res: add(node_of(L, *res))
            for d in (-1, 1):
                for sp in speeds:
                    if not ground_at(cx + d, row):
                        res = simulate(L, cx + 0.5 + d*0.8, y, d*sp, 0, None, record=cells_touched)
                        if res: add(node_of(L, *res))
            L.extra = []
    missing = []
    for (cx, row), c in targets.items():
        if c in 'rRDkm':
            # mice can be cornered anywhere on their floor segment: reachable if a standing node is on same row within the segment
            ok = (cx, row) in visited
            if not ok and c in 'rR':
                l = cx
                while ground_at(l-1, row) and L.ch(l-1,row) not in '#^': l -= 1
                r = cx
                while ground_at(r+1, row) and L.ch(r+1,row) not in '#^': r += 1
                ok = any((xx, row) in visited for xx in range(l, r+1))
            if not ok: missing.append((c, cx, row))
        elif c == 'f':
            if (cx, row) not in cells_touched and (cx, row) not in visited: missing.append((c, cx, row))
    if verbose:
        print(f"{path.split('/')[-1]} run={allow_run}: nodes={len(visited)} missing={missing}")
    return missing

if __name__ == '__main__':
    for p in sys.argv[1:]:
        check(p, True)

import os
RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
import numpy as np, wave, os, subprocess, random
SR = 32000
def note_hz(n): return 440.0 * 2 ** ((n - 69) / 12)   # MIDI
def osc(kind, freq, dur, duty=0.5):
    t = np.arange(int(SR * dur)) / SR
    if np.ndim(freq) == 0: ph = (freq * t) % 1.0
    else: ph = np.cumsum(freq) / SR % 1.0
    if kind == 'sq': return np.where(ph < duty, 1.0, -1.0)
    if kind == 'tri': return 4 * np.abs(ph - 0.5) - 1
    if kind == 'saw': return 2 * ph - 1
    if kind == 'sin': return np.sin(2 * np.pi * ph)
    raise ValueError
def noise(dur, seed=0):
    return np.random.RandomState(seed).uniform(-1, 1, int(SR * dur))
def env(n, a=0.005, d=0.05, s=0.6, r=0.05, total=None):
    total = total or n / SR
    t = np.arange(n) / SR
    e = np.ones(n) * s
    e[t < a] = t[t < a] / a
    m = (t >= a) & (t < a + d); e[m] = 1 - (1 - s) * (t[m] - a) / d
    rel = t > total - r; e[rel] *= np.clip((total - t[rel]) / r, 0, 1)
    return e
def sweep(f0, f1, dur): 
    n = int(SR * dur); return np.exp(np.linspace(np.log(f0), np.log(f1), n))
def save(path, x, vol=0.8):
    x = np.clip(x / (np.max(np.abs(x)) + 1e-9) * vol, -1, 1)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with wave.open(path, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes((x * 32767).astype(np.int16).tobytes())
def seq(*parts): return np.concatenate(parts)
def tone(kind, n, dur, vol=1.0, duty=0.5, **ek):
    x = osc(kind, note_hz(n), dur, duty); return x * env(len(x), **ek) * vol

OUT = RAIZ + '/Assets/Resources/Audio'
# ---------- SFX ----------
def sfx():
    s = {}
    f = sweep(320, 820, 0.16); x = osc('sq', f, 0.16, 0.25); s['sfx_pulo'] = x * env(len(x), 0.002, 0.05, 0.5, 0.06)
    x = seq(tone('sq', 84, 0.06, duty=0.25, r=0.01), tone('sq', 88, 0.06, duty=0.25, r=0.01), tone('sq', 91, 0.16, duty=0.25, r=0.1))
    sq = osc('sin', sweep(2400, 3400, 0.08), 0.08) * env(int(SR*0.08), 0.001, 0.02, 0.7, 0.03) * 0.6
    x[:len(sq)] += sq; s['sfx_rato'] = x
    s['sfx_peixe'] = seq(tone('sq', 83, 0.05, duty=0.5, r=0.01), tone('sq', 88, 0.14, duty=0.5, r=0.1))
    n = noise(0.3, 1) * env(int(SR*0.3), 0.001, 0.08, 0.2, 0.15)
    x = osc('sq', sweep(420, 120, 0.3), 0.3) * env(int(SR*0.3), 0.001, 0.1, 0.5, 0.1)
    s['sfx_dano'] = 0.6 * x + 0.5 * n
    x = osc('sin', sweep(180, 50, 0.18), 0.18) * env(int(SR*0.18), 0.001, 0.05, 0.6, 0.1)
    s['sfx_pisar'] = x + 0.3 * noise(0.18, 2) * env(int(SR*0.18), 0.001, 0.03, 0.1, 0.1)
    s['sfx_checkpoint'] = seq(*[tone('sq', n, 0.07, duty=0.5, r=0.02) for n in (72, 76, 79, 84)], tone('tri', 88, 0.3, r=0.25))
    clack = noise(0.05, 3) * env(int(SR*0.05), 0.001, 0.02, 0.2, 0.02)
    chord = sum(tone('tri', n, 0.6, r=0.4) for n in (67, 71, 74, 79)) / 3
    s['sfx_porta'] = seq(clack, np.zeros(int(SR*0.05)), chord)
    mel = [(72, .12), (72, .12), (72, .12), (79, .36), (77, .12), (79, .12), (84, .7)]
    lead = seq(*[tone('sq', n, d, duty=0.5, r=0.03) for n, d in mel])
    bass = seq(*[tone('tri', n, d, r=0.03) for n, d in [(48, .36), (55, .36), (53, .24), (48, .7)]])
    L = max(len(lead), len(bass)); lead = np.pad(lead, (0, L-len(lead))); bass = np.pad(bass, (0, L-len(bass)))
    s['sfx_vitoria'] = lead * 0.6 + bass * 0.6
    s['sfx_gameover'] = seq(*[tone('sq', n, 0.28, duty=0.5, r=0.05) for n in (67, 63, 60)], tone('tri', 55, 0.9, r=0.6))
    s['sfx_morte'] = osc('sq', sweep(700, 90, 0.7), 0.7, 0.5) * env(int(SR*0.7), 0.001, 0.1, 0.6, 0.3)
    s['sfx_leite'] = osc('tri', sweep(400, 1200, 0.3), 0.3) * env(int(SR*0.3), 0.01, 0.1, 0.6, 0.12)
    s['sfx_menu'] = tone('sq', 79, 0.05, duty=0.25, r=0.02)
    s['sfx_guincho'] = osc('sin', sweep(2600, 3600, 0.06), 0.06) * env(int(SR*0.06), 0.001, 0.02, 0.6, 0.02)
    s['sfx_aterrissar'] = noise(0.06, 5) * env(int(SR*0.06), 0.001, 0.02, 0.2, 0.03) * 0.5
    s['sfx_trancada'] = seq(tone('sq', 50, 0.08, duty=0.5, r=0.02), tone('sq', 47, 0.14, duty=0.5, r=0.05))
    for k, v in s.items(): save(f'{OUT}/{k}.wav', v, 0.75)
    return s

# ---------- música ----------
SCALES = {'maior': [0, 2, 4, 5, 7, 9, 11], 'menor': [0, 2, 3, 5, 7, 8, 10], 'harm': [0, 2, 3, 5, 7, 8, 11]}
def song(name, key, scale, bpm, chords, motif_a, motif_b, drums='pop', lead='sq', duty=0.5, seed=1, lead_oct=0, swing=0.0):
    """chords: list of scale degrees (0-based) per bar; motif: list of (step16_start, length16, degree_offset)"""
    sc = SCALES[scale]; beat = 60 / bpm; step = beat / 4
    bars = len(chords); total = bars * 16 * step
    N = int(SR * total) + SR
    out = np.zeros(N); bass = np.zeros(N); drm = np.zeros(N)
    def deg_to_midi(deg, base):
        o, i = divmod(deg, 7); return base + 12 * o + sc[i]
    root = key
    for b, ch in enumerate(chords):
        motif = motif_a if (b // 2) % 2 == 0 else motif_b
        if b == bars - 1: motif = motif_b
        for (st, ln, off) in motif:
            m = deg_to_midi(ch + off, root + 12 + 12 * lead_oct)
            t0 = (b * 16 + st) * step
            if swing and st % 2 == 1: t0 += step * swing
            d = ln * step * 0.92
            x = tone(lead, m, d, 0.5, duty=duty, a=0.004, d=0.06, s=0.55, r=0.03)
            i = int(t0 * SR); out[i:i+len(x)] += x
            if lead == 'sq':   # eco suave
                j = i + int(step * 3 * SR); out[j:j+len(x)] += 0.18 * x
        # baixo
        bpat = [(0, 4, 0), (4, 2, 0), (6, 2, 7), (8, 4, 0), (12, 2, 4), (14, 2, 7)] if drums != 'lento' else [(0, 8, 0), (8, 8, 4)]
        for (st, ln, off) in bpat:
            m = deg_to_midi(ch, root - 12) + (12 if off == 7 else 0) + (sc[(ch + 4) % 7] - sc[ch % 7] if off == 4 else 0)
            if off == 4: m = deg_to_midi(ch + 4, root - 12)
            if off == 7: m = deg_to_midi(ch, root - 12) + 12
            x = tone('tri', m, ln * step * 0.9, 0.7, a=0.003, d=0.05, s=0.8, r=0.02)
            i = int((b * 16 + st) * step * SR); bass[i:i+len(x)] += x
        # acompanhamento (arpejo suave)
        for k in range(8):
            m = deg_to_midi(ch + [0, 2, 4, 2][k % 4], root)
            x = tone('sq', m, step * 1.6, 0.12, duty=0.125, a=0.002, d=0.04, s=0.4, r=0.02)
            i = int((b * 16 + k * 2) * step * SR); out[i:i+len(x)] += x
        # bateria
        for s16 in range(16):
            i = int((b * 16 + s16) * step * SR)
            if drums == 'lento':
                if s16 in (0,):
                    k = osc('sin', sweep(120, 40, 0.25), 0.25) * env(int(SR*0.25), 0.001, 0.1, 0.3, 0.1); drm[i:i+len(k)] += 0.9 * k
                if s16 in (8,):
                    h = noise(0.12, s16 + b) * env(int(SR*0.12), 0.001, 0.04, 0.1, 0.06); drm[i:i+len(h)] += 0.25 * h
                continue
            if s16 % 4 == 0 and (drums == 'rapido' or s16 in (0, 8)):
                k = osc('sin', sweep(150, 45, 0.15), 0.15) * env(int(SR*0.15), 0.001, 0.05, 0.4, 0.08); drm[i:i+len(k)] += 0.9 * k
            if s16 in (4, 12):
                sn = noise(0.12, s16 * 7 + b) * env(int(SR*0.12), 0.001, 0.04, 0.2, 0.06); drm[i:i+len(sn)] += 0.45 * sn
            if s16 % 2 == 0:
                h = noise(0.03, s16 + b * 3) * env(int(SR*0.03), 0.001, 0.01, 0.1, 0.01); drm[i:i+len(h)] += 0.12 * h
    mix = 0.55 * out + 0.45 * bass + 0.5 * drm
    mix = mix[:int(SR * total)]
    # pequeno fade nas pontas p/ loop sem estalo
    f = int(SR * 0.01); mix[:f] *= np.linspace(0, 1, f); mix[-f:] *= np.linspace(1, 0, f)
    return mix

A_happy = [(0, 2, 4), (2, 2, 2), (4, 2, 0), (6, 2, 2), (8, 4, 4), (12, 2, 5), (14, 2, 4)]
B_happy = [(0, 3, 7), (3, 1, 6), (4, 2, 4), (6, 2, 2), (8, 6, 0), (14, 2, -1)]
A_regal = [(0, 4, 0), (4, 2, 4), (6, 2, 3), (8, 4, 4), (12, 4, 7)]
B_regal = [(0, 2, 7), (2, 2, 6), (4, 2, 4), (6, 2, 2), (8, 8, 4)]
A_dark = [(0, 6, 0), (6, 2, 2), (8, 6, 3), (14, 2, 1)]
B_dark = [(0, 4, 4), (4, 4, 3), (8, 8, 0)]
A_fast = [(0, 1, 0), (1, 1, 2), (2, 2, 4), (4, 1, 7), (5, 1, 4), (6, 2, 2), (8, 1, 0), (9, 1, 2), (10, 2, 4), (12, 2, 5), (14, 2, 4)]
B_fast = [(0, 2, 7), (2, 2, 6), (4, 2, 4), (6, 2, 6), (8, 4, 7), (12, 2, 4), (14, 2, 2)]
A_menu = [(0, 4, 4), (4, 2, 2), (6, 2, 4), (8, 6, 7), (14, 2, 4)]
B_menu = [(0, 4, 5), (4, 4, 4), (8, 8, 2)]
SONGS = {
 'musica_jardim': dict(key=60, scale='maior', bpm=132, chords=[0, 4, 5, 3, 0, 4, 3, 4] * 2, motif_a=A_happy, motif_b=B_happy, drums='pop', duty=0.25),
 'musica_castelo': dict(key=62, scale='menor', bpm=112, chords=[0, 5, 2, 6, 0, 5, 3, 4] * 2, motif_a=A_regal, motif_b=B_regal, drums='pop', duty=0.5),
 'musica_masmorra': dict(key=57, scale='harm', bpm=84, chords=[0, 5, 3, 4, 0, 5, 1, 4], motif_a=A_dark, motif_b=B_dark, drums='lento', lead='tri', lead_oct=0),
 'musica_torre': dict(key=64, scale='menor', bpm=150, chords=[0, 5, 6, 4, 0, 5, 3, 4] * 2, motif_a=A_fast, motif_b=B_fast, drums='rapido', duty=0.25),
 'musica_menu': dict(key=65, scale='maior', bpm=100, chords=[0, 2, 3, 4, 0, 2, 3, 4], motif_a=A_menu, motif_b=B_menu, drums='pop', lead='tri'),
}
def music():
    tmp = os.path.join(RAIZ, 'Temp', 'wav'); os.makedirs(tmp, exist_ok=True)
    for name, cfg in SONGS.items():
        x = song(name, **cfg)
        loop = np.concatenate([x, x]) if len(x) / SR < 20 else x
        save(f'{tmp}/{name}.wav', loop, 0.7)
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', f'{tmp}/{name}.wav', '-c:a', 'libvorbis', '-q:a', '4', f'{OUT}/{name}.ogg'], check=True)
        print(name, round(len(loop) / SR, 1), 's')
if __name__ == '__main__':
    sfx(); music()

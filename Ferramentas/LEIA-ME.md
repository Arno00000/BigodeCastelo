# Ferramentas

Scripts Python usados para criar os assets originais do jogo (Python 3 + Pillow + NumPy; ffmpeg para as trilhas .ogg).

| Script | O que faz |
|---|---|
| `cat.py`, `sprites.py`, `px.py` | Desenham os sprites em pixel art (gato, ratos, inimigos, itens, tiles, UI) a partir de mapas de pixels. |
| `bgs.py` | Gera os fundos em camadas (parallax) de cada área do castelo. |
| `audio.py` | Sintetiza os efeitos sonoros e compõe as 5 trilhas chiptune (melodia, baixo, arpejo e bateria). |
| `lv.py`, `levels.py` | Desenham as 4 fases e salvam os mapas em `Assets/Resources/Fases`. |
| `sim.py` | Validador: simula a física do gato (mesmos números do `PlayerController`) e confirma que todo rato, peixe, checkpoint e porta é alcançável, e que a Fase 2 exige correr. |
| `render_maps.py` | Gera as imagens dos mapas em `Docs/Mapas`. |

Uso: `python levels.py` e depois `python -c "import sim; sim.check('../Assets/Resources/Fases/Fase1.txt')"`.

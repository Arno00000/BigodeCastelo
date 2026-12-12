import os
RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from lv import L
import os
OUT = RAIZ + '/Assets/Resources/Fases'
os.makedirs(OUT, exist_ok=True)

# ---------------- FASE 1: O Jardim do Castelo (tutorial) ----------------
a = L(96, 16)
a.meta = dict(nome='O Jardim do Castelo', tema='jardim', musica='musica_jardim', velocidadeRato='3.2', fundo='fundo_jardim')
a.ground(0, 13, 13)
a.put(2, 12, 'P')
a.put(4, 12, '1'); a.hints[1] = 'Use A/D ou as SETAS para andar.'
a.row(7, 12, 'f.f.f')
a.ground(14, 23, 11)
a.put(11, 12, '2'); a.hints[2] = 'Aperte ESPAÇO para pular. Segure para pular mais alto!'
a.row(16, 9, 'f.f.f')
a.put(21, 10, 'm')
# pit 24-25
a.ground(26, 41, 13)
a.put(28, 12, '3'); a.hints[3] = 'Encoste nos ratos para pegá-los! A porta só abre com TODOS os ratos.'
a.put(31, 12, 'f'); a.put(36, 12, 'r')
a.ground(42, 61, 11)
a.put(39, 12, '4'); a.hints[4] = 'Cuidado com a aranha! Pule em cima dela para derrotá-la.'
a.put(51, 10, 's')
a.row(45, 8, '=====')
a.row(46, 7, 'f.f')
a.put(57, 10, 'k')
a.ground(62, 76, 6)
a.col(61, 4, 10)          # vinha: topo uma linha acima do muro
a.put(59, 10, '5'); a.hints[5] = 'Segure W ou SETA PARA CIMA na vinha para escalar.'
a.row(64, 5, 'f...f')
a.put(71, 5, 'r')
a.put(74, 5, 'f')
a.ground(77, 81, 13)
a.put(79, 12, 'r')
# pit 82-84
a.ground(85, 95, 13)
a.put(86, 12, '6'); a.hints[6] = 'Pegou todos os ratos? Entre na porta para seguir!'
a.put(91, 12, 'D')
a.row(80, 9, 'f')
a.border()
a.save(f'{OUT}/Fase1.txt')

# ---------------- FASE 2: O Grande Salão (correr + escalar) ----------------
b = L(124, 16)
b.meta = dict(nome='O Grande Salão', tema='salao', musica='musica_castelo', velocidadeRato='5.4', fundo='fundo_salao')
b.ground(0, 16, 13)
b.put(2, 12, 'P')
b.put(4, 12, '1'); b.hints[1] = 'Os ratos do salão são rápidos: segure SHIFT para CORRER!'
b.row(6, 12, 'f.f.f')
b.put(13, 12, 'r')         # rato encurralado contra o fosso
# fosso de 5: precisa correr
b.put(15, 12, '2'); b.hints[2] = 'Buraco largo! Corra (SHIFT) antes de pular para saltar mais longe.'
b.ground(22, 37, 13)
b.row(19, 9, 'f')
b.put(30, 12, 's')
# estante: plataformas de madeira (one-way) e tapeçaria
b.row(26, 10, '=====')
b.row(27, 9, 'f.f')
b.ground(38, 49, 7)         # parede alta
b.col(37, 6, 12)            # tapeçaria
b.put(34, 12, '3'); b.hints[3] = 'Dica: as plataformas de madeira podem ser atravessadas por baixo. Para descer, segure S e aperte ESPAÇO.'
b.row(40, 6, 'f.r.f.f')
b.put(48, 6, 'k')
# descida e fosso com espinho-livre
b.ground(50, 55, 10)
b.put(53, 9, 's')
b.ground(61, 68, 10)        # fosso 56-60 (5): correr
b.row(57, 6, 'f.f.f')
b.put(64, 9, 'm')
b.ground(69, 84, 13)
b.row(71, 10, '====')
b.row(78, 10, '====')
b.row(72, 8, 'f')
b.row(79, 8, 'f')
b.put(76, 12, 'r')
b.put(82, 12, 's')
b.put(84, 12, 'k')
# torre interna com escada
b.ground(86, 99, 5)
b.col(85, 4, 12)
b.ground(85, 85, 13)
b.row(88, 4, 'f.f.f')
b.put(95, 4, 'r')
b.row(100, 7, '===')
b.ground(105, 123, 13)      # fosso 100-104 com plataforma no meio
b.put(101, 6, 'f')
b.put(108, 12, 'r')
b.put(112, 12, 's')
b.put(118, 12, 'D')
b.put(106, 12, '4'); b.hints[4] = 'Quase lá! Pegue todos os ratos para destrancar a porta.'
b.border()
b.save(f'{OUT}/Fase2.txt')

# ---------------- FASE 3: A Masmorra (espinhos, morcegos, plataformas móveis) ----------------
c = L(132, 16)
c.meta = dict(nome='A Masmorra', tema='masmorra', musica='musica_masmorra', velocidadeRato='5.4', fundo='fundo_masmorra')
c.ground(0, 14, 13)
c.put(2, 12, 'P')
c.put(4, 12, '1'); c.hints[1] = 'Espinhos machucam! Pule por cima deles.'
c.row(8, 12, '^^')
c.row(7, 9, 'f.f.f')
c.ground(15, 30, 13)
c.row(15, 12, '^^^')        # espinhos logo após a beirada
c.put(22, 12, 'r')
c.put(27, 7, 'b')
c.row(24, 12, '^')
c.put(19, 9, 'f')
# fosso largo com plataforma móvel horizontal
c.put(29, 12, '2'); c.hints[2] = 'Suba na plataforma móvel e espere o momento certo.'
c.put(32, 12, 'M')          # move 4 para a direita
c.row(33, 10, 'f.f')
c.ground(41, 52, 13)
c.put(45, 12, 's')
c.put(50, 12, 'k')
c.row(41, 12, '.')
# corredor com morcegos e corrente
c.ground(53, 66, 7)
c.col(52, 6, 12)
c.row(55, 6, 'f.r..f')
c.put(60, 3, 'b')
c.row(63, 6, '^^')
c.ground(67, 70, 10)
c.row(67, 9, 'f')
# poço com espinhos no fundo e plataforma vertical
c.ground(71, 78, 15)
c.row(71, 14, '^^^^^^^^')
c.put(74, 12, 'V')          # sobe 4
c.ground(79, 90, 6)
c.row(81, 5, 'f.r.f')
c.put(88, 5, 'k')
c.put(86, 2, 'b')
c.ground(90, 96, 11)
c.put(94, 10, 'm')
c.ground(97, 104, 13)
c.row(97, 12, '..^^..')
c.put(101, 8, 'b')
c.ground(105, 131, 13)
c.put(109, 12, 'r')
c.put(113, 12, 's')
c.row(116, 12, '^^')
c.row(116, 10, '===')
c.row(117, 9, 'f')
c.put(121, 12, 'r')
c.put(126, 12, 'D')
c.put(118, 12, '3'); c.hints[3] = 'Use tudo que aprendeu: correr, pular e escalar!'
c.border()
c.save(f'{OUT}/Fase3.txt')


# ---------------- FASE 4: A Torre do Rei Rato (vertical, tudo junto) ----------------
d = L(34, 60)
d.meta = dict(nome='A Torre do Rei Rato', tema='torre', musica='musica_torre', velocidadeRato='5.6', fundo='fundo_torre')
d.ground(1, 32, 56)                       # F0  (em pé: 55)
d.put(3, 55, 'P')
d.put(5, 55, '1'); d.hints[1] = 'A Torre! Suba até o topo e capture o REI RATO.'
d.row(7, 55, 'f.f')
d.row(14, 55, '^^')
d.put(22, 55, 'r'); d.row(25, 55, 'f.f.f'); d.put(20, 52, 'b')
d.col(11, 47, 55)                         # corda F0 -> F1
d.rect(12, 32, 49, 50)                    # F1 (em pé: 48)
d.put(14, 48, 'k'); d.put(20, 48, 's'); d.row(23, 48, 'f.f'); d.put(29, 48, 'm')
d.row(27, 46, '===')                      # escada de tábuas F1 -> F2
d.row(23, 43, '===')
d.put(28, 45, 'f'); d.put(24, 42, 'f')
d.rect(1, 21, 42, 43)                     # F2 (em pé: 41)
d.put(8, 41, 'r'); d.row(12, 41, 'f.f.f'); d.put(13, 38, 'b')
d.row(8, 40, 'V')                          # plataforma vertical F2 -> F3 (sobe 5)
d.row(4, 41, '^^'); d.put(28, 39, 'b')
d.put(18, 41, '2'); d.hints[2] = 'Plataformas sobem e descem: pule no momento certo!'
d.rect(12, 32, 35, 36)                    # F3 (em pé: 34)
d.put(14, 34, 'k'); d.row(18, 34, '^^'); d.put(26, 34, 'r'); d.row(28, 34, 'f.f')
d.col(22, 26, 34)                         # corda F3 -> F4
d.rect(1, 21, 28, 29)                     # F4 (em pé: 27)
d.put(10, 27, 's'); d.row(3, 27, 'f.f'); d.row(13, 27, '^^'); d.put(15, 24, 'b'); d.row(16, 27, 'f.f')
d.row(4, 25, '===')                       # tábuas F4 -> F5
d.row(8, 22, '===')
d.put(5, 24, 'f'); d.put(9, 21, 'f')
d.rect(12, 32, 21, 22)                    # F5 (em pé: 20)
d.put(13, 20, 'k'); d.put(20, 20, 'r'); d.row(27, 20, '^'); d.put(30, 20, 'm'); d.row(16, 20, 'f'); d.row(23, 20, 'f')
d.put(23, 19, 'V')                        # plataforma vertical F5 -> F6
d.rect(1, 21, 14, 15)                     # F6 (em pé: 13)
d.put(12, 13, 's'); d.put(16, 10, 'b'); d.row(15, 13, '^^'); d.row(3, 13, 'f.f.f')
d.col(9, 5, 13)                           # corda F6 -> F7
d.rect(10, 32, 7, 8)                      # F7 topo (em pé: 6)
d.put(12, 6, '3'); d.hints[3] = 'Ali está o Rei Rato! Encurrale-o e pegue-o!'
d.put(20, 6, 'R'); d.row(15, 6, 'f'); d.row(25, 6, 'f')
d.put(31, 6, 'D')
d.border()
d.rect(0, 33, 0, 0)                       # teto
d.save(f'{OUT}/Fase4.txt')

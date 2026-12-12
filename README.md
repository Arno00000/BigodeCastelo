# 🐱 Bigode e o Castelo dos Ratos

Jogo de plataforma 2D feito na **Unity** com **C#** para a disciplina de Game Development (Prof. Vitor Vieira).

**Autor:** André Vitor de Oliveira Cirino (RA 119010)
Você controla **Bigode**, o gato guardião do Castelo de Pedravelha, e precisa caçar todos os ratos que invadiram o castelo, do jardim até a torre do **Rei Rato**.

![Mapa da Fase 1](Docs/Mapas/fase1_mapa.png)

---

## História

Numa noite de lua cheia, o Rei Rato liderou uma invasão ao Castelo de Pedravelha. Os ratos se espalharam pelo jardim, pelo Grande Salão, pela masmorra e pela torre, e trancaram as portas atrás de si. A Rainha conta com Bigode, o gato laranja de olhar afiado, para caçar cada um deles. Só quando todos os ratos de uma ala são pegos é que a porta para a próxima se abre. No topo da torre, o próprio Rei Rato espera.

## Objetivo

Em cada fase, **pegue todos os ratos** para destrancar a porta de saída e entre nela. Na última fase, encurrale e capture o **Rei Rato**.

## Mecânicas

| Mecânica | Como funciona |
|---|---|
| **Andar / correr** | Aceleração e desaceleração suaves. Correr (SHIFT) quase dobra a velocidade e aumenta o alcance do pulo. A partir da Fase 2 os ratos são mais rápidos que o gato andando, então correr é obrigatório. |
| **Pular** | Pulo de altura variável (segure para subir mais), *coyote time* (ainda dá para pular logo depois de sair da beirada) e *buffer* (o pulo apertado um pouco antes de tocar o chão é registrado). Cair é mais rápido que subir, para um pulo mais firme. **Pulo duplo:** aperte de novo no ar para um segundo impulso (recarrega ao tocar o chão, agarrar uma corda ou pisar num inimigo). |
| **Escalar** | Vinhas (jardim), tapeçarias (salão), correntes (masmorra) e cordas (torre). W/S sobe e desce; ESPAÇO salta da corda. |
| **Tábuas** | Plataformas de madeira atravessáveis por baixo. Para descer, use S + ESPAÇO. |
| **Plataformas móveis** | Horizontais e verticais. O gato é levado junto. |
| **Ratos (IA)** | Passeiam pela plataforma e fogem guinchando quando o gato chega perto. Nunca caem: ao chegar a uma borda, parede ou espinho, ficam encurralados, tremem e tentam passar pelo gato. |
| **Inimigos** | Aranhas patrulham o chão e morcegos voam em ondas. Pule em cima deles para derrotá-los; encostar de lado causa dano. |
| **Vida** | 3 corações por vida e **7 vidas** (é um gato, afinal). O dano empurra o gato e dá alguns instantes de invencibilidade. Cair num buraco custa uma vida. |
| **Checkpoints** | Os estandartes do castelo acendem e salvam o ponto de renascimento. |
| **Itens** | Peixe vale +10 pontos, e pegar todos os peixes de uma fase dá +1 vida. O leite recupera um coração. |
| **Pontuação** | Rato +100, Rei Rato +500, aranha +50, morcego +75, bônus de fase +500. O recorde fica salvo. |

## Controles

| Ação | Teclado | Controle |
|---|---|---|
| Andar | A / D ou ← / → | Analógico / direcional |
| Correr | SHIFT (ou J / X) | X / RB / RT |
| Pular / pulo duplo | ESPAÇO (ou K / Z), aperte de novo no ar | A |
| Escalar | W / S ou ↑ / ↓ | Analógico / direcional |
| Descer da tábua | S + ESPAÇO | baixo + A |
| Pausa | ESC ou P | START |
| Liga/desliga música | M | — |
| Confirmar no menu | ENTER | A |

## Fases (dificuldade crescente)

| # | Fase | O que ensina / cobra | Ratos |
|---|---|---|---|
| 1 | **O Jardim do Castelo** | Tutorial: andar, pular, pegar ratos lentos, primeira aranha, primeira vinha, checkpoint e porta. Dá para terminar sem correr. | 3 |
| 2 | **O Grande Salão** | Correr vira obrigatório: ratos rápidos e buracos de 5 tiles. Tapeçarias altas e tábuas atravessáveis. | 5 |
| 3 | **A Masmorra** | Espinhos, morcegos, plataformas móveis horizontal e vertical. Exige combinar corrida, pulo e escalada. | 5 |
| 4 | **A Torre do Rei Rato** | Fase vertical com 8 andares ligados por cordas, escadas de tábuas e elevadores. Junta tudo e termina no Rei Rato. | 4 + Rei |

Os mapas completos estão em [`Docs/Mapas`](Docs/Mapas). Cada fase é um arquivo de texto em `Assets/Resources/Fases/`, e um script do editor transforma esse texto na cena (veja a legenda em `LevelData.cs`).

## Como abrir e rodar

1. Instale o **Unity Hub** e a **Unity 6.3 LTS** (com *Windows Build Support*, que vem marcado por padrão no Windows). O código também compila na 2022.3 LTS.
2. No Unity Hub: **Add → Add project from disk** e escolha esta pasta.
3. Na primeira abertura, o script `Assets/Editor/ConstrutorDoJogo.cs` roda sozinho e:
   * configura os sprites (pixel art, 16 px por unidade, filtro *Point*);
   * cria tiles, animações (*Animation Clips* e *Animator Controllers*) e prefabs em `Assets/Gerado`;
   * gera as cenas `Menu`, `Fase1`…`Fase4` e `Final` em `Assets/Scenes` e coloca todas no Build;
   * exporta o executável em `Build/BigodeCastelo/`, cria o `.zip` de entrega em `Build/` e tira prints automáticos em `Prints/`.
4. Para jogar no editor: abra `Assets/Scenes/Menu.unity` e aperte ▶ Play.

O menu **Bigode** na barra da Unity repete qualquer etapa: *Construir TUDO*, *Construir cenas*, *Gerar executável*, *Tirar prints*.

**Executável:** `Build/BigodeCastelo/BigodeCastelo.exe` (ou o arquivo `Build/BigodeCastelo_Windows.zip`).
**Prints automáticos:** rode `BigodeCastelo.exe -prints "C:\caminho\Prints"`. O jogo percorre o menu, as fases e a tela final, salva os PNGs e fecha sozinho.

## Estrutura do projeto

```
Assets/
  Art/            sprites originais (gato, ratos, inimigos, itens, tiles, fundos, UI)
  Fonts/          Press Start 2P e Pixelify Sans (licença OFL)
  Resources/
    Audio/        trilhas (.ogg) e efeitos sonoros (.wav)
    Fases/        Fase1.txt … Fase4.txt (mapas em texto)
  Scripts/
    Core/         GameManager, AudioManager, GameInput, Rb2DExtensions
    Level/        LevelManager, LevelData (leitor dos mapas)
    Player/       PlayerController (movimento), PlayerHealth (dano/vidas)
    Characters/   Rato (IA de fuga), Inimigo, PatrulhaChao, PatrulhaVoo, SensorBorda
    World/        Coletavel, Perigo, Checkpoint, Porta, PlataformaMovel, Escalavel, DicaTrigger
    Camera/       CameraFollow (suavização, antecipação, tremor), Parallax
    FX/           Efeitos (partículas de feedback), Particula
    UI/           HUD, MenuPrincipal, TelaFinal, DesfileMenu
    Util/         CapturaDeTelas (modo de prints)
  Editor/         ConstrutorDoJogo (gera cenas, prefabs, animações e o build)
Docs/             mapas das fases e relatório
Ferramentas/      scripts Python que geraram a arte, o áudio e os mapas, e validam as fases
Prints/           capturas de tela do jogo (geradas pelo modo -prints)
```

### Arquitetura em uma frase por peça

* **GameManager** (persistente entre cenas): vidas, pontos, fase atual, recorde e troca de cenas.
* **LevelManager** (um por fase): conta ratos e peixes, abre a porta, faz o renascimento e conclui a fase.
* **PlayerController**: lê os comandos no `Update` e aplica a física no `FixedUpdate`, com uma máquina de estados (`Parado, Andando, Correndo, Pulando, Caindo, Escalando, Dano`) que comanda o Animator.
* **HUD**: lê o estado do jogo a cada quadro e anima os contadores quando eles mudam.
* **AudioManager**: um canal de música e um *pool* de canais de efeitos, com variação de tom.

## Áudio

Cinco trilhas chiptune originais (menu, jardim, salão, masmorra e torre), cada uma com o clima da sua área, e efeitos para pulo, aterrissagem, pegar rato, guincho de fuga, peixe, leite, dano, morte, pisar no inimigo, checkpoint, porta trancada/aberta, vitória e fim de jogo.

## Créditos

* **Arte, animações, trilha sonora, efeitos sonoros, fases e código:** originais, criados para este projeto. A arte e o áudio foram gerados por código; os scripts estão em `Ferramentas/`.
* **Fontes** (SIL Open Font License 1.1; as licenças estão em `Assets/Fonts`):
  * *Press Start 2P*, de CodeMan38
  * *Pixelify Sans*, de Stefie Justprince
* Feito com Unity e C#.

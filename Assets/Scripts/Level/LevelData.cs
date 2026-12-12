using System.Collections.Generic;
using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Lê um arquivo de fase em texto (Assets/Resources/Fases/FaseN.txt).
    /// O cabeçalho tem linhas "chave=valor" e depois de "mapa:" vem a grade ASCII.
    ///
    /// Legenda do mapa:
    ///  #  bloco sólido          =  tábua (atravessável por baixo)   H  vinha/corda/tapeçaria (escalável)
    ///  ^  espinhos              r  rato                              R  Rei Rato
    ///  f  peixe (pontos)        m  leite (recupera 1 coração)        s  aranha (patrulha no chão)
    ///  b  morcego (voa)         k  estandarte (checkpoint)           D  porta de saída
    ///  P  início do gato        M  plataforma móvel horizontal       V  plataforma móvel vertical
    ///  1..9  dica de tutorial (texto em "dicaN=")
    /// </summary>
    public class LevelData
    {
        public string nome = "Fase";
        public string tema = "jardim";
        public string musica = "musica_jardim";
        public string fundo = "fundo_jardim";
        public float velocidadeRato = 4f;
        public readonly Dictionary<int, string> dicas = new Dictionary<int, string>();
        public string[] linhas = new string[0];

        public int Largura { get { return linhas.Length > 0 ? linhas[0].Length : 0; } }
        public int Altura { get { return linhas.Length; } }

        public static LevelData Ler(string texto)
        {
            LevelData d = new LevelData();
            string[] todas = texto.Replace("\r", "").Split('\n');
            bool noMapa = false;
            List<string> mapa = new List<string>();
            foreach (string bruta in todas)
            {
                if (noMapa)
                {
                    if (bruta.Length > 0) mapa.Add(bruta);
                    continue;
                }
                string l = bruta.Trim();
                if (l.Length == 0) continue;
                if (l == "mapa:") { noMapa = true; continue; }
                int eq = l.IndexOf('=');
                if (eq <= 0) continue;
                string chave = l.Substring(0, eq).Trim();
                string valor = l.Substring(eq + 1).Trim();
                switch (chave)
                {
                    case "nome": d.nome = valor; break;
                    case "tema": d.tema = valor; break;
                    case "musica": d.musica = valor; break;
                    case "fundo": d.fundo = valor; break;
                    case "velocidadeRato":
                        float v;
                        if (float.TryParse(valor, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v))
                            d.velocidadeRato = v;
                        break;
                    default:
                        if (chave.StartsWith("dica"))
                        {
                            int n;
                            if (int.TryParse(chave.Substring(4), out n)) d.dicas[n] = valor;
                        }
                        break;
                }
            }
            // garante linhas do mesmo tamanho
            int largura = 0;
            foreach (string m in mapa) largura = Mathf.Max(largura, m.Length);
            d.linhas = new string[mapa.Count];
            for (int i = 0; i < mapa.Count; i++) d.linhas[i] = mapa[i].PadRight(largura, '.');
            return d;
        }

        /// <summary>Caractere na coluna x, linha y (y = 0 é a linha de CIMA do arquivo). Fora do mapa = vazio.</summary>
        public char Em(int x, int y)
        {
            if (y < 0 || y >= Altura || x < 0 || x >= Largura) return '.';
            return linhas[y][x];
        }

        /// <summary>Converte (coluna, linha do arquivo) para a célula do Tilemap (y cresce para cima).</summary>
        public Vector3Int Celula(int x, int y) { return new Vector3Int(x, Altura - 1 - y, 0); }

        /// <summary>Centro da célula em coordenadas de mundo (1 tile = 1 unidade).</summary>
        public Vector3 Centro(int x, int y) { return new Vector3(x + 0.5f, Altura - 1 - y + 0.5f, 0f); }
    }
}

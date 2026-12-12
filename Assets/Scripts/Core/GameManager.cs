using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bigode
{
    /// <summary>
    /// Estado global da partida (vidas, pontos, fase atual). Sobrevive à troca de
    /// cenas com DontDestroyOnLoad e é criado sob demanda na primeira vez em que
    /// alguém pede GameManager.Instance — por isso qualquer cena pode ser aberta
    /// e testada direto no editor.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const int VidasIniciais = 7;   // gatos têm sete vidas :)
        public const string CenaMenu = "Menu";
        public const string CenaFinal = "Final";
        public static readonly string[] Fases = { "Fase1", "Fase2", "Fase3", "Fase4" };
        const string ChaveRecorde = "bigode_recorde";

        static GameManager instancia;
        public static GameManager Instance
        {
            get
            {
                if (instancia == null)
                {
                    GameObject go = new GameObject("GameManager");
                    instancia = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go);
                }
                return instancia;
            }
        }

        public int Vidas { get; private set; }
        public int Pontos { get; private set; }
        public int FaseAtual { get; private set; }
        public int Recorde { get { return PlayerPrefs.GetInt(ChaveRecorde, 0); } }
        public bool NovoRecorde { get; private set; }

        int pontosNoInicioDaFase;

        void Awake()
        {
            if (instancia != null && instancia != this) { Destroy(gameObject); return; }
            instancia = this;
            Vidas = VidasIniciais;
            FaseAtual = -1;
        }

        /// <summary>Chamado pelo LevelManager de cada fase ao iniciar.</summary>
        public void RegistrarFase(int indice)
        {
            if (FaseAtual != indice)
            {
                FaseAtual = indice;
                pontosNoInicioDaFase = Pontos;
            }
        }

        public void NovoJogo()
        {
            Vidas = VidasIniciais;
            Pontos = 0;
            NovoRecorde = false;
            CarregarFase(0);
        }

        public void CarregarFase(int indice)
        {
            Time.timeScale = 1f;
            FaseAtual = indice;
            pontosNoInicioDaFase = Pontos;
            SceneManager.LoadScene(Fases[indice]);
        }

        public void ProximaFase()
        {
            int proxima = FaseAtual + 1;
            if (proxima < Fases.Length) CarregarFase(proxima);
            else
            {
                SalvarRecorde();
                Time.timeScale = 1f;
                SceneManager.LoadScene(CenaFinal);
            }
        }

        /// <summary>Recomeça a fase atual (pelo menu de pausa). Desfaz os pontos ganhos nela.</summary>
        public void ReiniciarFase()
        {
            Pontos = pontosNoInicioDaFase;
            CarregarFase(Mathf.Max(0, FaseAtual));
        }

        /// <summary>Depois do Fim de Jogo: as sete vidas voltam e a fase recomeça.</summary>
        public void TentarNovamente()
        {
            Vidas = VidasIniciais;
            ReiniciarFase();
        }

        public void IrParaMenu()
        {
            SalvarRecorde();
            Time.timeScale = 1f;
            SceneManager.LoadScene(CenaMenu);
        }

        /// <summary>Tira uma vida. Retorna true se ainda sobrou alguma.</summary>
        public bool PerderVida()
        {
            Vidas = Mathf.Max(0, Vidas - 1);
            if (Vidas == 0) SalvarRecorde();
            return Vidas > 0;
        }

        public void GanharVida() { Vidas = Mathf.Min(99, Vidas + 1); }

        public void AdicionarPontos(int quantidade) { Pontos = Mathf.Max(0, Pontos + quantidade); }

        public void SalvarRecorde()
        {
            if (Pontos > Recorde)
            {
                PlayerPrefs.SetInt(ChaveRecorde, Pontos);
                PlayerPrefs.Save();
                NovoRecorde = true;
            }
        }
    }
}

using System.Collections;
using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Regras de UMA fase: conta ratos e peixes, abre a porta quando todos os ratos
    /// forem pegos, cuida do checkpoint/renascimento, da morte por queda e da
    /// conclusão da fase. As referências e totais são preenchidos pelo construtor
    /// de cenas (Editor/ConstrutorDoJogo.cs).
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Dados da fase")]
        public int indiceFase;
        public string nomeFase = "Fase";
        public string musica = "musica_jardim";
        public float velocidadeRatos = 4f;
        public int totalRatos;
        public int totalPeixes;
        public int bonusConclusao = 500;

        [Header("Referências")]
        public PlayerController jogador;
        public Porta porta;
        public CameraFollow cameraJogo;
        public Rect limites;
        public Vector3[] pontosDePrint;

        public int RatosPegos { get; private set; }
        public int PeixesPegos { get; private set; }
        public int InimigosDerrotados { get; set; }
        public bool FaseConcluida { get; private set; }
        public bool FimDeJogo { get; private set; }
        public bool AvancoConfirmado { get; set; }
        public int RatosRestantes { get { return Mathf.Max(0, totalRatos - RatosPegos); } }

        Vector3 pontoRespawn;

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            GameManager.Instance.RegistrarFase(indiceFase);
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start()
        {
            if (jogador != null) pontoRespawn = jogador.transform.position;
            if (cameraJogo != null && jogador != null)
            {
                cameraJogo.alvo = jogador.transform;
                cameraJogo.limites = limites;
                cameraJogo.Encaixar();
            }
            AudioManager.Instance.TocarMusica(musica);
            if (HUD.Instance != null) HUD.Instance.MostrarTitulo("FASE " + (indiceFase + 1), nomeFase);
        }

        void Update()
        {
            if (FaseConcluida || FimDeJogo || jogador == null) return;
            if (jogador.transform.position.y < limites.yMin - 2f)
            {
                PlayerHealth vida = jogador.GetComponent<PlayerHealth>();
                if (vida != null && !vida.Morto) vida.Morrer(true);
            }
        }

        public void RatoPego(Rato rato)
        {
            RatosPegos++;
            GameManager.Instance.AdicionarPontos(rato.pontos);
            if (RatosPegos >= totalRatos)
            {
                if (porta != null && !porta.Aberta)
                {
                    porta.Abrir();
                    if (HUD.Instance != null) HUD.Instance.MostrarDica("Todos os ratos foram pegos! A porta se abriu!", 3.5f);
                }
            }
            else if (HUD.Instance != null)
            {
                int faltam = RatosRestantes;
                HUD.Instance.MostrarDica(faltam == 1 ? "Falta só 1 rato!" : "Faltam " + faltam + " ratos!", 2f);
            }
        }

        public void PeixeColetado() { PeixesPegos++; }

        public void DefinirRespawn(Vector3 posicao) { pontoRespawn = posicao; }

        public void JogadorMorreu() { StartCoroutine(RotinaMorte()); }

        IEnumerator RotinaMorte()
        {
            yield return new WaitForSeconds(1.4f);
            if (GameManager.Instance.PerderVida())
            {
                PlayerHealth vida = jogador.GetComponent<PlayerHealth>();
                jogador.Renascer(pontoRespawn);
                if (vida != null) vida.Restaurar();
                if (cameraJogo != null) cameraJogo.Encaixar();
            }
            else
            {
                FimDeJogo = true;
                AudioManager.Instance.PararMusica();
                AudioManager.Instance.Tocar("sfx_gameover");
                if (HUD.Instance != null) HUD.Instance.MostrarFimDeJogo(GameManager.Instance.Pontos);
            }
        }

        public void ConcluirFase()
        {
            if (FaseConcluida || FimDeJogo) return;
            FaseConcluida = true;
            jogador.Congelar();
            AudioManager.Instance.PararMusica();
            AudioManager.Instance.Tocar("sfx_vitoria");
            bool todosPeixes = totalPeixes > 0 && PeixesPegos >= totalPeixes;
            if (todosPeixes) GameManager.Instance.GanharVida();
            GameManager.Instance.AdicionarPontos(bonusConclusao);
            if (HUD.Instance != null)
                HUD.Instance.MostrarFaseConcluida(RatosPegos, totalRatos, PeixesPegos, totalPeixes, bonusConclusao, todosPeixes);
            StartCoroutine(RotinaProximaFase());
        }

        IEnumerator RotinaProximaFase()
        {
            float t = 0f;
            AvancoConfirmado = false;
            while (t < 5f && !AvancoConfirmado)
            {
                t += Time.unscaledDeltaTime;
                if (t > 0.8f && GameInput.ConfirmarPressionado()) AvancoConfirmado = true;
                yield return null;
            }
            GameManager.Instance.ProximaFase();
        }
    }
}

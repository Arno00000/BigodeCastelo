using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bigode
{
    /// <summary>
    /// Interface durante a fase: corações, vidas, ratos, peixes e pontos, mensagens
    /// de tutorial, título da fase, textos flutuantes ("+100") e os painéis de
    /// pausa, fase concluída e fim de jogo. Os contadores "pulam" quando mudam.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        public static HUD Instance { get; private set; }

        [Header("Contadores")]
        public Image[] coracoes;
        public Sprite coracaoCheio;
        public Sprite coracaoVazio;
        public Text txtVidas;
        public Text txtRatos;
        public Text txtPeixes;
        public Text txtPontos;
        public RectTransform grupoCoracoes;
        public RectTransform grupoVidas;
        public RectTransform grupoRatos;
        public RectTransform grupoPeixes;
        public RectTransform grupoPontos;

        [Header("Mensagens")]
        public CanvasGroup grupoTitulo;
        public Text txtTitulo;
        public Text txtSubtitulo;
        public GameObject caixaDica;
        public Text txtDica;
        public RectTransform camadaFlutuante;
        public Font fonte;

        [Header("Painéis")]
        public GameObject painelPausa;
        public GameObject painelFimDeJogo;
        public GameObject painelConcluida;
        public Text txtFimDeJogo;
        public Text txtConcluida;
        public Button btnContinuar;
        public Button btnReiniciar;
        public Button btnMenuPausa;
        public Button btnTentarDeNovo;
        public Button btnMenuFim;
        public Button btnAvancar;

        class Flutuante { public RectTransform rt; public Text txt; public Vector3 mundo; public float t; public Color cor; }
        readonly List<Flutuante> flutuantes = new List<Flutuante>();
        int ultVida = -1, ultVidas = -1, ultRatos = -1, ultPeixes = -1, ultPontos = -1;
        float timerDica, timerTitulo;
        bool pausado;
        PlayerHealth vidaGato;

        void Awake()
        {
            Instance = this;
            if (painelPausa != null) painelPausa.SetActive(false);
            if (painelFimDeJogo != null) painelFimDeJogo.SetActive(false);
            if (painelConcluida != null) painelConcluida.SetActive(false);
            if (caixaDica != null) caixaDica.SetActive(false);
            if (grupoTitulo != null) grupoTitulo.alpha = 0f;

            Ligar(btnContinuar, AlternarPausa);
            Ligar(btnReiniciar, delegate { Clique(); GameManager.Instance.ReiniciarFase(); });
            Ligar(btnMenuPausa, delegate { Clique(); GameManager.Instance.IrParaMenu(); });
            Ligar(btnTentarDeNovo, delegate { Clique(); GameManager.Instance.TentarNovamente(); });
            Ligar(btnMenuFim, delegate { Clique(); GameManager.Instance.IrParaMenu(); });
            Ligar(btnAvancar, delegate { Clique(); if (LevelManager.Instance != null) LevelManager.Instance.AvancoConfirmado = true; });
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        static void Ligar(Button b, UnityEngine.Events.UnityAction acao)
        {
            if (b != null) b.onClick.AddListener(acao);
        }

        static void Clique() { AudioManager.Instance.Tocar("sfx_menu"); }

        static void Selecionar(Button b)
        {
            if (b != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject);
        }

        void Update()
        {
            LevelManager lm = LevelManager.Instance;
            GameManager gm = GameManager.Instance;

            if (vidaGato == null && lm != null && lm.jogador != null) vidaGato = lm.jogador.GetComponent<PlayerHealth>();
            int vida = vidaGato != null ? vidaGato.Vida : 3;
            if (vida != ultVida)
            {
                for (int i = 0; i < coracoes.Length; i++)
                    if (coracoes[i] != null) coracoes[i].sprite = i < vida ? coracaoCheio : coracaoVazio;
                if (ultVida != -1) Pulsar(grupoCoracoes);
                ultVida = vida;
            }
            if (gm.Vidas != ultVidas) { txtVidas.text = "x" + gm.Vidas; if (ultVidas != -1) Pulsar(grupoVidas); ultVidas = gm.Vidas; }
            if (lm != null)
            {
                if (lm.RatosPegos != ultRatos) { txtRatos.text = lm.RatosPegos + "/" + lm.totalRatos; if (ultRatos != -1) Pulsar(grupoRatos); ultRatos = lm.RatosPegos; }
                if (lm.PeixesPegos != ultPeixes) { txtPeixes.text = lm.PeixesPegos + "/" + lm.totalPeixes; if (ultPeixes != -1) Pulsar(grupoPeixes); ultPeixes = lm.PeixesPegos; }
            }
            if (gm.Pontos != ultPontos) { txtPontos.text = gm.Pontos.ToString("000000"); if (ultPontos != -1) Pulsar(grupoPontos); ultPontos = gm.Pontos; }

            Relaxar(grupoCoracoes); Relaxar(grupoVidas); Relaxar(grupoRatos); Relaxar(grupoPeixes); Relaxar(grupoPontos);

            float dt = Time.unscaledDeltaTime;
            if (timerDica > 0f)
            {
                timerDica -= dt;
                if (timerDica <= 0f && caixaDica != null) caixaDica.SetActive(false);
            }
            if (timerTitulo > 0f && grupoTitulo != null)
            {
                timerTitulo -= dt;
                grupoTitulo.alpha = Mathf.Clamp01(timerTitulo / 0.6f);
            }
            AtualizarFlutuantes(dt);

            bool podePausar = lm != null && !lm.FaseConcluida && !lm.FimDeJogo;
            if (podePausar && GameInput.PausaPressionada()) AlternarPausa();
        }

        static void Pulsar(RectTransform rt) { if (rt != null) rt.localScale = Vector3.one * 1.35f; }
        static void Relaxar(RectTransform rt)
        {
            if (rt != null) rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one, Time.unscaledDeltaTime * 10f);
        }

        public void AlternarPausa()
        {
            pausado = !pausado;
            Clique();
            if (painelPausa != null) painelPausa.SetActive(pausado);
            Time.timeScale = pausado ? 0f : 1f;
            if (pausado) Selecionar(btnContinuar);
        }

        public void MostrarTitulo(string titulo, string subtitulo)
        {
            if (txtTitulo != null) txtTitulo.text = titulo;
            if (txtSubtitulo != null) txtSubtitulo.text = subtitulo;
            if (grupoTitulo != null) grupoTitulo.alpha = 1f;
            timerTitulo = 3f;
        }

        public void MostrarDica(string texto, float duracao)
        {
            if (caixaDica == null || txtDica == null) return;
            txtDica.text = texto;
            caixaDica.SetActive(true);
            timerDica = duracao;
        }

        public void MostrarFaseConcluida(int ratos, int totalRatos, int peixes, int totalPeixes, int bonus, bool vidaExtra)
        {
            if (caixaDica != null) caixaDica.SetActive(false);
            if (painelConcluida == null) return;
            painelConcluida.SetActive(true);
            string s = "Ratos pegos: " + ratos + "/" + totalRatos + "\n"
                     + "Peixes: " + peixes + "/" + totalPeixes + "\n"
                     + "Bônus da fase: +" + bonus + "\n";
            if (vidaExtra) s += "Todos os peixes! +1 VIDA\n";
            s += "\nPontos: " + GameManager.Instance.Pontos;
            txtConcluida.text = s;
            Selecionar(btnAvancar);
        }

        public void MostrarFimDeJogo(int pontos)
        {
            if (caixaDica != null) caixaDica.SetActive(false);
            if (painelFimDeJogo == null) return;
            painelFimDeJogo.SetActive(true);
            txtFimDeJogo.text = "Suas sete vidas acabaram...\n\nPontos: " + pontos + "\nRecorde: " + GameManager.Instance.Recorde;
            Selecionar(btnTentarDeNovo);
        }

        /// <summary>Texto que sobe e desaparece sobre um ponto do mundo ("+100", "Checkpoint!").</summary>
        public void TextoFlutuante(Vector3 posMundo, string texto, Color cor)
        {
            if (camadaFlutuante == null || fonte == null) return;
            GameObject go = new GameObject("texto", typeof(RectTransform));
            go.transform.SetParent(camadaFlutuante, false);
            Text t = go.AddComponent<Text>();
            t.font = fonte;
            t.fontSize = 16;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = texto;
            t.color = cor;
            Shadow sombra = go.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.8f);
            sombra.effectDistance = new Vector2(2f, -2f);
            Flutuante f = new Flutuante();
            f.rt = go.GetComponent<RectTransform>();
            f.txt = t;
            f.mundo = posMundo + Vector3.up * 0.6f;
            f.cor = cor;
            flutuantes.Add(f);
            Posicionar(f);
        }

        void AtualizarFlutuantes(float dt)
        {
            for (int i = flutuantes.Count - 1; i >= 0; i--)
            {
                Flutuante f = flutuantes[i];
                f.t += dt;
                f.mundo += Vector3.up * (1.2f * dt);
                Posicionar(f);
                float a = 1f - Mathf.Clamp01((f.t - 0.6f) / 0.4f);
                f.txt.color = new Color(f.cor.r, f.cor.g, f.cor.b, a);
                if (f.t >= 1f)
                {
                    Destroy(f.rt.gameObject);
                    flutuantes.RemoveAt(i);
                }
            }
        }

        void Posicionar(Flutuante f)
        {
            Camera c = Camera.main;
            if (c != null) f.rt.position = c.WorldToScreenPoint(f.mundo);
        }
    }
}

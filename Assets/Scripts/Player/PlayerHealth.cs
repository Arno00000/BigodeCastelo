using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Corações do Bigode (3 por vida). Levar dano tira um coração, empurra o gato,
    /// dá alguns instantes de invencibilidade (o sprite pisca) e treme a câmera.
    /// Sem corações -> perde uma das sete vidas.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour
    {
        public int vidaMaxima = 3;
        public float tempoInvencivel = 1.3f;

        public int Vida { get; private set; }
        public bool Morto { get; private set; }
        public bool Invencivel { get { return timerInvencivel > 0f || ModoPrint; } }
        public static bool ModoPrint;   // ligado pelo modo de captura de telas

        PlayerController pc;
        SpriteRenderer sr;
        float timerInvencivel;

        void Awake()
        {
            pc = GetComponent<PlayerController>();
            sr = GetComponentInChildren<SpriteRenderer>();
            Vida = vidaMaxima;
        }

        void Update()
        {
            if (timerInvencivel > 0f)
            {
                timerInvencivel -= Time.deltaTime;
                if (sr != null && !Morto) sr.enabled = timerInvencivel <= 0f || Mathf.FloorToInt(timerInvencivel * 16f) % 2 == 0;
            }
        }

        public void LevarDano(Vector3 origem)
        {
            if (Morto || Invencivel) return;
            LevelManager lm = LevelManager.Instance;
            if (lm != null && (lm.FaseConcluida || lm.FimDeJogo)) return;

            Vida--;
            AudioManager.Instance.Tocar("sfx_dano", 0.05f);
            CameraFollow.Tremer(0.25f, 0.25f);
            Efeitos.Faiscas(transform.position, new Color(1f, 0.35f, 0.35f));
            if (Vida <= 0) { Morrer(false); return; }

            timerInvencivel = tempoInvencivel;
            float dir = Mathf.Sign(transform.position.x - origem.x);
            if (Mathf.Abs(transform.position.x - origem.x) < 0.05f) dir = -pc.Direcao;
            pc.AplicarEmpurrao(new Vector2(dir * 6f, 9f), 0.3f);
        }

        public void Morrer(bool caiu)
        {
            if (Morto) return;
            Morto = true;
            Vida = 0;
            if (sr != null) sr.enabled = true;
            pc.Morrer(caiu);
            AudioManager.Instance.Tocar("sfx_morte");
            CameraFollow.Tremer(0.35f, 0.3f);
            if (LevelManager.Instance != null) LevelManager.Instance.JogadorMorreu();
        }

        /// <summary>Recupera corações. Retorna false se já estava com a vida cheia.</summary>
        public bool Curar(int quantidade)
        {
            if (Morto || Vida >= vidaMaxima) return false;
            Vida = Mathf.Min(vidaMaxima, Vida + quantidade);
            return true;
        }

        public void Restaurar()
        {
            Morto = false;
            Vida = vidaMaxima;
            timerInvencivel = 1.5f;
        }
    }
}

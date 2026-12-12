using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// IA dos ratos. Passeiam devagar pela plataforma; quando o gato chega perto,
    /// soltam um guincho e fogem. Nunca caem da plataforma: ao chegar numa borda,
    /// parede ou espinho ficam encurralados, tremem e tentam passar pelo gato —
    /// é a hora de pegá-los! O Rei Rato é maior, mais rápido e vale mais pontos.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Rato : MonoBehaviour
    {
        public bool reiRato;
        public int pontos = 100;
        public float velocidadePasseio = 1.2f;
        public float distanciaFuga = 4.5f;

        Rigidbody2D rb;
        Collider2D col;
        SpriteRenderer sr;
        Animator anim;
        float velocidadeFuga = 4f;
        int dir = 1;
        bool fugindo, pego;
        float timerDecisao, timerPausa, timerTremer, timerEncurralado;
        Vector3 posSpriteBase;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            sr = GetComponentInChildren<SpriteRenderer>();
            anim = GetComponentInChildren<Animator>();
            if (sr != null) posSpriteBase = sr.transform.localPosition;
        }

        void Start()
        {
            LevelManager lm = LevelManager.Instance;
            velocidadeFuga = lm != null ? lm.velocidadeRatos : 4f;
            if (reiRato) velocidadeFuga *= 1.2f;
            dir = Random.value < 0.5f ? -1 : 1;
            timerDecisao = Random.Range(1f, 3f);
        }

        void FixedUpdate()
        {
            if (pego) return;
            float dt = Time.fixedDeltaTime;
            float vel = 0f;
            Vector2 pe = new Vector2(col.bounds.center.x, col.bounds.min.y);
            float meia = col.bounds.extents.x;

            PlayerController gato = LevelManager.Instance != null ? LevelManager.Instance.jogador : null;
            bool perto = false;
            int direcaoFuga = dir;
            if (gato != null)
            {
                Vector2 d = gato.transform.position - transform.position;
                perto = Mathf.Abs(d.x) < distanciaFuga && Mathf.Abs(d.y) < 1.6f;
                direcaoFuga = d.x > 0f ? -1 : 1;
            }

            if (perto && !fugindo)
            {
                fugindo = true;
                dir = direcaoFuga;
                timerTremer = 0.18f;
                AudioManager.Instance.Tocar("sfx_guincho", 0.15f, 0.7f, 0.25f);
            }
            else if (!perto && fugindo && timerEncurralado <= 0f) fugindo = false;

            if (timerEncurralado > 0f) timerEncurralado -= dt;

            if (timerTremer > 0f)
            {
                timerTremer -= dt;
                vel = 0f;
            }
            else if (fugindo)
            {
                if (timerEncurralado <= 0f) dir = direcaoFuga;
                if (SensorBorda.Bloqueado(pe, dir, meia))
                {
                    // encurralado: vira e tenta passar pelo gato
                    dir = -dir;
                    timerEncurralado = 1f;
                    timerTremer = 0.3f;
                    AudioManager.Instance.Tocar("sfx_guincho", 0.2f, 0.7f, 0.25f);
                }
                vel = timerTremer > 0f ? 0f : velocidadeFuga;
            }
            else
            {
                timerDecisao -= dt;
                if (timerDecisao <= 0f)
                {
                    if (Random.value < 0.4f) timerPausa = Random.Range(0.5f, 1.4f);
                    else dir = Random.value < 0.5f ? -1 : 1;
                    timerDecisao = Random.Range(1.5f, 3.5f);
                }
                if (timerPausa > 0f) { timerPausa -= dt; vel = 0f; }
                else
                {
                    if (SensorBorda.Bloqueado(pe, dir, meia)) dir = -dir;
                    vel = velocidadePasseio;
                }
            }

            rb.MovePosition(rb.position + new Vector2(dir * vel * dt, 0f));

            if (sr != null)
            {
                sr.flipX = dir < 0;
                float tremor = timerTremer > 0f ? Mathf.Sin(Time.time * 90f) * 0.04f : 0f;
                sr.transform.localPosition = posSpriteBase + new Vector3(tremor, 0f, 0f);
            }
            if (anim != null) anim.speed = vel > 0.01f ? Mathf.Clamp(vel / 2f, 0.7f, 2.5f) : 0f;
        }

        void OnTriggerEnter2D(Collider2D outro) { TentarPegar(outro); }
        void OnTriggerStay2D(Collider2D outro) { TentarPegar(outro); }

        void TentarPegar(Collider2D outro)
        {
            if (pego) return;
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            PlayerHealth vida = gato.GetComponent<PlayerHealth>();
            if (vida != null && vida.Morto) return;

            pego = true;
            col.enabled = false;
            AudioManager.Instance.Tocar("sfx_rato", 0.04f);
            Efeitos.Fumaca(transform.position);
            Efeitos.Brilhos(transform.position, new Color(1f, 0.9f, 0.4f), reiRato ? 18 : 10);
            if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position, "+" + pontos, new Color(1f, 0.92f, 0.45f));
            if (LevelManager.Instance != null) LevelManager.Instance.RatoPego(this);
            CameraFollow.Tremer(reiRato ? 0.3f : 0.08f, 0.15f);
            Destroy(gameObject);
        }
    }
}

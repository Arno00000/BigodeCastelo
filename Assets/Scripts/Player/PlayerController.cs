using UnityEngine;

namespace Bigode
{
    /// <summary>Estados do gato. Os números são os mesmos do parâmetro "Estado" do Animator.</summary>
    public enum EstadoGato { Parado = 0, Andando = 1, Correndo = 2, Pulando = 3, Caindo = 4, Escalando = 5, Dano = 6 }

    /// <summary>
    /// Movimento do Bigode: andar, correr, pular (com altura variável, "coyote time"
    /// e "buffer" de pulo), escalar e descer de tábuas. A leitura de comandos
    /// acontece no Update (a cada quadro) e a física no FixedUpdate (passo fixo),
    /// que é a separação recomendada pela Unity para física estável.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movimento")]
        public float velocidadeAndar = 4.5f;
        public float velocidadeCorrer = 8f;
        public float aceleracaoChao = 70f;
        public float desaceleracaoChao = 90f;
        public float aceleracaoAr = 45f;

        [Header("Pulo")]
        public float velocidadePulo = 14.8f;     // ~3,2 tiles de altura com a gravidade abaixo
        public float gravidadeSubida = 3.5f;
        public float gravidadeQueda = 5f;        // cair mais rápido que subir deixa o pulo "firme"
        [Range(0.1f, 1f)] public float cortePulo = 0.5f;
        public float quedaMaxima = 18f;
        public float tempoCoyote = 0.1f;
        public float tempoBufferPulo = 0.12f;

        [Header("Pulo duplo")]
        public int pulosExtras = 1;              // quantos pulos a mais no ar
        [Range(0.5f, 1f)] public float forcaPuloDuplo = 0.9f;

        [Header("Escalada")]
        public float velocidadeEscalada = 4f;
        public float velocidadeLateralEscalada = 2.5f;

        public EstadoGato Estado { get; private set; }
        public bool NoChao { get; private set; }
        public bool EstaEscalando { get { return escalando; } }
        public int Direcao { get; private set; }
        public Rigidbody2D Corpo { get { return rb; } }
        public bool ControleAtivo { get; set; }

        Rigidbody2D rb;
        Collider2D col;
        Animator anim;
        SpriteRenderer sr;
        readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        readonly Collider2D[] sobrepostos = new Collider2D[8];
        ContactFilter2D filtroSolido;
        ContactFilter2D filtroTudo;

        float inputX, inputY;
        bool correr, puloSegurado;
        float timerCoyote, timerBuffer, timerEmpurrao, timerAtravessar;
        float velRelX;               // velocidade horizontal "própria" (sem a da plataforma)
        int pulosNoArRestantes;
        bool escalando, subindoDoPulo, cortouPulo, morto;
        bool estavaNoChao;
        float menorVelY;
        Collider2D chao;
        PlataformaMovel plataforma;
        Collider2D tabuaIgnorada;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            anim = GetComponentInChildren<Animator>();
            sr = GetComponentInChildren<SpriteRenderer>();
            filtroSolido = new ContactFilter2D();
            filtroSolido.useTriggers = false;
            filtroTudo = new ContactFilter2D();
            filtroTudo.useTriggers = true;
            rb.gravityScale = gravidadeSubida;
            rb.freezeRotation = true;
            Direcao = 1;
            ControleAtivo = true;
        }

        void Update()
        {
            if (Time.timeScale <= 0f) return;
            if (ControleAtivo && !morto)
            {
                inputX = GameInput.Horizontal();
                inputY = GameInput.Vertical();
                correr = GameInput.Correr();
                puloSegurado = GameInput.PuloSegurado();
                if (GameInput.PuloPressionado()) timerBuffer = tempoBufferPulo;
            }
            else
            {
                inputX = 0f; inputY = 0f; correr = false; puloSegurado = false;
            }
            if (timerBuffer > 0f) timerBuffer -= Time.deltaTime;
            AtualizarAnimacao();
        }

        void FixedUpdate()
        {
            if (morto) return;
            float dt = Time.fixedDeltaTime;
            Vector2 v = rb.Vel();

            VerificarChao(v);
            if (NoChao) { timerCoyote = tempoCoyote; pulosNoArRestantes = pulosExtras; }
            else timerCoyote -= dt;

            if (NoChao && !estavaNoChao && menorVelY < -7f)
            {
                AudioManager.Instance.Tocar("sfx_aterrissar", 0.1f, 0.6f);
                Efeitos.Poeira(Pes());
            }
            menorVelY = NoChao ? 0f : Mathf.Min(menorVelY, v.y);

            if (timerAtravessar > 0f)
            {
                timerAtravessar -= dt;
                if (timerAtravessar <= 0f && tabuaIgnorada != null)
                {
                    Physics2D.IgnoreCollision(col, tabuaIgnorada, false);
                    tabuaIgnorada = null;
                }
            }

            // Empurrão de dano: por um instante a física manda, não o jogador.
            if (timerEmpurrao > 0f)
            {
                timerEmpurrao -= dt;
                rb.gravityScale = gravidadeQueda;
                v.y = Mathf.Max(v.y, -quedaMaxima);
                rb.SetVel(v);
                return;
            }

            // ---------- Escalada ----------
            Escalavel escada = EscalavelEm(Centro());
            if (!escalando && escada != null && ControleAtivo)
            {
                bool querSubir = inputY > 0.5f;
                bool querDescer = inputY < -0.5f && !NoChao;
                if (querSubir || querDescer) IniciarEscalada();
            }
            if (escalando)
            {
                MoverEscalando(escada);
                return;
            }

            // ---------- Horizontal ----------
            float alvo = inputX * (correr ? velocidadeCorrer : velocidadeAndar);
            float acel;
            if (NoChao) acel = Mathf.Abs(inputX) > 0.01f ? aceleracaoChao : desaceleracaoChao;
            else acel = aceleracaoAr;
            velRelX = Mathf.MoveTowards(velRelX, alvo, acel * dt);
            if (Mathf.Abs(inputX) > 0.01f) Direcao = inputX > 0f ? 1 : -1;

            // ---------- Pulo ----------
            bool pulou = false;
            if (timerBuffer > 0f)
            {
                PlatformEffector2D efetor = chao != null ? chao.GetComponent<PlatformEffector2D>() : null;
                if (NoChao && inputY < -0.5f && efetor != null)
                {
                    AtravessarTabua(chao);
                    timerBuffer = 0f;
                }
                else if (timerCoyote > 0f)
                {
                    v.y = velocidadePulo;
                    pulou = true;
                    AoPular();
                }
                else if (pulosNoArRestantes > 0)
                {
                    // pulo duplo: um segundo impulso no ar
                    pulosNoArRestantes--;
                    v.y = velocidadePulo * forcaPuloDuplo;
                    pulou = true;
                    AoPular();
                    Efeitos.Brilhos(Pes(), new Color(1f, 1f, 1f, 0.9f), 6);
                }
            }

            // pulo de altura variável: soltou o botão subindo -> corta a subida
            if (subindoDoPulo && !puloSegurado && !cortouPulo && v.y > 0f)
            {
                v.y *= cortePulo;
                cortouPulo = true;
            }
            if (v.y <= 0f) subindoDoPulo = false;

            // ---------- Plataformas móveis ----------
            float vxPlataforma = 0f;
            if (NoChao && plataforma != null && !pulou)
            {
                vxPlataforma = plataforma.Velocidade.x;
                v.y = plataforma.Velocidade.y;
            }

            rb.gravityScale = v.y > 0.01f ? gravidadeSubida : gravidadeQueda;
            v.x = velRelX + vxPlataforma;
            v.y = Mathf.Max(v.y, -quedaMaxima);
            rb.SetVel(v);
        }

        void VerificarChao(Vector2 v)
        {
            estavaNoChao = NoChao;
            NoChao = false;
            chao = null;
            plataforma = null;
            int n = rb.Cast(Vector2.down, filtroSolido, hits, 0.06f);
            for (int i = 0; i < n; i++)
            {
                if (hits[i].normal.y < 0.6f) continue;
                if (hits[i].collider == tabuaIgnorada) continue;
                PlataformaMovel pm = hits[i].collider.GetComponentInParent<PlataformaMovel>();
                bool acompanhandoPlataforma = pm != null && v.y <= pm.Velocidade.y + 0.6f;
                if (v.y > 0.6f && !acompanhandoPlataforma) continue;   // subindo através de uma tábua
                NoChao = true;
                chao = hits[i].collider;
                plataforma = pm;
                subindoDoPulo = subindoDoPulo && v.y > 0.6f;
                break;
            }
        }

        void AoPular()
        {
            timerCoyote = 0f;
            timerBuffer = 0f;
            subindoDoPulo = true;
            cortouPulo = false;
            NoChao = false;
            AudioManager.Instance.Tocar("sfx_pulo", 0.06f, 0.8f);
            Efeitos.Poeira(Pes());
        }

        void AtravessarTabua(Collider2D tabua)
        {
            Physics2D.IgnoreCollision(col, tabua, true);
            tabuaIgnorada = tabua;
            timerAtravessar = 0.35f;
            NoChao = false;
        }

        // ---------- Escalada ----------
        void IniciarEscalada()
        {
            escalando = true;
            pulosNoArRestantes = pulosExtras;
            subindoDoPulo = false;
            velRelX = 0f;
            rb.gravityScale = 0f;
            rb.SetVel(Vector2.zero);
        }

        void PararEscalada()
        {
            escalando = false;
            rb.gravityScale = gravidadeQueda;
        }

        void MoverEscalando(Escalavel escada)
        {
            if (escada == null) { PararEscalada(); return; }
            if (timerBuffer > 0f)
            {
                PararEscalada();
                Vector2 vp = new Vector2(inputX * velocidadeAndar, velocidadePulo * 0.85f);
                velRelX = vp.x;
                rb.gravityScale = gravidadeSubida;
                rb.SetVel(vp);
                AoPular();
                return;
            }
            if (NoChao && inputY < -0.1f) { PararEscalada(); return; }

            float vy = inputY * velocidadeEscalada;
            // no topo da escada o gato "segura" em vez de sair voando
            if (vy > 0f && EscalavelEm(Centro() + Vector2.up * 0.2f) == null) vy = 0f;
            float vx = inputX * velocidadeLateralEscalada;
            if (Mathf.Abs(inputX) < 0.01f)
            {
                float centroColuna = Mathf.Floor(rb.position.x) + 0.5f;   // alinha o gato no meio da corda
                vx = (centroColuna - rb.position.x) * 12f;
            }
            else Direcao = inputX > 0f ? 1 : -1;
            rb.SetVel(new Vector2(vx, vy));
        }

        Escalavel EscalavelEm(Vector2 ponto)
        {
            int n = Physics2D.OverlapPoint(ponto, filtroTudo, sobrepostos);
            for (int i = 0; i < n; i++)
            {
                Escalavel e = sobrepostos[i].GetComponentInParent<Escalavel>();
                if (e != null) return e;
            }
            return null;
        }

        Vector2 Centro() { return col.bounds.center; }
        Vector2 Pes() { return new Vector2(col.bounds.center.x, col.bounds.min.y); }

        // ---------- Chamadas externas ----------
        /// <summary>Quique depois de pisar num inimigo (segurando pulo = quique mais alto).</summary>
        public void Quicar(float forca)
        {
            Vector2 v = rb.Vel();
            v.y = puloSegurado ? forca * 1.3f : forca;
            rb.SetVel(v);
            subindoDoPulo = true;
            cortouPulo = false;
            escalando = false;
            pulosNoArRestantes = pulosExtras;   // pisar no inimigo devolve o pulo duplo
        }

        public void AplicarEmpurrao(Vector2 velocidade, float duracao)
        {
            if (escalando) PararEscalada();
            velRelX = velocidade.x;
            rb.SetVel(velocidade);
            timerEmpurrao = duracao;
        }

        public void Morrer(bool caiu)
        {
            morto = true;
            escalando = false;
            Estado = EstadoGato.Dano;
            col.enabled = false;
            rb.gravityScale = gravidadeSubida;
            rb.SetVel(caiu ? Vector2.zero : new Vector2(0f, 12f));
            if (caiu) rb.bodyType = RigidbodyType2D.Kinematic;
            if (anim != null) { anim.SetInteger("Estado", (int)EstadoGato.Dano); anim.speed = 1f; }
        }

        public void Renascer(Vector3 posicao)
        {
            morto = false;
            rb.bodyType = RigidbodyType2D.Dynamic;
            transform.position = posicao;
            rb.position = posicao;
            rb.SetVel(Vector2.zero);
            rb.gravityScale = gravidadeQueda;
            col.enabled = true;
            escalando = false;
            velRelX = 0f;
            timerEmpurrao = 0f;
            ControleAtivo = true;
            if (sr != null) sr.enabled = true;
        }

        /// <summary>Para o gato (fim de fase).</summary>
        public void Congelar()
        {
            ControleAtivo = false;
            velRelX = 0f;
            escalando = false;
            rb.SetVel(new Vector2(0f, Mathf.Min(0f, rb.Vel().y)));
        }

        /// <summary>Usado pelo modo de captura de telas.</summary>
        public void Teleportar(Vector3 posicao)
        {
            transform.position = posicao;
            rb.position = posicao;
            rb.SetVel(Vector2.zero);
        }

        void AtualizarAnimacao()
        {
            Vector2 v = rb.Vel();
            EstadoGato e;
            if (morto || timerEmpurrao > 0f) e = EstadoGato.Dano;
            else if (escalando) e = EstadoGato.Escalando;
            else if (!NoChao) e = v.y > 0.1f ? EstadoGato.Pulando : EstadoGato.Caindo;
            else if (Mathf.Abs(velRelX) > 0.3f)
                e = Mathf.Abs(velRelX) > velocidadeAndar + 0.25f ? EstadoGato.Correndo : EstadoGato.Andando;
            else e = EstadoGato.Parado;
            Estado = e;

            if (anim != null)
            {
                anim.SetInteger("Estado", (int)e);
                bool paradoNaCorda = e == EstadoGato.Escalando && Mathf.Abs(v.y) < 0.05f && Mathf.Abs(inputX) < 0.01f;
                anim.speed = paradoNaCorda ? 0f : 1f;
            }
            if (sr != null) sr.flipX = Direcao < 0;
        }
    }
}

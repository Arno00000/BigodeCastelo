using System.Collections;
using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Contato entre gato e inimigo. Se o gato cai por cima, o inimigo é derrotado
    /// e o gato quica; caso contrário, o gato leva dano.
    /// </summary>
    public class Inimigo : MonoBehaviour
    {
        public int pontos = 50;
        public bool podeSerPisado = true;
        public Sprite spriteDerrotado;

        bool derrotado;
        Collider2D col;

        void Awake() { col = GetComponent<Collider2D>(); }

        void OnTriggerEnter2D(Collider2D outro) { Contato(outro); }
        void OnTriggerStay2D(Collider2D outro) { Contato(outro); }

        void Contato(Collider2D outro)
        {
            if (derrotado) return;
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            PlayerHealth vida = gato.GetComponent<PlayerHealth>();
            if (vida == null || vida.Morto) return;

            float peDoGato = outro.bounds.min.y;
            float meio = col != null ? col.bounds.center.y : transform.position.y;
            bool caindoPorCima = gato.Corpo.Vel().y < 0.5f && peDoGato > meio - 0.05f;
            if (podeSerPisado && caindoPorCima)
            {
                Derrotar();
                gato.Quicar(11f);
            }
            else vida.LevarDano(transform.position);
        }

        public void Derrotar()
        {
            if (derrotado) return;
            derrotado = true;
            GameManager.Instance.AdicionarPontos(pontos);
            if (LevelManager.Instance != null) LevelManager.Instance.InimigosDerrotados++;
            AudioManager.Instance.Tocar("sfx_pisar", 0.08f);
            Efeitos.Fumaca(transform.position);
            if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position, "+" + pontos, Color.white);
            CameraFollow.Tremer(0.12f, 0.12f);

            foreach (MonoBehaviour m in GetComponents<MonoBehaviour>()) if (m != this) m.enabled = false;
            if (col != null) col.enabled = false;
            Animator anim = GetComponentInChildren<Animator>();
            if (anim != null) anim.enabled = false;
            StartCoroutine(Sumir());
        }

        IEnumerator Sumir()
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (spriteDerrotado != null && sr != null)
            {
                sr.sprite = spriteDerrotado;
                yield return new WaitForSeconds(0.5f);
            }
            else if (sr != null)
            {
                // morcego: vira de cabeça para baixo e cai
                sr.flipY = true;
                float vy = 3f;
                for (float t = 0f; t < 0.8f; t += Time.deltaTime)
                {
                    vy -= 25f * Time.deltaTime;
                    transform.position += new Vector3(0f, vy * Time.deltaTime, 0f);
                    yield return null;
                }
            }
            if (sr != null)
            {
                Color c = sr.color;
                for (float t = 0f; t < 0.25f; t += Time.deltaTime)
                {
                    sr.color = new Color(c.r, c.g, c.b, 1f - t / 0.25f);
                    yield return null;
                }
            }
            Destroy(gameObject);
        }
    }
}

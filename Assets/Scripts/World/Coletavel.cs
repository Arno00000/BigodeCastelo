using UnityEngine;

namespace Bigode
{
    public enum TipoColetavel { Peixe, Leite }

    /// <summary>Peixe (pontos) ou garrafa de leite (recupera um coração). Flutua de leve para chamar atenção.</summary>
    public class Coletavel : MonoBehaviour
    {
        public TipoColetavel tipo = TipoColetavel.Peixe;
        public int pontos = 10;

        Vector3 basePos;
        float fase;
        bool coletado;

        void Start()
        {
            basePos = transform.position;
            fase = transform.position.x * 0.9f;
        }

        void Update()
        {
            if (!coletado) transform.position = basePos + Vector3.up * (Mathf.Sin(Time.time * 3f + fase) * 0.08f);
        }

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (coletado) return;
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            PlayerHealth vida = gato.GetComponent<PlayerHealth>();
            if (vida == null || vida.Morto) return;

            coletado = true;
            if (tipo == TipoColetavel.Peixe)
            {
                GameManager.Instance.AdicionarPontos(pontos);
                if (LevelManager.Instance != null) LevelManager.Instance.PeixeColetado();
                AudioManager.Instance.Tocar("sfx_peixe", 0.04f, 0.9f);
                Efeitos.Brilhos(transform.position, new Color(0.5f, 0.85f, 1f), 8);
                if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position, "+" + pontos, new Color(0.6f, 0.9f, 1f));
            }
            else
            {
                AudioManager.Instance.Tocar("sfx_leite");
                Efeitos.Brilhos(transform.position, Color.white, 12);
                if (vida.Curar(1))
                {
                    if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position, "+1 coração", new Color(1f, 0.6f, 0.7f));
                }
                else
                {
                    GameManager.Instance.AdicionarPontos(25);
                    if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position, "+25", Color.white);
                }
            }
            Destroy(gameObject);
        }
    }
}

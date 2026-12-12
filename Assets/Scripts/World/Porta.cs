using UnityEngine;

namespace Bigode
{
    /// <summary>Porta de saída. Fica trancada até todos os ratos da fase serem pegos.</summary>
    public class Porta : MonoBehaviour
    {
        public Sprite spriteTrancada;
        public Sprite spriteAberta;
        public bool Aberta { get; private set; }

        SpriteRenderer sr;
        float proximoAviso;

        void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null && spriteTrancada != null) sr.sprite = spriteTrancada;
        }

        public void Abrir()
        {
            if (Aberta) return;
            Aberta = true;
            if (sr != null && spriteAberta != null) sr.sprite = spriteAberta;
            AudioManager.Instance.Tocar("sfx_porta");
            Efeitos.Brilhos(transform.position, new Color(1f, 0.9f, 0.5f), 20);
        }

        void OnTriggerEnter2D(Collider2D outro) { Tocar(outro); }
        void OnTriggerStay2D(Collider2D outro) { Tocar(outro); }

        void Tocar(Collider2D outro)
        {
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            PlayerHealth vida = gato.GetComponent<PlayerHealth>();
            if (vida != null && vida.Morto) return;
            LevelManager lm = LevelManager.Instance;
            if (lm == null) return;
            if (Aberta) { lm.ConcluirFase(); return; }
            if (Time.time >= proximoAviso)
            {
                proximoAviso = Time.time + 2.5f;
                AudioManager.Instance.Tocar("sfx_trancada");
                int faltam = lm.RatosRestantes;
                if (HUD.Instance != null)
                    HUD.Instance.MostrarDica("Trancada! " + (faltam == 1 ? "Falta 1 rato." : "Faltam " + faltam + " ratos."), 2.5f);
            }
        }
    }
}

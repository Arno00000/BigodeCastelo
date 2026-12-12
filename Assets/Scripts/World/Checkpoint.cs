using UnityEngine;

namespace Bigode
{
    /// <summary>Estandarte do castelo: ao ser tocado, vira o ponto de renascimento.</summary>
    public class Checkpoint : MonoBehaviour
    {
        public Vector3 offsetRenascer = new Vector3(0f, -0.5f, 0f);
        bool ativo;
        Animator anim;

        void Awake() { anim = GetComponentInChildren<Animator>(); }

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (ativo) return;
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            ativo = true;
            if (anim != null) anim.SetBool("Aceso", true);
            if (LevelManager.Instance != null) LevelManager.Instance.DefinirRespawn(transform.position + offsetRenascer);
            AudioManager.Instance.Tocar("sfx_checkpoint");
            Efeitos.Brilhos(transform.position + Vector3.up * 0.4f, new Color(1f, 0.85f, 0.3f), 14);
            if (HUD.Instance != null) HUD.Instance.TextoFlutuante(transform.position + Vector3.up, "Checkpoint!", new Color(1f, 0.85f, 0.3f));
        }
    }
}

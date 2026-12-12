using UnityEngine;

namespace Bigode
{
    /// <summary>Área invisível que mostra uma dica de tutorial na primeira vez em que o gato passa.</summary>
    public class DicaTrigger : MonoBehaviour
    {
        [TextArea] public string texto;
        public float duracao = 5f;
        bool mostrada;

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (mostrada || outro.GetComponentInParent<PlayerController>() == null) return;
            mostrada = true;
            if (HUD.Instance != null) HUD.Instance.MostrarDica(texto, duracao);
        }
    }
}

using UnityEngine;

namespace Bigode
{
    /// <summary>Espinhos: machucam o gato ao toque (e servem de "parede" para ratos e aranhas).</summary>
    public class Perigo : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D outro) { Ferir(outro); }
        void OnTriggerStay2D(Collider2D outro) { Ferir(outro); }

        void Ferir(Collider2D outro)
        {
            PlayerController gato = outro.GetComponentInParent<PlayerController>();
            if (gato == null) return;
            PlayerHealth vida = gato.GetComponent<PlayerHealth>();
            if (vida != null) vida.LevarDano(transform.position);
        }
    }
}

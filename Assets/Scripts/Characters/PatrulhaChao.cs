using UnityEngine;

namespace Bigode
{
    /// <summary>Aranha: anda de um lado para o outro e vira ao encontrar parede, borda ou espinho.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PatrulhaChao : MonoBehaviour
    {
        public float velocidade = 1.6f;
        int dir = -1;
        Rigidbody2D rb;
        Collider2D col;
        SpriteRenderer sr;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        void FixedUpdate()
        {
            Vector2 pe = new Vector2(col.bounds.center.x, col.bounds.min.y);
            if (SensorBorda.Bloqueado(pe, dir, col.bounds.extents.x)) dir = -dir;
            rb.MovePosition(rb.position + new Vector2(dir * velocidade * Time.fixedDeltaTime, 0f));
            if (sr != null) sr.flipX = dir > 0;
        }
    }
}

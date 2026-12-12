using UnityEngine;

namespace Bigode
{
    /// <summary>Morcego: voa em vai-e-vem horizontal com uma ondulação vertical.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PatrulhaVoo : MonoBehaviour
    {
        public float alcance = 3f;
        public float velocidade = 2f;
        public float amplitude = 0.5f;
        public float frequencia = 3f;

        Rigidbody2D rb;
        SpriteRenderer sr;
        Vector2 origem;
        float fase;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponentInChildren<SpriteRenderer>();
            origem = rb.position;
            fase = Random.value * 10f;
        }

        void FixedUpdate()
        {
            fase += Time.fixedDeltaTime;
            float x = Mathf.PingPong(fase * velocidade, alcance * 2f) - alcance;
            float y = Mathf.Sin(fase * frequencia) * amplitude;
            Vector2 alvo = origem + new Vector2(x, y);
            if (sr != null) sr.flipX = alvo.x < rb.position.x;
            rb.MovePosition(alvo);
        }
    }
}

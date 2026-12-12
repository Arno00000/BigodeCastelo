using UnityEngine;

namespace Bigode
{
    /// <summary>Partícula simples (sprite) com velocidade, gravidade, encolhimento e fade.</summary>
    public class Particula : MonoBehaviour
    {
        public Vector2 velocidade;
        public float gravidade;
        public float vida = 0.5f;
        public float escalaInicial = 1f;
        public float escalaFinal;
        public float giro;

        float t;
        SpriteRenderer sr;
        Color cor;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            cor = sr.color;
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / vida);
            velocidade.y -= gravidade * Time.deltaTime;
            transform.position += (Vector3)(velocidade * Time.deltaTime);
            transform.Rotate(0f, 0f, giro * Time.deltaTime);
            float e = Mathf.Lerp(escalaInicial, escalaFinal, k);
            transform.localScale = new Vector3(e, e, 1f);
            sr.color = new Color(cor.r, cor.g, cor.b, cor.a * (1f - k * k));
            if (t >= vida) Destroy(gameObject);
        }
    }
}

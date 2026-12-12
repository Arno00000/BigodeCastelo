using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Plataforma que vai e volta entre a posição inicial e (inicial + deslocamento),
    /// com uma pausa em cada ponta. Expõe a Velocidade para o gato "pegar carona".
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlataformaMovel : MonoBehaviour
    {
        public Vector2 deslocamento = new Vector2(4f, 0f);
        public float velocidade = 2f;
        public float pausa = 0.6f;

        public Vector2 Velocidade { get; private set; }

        Rigidbody2D rb;
        Vector2 a, b;
        float t;
        int sentido = 1;
        float timerPausa;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            a = rb.position;
            b = a + deslocamento;
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (timerPausa > 0f)
            {
                timerPausa -= dt;
                Velocidade = Vector2.zero;
                return;
            }
            float distancia = Mathf.Max(0.01f, deslocamento.magnitude);
            Vector2 antes = Vector2.Lerp(a, b, t);
            t += sentido * velocidade * dt / distancia;
            if (t >= 1f) { t = 1f; sentido = -1; timerPausa = pausa; }
            else if (t <= 0f) { t = 0f; sentido = 1; timerPausa = pausa; }
            Vector2 nova = Vector2.Lerp(a, b, t);
            Velocidade = (nova - antes) / dt;
            rb.MovePosition(nova);
        }
    }
}

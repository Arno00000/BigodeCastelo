using UnityEngine;

namespace Bigode
{
    /// <summary>Animação decorativa do menu: o gato atravessa a tela correndo atrás de um rato.</summary>
    public class DesfileMenu : MonoBehaviour
    {
        public float velocidade = 3f;
        public float limiteEsquerdo = -18f;
        public float limiteDireito = 18f;

        void Update()
        {
            Vector3 p = transform.position;
            p.x += velocidade * Time.deltaTime;
            if (p.x > limiteDireito) p.x = limiteEsquerdo;
            transform.position = p;
        }
    }
}

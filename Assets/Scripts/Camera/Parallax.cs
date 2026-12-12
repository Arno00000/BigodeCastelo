using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Camada de fundo que se move mais devagar que a câmera (efeito de profundidade).
    /// Os filhos são cópias lado a lado; o objeto "pula" uma largura inteira quando
    /// necessário, criando um fundo infinito.
    /// </summary>
    public class Parallax : MonoBehaviour
    {
        [Range(0f, 1f)] public float fatorX = 0.5f;
        [Range(0f, 1f)] public float fatorY = 0.5f;
        public bool repetirX = true;
        public bool repetirY;
        public float largura = 20f;
        public float altura = 11.25f;

        Transform cam;
        Vector3 inicio, camInicio;

        void Start()
        {
            Camera c = Camera.main;
            if (c == null) { enabled = false; return; }
            cam = c.transform;
            inicio = transform.position;
            camInicio = cam.position;
        }

        void LateUpdate()
        {
            Vector3 d = cam.position - camInicio;
            Vector3 p = inicio + new Vector3(d.x * fatorX, d.y * fatorY, 0f);
            if (repetirX && largura > 0f) p.x += Mathf.Round((cam.position.x - p.x) / largura) * largura;
            if (repetirY && altura > 0f) p.y += Mathf.Round((cam.position.y - p.y) / altura) * altura;
            transform.position = p;
        }
    }
}

using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Câmera que segue o gato suavemente (SmoothDamp), olha um pouco à frente na
    /// direção em que ele anda, respeita os limites da fase e pode tremer.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        public Transform alvo;
        public float suavidade = 0.15f;
        public float antecipacaoX = 1.5f;
        public float offsetY = 1.5f;
        public Rect limites;

        static CameraFollow instancia;
        Camera cam;
        Vector3 posBase, velocidade;
        float antecipacao;
        float tremorTempo, tremorForca;

        void Awake()
        {
            instancia = this;
            cam = GetComponent<Camera>();
            posBase = transform.position;
        }

        public static void Tremer(float forca, float duracao)
        {
            if (instancia == null) return;
            instancia.tremorForca = Mathf.Max(instancia.tremorForca, forca);
            instancia.tremorTempo = Mathf.Max(instancia.tremorTempo, duracao);
        }

        public void Encaixar()
        {
            if (alvo == null) return;
            antecipacao = 0f;
            posBase = Limitar(Desejado());
            velocidade = Vector3.zero;
            transform.position = posBase;
        }

        Vector3 Desejado()
        {
            return new Vector3(alvo.position.x + antecipacao, alvo.position.y + offsetY, transform.position.z);
        }

        void LateUpdate()
        {
            if (alvo == null) return;
            PlayerController pc = alvo.GetComponent<PlayerController>();
            float dir = pc != null ? pc.Direcao : 1f;
            antecipacao = Mathf.MoveTowards(antecipacao, dir * antecipacaoX, Time.deltaTime * 3f);
            posBase = Limitar(Vector3.SmoothDamp(posBase, Desejado(), ref velocidade, suavidade));

            Vector3 tremor = Vector3.zero;
            if (tremorTempo > 0f)
            {
                tremorTempo -= Time.unscaledDeltaTime;
                tremor = (Vector3)(Random.insideUnitCircle * tremorForca);
                if (tremorTempo <= 0f) tremorForca = 0f;
            }
            transform.position = posBase + tremor;
        }

        Vector3 Limitar(Vector3 p)
        {
            if (limites.width <= 0f) return p;
            float h = cam.orthographicSize;
            float w = h * cam.aspect;
            p.x = limites.width > 2f * w ? Mathf.Clamp(p.x, limites.xMin + w, limites.xMax - w) : limites.center.x;
            p.y = limites.height > 2f * h ? Mathf.Clamp(p.y, limites.yMin + h, limites.yMax - h) : limites.yMin + h;
            return p;
        }
    }
}

using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// Fábrica de efeitos visuais de feedback: poeira ao pular/aterrissar, brilhos ao
    /// coletar, fumaça ao pegar ratos/derrotar inimigos e faíscas ao levar dano.
    /// Os sprites ficam num objeto "Efeitos" em cada cena (preenchido pelo construtor).
    /// </summary>
    public class Efeitos : MonoBehaviour
    {
        public Sprite particula;
        public Sprite brilho;
        public Sprite fumaca;
        public Material material;   // preenchido só em projetos URP (sprite sem iluminação)

        static Efeitos instancia;

        void Awake() { instancia = this; }

        static Particula Criar(Sprite s, Vector2 pos, Color cor, int ordem)
        {
            GameObject go = new GameObject("fx");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = cor;
            sr.sortingOrder = ordem;
            if (instancia != null && instancia.material != null) sr.sharedMaterial = instancia.material;
            return go.AddComponent<Particula>();
        }

        public static void Poeira(Vector2 pos)
        {
            if (instancia == null || instancia.fumaca == null) return;
            for (int i = 0; i < 4; i++)
            {
                Particula p = Criar(instancia.fumaca, pos + new Vector2(Random.Range(-0.2f, 0.2f), 0.05f), new Color(0.95f, 0.92f, 0.85f, 0.8f), 25);
                p.velocidade = new Vector2((i < 2 ? -1f : 1f) * Random.Range(0.6f, 1.6f), Random.Range(0.2f, 0.8f));
                p.vida = 0.35f;
                p.escalaInicial = Random.Range(0.5f, 0.8f);
                p.escalaFinal = 0.1f;
            }
        }

        public static void Brilhos(Vector2 pos, Color cor, int quantidade)
        {
            if (instancia == null || instancia.brilho == null) return;
            for (int i = 0; i < quantidade; i++)
            {
                float ang = (i / (float)quantidade) * Mathf.PI * 2f + Random.Range(-0.3f, 0.3f);
                Particula p = Criar(instancia.brilho, pos, cor, 31);
                p.velocidade = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * Random.Range(2f, 4.5f);
                p.gravidade = 4f;
                p.vida = Random.Range(0.35f, 0.6f);
                p.escalaInicial = Random.Range(0.8f, 1.3f);
                p.escalaFinal = 0.2f;
                p.giro = Random.Range(-360f, 360f);
            }
        }

        public static void Fumaca(Vector2 pos)
        {
            if (instancia == null || instancia.fumaca == null) return;
            for (int i = 0; i < 7; i++)
            {
                Particula p = Criar(instancia.fumaca, pos + Random.insideUnitCircle * 0.25f, new Color(0.85f, 0.85f, 0.95f, 0.9f), 30);
                p.velocidade = Random.insideUnitCircle * 1.5f + Vector2.up * 0.8f;
                p.vida = Random.Range(0.4f, 0.6f);
                p.escalaInicial = Random.Range(0.8f, 1.4f);
                p.escalaFinal = 0.2f;
            }
        }

        public static void Faiscas(Vector2 pos, Color cor)
        {
            if (instancia == null || instancia.particula == null) return;
            for (int i = 0; i < 12; i++)
            {
                Particula p = Criar(instancia.particula, pos, cor, 31);
                p.velocidade = Random.insideUnitCircle.normalized * Random.Range(3f, 6f);
                p.gravidade = 12f;
                p.vida = 0.45f;
                p.escalaInicial = 1.5f;
                p.escalaFinal = 0.5f;
            }
        }
    }
}

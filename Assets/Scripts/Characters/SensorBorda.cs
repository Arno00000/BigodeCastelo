using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// "Sensores" usados por ratos e aranhas para não cair de plataformas:
    /// detecta parede à frente, fim do chão (borda) e espinhos.
    /// </summary>
    public static class SensorBorda
    {
        static readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        static readonly Collider2D[] cols = new Collider2D[8];

        static ContactFilter2D Solido()
        {
            ContactFilter2D f = new ContactFilter2D();
            f.useTriggers = false;
            return f;
        }

        static ContactFilter2D Todos()
        {
            ContactFilter2D f = new ContactFilter2D();
            f.useTriggers = true;
            return f;
        }

        /// <param name="pe">ponto no meio da base do personagem</param>
        /// <param name="dir">-1 esquerda, +1 direita</param>
        public static bool Bloqueado(Vector2 pe, int dir, float meiaLargura)
        {
            ContactFilter2D solido = Solido();
            // parede
            int n = Physics2D.Raycast(pe + Vector2.up * 0.25f, new Vector2(dir, 0f), solido, hits, meiaLargura + 0.12f);
            for (int i = 0; i < n; i++) if (EhCenario(hits[i].collider)) return true;
            // borda (sem chão logo à frente)
            Vector2 frente = pe + new Vector2(dir * (meiaLargura + 0.08f), 0f);
            n = Physics2D.Raycast(frente + Vector2.up * 0.1f, Vector2.down, solido, hits, 0.4f);
            bool temChao = false;
            for (int i = 0; i < n; i++) if (EhCenario(hits[i].collider)) { temChao = true; break; }
            if (!temChao) return true;
            // espinhos
            n = Physics2D.OverlapPoint(frente + new Vector2(dir * 0.35f, 0.25f), Todos(), cols);
            for (int i = 0; i < n; i++) if (cols[i].GetComponentInParent<Perigo>() != null) return true;
            return false;
        }

        static bool EhCenario(Collider2D c)
        {
            return c != null && c.GetComponentInParent<PlayerController>() == null;
        }
    }
}

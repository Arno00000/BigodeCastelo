using UnityEngine;

namespace Bigode
{
    /// <summary>
    /// A Unity 6 trocou Rigidbody2D.velocity por linearVelocity.
    /// Estes atalhos deixam o projeto compilar tanto na Unity 6 quanto na 2022 LTS.
    /// </summary>
    public static class Rb2DExtensions
    {
        public static Vector2 Vel(this Rigidbody2D rb)
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        public static void SetVel(this Rigidbody2D rb, Vector2 v)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }
    }
}

using UnityEngine;

namespace Game.Runtime.Helper
{
    public static class RaycastHitBuffer
    {
        public static readonly RaycastHit[] Hits = new RaycastHit[16];
        public static readonly Collider[] Colliders = new Collider[16];
        public static readonly RaycastHit2D[] Hits2D = new RaycastHit2D[16];
        public static readonly Collider2D[] Colliders2D = new Collider2D[16];
    }
}

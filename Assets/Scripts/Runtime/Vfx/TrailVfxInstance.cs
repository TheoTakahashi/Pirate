using Game.Data;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime.Vfx
{
    public class TrailVfxInstance
    {
        public TrailVfxReference Vfx { get; private set; } = null!;
        public ObjectPool<TrailVfxReference> Pool { get; private set; } = null!;
        public Transform FollowTransform { get; private set; } = null!;
        public bool Following { get; private set; }
        public float LingerTime { get; private set; }
        public bool ReadyToRelease { get; private set; }

        public void OnPoolGet(TrailVfxReference vfx, ObjectPool<TrailVfxReference> pool, Transform followTransform)
        {
            Vfx = vfx;
            Pool = pool;
            FollowTransform = followTransform;
            Following = true;
            LingerTime = 0f;
            ReadyToRelease = false;
        }

        public void OnUpdate(float deltaTime)
        {
            if (Following)
            {
                Vfx.transform.position = FollowTransform.position;
                return;
            }
            LingerTime -= deltaTime;
            if (LingerTime <= 0f)
                ReadyToRelease = true;
        }

        public void EndFollow(float lingerTime)
        {
            Following = false;
            FollowTransform = null!;
            LingerTime = lingerTime;
        }
    }
}

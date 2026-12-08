using Game.Data;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime.Vfx
{
    public class VfxInstance
    {
        public VfxReference Vfx { get; private set; }
        public ObjectPool<VfxReference> Pool { get; private set; }
        public float LifeTime { get; private set; }
        public bool ReadyToRelease { get; private set; }

        public VfxInstance()
        {
            Vfx = null!;
            Pool = null!;
            LifeTime = 0f;
            ReadyToRelease = false;
        }

        public void OnPoolGet(VfxReference vfx, ObjectPool<VfxReference> pool, float lifeTime)
        {
            Vfx = vfx;
            Pool = pool;
            LifeTime = lifeTime;
            ReadyToRelease = false;
        }

        public void OnAttached(VfxReference vfx, ObjectPool<VfxReference> pool)
        {
            Vfx = vfx;
            Pool = pool;
            LifeTime = 0f;
            ReadyToRelease = false;
        }

        public void OnUpdate(float deltaTime)
        {
            LifeTime -= deltaTime;
            if (LifeTime <= 0f)
                ReadyToRelease = true;
        }
    }
}

using Game.Data;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime.Vfx
{
    public class ParticleTrailVfxInstance
    {
        public ParticleTrailVfxReference Vfx { get; private set; } = null!;
        public ObjectPool<ParticleTrailVfxReference> Pool { get; private set; } = null!;
        public Transform FollowTransform { get; private set; } = null!;
        public bool Following { get; private set; }
        public bool ReadyToRelease { get; private set; }

        public void OnPoolGet(ParticleTrailVfxReference vfx, ObjectPool<ParticleTrailVfxReference> pool, Transform followTransform)
        {
            Vfx = vfx;
            Pool = pool;
            FollowTransform = followTransform;
            Following = true;
            ReadyToRelease = false;
        }

        public void OnUpdate(float deltaTime)
        {
            if (Following)
            {
                Vfx.transform.position = FollowTransform.position;
                return;
            }
            if (!Vfx.Particle.IsAlive(true))
                ReadyToRelease = true;
        }

        public void EndFollow()
        {
            Following = false;
            FollowTransform = null!;
            Vfx.Particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}

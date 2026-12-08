using System.Collections.Generic;
using Game.Data;
using Game.Runtime.Core;
using Game.Runtime.Vfx;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime.Manager
{
    public class VfxManager : MonoBehaviour, IUpdatable
    {
        public static VfxManager Instance { get; private set; }

        [SerializeField] VfxDataSO _vfxDataSO;

        public UpdateOrder UpdateOrder => UpdateOrder.Late;

        readonly Dictionary<VfxReference, ObjectPool<VfxReference>> _poolMap = new();
        readonly Dictionary<VfxKey, VfxData> _map = new();
        readonly List<VfxInstance> _vfxInstances = new();
        ObjectPool<VfxInstance> _vfxInstancePool;
        GameObject _vfxRoot;

        readonly Dictionary<TrailVfxReference, ObjectPool<TrailVfxReference>> _trailPoolMap = new();
        readonly Dictionary<TrailVfxKey, TrailVfxData> _trailMap = new();
        readonly List<TrailVfxInstance> _trailInstances = new();
        ObjectPool<TrailVfxInstance> _trailInstancePool;

        readonly Dictionary<ParticleTrailVfxReference, ObjectPool<ParticleTrailVfxReference>> _particleTrailPoolMap = new();
        readonly Dictionary<ParticleTrailVfxKey, ParticleTrailVfxData> _particleTrailMap = new();
        readonly List<ParticleTrailVfxInstance> _particleTrailInstances = new();
        ObjectPool<ParticleTrailVfxInstance> _particleTrailInstancePool;

        public void Construct(UpdateManager update)
        {
            Instance = this;
            _vfxRoot = new("VfxRoot");

            _vfxInstancePool = new(createFunc: () => new VfxInstance());
            foreach (var data in _vfxDataSO.VfxDataList)
                _map[data.Key] = data;

            _trailInstancePool = new(createFunc: () => new TrailVfxInstance());
            foreach (var data in _vfxDataSO.TrailVfxDataList)
                _trailMap[data.Key] = data;

            _particleTrailInstancePool = new(createFunc: () => new ParticleTrailVfxInstance());
            foreach (var data in _vfxDataSO.ParticleTrailVfxDataList)
                _particleTrailMap[data.Key] = data;

            update.Register(this);
        }

        public void OnUpdate(float deltaTime)
        {
            for (var i = _vfxInstances.Count - 1; i >= 0; i--)
            {
                var vfxInstance = _vfxInstances[i];
                vfxInstance.OnUpdate(deltaTime);
                if (!vfxInstance.ReadyToRelease)
                    continue;
                _vfxInstances.RemoveAt(i);
                vfxInstance.Pool.Release(vfxInstance.Vfx);
                _vfxInstancePool.Release(vfxInstance);
            }

            for (var i = _trailInstances.Count - 1; i >= 0; i--)
            {
                var trailInstance = _trailInstances[i];
                trailInstance.OnUpdate(deltaTime);
                if (!trailInstance.ReadyToRelease)
                    continue;
                _trailInstances.RemoveAt(i);
                trailInstance.Pool.Release(trailInstance.Vfx);
                _trailInstancePool.Release(trailInstance);
            }

            for (var i = _particleTrailInstances.Count - 1; i >= 0; i--)
            {
                var trailInstance = _particleTrailInstances[i];
                trailInstance.OnUpdate(deltaTime);
                if (!trailInstance.ReadyToRelease)
                    continue;
                _particleTrailInstances.RemoveAt(i);
                trailInstance.Pool.Release(trailInstance.Vfx);
                _particleTrailInstancePool.Release(trailInstance);
            }
        }

        public void Play(VfxKey key, Vector3 position) => Play(key, position, Quaternion.identity);

        public void Play(VfxKey key, Vector3 position, Quaternion rotation)
        {
            if (key == VfxKey.None)
                return;

            if (!_map.ContainsKey(key))
            {
                Debug.LogError($"VfxKey not found: {key}");
                return;
            }

            Spawn(key, position, rotation);
        }

        public GameObject Spawn(VfxKey key, Vector3 position, Quaternion rotation)
        {
            var data = _map[key];
            var pool = GetOrCreatePool(data.Prefab);
            var vfx = pool.Get();
            vfx.transform.SetPositionAndRotation(position, rotation);
            vfx.gameObject.SetActive(false);

            var vfxInstance = _vfxInstancePool.Get();
            vfxInstance.OnPoolGet(vfx, pool, data.LifeTime);
            _vfxInstances.Add(vfxInstance);
            vfx.gameObject.SetActive(true);
            return vfx.gameObject;
        }

        public bool TryAttachBody(VfxKey key, Transform parent, out VfxInstance body)
        {
            if (!TryGetData(key, out var data))
            {
                body = null;
                return false;
            }

            var pool = GetOrCreatePool(data.Prefab);
            var vfx = pool.Get();
            var tr = vfx.transform;
            tr.SetParent(parent, false);
            tr.localPosition = Vector3.zero;
            tr.localRotation = Quaternion.identity;
            tr.localScale = Vector3.one;
            vfx.Particle.Clear(true);
            vfx.Particle.Play(true);

            body = _vfxInstancePool.Get();
            body.OnAttached(vfx, pool);
            return true;
        }

        public bool TrySpawnManual(VfxKey key, Vector3 position, out VfxInstance body)
        {
            if (!TryGetData(key, out var data))
            {
                body = null;
                return false;
            }

            var pool = GetOrCreatePool(data.Prefab);
            var vfx = pool.Get();
            var tr = vfx.transform;
            tr.SetParent(_vfxRoot.transform, true);
            tr.SetPositionAndRotation(position, Quaternion.identity);
            vfx.Particle.Clear(true);
            vfx.Particle.Play(true);

            body = _vfxInstancePool.Get();
            body.OnAttached(vfx, pool);
            return true;
        }

        public void ReleaseAttachedBody(VfxInstance body)
        {
            body.Vfx.transform.SetParent(_vfxRoot.transform, true);
            body.Pool.Release(body.Vfx);
            _vfxInstancePool.Release(body);
        }

        public bool TrySpawnTrail(TrailVfxKey key, Vector3 position, Transform followTransform, out TrailVfxInstance trailVfx)
        {
            trailVfx = null;
            if (key == TrailVfxKey.None)
                return false;

            if (!_trailMap.TryGetValue(key, out var data))
            {
                Debug.LogError($"TrailVfxKey not found: {key}");
                return false;
            }

            var pool = GetOrCreateTrailPool(data.Prefab);
            var vfx = pool.Get();
            vfx.transform.position = position;
            vfx.Trail.Clear();
            vfx.Trail.emitting = true;

            trailVfx = _trailInstancePool.Get();
            trailVfx.OnPoolGet(vfx, pool, followTransform);
            _trailInstances.Add(trailVfx);
            return true;
        }

        public void ReleaseTrailRenderer(TrailVfxInstance trailInstance)
        {
            trailInstance.Vfx.Trail.emitting = false;
            trailInstance.EndFollow(trailInstance.Vfx.Trail.time);
        }

        public bool TrySpawnParticleTrail(ParticleTrailVfxKey key, Vector3 position, Transform followTransform, out ParticleTrailVfxInstance trailVfx)
        {
            trailVfx = null;
            if (key == ParticleTrailVfxKey.None)
                return false;

            if (!_particleTrailMap.TryGetValue(key, out var data))
            {
                Debug.LogError($"ParticleTrailVfxKey not found: {key}");
                return false;
            }

            var pool = GetOrCreateParticleTrailPool(data.Prefab);
            var vfx = pool.Get();
            vfx.transform.position = position;
            vfx.Particle.Clear(true);
            vfx.Particle.Play(true);

            trailVfx = _particleTrailInstancePool.Get();
            trailVfx.OnPoolGet(vfx, pool, followTransform);
            _particleTrailInstances.Add(trailVfx);
            return true;
        }

        public void ReleaseParticleTrail(ParticleTrailVfxInstance trailInstance) => trailInstance.EndFollow();

        bool TryGetData(VfxKey key, out VfxData data)
        {
            data = null;
            if (key == VfxKey.None)
                return false;

            if (_map.TryGetValue(key, out data))
                return true;

            Debug.LogError($"VfxKey not found: {key}");
            return false;
        }

        ObjectPool<VfxReference> GetOrCreatePool(VfxReference prefab)
        {
            if (_poolMap.TryGetValue(prefab, out var pool))
                return pool;

            pool = new(
                createFunc: () => Instantiate(prefab, _vfxRoot.transform),
                actionOnGet: vfx => vfx.gameObject.SetActive(true),
                actionOnRelease: vfx =>
                {
                    vfx.Particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    vfx.gameObject.SetActive(false);
                },
                actionOnDestroy: DestroyPooled);

            _poolMap.Add(prefab, pool);
            return pool;
        }

        ObjectPool<TrailVfxReference> GetOrCreateTrailPool(TrailVfxReference prefab)
        {
            if (_trailPoolMap.TryGetValue(prefab, out var pool))
                return pool;

            pool = new(
                createFunc: () => Instantiate(prefab, _vfxRoot.transform),
                actionOnGet: vfx => vfx.gameObject.SetActive(true),
                actionOnRelease: vfx =>
                {
                    vfx.Trail.Clear();
                    vfx.gameObject.SetActive(false);
                },
                actionOnDestroy: DestroyPooled);

            _trailPoolMap.Add(prefab, pool);
            return pool;
        }

        ObjectPool<ParticleTrailVfxReference> GetOrCreateParticleTrailPool(ParticleTrailVfxReference prefab)
        {
            if (_particleTrailPoolMap.TryGetValue(prefab, out var pool))
                return pool;

            pool = new(
                createFunc: () => Instantiate(prefab, _vfxRoot.transform),
                actionOnGet: vfx => vfx.gameObject.SetActive(true),
                actionOnRelease: vfx =>
                {
                    vfx.Particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    vfx.gameObject.SetActive(false);
                },
                actionOnDestroy: DestroyPooled);

            _particleTrailPoolMap.Add(prefab, pool);
            return pool;
        }

        static void DestroyPooled(Component vfx)
        {
            if (vfx != null)
                Destroy(vfx.gameObject);
        }

        void OnDestroy()
        {
            foreach (var pool in _poolMap.Values)
                pool.Dispose();
            foreach (var pool in _trailPoolMap.Values)
                pool.Dispose();
            foreach (var pool in _particleTrailPoolMap.Values)
                pool.Dispose();
        }
    }
}

using System;
using System.Collections.Generic;
using Game.Runtime.Core;
using UnityEngine;

namespace Game.Runtime.Manager
{
    public class UpdateManager : MonoBehaviour
    {
        public static UpdateManager Instance { get; private set; }

        TimeManager _time;
        HashSet<IUpdatable>[] _buckets;
        readonly HashSet<IFixedUpdatable> _fixedUpdatables = new();
        readonly List<IUpdatable> _snapshot = new(256);
        readonly List<IFixedUpdatable> _fixedSnapshot = new(64);

        public void Construct(TimeManager time)
        {
            Instance = this;
            _time = time;

            var orderCount = Enum.GetValues(typeof(UpdateOrder)).Length;
            _buckets = new HashSet<IUpdatable>[orderCount];
            for (var i = 0; i < orderCount; i++)
                _buckets[i] = new();
        }

        public void Register(IUpdatable updatable) => _buckets[(int)updatable.UpdateOrder].Add(updatable);

        public void Unregister(IUpdatable updatable) => _buckets[(int)updatable.UpdateOrder].Remove(updatable);

        public void Register(IFixedUpdatable fixedUpdatable) => _fixedUpdatables.Add(fixedUpdatable);

        public void Unregister(IFixedUpdatable fixedUpdatable) => _fixedUpdatables.Remove(fixedUpdatable);

        void Update()
        {
            if (_time.IsGamePaused)
                return;

            var deltaTime = Time.deltaTime;
            _time.OnUpdate(deltaTime);

            for (var i = 0; i < _buckets.Length && !_time.IsGamePaused; i++)
                UpdateBucket(_buckets[i], deltaTime);
        }

        void UpdateBucket(HashSet<IUpdatable> bucket, float deltaTime)
        {
            _snapshot.Clear();
            _snapshot.AddRange(bucket);

            for (var i = 0; i < _snapshot.Count; i++)
            {
                if (_time.IsGamePaused)
                    break;
                _snapshot[i].OnUpdate(deltaTime);
            }
        }

        void FixedUpdate()
        {
            if (_time.IsGamePaused)
                return;

            var fixedDeltaTime = Time.fixedDeltaTime;
            _fixedSnapshot.Clear();
            _fixedSnapshot.AddRange(_fixedUpdatables);

            for (var i = 0; i < _fixedSnapshot.Count; i++)
                _fixedSnapshot[i].OnFixedUpdate(fixedDeltaTime);
        }
    }
}

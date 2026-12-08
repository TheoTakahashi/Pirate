using System;
using System.Collections.Generic;
using Game.Runtime.Core;
using UnityEngine;

namespace Game.Runtime.Manager
{
    /// <summary>
    /// 게임 로직의 단일 프레임 루프. IUpdatable을 UpdateOrder 버킷 순서대로 돌린다.
    /// 일시정지 중에는 프레임 전체를 건너뛰고, 버킷 도중 Pause가 걸리면 남은 호출도 끊는다.
    /// </summary>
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
            // OnUpdate 안에서 Register/Unregister가 일어날 수 있어 스냅샷을 돈다.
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

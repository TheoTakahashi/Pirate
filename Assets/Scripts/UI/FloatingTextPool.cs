using System.Collections.Generic;
using Game.Runtime.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.UI
{
    public class FloatingTextPool : IUpdatable
    {
        readonly ObjectPool<FloatingText> _pool;
        readonly List<FloatingText> _active = new();
        readonly Transform _cameraTransform;

        public UpdateOrder UpdateOrder => UpdateOrder.Late;

        public FloatingTextPool(Transform root, FloatingText prefab, Transform cameraTransform)
        {
            _cameraTransform = cameraTransform;
            prefab.gameObject.SetActive(false);
            _pool = new(
                createFunc: () =>
                {
                    var text = Object.Instantiate(prefab, root);
                    text.Construct();
                    return text;
                },
                actionOnGet: text => text.gameObject.SetActive(true),
                actionOnRelease: text => text.gameObject.SetActive(false),
                actionOnDestroy: text =>
                {
                    if (text != null)
                        Object.Destroy(text.gameObject);
                });
        }

        public void Show(string text, Color color, Vector3 worldPosition)
        {
            var floatingText = _pool.Get();
            floatingText.Set(text, color, worldPosition, _cameraTransform);
            _active.Add(floatingText);
        }

        public void OnUpdate(float deltaTime)
        {
            for (var i = _active.Count - 1; i >= 0; i--)
            {
                var floatingText = _active[i];
                floatingText.Tick(deltaTime, _cameraTransform);
                if (!floatingText.IsExpired)
                    continue;
                _active.RemoveAt(i);
                _pool.Release(floatingText);
            }
        }

        public void Dispose() => _pool.Dispose();
    }
}

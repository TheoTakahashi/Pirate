using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class FloatingText : MonoBehaviour
    {
        [SerializeField] TMP_Text _text;
        [SerializeField] float _lifeTime = 1.2f;
        [SerializeField] float _riseSpeed = 1f;
        [SerializeField] float _horizontalJitter = 0.3f;
        [SerializeField] float _verticalJitter = 0.3f;

        RectTransform _rect;
        float _timer;

        public bool IsExpired => _timer >= _lifeTime;

        public void Construct()
        {
            _rect = transform as RectTransform;
        }

        public void Set(string text, Color color, Vector3 worldPosition, Transform cameraTransform)
        {
            _timer = 0f;
            _text.text = text;
            _text.color = color;
            var jitter = new Vector3(
                Random.Range(-_horizontalJitter, _horizontalJitter),
                Random.Range(0f, _verticalJitter),
                0f);
            _rect.position = worldPosition + jitter;
            _rect.rotation = cameraTransform.rotation;
        }

        public void Tick(float deltaTime, Transform cameraTransform)
        {
            _timer += deltaTime;
            _rect.position += Vector3.up * (_riseSpeed * deltaTime);
            _rect.rotation = cameraTransform.rotation;
        }
    }
}

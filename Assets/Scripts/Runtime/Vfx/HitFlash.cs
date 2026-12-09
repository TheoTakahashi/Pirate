using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Game.Runtime.Vfx
{
    public class HitFlash : MonoBehaviour
    {
        const string EmissionKeyword = "_EMISSION";

        static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        static readonly int BrightnessId = Shader.PropertyToID("_Brightness");

        Material[] _materials;
        Color[] _originalEmission;
        float[] _originalBrightness;
        bool[] _hasEmission;
        bool[] _hasBrightness;
        bool[] _hadEmissionKeyword;

        float _duration;
        Color _emissionFlash;
        float _brightnessBoost;
        Tween _tween;
        bool _flashing;

        public void Construct(float duration, Color flashColor, float emissionIntensity)
        {
            _duration = Mathf.Max(0.03f, duration);
            var tint = flashColor.a < 0.01f ? Color.white : flashColor;
            var intensity = Mathf.Max(0.1f, emissionIntensity);
            _emissionFlash = new Color(tint.r * intensity, tint.g * intensity, tint.b * intensity, 1f);
            _brightnessBoost = intensity * 0.35f;
            CacheMaterials();
        }

        void CacheMaterials()
        {
            var renderers = GetComponentsInChildren<Renderer>(true);
            List<Material> materials = new(4);
            foreach (var r in renderers)
            {
                if (r is ParticleSystemRenderer or TrailRenderer or LineRenderer)
                    continue;
                materials.AddRange(r.materials);
            }

            _materials = materials.ToArray();
            var n = _materials.Length;
            _originalEmission = new Color[n];
            _originalBrightness = new float[n];
            _hasEmission = new bool[n];
            _hasBrightness = new bool[n];
            _hadEmissionKeyword = new bool[n];

            for (var i = 0; i < n; i++)
            {
                var mat = _materials[i];
                _hasEmission[i] = mat.HasProperty(EmissionColorId);
                if (_hasEmission[i])
                {
                    _originalEmission[i] = mat.GetColor(EmissionColorId);
                    _hadEmissionKeyword[i] = mat.IsKeywordEnabled(EmissionKeyword);
                }

                _hasBrightness[i] = mat.HasProperty(BrightnessId);
                if (_hasBrightness[i])
                    _originalBrightness[i] = mat.GetFloat(BrightnessId);
            }
        }

        public void Play()
        {
            if (_materials.Length == 0)
                return;

            ApplyFlash();
            _tween?.Kill();
            _tween = DOVirtual.DelayedCall(_duration, ClearFlash, ignoreTimeScale: false);
        }

        public void ResetForPool()
        {
            _tween?.Kill();
            _tween = null;
            ClearFlash();
        }

        void ApplyFlash()
        {
            _flashing = true;
            for (var i = 0; i < _materials.Length; i++)
            {
                var mat = _materials[i];
                if (_hasEmission[i])
                {
                    mat.EnableKeyword(EmissionKeyword);
                    mat.SetColor(EmissionColorId, _emissionFlash);
                }
                else if (_hasBrightness[i])
                {
                    mat.SetFloat(BrightnessId, _originalBrightness[i] + _brightnessBoost);
                }
            }
        }

        void ClearFlash()
        {
            _tween = null;
            if (!_flashing)
                return;

            for (var i = 0; i < _materials.Length; i++)
            {
                var mat = _materials[i];
                if (_hasEmission[i])
                {
                    mat.SetColor(EmissionColorId, _originalEmission[i]);
                    if (!_hadEmissionKeyword[i])
                        mat.DisableKeyword(EmissionKeyword);
                }

                if (_hasBrightness[i])
                    mat.SetFloat(BrightnessId, _originalBrightness[i]);
            }

            _flashing = false;
        }

        void OnDestroy() => _tween?.Kill();
    }
}

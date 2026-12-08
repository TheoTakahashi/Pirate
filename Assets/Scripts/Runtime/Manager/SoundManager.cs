#nullable enable

using System.Collections.Generic;
using DG.Tweening;
using Game.Data;
using Sonity;
using UnityEngine;
using UnityEngine.Audio;

namespace Game.Runtime.Manager
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; } = null!;

        [SerializeField] Sonity.SoundManager _sonity = null!;
        [SerializeField] SoundBankSO _bank = null!;

        [SerializeField] AudioMixer _gameMixer = null!;

        const string MusicLowpassParam = "MusicLowpassCutoff";
        const string MusicVolumeParam = "MusicVolume";

        [Header("Music Muffle")]
        [SerializeField] float _musicCutoffOpen = 22000f;
        [SerializeField] float _musicCutoffMuffled = 700f;
        [SerializeField] float _musicVolumeOpen = 0f;
        [SerializeField] float _musicVolumeMuffled = -5f;

        [Header("SFX Spam Duck")]
        [Tooltip("이 시간(초) 안의 Play2D/Play3D 횟수로 스팸 볼륨을 계산. unscaledTime.")]
        [SerializeField] float _spamWindowSeconds = 0.35f;
        [Tooltip("윈도우 안 이 개수까지는 풀볼륨. 초과분부터 감쇠.")]
        [SerializeField] int _spamFullVolumeCount = 2;
        [Tooltip("풀볼륨 초과 후, 이만큼 더 쌓이면 최소 볼륨에 도달.")]
        [SerializeField] int _spamFalloffCount = 8;
        [Tooltip("스팸 최대일 때 볼륨 배율(0~1).")]
        [SerializeField] [Range(0.05f, 1f)] float _spamMinVolumeRatio = 0.2f;

        readonly Dictionary<SoundKey, SoundEvent> _map = new();
        readonly Queue<float> _recentSfxTimes = new();
        readonly SoundParameterVolumeRatio _spamVolumeParam = new(1f);
        readonly SoundParameterVolumeRatio _bgmVolumeParam = new(1f, UpdateMode.Continuous);
        float _masterVolume = 1f;
        float _sfxVolume = 1f;
        Tween? _musicMuffleTween;

        public float MasterVolume
        {
            get => _masterVolume;
            set
            {
                _masterVolume = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(PlayerPrefsKeys.MasterVolume, _masterVolume);
                ApplyMasterVolume();
            }
        }

        public float BgmVolume
        {
            get => _bgmVolumeParam.VolumeRatio;
            set
            {
                _bgmVolumeParam.VolumeRatio = value;
                PlayerPrefs.SetFloat(PlayerPrefsKeys.BgmVolume, _bgmVolumeParam.VolumeRatio);
            }
        }

        public float SfxVolume
        {
            get => _sfxVolume;
            set
            {
                _sfxVolume = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(PlayerPrefsKeys.SfxVolume, _sfxVolume);
            }
        }

        public void Construct()
        {
            Instance = this;

            _map.Clear();
            foreach (var entry in _bank.Entries)
            {
                if (entry.Event == null)
                    continue;
                _map[entry.Key] = entry.Event;
            }

            _masterVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.MasterVolume, 1f);
            _bgmVolumeParam.VolumeRatio = PlayerPrefs.GetFloat(PlayerPrefsKeys.BgmVolume, 1f);
            _sfxVolume = PlayerPrefs.GetFloat(PlayerPrefsKeys.SfxVolume, 1f);
            ApplyMasterVolume();
        }

        public bool TryGetSoundEvent(SoundKey key, out SoundEvent soundEvent)
        {
            if (key == SoundKey.None)
            {
                Debug.Assert(false, "SoundKey.None은 유효한 사운드 키가 아닙니다");
                soundEvent = null!;
                return false;
            }

            if (_map.TryGetValue(key, out soundEvent!))
                return true;

            Debug.Assert(false, $"SoundEvent를 찾을 수 없습니다: {key}");
            return false;
        }

        public void Play2DSound(SoundKey key)
        {
            if (!TryGetSoundEvent(key, out var soundEvent))
                return;

            var volume = RegisterSpamAndGetVolumeRatio();
            if (volume >= 0.999f)
                soundEvent.UIPlay();
            else
            {
                _spamVolumeParam.VolumeRatio = volume;
                soundEvent.UIPlay(_spamVolumeParam);
            }
        }

        public void Play3DSound(SoundKey key, Transform owner)
        {
            if (!TryGetSoundEvent(key, out var soundEvent))
                return;

            var volume = RegisterSpamAndGetVolumeRatio();
            if (volume >= 0.999f)
                soundEvent.Play(owner);
            else
            {
                _spamVolumeParam.VolumeRatio = volume;
                soundEvent.Play(owner, _spamVolumeParam);
            }
        }

        public void Play3DSound(SoundKey key, Vector3 position)
        {
            if (!TryGetSoundEvent(key, out var soundEvent))
                return;

            var volume = RegisterSpamAndGetVolumeRatio();
            if (volume >= 0.999f)
                soundEvent.PlayAtPosition(transform, position);
            else
            {
                _spamVolumeParam.VolumeRatio = volume;
                soundEvent.PlayAtPosition(transform, position, _spamVolumeParam);
            }
        }

        public void PlayUIButtonClick() => Play2DSound(SoundKey.UI_Button_Click);

        public void PlayBGM(SoundKey key)
        {
            if (TryGetSoundEvent(key, out var soundEvent))
                soundEvent.MusicPlay(true, true, _bgmVolumeParam);
        }

        public void StopBGM() => _sonity.MusicStopAll();

        public void SetMusicMuffled(bool muffled, float duration = 0.35f)
        {
            _musicMuffleTween?.Kill();

            var cutoffTarget = muffled ? _musicCutoffMuffled : _musicCutoffOpen;
            var volumeTarget = muffled ? _musicVolumeMuffled : _musicVolumeOpen;

            if (!_gameMixer.GetFloat(MusicLowpassParam, out var cutoffFrom))
                cutoffFrom = _musicCutoffOpen;
            if (!_gameMixer.GetFloat(MusicVolumeParam, out var volumeFrom))
                volumeFrom = _musicVolumeOpen;

            _musicMuffleTween = DOTween.Sequence()
                .Join(DOVirtual.Float(cutoffFrom, cutoffTarget, duration,
                    v => _gameMixer.SetFloat(MusicLowpassParam, v)))
                .Join(DOVirtual.Float(volumeFrom, volumeTarget, duration,
                    v => _gameMixer.SetFloat(MusicVolumeParam, v)))
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        void ApplyMasterVolume() => _sonity.SetGlobalVolumeRatio(_masterVolume);

        float RegisterSpamAndGetVolumeRatio()
        {
            var now = Time.unscaledTime;
            var window = Mathf.Max(0.01f, _spamWindowSeconds);
            while (_recentSfxTimes.Count > 0 && now - _recentSfxTimes.Peek() > window)
                _recentSfxTimes.Dequeue();

            _recentSfxTimes.Enqueue(now);

            var full = Mathf.Max(1, _spamFullVolumeCount);
            var falloff = Mathf.Max(1, _spamFalloffCount);
            var excess = _recentSfxTimes.Count - full;
            if (excess <= 0)
                return _sfxVolume;

            var t = Mathf.Clamp01(excess / (float)falloff);
            return Mathf.Lerp(1f, _spamMinVolumeRatio, t) * _sfxVolume;
        }
    }
}

using System;
using System.Collections.Generic;
using Game.Runtime.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public struct SettingsMenuValues
    {
        public float MasterVolume;
        public float BgmVolume;
        public float SfxVolume;
        public int ResolutionIndex;
        public bool Fullscreen;
    }

    public class SettingsMenuView : MonoBehaviour, IDisposable
    {
        [Serializable]
        struct Tab
        {
            public Button Button;
            public Image Background;
            public GameObject Panel;
        }

        [SerializeField] GameObject _root;
        [Tooltip("탭이 없으면 비워둔다. 모든 항목이 한 패널에 보인다.")]
        [SerializeField] Tab[] _tabs = Array.Empty<Tab>();
        [SerializeField] Color _tabSelectedColor = new(0.35f, 0.40f, 0.46f, 1f);
        [SerializeField] Color _tabNormalColor = new(0.08f, 0.10f, 0.12f, 0.6f);
        [SerializeField] Slider _masterVolumeSlider;
        [SerializeField] Slider _bgmVolumeSlider;
        [SerializeField] Slider _sfxVolumeSlider;
        [SerializeField] TMP_Dropdown _resolutionDropdown;
        [SerializeField] Toggle _fullscreenToggle;
        [SerializeField] Button _closeButton;

        public event Action OnClose;
        public event Action<int> OnTabSelected;
        public event Action<float> OnMasterVolumeChanged;
        public event Action<float> OnBgmVolumeChanged;
        public event Action<float> OnSfxVolumeChanged;
        public event Action<int> OnResolutionChanged;
        public event Action<bool> OnFullscreenChanged;

        public void Construct(SoundManager sound)
        {
            for (var i = 0; i < _tabs.Length; i++)
            {
                var index = i;
                _tabs[i].Button.onClick.AddListener(() =>
                {
                    sound.PlayUIButtonClick();
                    OnTabSelected?.Invoke(index);
                });
            }
            _masterVolumeSlider.onValueChanged.AddListener(value => OnMasterVolumeChanged?.Invoke(value));
            _bgmVolumeSlider.onValueChanged.AddListener(value => OnBgmVolumeChanged?.Invoke(value));
            _sfxVolumeSlider.onValueChanged.AddListener(value => OnSfxVolumeChanged?.Invoke(value));
            _resolutionDropdown.onValueChanged.AddListener(index => OnResolutionChanged?.Invoke(index));
            _fullscreenToggle.onValueChanged.AddListener(value => OnFullscreenChanged?.Invoke(value));
            _closeButton.onClick.AddListener(() =>
            {
                sound.PlayUIButtonClick();
                OnClose?.Invoke();
            });
            Hide();
        }

        public void SetResolutionOptions(List<string> options)
        {
            _resolutionDropdown.ClearOptions();
            _resolutionDropdown.AddOptions(options);
        }

        public void Show(SettingsMenuValues values)
        {
            _masterVolumeSlider.SetValueWithoutNotify(values.MasterVolume);
            _bgmVolumeSlider.SetValueWithoutNotify(values.BgmVolume);
            _sfxVolumeSlider.SetValueWithoutNotify(values.SfxVolume);
            _resolutionDropdown.SetValueWithoutNotify(values.ResolutionIndex);
            _fullscreenToggle.SetIsOnWithoutNotify(values.Fullscreen);
            _root.SetActive(true);
        }

        public void SelectTab(int index)
        {
            for (var i = 0; i < _tabs.Length; i++)
            {
                var selected = i == index;
                _tabs[i].Panel.SetActive(selected);
                _tabs[i].Background.color = selected ? _tabSelectedColor : _tabNormalColor;
            }
        }

        public void Hide() => _root.SetActive(false);

        public void Dispose()
        {
            foreach (var tab in _tabs)
                tab.Button.onClick.RemoveAllListeners();
            _masterVolumeSlider.onValueChanged.RemoveAllListeners();
            _bgmVolumeSlider.onValueChanged.RemoveAllListeners();
            _sfxVolumeSlider.onValueChanged.RemoveAllListeners();
            _resolutionDropdown.onValueChanged.RemoveAllListeners();
            _fullscreenToggle.onValueChanged.RemoveAllListeners();
            _closeButton.onClick.RemoveAllListeners();
        }
    }
}

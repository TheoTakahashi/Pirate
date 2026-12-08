using System;
using System.Collections.Generic;
using Game.Runtime.Manager;
using R3;
using UnityEngine;

namespace Game.UI
{
    public class SettingsMenuPresenter : IDisposable
    {
        readonly SettingsMenuView _view;
        readonly SoundManager _sound;
        readonly UIEscapeStack _escapeStack;
        readonly Action _escapeAction;
        readonly List<Vector2Int> _resolutions = new();
        DisposableBag _bag;

        public event Action OnCloseRequested;

        public SettingsMenuPresenter(SettingsMenuView view, SoundManager sound, UIEscapeStack escapeStack)
        {
            _view = view;
            _sound = sound;
            _escapeStack = escapeStack;
            _escapeAction = Hide;
            _view.Construct(sound);
            BuildResolutionOptions();

            _view.OnClose += RequestClose;
            _view.OnTabSelected += _view.SelectTab;
            _view.OnMasterVolumeChanged += SetMasterVolume;
            _view.OnBgmVolumeChanged += SetBgmVolume;
            _view.OnSfxVolumeChanged += SetSfxVolume;
            _view.OnResolutionChanged += SetResolution;
            _view.OnFullscreenChanged += SetFullscreen;
            Disposable.Create(() =>
                {
                    _view.OnClose -= RequestClose;
                    _view.OnTabSelected -= _view.SelectTab;
                    _view.OnMasterVolumeChanged -= SetMasterVolume;
                    _view.OnBgmVolumeChanged -= SetBgmVolume;
                    _view.OnSfxVolumeChanged -= SetSfxVolume;
                    _view.OnResolutionChanged -= SetResolution;
                    _view.OnFullscreenChanged -= SetFullscreen;
                })
                .AddTo(ref _bag);
        }

        void BuildResolutionOptions()
        {
            _resolutions.Clear();
            foreach (var resolution in Screen.resolutions)
            {
                var size = new Vector2Int(resolution.width, resolution.height);
                if (!_resolutions.Contains(size))
                    _resolutions.Add(size);
            }
            _resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));

            List<string> options = new();
            foreach (var size in _resolutions)
                options.Add($"{size.x} x {size.y}");
            _view.SetResolutionOptions(options);
        }

        void RequestClose() => OnCloseRequested?.Invoke();

        public void Enter()
        {
            _view.Show(new SettingsMenuValues
            {
                MasterVolume = _sound.MasterVolume,
                BgmVolume = _sound.BgmVolume,
                SfxVolume = _sound.SfxVolume,
                ResolutionIndex = FindCurrentResolutionIndex(),
                Fullscreen = Screen.fullScreen,
            });
            _view.SelectTab(0);
        }

        public void Exit() => _view.Hide();

        public void Show()
        {
            Enter();
            _escapeStack.Push(_escapeAction);
        }

        public void Hide()
        {
            _escapeStack.Remove(_escapeAction);
            Exit();
        }

        int FindCurrentResolutionIndex()
        {
            var index = _resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
            return index >= 0 ? index : _resolutions.Count - 1;
        }

        void SetMasterVolume(float volume) => _sound.MasterVolume = volume;

        void SetBgmVolume(float volume) => _sound.BgmVolume = volume;

        void SetSfxVolume(float volume) => _sound.SfxVolume = volume;

        void SetResolution(int index)
        {
            var resolution = _resolutions[index];
            Screen.SetResolution(resolution.x, resolution.y, Screen.fullScreenMode);
        }

        void SetFullscreen(bool fullscreen)
            => Screen.fullScreenMode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

        public void Dispose()
        {
            _bag.Dispose();
            _view.Dispose();
        }
    }
}

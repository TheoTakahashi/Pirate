using System;
using Game.Runtime.Manager;
using R3;

namespace Game.UI
{
    public class PauseMenuPresenter : IDisposable
    {
        readonly PauseMenuView _view;
        readonly TimeManager _time;
        readonly SoundManager _sound;
        DisposableBag _bag;
        bool _isPaused;

        public bool IsPaused => _isPaused;

        public event Action OnSettingsRequested;
        public event Action OnQuitRequested;

        public PauseMenuPresenter(PauseMenuView view, TimeManager time, SoundManager sound)
        {
            _view = view;
            _time = time;
            _sound = sound;
            _view.Construct(sound);

            _view.OnResume += Resume;
            _view.OnSettings += RequestSettings;
            _view.OnQuit += RequestQuit;
            Disposable.Create(() =>
                {
                    _view.OnResume -= Resume;
                    _view.OnSettings -= RequestSettings;
                    _view.OnQuit -= RequestQuit;
                })
                .AddTo(ref _bag);
        }

        public void Toggle()
        {
            if (_isPaused)
                Resume();
            else
                Pause();
        }

        public void Pause()
        {
            if (_isPaused)
                return;

            _isPaused = true;
            _view.Show();
            _time.Pause();
            _sound.SetMusicMuffled(true);
        }

        public void Resume()
        {
            if (!_isPaused)
                return;

            _isPaused = false;
            _sound.SetMusicMuffled(false);
            _time.Resume();
            _view.Hide();
        }

        void RequestSettings() => OnSettingsRequested?.Invoke();

        void RequestQuit() => OnQuitRequested?.Invoke();

        public void Dispose()
        {
            _bag.Dispose();
            _view.Dispose();
        }
    }
}

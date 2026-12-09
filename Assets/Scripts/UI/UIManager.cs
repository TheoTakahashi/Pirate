using Game.Runtime.Interaction;
using Game.Runtime.Manager;
using R3;
using UnityEngine;

namespace Game.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] TimeManager _time;
        [SerializeField] UpdateManager _update;
        [SerializeField] SoundManager _sound;
        [SerializeField] InputManager _input;
        [SerializeField] ScreenTransitionManager _transition;
        [SerializeField] InteractionSystem _interaction;

        [Header("Views")]
        [SerializeField] ScreenFadeView _screenFadeView;
        [SerializeField] PauseMenuView _pauseMenuView;
        [SerializeField] SettingsMenuView _settingsMenuView;
        [SerializeField] ToastView _toastView;
        [SerializeField] InteractionPromptView _interactionPromptView;

        [Header("Floating Text")]
        [SerializeField] FloatingText _floatingTextPrefab;
        [SerializeField] Transform _floatingTextRoot;

        DisposableBag _bag;
        UIEscapeStack _escapeStack;
        UIScreenNavigator _screenNavigator;
        PauseMenuPresenter _pauseMenuPresenter;
        SettingsMenuPresenter _settingsMenuPresenter;
        SettingsMenuScreen _settingsMenuScreen;

        public FloatingTextPool FloatingText { get; private set; }
        public ToastPresenter Toast { get; private set; }
        public UIScreenNavigator ScreenNavigator => _screenNavigator;

        public void Construct()
        {
            _escapeStack = new();
            _screenNavigator = new();

            new ScreenFadePresenter(_screenFadeView, _transition, _input).AddTo(ref _bag);

            _settingsMenuPresenter = new SettingsMenuPresenter(_settingsMenuView, _sound, _escapeStack);
            _settingsMenuPresenter.AddTo(ref _bag);
            _settingsMenuScreen = new SettingsMenuScreen(_settingsMenuPresenter);
            _settingsMenuPresenter.OnCloseRequested += OnSettingsCloseRequested;
            Disposable.Create(() => _settingsMenuPresenter.OnCloseRequested -= OnSettingsCloseRequested)
                .AddTo(ref _bag);

            _pauseMenuPresenter = new PauseMenuPresenter(_pauseMenuView, _time, _sound);
            _pauseMenuPresenter.AddTo(ref _bag);
            _pauseMenuPresenter.OnSettingsRequested += _settingsMenuPresenter.Show;
            _pauseMenuPresenter.OnQuitRequested += Quit;
            Disposable.Create(() =>
                {
                    _pauseMenuPresenter.OnSettingsRequested -= _settingsMenuPresenter.Show;
                    _pauseMenuPresenter.OnQuitRequested -= Quit;
                })
                .AddTo(ref _bag);

            var cameraTransform = Camera.main.transform;

            Toast = new ToastPresenter(_toastView);
            Toast.AddTo(ref _bag);

            new InteractionPromptPresenter(_interactionPromptView, _interaction, _update, cameraTransform).AddTo(ref _bag);

            FloatingText = new FloatingTextPool(_floatingTextRoot, _floatingTextPrefab, cameraTransform);
            _update.Register(FloatingText);
            Disposable.Create(() =>
                {
                    _update.Unregister(FloatingText);
                    FloatingText.Dispose();
                })
                .AddTo(ref _bag);

            _input.EscapePerformed
                .Subscribe(OnEscapePerformed)
                .AddTo(ref _bag);
        }

        public void OpenSettingsPage() => _screenNavigator.Push(_settingsMenuScreen);

        void OnSettingsCloseRequested()
        {
            if (!_screenNavigator.TryPop())
                _settingsMenuPresenter.Hide();
        }

        void OnEscapePerformed(Unit _)
        {
            if (_escapeStack.TryPop())
                return;
            if (_screenNavigator.TryPop())
                return;
            _pauseMenuPresenter.Toggle();
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void OnDestroy() => _bag.Dispose();
    }
}

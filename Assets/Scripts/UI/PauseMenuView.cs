using System;
using Game.Runtime.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class PauseMenuView : MonoBehaviour, IDisposable
    {
        [SerializeField] GameObject _root;
        [SerializeField] Button _resumeButton;
        [SerializeField] Button _settingsButton;
        [SerializeField] Button _quitButton;

        public event Action OnResume;
        public event Action OnSettings;
        public event Action OnQuit;

        public void Construct(SoundManager sound)
        {
            _resumeButton.onClick.AddListener(() =>
            {
                sound.PlayUIButtonClick();
                OnResume?.Invoke();
            });
            _settingsButton.onClick.AddListener(() =>
            {
                sound.PlayUIButtonClick();
                OnSettings?.Invoke();
            });
            _quitButton.onClick.AddListener(() =>
            {
                sound.PlayUIButtonClick();
                OnQuit?.Invoke();
            });
            Hide();
        }

        public void Show() => _root.SetActive(true);

        public void Hide() => _root.SetActive(false);

        public void Dispose()
        {
            _resumeButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.RemoveAllListeners();
            _quitButton.onClick.RemoveAllListeners();
        }
    }
}

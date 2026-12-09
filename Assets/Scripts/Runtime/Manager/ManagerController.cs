using Game.Runtime.Interaction;
using Game.Runtime.Save;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Runtime.Manager
{
    [DefaultExecutionOrder(-1)]
    public class ManagerController : MonoBehaviour
    {
        [SerializeField] TimeManager _time;
        [SerializeField] UpdateManager _update;
        [SerializeField] InputManager _input;
        [SerializeField] SoundManager _sound;
        [SerializeField] VfxManager _vfx;
        [SerializeField] ScreenTransitionManager _transition;
        [SerializeField] InteractionSystem _interaction;
        [SerializeField] UnityEvent _ui;

        public SaveService Save { get; private set; }

        void Awake()
        {
            _time.Construct();
            _update.Construct(_time);
            _input.Construct(_update);
            _sound.Construct();
            _vfx.Construct(_update);
            _transition.Construct();
            _interaction.Construct(_update, _input);
            Save = new SaveService();
            Save.Load();
            _ui.Invoke();
        }
    }
}

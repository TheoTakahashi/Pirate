using UnityEngine;
using UnityEngine.Events;

namespace Game.Runtime.Manager
{
    [DefaultExecutionOrder(-1)]
    public class ManagerController : MonoBehaviour
    {
        [SerializeField] TimeManager _time;
        [SerializeField] UpdateManager _update;
        [SerializeField] SoundManager _sound;
        [SerializeField] VfxManager _vfx;
        [SerializeField] UnityEvent _ui;

        void Awake()
        {
            _time.Construct();
            _update.Construct(_time);
            _sound.Construct();
            _vfx.Construct(_update);
            _ui.Invoke();
        }
    }
}

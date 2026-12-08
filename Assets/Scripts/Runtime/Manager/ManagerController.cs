using UnityEngine;
using UnityEngine.Events;

namespace Game.Runtime.Manager
{
    /// <summary>
    /// 유일한 부트스트랩 진입점. 매니저를 의존 순서대로 Construct한 뒤 UI 초기화 이벤트를 호출한다.
    /// 새 매니저는 여기에 SerializeField로 추가하고 필요한 의존성을 Construct 인자로 넘긴다.
    /// </summary>
    [DefaultExecutionOrder(-1)]
    public class ManagerController : MonoBehaviour
    {
        [SerializeField] TimeManager _time;
        [SerializeField] UpdateManager _update;
        [SerializeField] UnityEvent _ui;

        void Awake()
        {
            _time.Construct();
            _update.Construct(_time);
            _ui.Invoke();
        }
    }
}

using UnityEngine;

namespace Game.Library
{
    // 빌드 전에 처리되어야 하는 작업들을 명시하는 컴포넌트.
    public class TODOComponent : MonoBehaviour
    {
        [TextArea(3, 10)]
        [SerializeField] string _todo;
    }
}

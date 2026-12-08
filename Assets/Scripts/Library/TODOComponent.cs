using UnityEngine;

namespace Game.Library
{
    public class TODOComponent : MonoBehaviour
    {
        [TextArea(3, 10)]
        [SerializeField] string _todo;
    }
}

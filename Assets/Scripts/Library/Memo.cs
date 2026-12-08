using UnityEngine;

namespace Game.Library
{
    public class Memo : MonoBehaviour
    {
        [TextArea(3, 10)]
        [SerializeField] string _memo;
    }
}

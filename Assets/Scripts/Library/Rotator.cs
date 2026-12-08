using UnityEngine;

namespace Game.Library
{
    public class Rotator : MonoBehaviour
    {
        public float x = 0f;
        public float y = 0f;
        public float z = 0f;

        void Update()
        {
            transform.Rotate(new Vector3(x, y, z) * Time.deltaTime);
        }

    }
}
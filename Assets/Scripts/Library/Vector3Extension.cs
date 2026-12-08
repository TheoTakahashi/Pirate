using UnityEngine;

namespace Game.Library
{
    public static class Vector3Extension
    {
        public static Vector3 XZ(this Vector3 vector3)
        {
            return new Vector3(vector3.x, 0f, vector3.z);
        }
    }
}

using UnityEngine;

namespace Game.Library
{
    public static class DebugShape
    {
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0f, int segments = 16)
        {
#if UNITY_EDITOR
            float angleStep = 360f / segments;

            for (int i = 0; i < segments; i++)
            {
                float angle = i * angleStep * Mathf.Deg2Rad;
                float nextAngle = (i + 1) * angleStep * Mathf.Deg2Rad;

                Vector3 point1 = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
                Vector3 point2 = center + new Vector3(Mathf.Cos(nextAngle) * radius, 0, Mathf.Sin(nextAngle) * radius);
                Debug.DrawLine(point1, point2, color, duration);

                point1 = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
                point2 = center + new Vector3(Mathf.Cos(nextAngle) * radius, Mathf.Sin(nextAngle) * radius, 0);
                Debug.DrawLine(point1, point2, color, duration);

                point1 = center + new Vector3(0, Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
                point2 = center + new Vector3(0, Mathf.Cos(nextAngle) * radius, Mathf.Sin(nextAngle) * radius);
                Debug.DrawLine(point1, point2, color, duration);
            }
#endif
        }
    }
}
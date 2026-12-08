using UnityEngine;

namespace Game.Library
{
    public static class DebugShape
    {
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0f, int segments = 16)
        {
#if UNITY_EDITOR
            // 원의 각 포인트들을 계산하기 위한 증분값
            float angleStep = 360f / segments;

            // 세 개의 주요 평면(XY, XZ, YZ)에 원을 그려 구체 형태를 만듭니다.
            for (int i = 0; i < segments; i++)
            {
                float angle = i * angleStep * Mathf.Deg2Rad;
                float nextAngle = (i + 1) * angleStep * Mathf.Deg2Rad;

                // XZ 평면 (수평선)
                Vector3 point1 = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
                Vector3 point2 = center + new Vector3(Mathf.Cos(nextAngle) * radius, 0, Mathf.Sin(nextAngle) * radius);
                Debug.DrawLine(point1, point2, color, duration);

                // XY 평면 (수직선 1)
                point1 = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
                point2 = center + new Vector3(Mathf.Cos(nextAngle) * radius, Mathf.Sin(nextAngle) * radius, 0);
                Debug.DrawLine(point1, point2, color, duration);

                // YZ 평면 (수직선 2)
                point1 = center + new Vector3(0, Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
                point2 = center + new Vector3(0, Mathf.Cos(nextAngle) * radius, Mathf.Sin(nextAngle) * radius);
                Debug.DrawLine(point1, point2, color, duration);
            }
#endif
        }
    }
}
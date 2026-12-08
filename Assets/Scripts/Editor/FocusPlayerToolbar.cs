using UnityEditor;
using UnityEngine;
using UnityToolbarExtender;

namespace Game.Editor
{
    [InitializeOnLoad]
    public static class FocusPlayerToolbar
    {
        const string PlayerTag = "Player";

        static FocusPlayerToolbar()
        {
            ToolbarExtender.RightToolbarGUI.Add(OnToolbarGUI);
        }

        static void FocusOnPlayer()
        {
            var player = GameObject.FindWithTag(PlayerTag);
            if (player == null)
            {
                Debug.LogWarning($"[Focus Player] '{PlayerTag}' 태그가 붙은 오브젝트가 씬에 없습니다.");
                return;
            }

            var sceneView = SceneView.lastActiveSceneView;
            if (sceneView == null)
            {
                Debug.LogWarning("[Focus Player] 활성화된 Scene View가 없습니다.");
                return;
            }

            sceneView.LookAt(player.transform.position);
            Selection.activeGameObject = player;
        }

        static void OnToolbarGUI()
        {
            if (GUILayout.Button(new GUIContent("Focus Player"), GUILayout.Width(100)))
                FocusOnPlayer();
        }
    }
}

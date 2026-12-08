using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor
{
    public class ReplaceTmpFontTool : EditorWindow
    {
        TMP_FontAsset _font;
        bool _assignDefaultMaterial = true;
        bool _clearFontOverridesOnInstances = true;
        Vector2 _scroll;
        string _log = string.Empty;

        [MenuItem("Tools/Pirate/Replace TMP Font In Scene")]
        static void Open()
        {
            GetWindow<ReplaceTmpFontTool>("Replace TMP Font");
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("열린 씬의 TextMeshPro 폰트 일괄 교체", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "• 씬 전용 오브젝트 → 씬에서 직접 수정\n" +
                "• 프리팹 인스턴스 → 원본 .prefab 에셋 내부를 수정 (오버라이드가 아님)\n" +
                "• 중첩 프리팹도 원본 소스 프리팹을 찾아 수정",
                MessageType.Info);

            _font = (TMP_FontAsset)EditorGUILayout.ObjectField("새 Font Asset", _font, typeof(TMP_FontAsset), false);
            _assignDefaultMaterial = EditorGUILayout.ToggleLeft("font의 기본 Material도 같이 할당", _assignDefaultMaterial);
            _clearFontOverridesOnInstances = EditorGUILayout.ToggleLeft(
                "씬 인스턴스의 font 오버라이드 제거 (프리팹 값 따르기)", _clearFontOverridesOnInstances);

            using (new EditorGUI.DisabledScope(_font == null))
            {
                if (GUILayout.Button("교체 실행", GUILayout.Height(32)))
                    Replace();
            }

            EditorGUILayout.Space(8);
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.TextArea(_log, GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
        }

        void Replace()
        {
            var texts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var prefabPaths = new HashSet<string>();
            var sceneOnly = new List<TMP_Text>();
            var instanceTexts = new List<TMP_Text>();

            foreach (var text in texts)
            {
                if (text == null)
                    continue;

                if (PrefabUtility.IsPartOfPrefabInstance(text))
                {
                    instanceTexts.Add(text);
                    var path = GetDefiningPrefabAssetPath(text);
                    if (!string.IsNullOrEmpty(path))
                        prefabPaths.Add(path);
                    else
                        sceneOnly.Add(text);
                }
                else
                {
                    sceneOnly.Add(text);
                }
            }

            var prefabChanged = 0;
            var prefabTextCount = 0;
            var sceneChanged = 0;

            try
            {
                AssetDatabase.StartAssetEditing();

                foreach (var path in prefabPaths)
                {
                    var root = PrefabUtility.LoadPrefabContents(path);
                    try
                    {
                        var prefabTexts = root.GetComponentsInChildren<TMP_Text>(true);
                        var dirty = false;
                        foreach (var text in prefabTexts)
                        {
                            if (text.font == _font && (!_assignDefaultMaterial || text.fontSharedMaterial == _font.material))
                                continue;

                            text.font = _font;
                            if (_assignDefaultMaterial && _font.material != null)
                                text.fontSharedMaterial = _font.material;
                            EditorUtility.SetDirty(text);
                            dirty = true;
                            prefabTextCount++;
                        }

                        if (dirty)
                        {
                            PrefabUtility.SaveAsPrefabAsset(root, path);
                            prefabChanged++;
                        }
                    }
                    finally
                    {
                        PrefabUtility.UnloadPrefabContents(root);
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
            }

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Replace TMP Font In Scene");

            foreach (var text in sceneOnly)
            {
                if (text.font == _font && (!_assignDefaultMaterial || text.fontSharedMaterial == _font.material))
                    continue;

                Undo.RecordObject(text, "Replace TMP Font");
                text.font = _font;
                if (_assignDefaultMaterial && _font.material != null)
                    text.fontSharedMaterial = _font.material;
                EditorUtility.SetDirty(text);
                if (text.gameObject.scene.IsValid())
                    EditorSceneManager.MarkSceneDirty(text.gameObject.scene);
                sceneChanged++;
            }

            var overridesCleared = 0;
            if (_clearFontOverridesOnInstances)
            {
                foreach (var text in instanceTexts)
                {
                    if (ClearFontPropertyOverrides(text))
                        overridesCleared++;
                }
            }

            Undo.CollapseUndoOperations(undoGroup);

            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded)
                    EditorSceneManager.MarkSceneDirty(scene);
            }

            _log =
                $"완료\n" +
                $"- 씬 TMP 검색: {texts.Length}\n" +
                $"- 수정한 프리팹 에셋: {prefabChanged} (내부 TMP {prefabTextCount}개)\n" +
                $"- 씬 전용 수정: {sceneChanged}\n" +
                $"- font 오버라이드 제거: {overridesCleared}\n" +
                $"- 프리팹 경로:\n  {(prefabPaths.Count == 0 ? "(없음)" : string.Join("\n  ", prefabPaths))}";

            Debug.Log($"[ReplaceTmpFontTool]\n{_log}");
            EditorUtility.DisplayDialog("Replace TMP Font", _log, "OK");
        }

        static string GetDefiningPrefabAssetPath(Object component)
        {
            var original = PrefabUtility.GetCorrespondingObjectFromOriginalSource(component);
            if (original == null)
                return PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(((Component)component).gameObject);

            var path = AssetDatabase.GetAssetPath(original);
            return string.IsNullOrEmpty(path) ? null : path;
        }

        static bool ClearFontPropertyOverrides(TMP_Text text)
        {
            if (!PrefabUtility.IsPartOfPrefabInstance(text))
                return false;

            var so = new SerializedObject(text);
            var fontProp = so.FindProperty("m_fontAsset");
            var matProp = so.FindProperty("m_sharedMaterial");
            var changed = false;

            if (fontProp != null && fontProp.prefabOverride)
            {
                PrefabUtility.RevertPropertyOverride(fontProp, InteractionMode.AutomatedAction);
                changed = true;
            }

            if (matProp != null && matProp.prefabOverride)
            {
                PrefabUtility.RevertPropertyOverride(matProp, InteractionMode.AutomatedAction);
                changed = true;
            }

            if (changed && text.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(text.gameObject.scene);

            return changed;
        }
    }
}

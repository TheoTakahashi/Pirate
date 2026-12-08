#nullable enable

using System;
using System.Collections.Generic;
using Game.Data;
using UnityEditor;
using UnityEngine;
using UnityToolbarExtender;
using Object = UnityEngine.Object;

namespace Game.Editor
{
    public sealed class ProjectAssetReferenceHub : EditorWindow
    {
        const string FavoritesPrefsKey = "Pirate.ProjectAssetReferenceHub.Favorites";
        const string SearchRoot = "Assets/Data";

        static readonly CatalogEntry[] Catalog =
        {
            new("Sound Bank", typeof(SoundBankSO)),
            new("VFX Data", typeof(VfxDataSO)),
        };

        Vector2 _scroll;
        string _filter = string.Empty;
        List<string> _favoriteGuids = new();
        Object? _favoriteDropTarget;

        [MenuItem("Tools/Pirate/Asset Reference Hub")]
        static void Open()
        {
            var window = GetWindow<ProjectAssetReferenceHub>("Asset Hub");
            window.minSize = new Vector2(360f, 420f);
            window.Show();
        }

        [InitializeOnLoadMethod]
        static void RegisterToolbar()
        {
            ToolbarExtender.RightToolbarGUI.Add(OnToolbarGUI);
        }

        static void OnToolbarGUI()
        {
            if (GUILayout.Button(new GUIContent("Asset Hub"), GUILayout.Width(80)))
                Open();
        }

        void OnEnable()
        {
            LoadFavorites();
        }

        void OnGUI()
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Project Asset References", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "자주 쓰는 ScriptableObject를 한곳에서 선택·핑합니다. Favorites에 드래그해서 추가할 수 있습니다.",
                MessageType.None);

            using (new EditorGUILayout.HorizontalScope())
            {
                _filter = EditorGUILayout.TextField("Filter", _filter);
                if (GUILayout.Button("Clear", GUILayout.Width(52)))
                    _filter = string.Empty;
            }

            EditorGUILayout.Space(4);
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawCatalog();
            EditorGUILayout.Space(10);
            DrawFavorites();

            EditorGUILayout.EndScrollView();
        }

        void DrawCatalog()
        {
            EditorGUILayout.LabelField("Data Assets", EditorStyles.boldLabel);

            foreach (var entry in Catalog)
            {
                if (!PassesFilter(entry.Label, entry.Type.Name))
                    continue;

                var assets = FindAssetsOfType(entry.Type);
                if (assets.Count == 0)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.PrefixLabel(entry.Label);
                        EditorGUILayout.LabelField($"({entry.Type.Name} not found)", EditorStyles.miniLabel);
                    }
                    continue;
                }

                for (var i = 0; i < assets.Count; i++)
                {
                    var label = assets.Count == 1 ? entry.Label : $"{entry.Label} [{i + 1}]";
                    DrawAssetRow(label, assets[i]);
                }
            }
        }

        void DrawFavorites()
        {
            EditorGUILayout.LabelField("Favorites", EditorStyles.boldLabel);

            for (var i = _favoriteGuids.Count - 1; i >= 0; i--)
            {
                var guid = _favoriteGuids[i];
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = string.IsNullOrEmpty(path)
                    ? null
                    : AssetDatabase.LoadAssetAtPath<Object>(path);

                if (asset == null)
                {
                    _favoriteGuids.RemoveAt(i);
                    SaveFavorites();
                    continue;
                }

                if (!PassesFilter(asset.name, path))
                    continue;

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUI.BeginChangeCheck();
                    var next = EditorGUILayout.ObjectField(asset.name, asset, typeof(Object), false);
                    if (EditorGUI.EndChangeCheck() && next != asset)
                    {
                        if (next == null)
                        {
                            _favoriteGuids.RemoveAt(i);
                            SaveFavorites();
                            continue;
                        }

                        var nextGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(next));
                        if (!string.IsNullOrEmpty(nextGuid))
                        {
                            _favoriteGuids[i] = nextGuid;
                            SaveFavorites();
                        }
                    }

                    DrawActionButtons(asset);

                    if (GUILayout.Button("−", GUILayout.Width(24)))
                    {
                        _favoriteGuids.RemoveAt(i);
                        SaveFavorites();
                    }
                }
            }

            EditorGUI.BeginChangeCheck();
            _favoriteDropTarget = EditorGUILayout.ObjectField(
                "Add Favorite",
                _favoriteDropTarget,
                typeof(Object),
                false);
            if (EditorGUI.EndChangeCheck() && _favoriteDropTarget != null)
            {
                TryAddFavorite(_favoriteDropTarget);
                _favoriteDropTarget = null;
            }
        }

        void DrawAssetRow(string label, Object asset)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.ObjectField(label, asset, asset.GetType(), false);
                DrawActionButtons(asset);
                if (GUILayout.Button("+", GUILayout.Width(24)))
                    TryAddFavorite(asset);
            }
        }

        static void DrawActionButtons(Object asset)
        {
            if (GUILayout.Button("Select", GUILayout.Width(52)))
            {
                Selection.activeObject = asset;
                EditorGUIUtility.PingObject(asset);
            }

            if (GUILayout.Button("Ping", GUILayout.Width(40)))
                EditorGUIUtility.PingObject(asset);
        }

        bool PassesFilter(params string[] parts)
        {
            if (string.IsNullOrWhiteSpace(_filter))
                return true;

            var needle = _filter.Trim();
            foreach (var part in parts)
            {
                if (!string.IsNullOrEmpty(part) &&
                    part.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        static List<Object> FindAssetsOfType(Type type)
        {
            var results = new List<Object>();
            var guids = AssetDatabase.FindAssets($"t:{type.Name}", new[] { SearchRoot });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath(path, type);
                if (asset != null)
                    results.Add(asset);
            }

            return results;
        }

        void TryAddFavorite(Object asset)
        {
            var path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path))
                return;

            var guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid) || _favoriteGuids.Contains(guid))
                return;

            _favoriteGuids.Add(guid);
            SaveFavorites();
        }

        void LoadFavorites()
        {
            _favoriteGuids = new List<string>();
            var raw = EditorPrefs.GetString(FavoritesPrefsKey, string.Empty);
            if (string.IsNullOrEmpty(raw))
                return;

            foreach (var guid in raw.Split('|', StringSplitOptions.RemoveEmptyEntries))
                _favoriteGuids.Add(guid);
        }

        void SaveFavorites()
        {
            EditorPrefs.SetString(FavoritesPrefsKey, string.Join("|", _favoriteGuids));
        }

        readonly struct CatalogEntry
        {
            public readonly string Label;
            public readonly Type Type;

            public CatalogEntry(string label, Type type)
            {
                Label = label;
                Type = type;
            }
        }
    }
}

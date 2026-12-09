using System.Reflection;
using Game.Data;
using Game.Runtime.Interaction;
using Game.Runtime.Manager;
using Game.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Editor
{
    public static class SetupBootstrapScene
    {
        const string DataFolder = "Assets/Data";
        const string SoundBankPath = DataFolder + "/SoundBankSO.asset";
        const string VfxDataPath = DataFolder + "/VfxDataSO.asset";
        const string MixerPath = "Assets/Audio/GameAudioMixer.mixer";
        const string EscapeMaterialPath = "Assets/Shaders/UI/EscapeTransition.mat";

        [MenuItem("Tools/Pirate/Setup Bootstrap Scene")]
        public static void Run()
        {
            if (GameObject.Find("Managers") != null)
            {
                Debug.LogWarning("[Setup] 'Managers' 오브젝트가 이미 있습니다. 다시 만들려면 Managers와 UI를 지운 뒤 실행하세요.");
                return;
            }

            var soundBank = LoadOrCreateAsset<SoundBankSO>(SoundBankPath);
            var vfxData = LoadOrCreateAsset<VfxDataSO>(VfxDataPath);

            var managers = new GameObject("Managers");
            var controller = managers.AddComponent<ManagerController>();
            var time = managers.AddComponent<TimeManager>();
            var update = managers.AddComponent<UpdateManager>();
            var input = managers.AddComponent<InputManager>();
            var sound = managers.AddComponent<SoundManager>();
            var vfx = managers.AddComponent<VfxManager>();
            var transition = managers.AddComponent<ScreenTransitionManager>();
            var interaction = managers.AddComponent<InteractionSystem>();

            var sonityGo = new GameObject("SonitySoundManager");
            sonityGo.transform.SetParent(managers.transform, false);
            var sonity = sonityGo.AddComponent<Sonity.SoundManager>();

            Set(sound, "_sonity", sonity);
            Set(sound, "_bank", soundBank);
            Set(sound, "_gameMixer", AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath));
            Set(vfx, "_vfxDataSO", vfxData);

            Set(controller, "_time", time);
            Set(controller, "_update", update);
            Set(controller, "_input", input);
            Set(controller, "_sound", sound);
            Set(controller, "_vfx", vfx);
            Set(controller, "_transition", transition);
            Set(controller, "_interaction", interaction);

            var uiManager = BuildUI(time, update, sound, input, transition, interaction);
            EnsureEventSystem();

            var uiEvent = (UnityEvent)typeof(ManagerController)
                .GetField("_ui", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(controller);
            UnityEventTools.AddVoidPersistentListener(uiEvent, uiManager.Construct);
            EditorUtility.SetDirty(controller);

            var scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject = managers;
            Debug.Log("[Setup] 부트스트랩 씬 구성 완료. Play로 확인하세요 (ESC: 일시정지 메뉴).");
        }

        static UIManager BuildUI(TimeManager time, UpdateManager update, SoundManager sound, InputManager input,
            ScreenTransitionManager transition, InteractionSystem interaction)
        {
            var canvasGo = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = LayerMask.NameToLayer("UI");
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var pauseView = BuildPauseMenu(canvasGo.transform);
            var settingsView = BuildSettingsMenu(canvasGo.transform);
            var toastView = BuildToast(canvasGo.transform);
            var fadeView = BuildScreenFade(canvasGo.transform);
            var (floatingRoot, floatingPrefab, promptView) = BuildWorldUI();

            var uiManager = canvasGo.AddComponent<UIManager>();
            Set(uiManager, "_time", time);
            Set(uiManager, "_update", update);
            Set(uiManager, "_sound", sound);
            Set(uiManager, "_input", input);
            Set(uiManager, "_transition", transition);
            Set(uiManager, "_interaction", interaction);
            Set(uiManager, "_screenFadeView", fadeView);
            Set(uiManager, "_pauseMenuView", pauseView);
            Set(uiManager, "_settingsMenuView", settingsView);
            Set(uiManager, "_toastView", toastView);
            Set(uiManager, "_interactionPromptView", promptView);
            Set(uiManager, "_floatingTextPrefab", floatingPrefab);
            Set(uiManager, "_floatingTextRoot", floatingRoot);
            return uiManager;
        }

        static ScreenFadeView BuildScreenFade(Transform parent)
        {
            var go = CreateUIObject("ScreenFade", parent);
            Stretch(go);
            var image = go.AddComponent<Image>();
            image.color = Color.black;
            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            var view = go.AddComponent<ScreenFadeView>();
            Set(view, "_group", group);
            Set(view, "_coverImage", image);
            Set(view, "_escapeMaterial", AssetDatabase.LoadAssetAtPath<Material>(EscapeMaterialPath));
            return view;
        }

        static PauseMenuView BuildPauseMenu(Transform parent)
        {
            var go = CreateUIObject("PauseMenu", parent);
            Stretch(go);
            var root = CreateOverlay(go.transform, "PauseRoot");
            var content = CreatePanel(root.transform, new Vector2(420f, 360f));

            CreateLabel(content, "Paused", 44f);
            var resume = CreateButton(content, "Resume");
            var settings = CreateButton(content, "Settings");
            var quit = CreateButton(content, "Quit");

            var view = go.AddComponent<PauseMenuView>();
            Set(view, "_root", root);
            Set(view, "_resumeButton", resume);
            Set(view, "_settingsButton", settings);
            Set(view, "_quitButton", quit);
            return view;
        }

        static SettingsMenuView BuildSettingsMenu(Transform parent)
        {
            var go = CreateUIObject("SettingsMenu", parent);
            Stretch(go);
            var root = CreateOverlay(go.transform, "SettingsRoot");
            var content = CreatePanel(root.transform, new Vector2(560f, 640f));

            CreateLabel(content, "Settings", 44f);
            var master = CreateLabeledSlider(content, "Master Volume");
            var bgm = CreateLabeledSlider(content, "BGM Volume");
            var sfx = CreateLabeledSlider(content, "SFX Volume");

            CreateLabel(content, "Resolution", 26f);
            var dropdownGo = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
            dropdownGo.transform.SetParent(content, false);
            SetHeight(dropdownGo, 40f);
            var dropdown = dropdownGo.GetComponent<TMP_Dropdown>();

            var toggleGo = DefaultControls.CreateToggle(new DefaultControls.Resources());
            toggleGo.transform.SetParent(content, false);
            SetHeight(toggleGo, 32f);
            var toggleLabel = toggleGo.GetComponentInChildren<Text>();
            toggleLabel.text = "Fullscreen";
            toggleLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            toggleLabel.fontSize = 22;
            toggleLabel.color = Color.white;
            var toggle = toggleGo.GetComponent<Toggle>();

            var close = CreateButton(content, "Close");

            var view = go.AddComponent<SettingsMenuView>();
            Set(view, "_root", root);
            Set(view, "_masterVolumeSlider", master);
            Set(view, "_bgmVolumeSlider", bgm);
            Set(view, "_sfxVolumeSlider", sfx);
            Set(view, "_resolutionDropdown", dropdown);
            Set(view, "_fullscreenToggle", toggle);
            Set(view, "_closeButton", close);
            return view;
        }

        static ToastView BuildToast(Transform parent)
        {
            var go = CreateUIObject("Toast", parent);
            Stretch(go);
            var group = go.AddComponent<CanvasGroup>();

            var content = CreateUIObject("Content", go.transform);
            var rect = (RectTransform)content.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -120f);
            rect.sizeDelta = new Vector2(900f, 90f);
            var label = content.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 48f;
            label.text = "Toast";

            var view = go.AddComponent<ToastView>();
            Set(view, "_group", group);
            Set(view, "_content", rect);
            Set(view, "_label", label);
            return view;
        }

        static InteractionPromptView BuildInteractionPrompt(Transform parent)
        {
            var go = CreateUIObject("InteractionPrompt", parent);
            var moveTarget = CreateUIObject("Root", go.transform);
            ((RectTransform)moveTarget.transform).sizeDelta = new Vector2(200f, 60f);
            var group = moveTarget.AddComponent<CanvasGroup>();

            var content = CreateUIObject("Content", moveTarget.transform);
            Stretch(content);
            var label = content.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 40f;
            label.text = "[F]";

            var view = go.AddComponent<InteractionPromptView>();
            Set(view, "_moveTarget", moveTarget.transform);
            Set(view, "_group", group);
            Set(view, "_content", content.transform);
            return view;
        }

        static (Transform root, FloatingText prefab, InteractionPromptView prompt) BuildWorldUI()
        {
            var canvasGo = new GameObject("WorldUI", typeof(Canvas));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvasGo.transform.localScale = Vector3.one * 0.01f;

            var template = CreateUIObject("FloatingTextTemplate", canvasGo.transform);
            var rect = (RectTransform)template.transform;
            rect.sizeDelta = new Vector2(300f, 80f);
            var text = template.AddComponent<TextMeshProUGUI>();
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 48f;
            text.text = "0";
            var floating = template.AddComponent<FloatingText>();
            Set(floating, "_text", text);
            template.SetActive(false);

            var prompt = BuildInteractionPrompt(canvasGo.transform);
            return (canvasGo.transform, floating, prompt);
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        static GameObject CreateOverlay(Transform parent, string name)
        {
            var go = CreateUIObject(name, parent);
            Stretch(go);
            go.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            return go;
        }

        static Transform CreatePanel(Transform parent, Vector2 size)
        {
            var go = CreateUIObject("Panel", parent);
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = size;
            go.AddComponent<Image>().color = new Color(0.08f, 0.10f, 0.12f, 0.95f);
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(32, 32, 28, 28);
            layout.spacing = 14f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return go.transform;
        }

        static void CreateLabel(Transform parent, string label, float size)
        {
            var go = CreateUIObject(label + "Label", parent);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            SetHeight(go, size + 12f);
        }

        static Button CreateButton(Transform parent, string label)
        {
            var go = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
            go.name = label + "Button";
            go.transform.SetParent(parent, false);
            var text = go.GetComponentInChildren<TMP_Text>();
            text.text = label;
            text.fontSize = 28f;
            SetHeight(go, 56f);
            return go.GetComponent<Button>();
        }

        static Slider CreateLabeledSlider(Transform parent, string label)
        {
            CreateLabel(parent, label, 26f);
            var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
            go.name = label.Replace(" ", "") + "Slider";
            go.transform.SetParent(parent, false);
            SetHeight(go, 28f);
            var slider = go.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = LayerMask.NameToLayer("UI");
            return go;
        }

        static void Stretch(GameObject go)
        {
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void SetHeight(GameObject go, float height)
        {
            if (!go.TryGetComponent<LayoutElement>(out var element))
                element = go.AddComponent<LayoutElement>();
            element.preferredHeight = height;
            element.minHeight = height;
        }

        static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            if (!AssetDatabase.IsValidFolder(DataFolder))
                AssetDatabase.CreateFolder("Assets", "Data");
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            return asset;
        }

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Setup] {target.GetType().Name}에 '{field}' 필드가 없습니다.");
                return;
            }
            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

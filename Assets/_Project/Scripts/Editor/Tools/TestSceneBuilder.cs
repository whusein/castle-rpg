using System.IO;
using CastleRPG.Player;
using CastleRPG.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CastleRPG.EditorTools
{
    /// <summary>
    /// Builds Map_Test: a ground area about two screens wide, block walls, a few
    /// trees, one building, a sun, a placeholder pixel character, a tilted
    /// Cinemachine follow camera and on-screen touch controls.
    /// Greybox only; real art replaces these shapes in later steps.
    /// </summary>
    public static class TestSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Map_Test.unity";
        private const string InputPath = "Assets/_Project/Settings/GameInput.inputactions";
        private const string PlaceholderPath = "Assets/_Project/Art/Sprites/SPR_Placeholder_Hero.png";
        private const int PixelsPerUnit = 16;

        [MenuItem("CastleRPG/Setup/2. Build test map scene", priority = 1)]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLight();
            var env = new GameObject("Environment").transform;
            BuildGround(env);
            BuildWalls(env);
            BuildProps(env);
            var player = BuildPlayer();
            BuildCamera(player.transform);
            BuildTouchUI();
            new GameObject("[Debug]").AddComponent<FrameRateCounter>();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Debug.Log("[CastleRPG] Built " + ScenePath + ". Press Play and move with WASD, a gamepad or the on-screen stick.");
        }

        private static void BuildLight()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.45f, 0.45f);
            RenderSettings.ambientGroundColor = new Color(0.25f, 0.22f, 0.2f);
        }

        private static Material Mat(string name, Color color)
        {
            var dir = "Assets/_Project/Art/Materials";
            Directory.CreateDirectory(dir);
            var path = $"{dir}/MAT_{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static GameObject Block(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, PrimitiveType type = PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.isStatic = true;
            return go;
        }

        private static void BuildGround(Transform env)
        {
            Block("Ground", env, new Vector3(0, -0.5f, 0), new Vector3(36, 1, 20), Mat("Ground_Grass", new Color(0.36f, 0.55f, 0.3f)));
        }

        private static void BuildWalls(Transform env)
        {
            var stone = Mat("Wall_Stone", new Color(0.55f, 0.53f, 0.5f));
            Block("Wall_N", env, new Vector3(0, 1, 10), new Vector3(36, 2, 1), stone);
            Block("Wall_S", env, new Vector3(0, 0.5f, -10), new Vector3(36, 1, 1), stone);
            Block("Wall_W", env, new Vector3(-18, 1, 0), new Vector3(1, 2, 20), stone);
            Block("Wall_E", env, new Vector3(18, 1, 0), new Vector3(1, 2, 20), stone);
            Block("Wall_Inner", env, new Vector3(-6, 1, 2), new Vector3(1, 2, 8), stone);
        }

        private static void BuildProps(Transform env)
        {
            var trunk = Mat("Tree_Trunk", new Color(0.4f, 0.27f, 0.17f));
            var leaves = Mat("Tree_Leaves", new Color(0.2f, 0.45f, 0.22f));
            var spots = new[] { new Vector3(-12, 0, -5), new Vector3(-14, 0, 6), new Vector3(10, 0, -6), new Vector3(4, 0, 7), new Vector3(14, 0, 4) };
            int i = 0;
            foreach (var p in spots)
            {
                var tree = new GameObject($"Tree_{++i:00}").transform;
                tree.SetParent(env);
                tree.position = p;
                Block("Trunk", tree, p + Vector3.up * 1f, new Vector3(0.5f, 1f, 0.5f), trunk, PrimitiveType.Cylinder);
                Block("Leaves", tree, p + Vector3.up * 2.6f, new Vector3(2.2f, 2.2f, 2.2f), leaves, PrimitiveType.Sphere);
            }

            var house = new GameObject("Building_01").transform;
            house.SetParent(env);
            Block("Body", house, new Vector3(8, 1.5f, 3), new Vector3(5, 3, 4), Mat("Building_Plaster", new Color(0.85f, 0.8f, 0.7f)));
            var roof = Block("Roof", house, new Vector3(8, 3.5f, 3), new Vector3(3.8f, 3.8f, 4.2f), Mat("Building_Roof", new Color(0.6f, 0.25f, 0.2f)));
            roof.transform.rotation = Quaternion.Euler(0, 0, 45);
        }

        private static GameObject BuildPlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0, 0.1f, -3);

            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.2f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.6f, 0);

            var reader = player.AddComponent<InputReader>();
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            Set(reader, "actions", asset);

            var mover = player.AddComponent<PlayerMover>();
            Set(mover, "input", reader);

            var spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(player.transform, false);
            spriteGo.transform.localPosition = Vector3.zero; // sprite pivot is at the feet
            var sr = spriteGo.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderSprite();
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            spriteGo.AddComponent<SpriteBillboard>();
            var anim = spriteGo.AddComponent<SpriteDirectionAnimator>();
            Set(anim, "spriteRenderer", sr);
            Set(anim, "mover", mover);
            return player;
        }

        private static void BuildCamera(Transform target)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 30f; // narrow FOV keeps the tilted view close to the classic 2.5D look
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CinemachineBrain>();

            var vcamGo = new GameObject("CM_FollowCamera");
            vcamGo.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
            vcam.Follow = target;
            vcam.Lens.FieldOfView = 30f;
            var composer = vcamGo.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 18f;
            composer.Damping = new Vector3(0.4f, 0.4f, 0.4f);
            composer.TargetOffset = new Vector3(0, 0.75f, 0);
            vcamGo.transform.position = target.position - vcamGo.transform.forward * 18f;
        }

        private static void BuildTouchUI()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            var canvasGo = new GameObject("HUD Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var safe = UIRect("SafeArea", canvasGo.transform);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            var touch = UIRect("TouchControls", safe);
            Stretch(touch);

            var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            var stickBase = UIRect("StickBase", touch);
            stickBase.anchorMin = stickBase.anchorMax = new Vector2(0, 0);
            stickBase.anchoredPosition = new Vector2(260, 260);
            stickBase.sizeDelta = new Vector2(280, 280);
            var baseImg = stickBase.gameObject.AddComponent<Image>();
            baseImg.sprite = knob; baseImg.color = new Color(1, 1, 1, 0.15f);

            var stick = UIRect("Stick", stickBase);
            stick.sizeDelta = new Vector2(130, 130);
            var stickImg = stick.gameObject.AddComponent<Image>();
            stickImg.sprite = knob; stickImg.color = new Color(1, 1, 1, 0.5f);
            var onStick = stick.gameObject.AddComponent<OnScreenStick>();
            onStick.controlPath = "<Gamepad>/leftStick";
            onStick.movementRange = 100f;

            Button("Btn_Attack", touch, new Vector2(-220, 220), "<Gamepad>/buttonWest", knob);
            Button("Btn_Dodge", touch, new Vector2(-380, 140), "<Gamepad>/buttonSouth", knob);
            Button("Btn_Swap", touch, new Vector2(-180, 400), "<Gamepad>/rightShoulder", knob);

            var vis = canvasGo.AddComponent<TouchControlsVisibility>();
            Set(vis, "touchControls", touch.gameObject);
        }

        private static void Button(string name, Transform parent, Vector2 pos, string path, Sprite sprite)
        {
            var rt = UIRect(name, parent);
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(150, 150);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite; img.color = new Color(1, 1, 1, 0.35f);
            rt.gameObject.AddComponent<OnScreenButton>().controlPath = path;
        }

        private static RectTransform UIRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>A 16x24 single-colour figure, imported as a point-filtered sprite. Replaced by real art on days 6 to 8.</summary>
        private static Sprite PlaceholderSprite()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
            if (existing != null) return existing;

            const int w = 16, h = 24;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var clear = new Color(0, 0, 0, 0);
            var body = new Color(0.25f, 0.4f, 0.8f);
            var skin = new Color(0.95f, 0.8f, 0.65f);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool head = y >= 16 && y < 23 && x >= 5 && x < 11;
                bool torso = y >= 6 && y < 16 && x >= 4 && x < 12;
                bool legs = y < 6 && (x >= 5 && x < 7 || x >= 9 && x < 11);
                tex.SetPixel(x, y, head ? skin : torso || legs ? body : clear);
            }
            tex.Apply();

            Directory.CreateDirectory(Path.GetDirectoryName(PlaceholderPath));
            File.WriteAllBytes(PlaceholderPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(PlaceholderPath);

            var importer = (TextureImporter)AssetImporter.GetAtPath(PlaceholderPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritePivot = new Vector2(0.5f, 0f);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
        }

        private static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogError($"[CastleRPG] Field '{field}' not found on {target.GetType().Name}"); return; }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddToBuildSettings(string path)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == path)) return;
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}

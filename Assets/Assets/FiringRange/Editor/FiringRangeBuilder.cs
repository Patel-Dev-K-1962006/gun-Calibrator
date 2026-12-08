using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using FiringRange;

namespace FiringRangeEditor
{
    /// <summary>
    /// One-click builder: generates the materials, textures, prefabs, config asset and the playable scene.
    /// Menu: Firing Range > Build Prefabs and Scene. Safe to run again; it updates existing assets in place.
    /// </summary>
    public static class FiringRangeBuilder
    {
        const string Root = "Assets/FiringRange";
        const string PrefabDir = Root + "/Prefabs";
        const string MatDir = Root + "/Materials";
        const string TexDir = Root + "/Textures";
        const string DataDir = Root + "/Data";
        const string SceneDir = Root + "/Scenes";
        public const string ScenePath = SceneDir + "/FiringRange.unity";

        // room layout (metres)
        const float RoomW = 10f, RoomH = 5f, RoomZ0 = -4.5f, RoomZ1 = 100f;
        static readonly float[] MarkerDistances = { 10f, 20f, 35f, 50f, 70f };

        static readonly Color RoomWhite = new Color(0.94f, 0.94f, 0.95f);
        static readonly Color Ink = new Color(0.10f, 0.10f, 0.11f);
        static readonly Color Accent = new Color(1.00f, 0.40f, 0.10f);

        static Shader shader;
        static readonly Dictionary<string, Material> M = new Dictionary<string, Material>();

        // ------------------------------------------------------------------
        [MenuItem("Firing Range/Build Prefabs and Scene")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            foreach (string dir in new[] { PrefabDir, MatDir, TexDir, DataDir, SceneDir }) EnsureFolder(dir);

            // a clean scene to build in; it becomes the final scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            shader = DefaultShader();
            M.Clear();
            BuildMaterials();

            GameObject holePrefab = BuildBulletHole();
            GameObject targetPrefab = BuildTarget();
            GameObject riflePrefab = BuildRifle();
            GameObject roomPrefab = BuildRoom();
            WeaponStatsConfig config = BuildConfig();
            GameObject playerPrefab = BuildPlayer(riflePrefab, holePrefab, config);
            GameObject uiPrefab = BuildUi();

            BuildScene(scene, roomPrefab, playerPrefab, uiPrefab, targetPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Firing Range: prefabs and scene built. Open " + ScenePath + " and press Play.");
        }

        // ------------------------------------------------------------------
        //  Assets
        // ------------------------------------------------------------------
        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static Shader DefaultShader()
        {
            // take the shader of whatever material this project's pipeline gives a new primitive
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Shader s = tmp.GetComponent<Renderer>().sharedMaterial.shader;
            Object.DestroyImmediate(tmp);
            return s != null ? s : Shader.Find("Standard");
        }

        static Texture2D SaveTexture(string name, Texture2D source, bool repeat)
        {
            string path = TexDir + "/" + name + ".png";
            File.WriteAllBytes(path, source.EncodeToPNG());
            Object.DestroyImmediate(source);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.anisoLevel = 8;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Material MakeMaterial(string name, Color color, float smoothness, Texture2D tex, Vector2? tiling, bool emissive)
        {
            string path = MatDir + "/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = m == null;
            if (isNew) m = new Material(shader);
            m.shader = shader;
            m.color = color;
            m.SetFloat("_Glossiness", smoothness);   // Built-in
            m.SetFloat("_Smoothness", smoothness);   // URP / HDRP
            m.SetFloat("_Metallic", 0f);
            if (tex != null) m.mainTexture = tex;
            if (tiling.HasValue) m.mainTextureScale = tiling.Value;
            if (emissive)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 1.1f);
            }
            if (isNew) AssetDatabase.CreateAsset(m, path);
            else EditorUtility.SetDirty(m);
            M[name] = m;
            return m;
        }

        static void BuildMaterials()
        {
            float len = RoomZ1 - RoomZ0;
            Texture2D grid = SaveTexture("FloorGrid", ProceduralTextures.Grid(128), true);
            Texture2D face = SaveTexture("TargetFace", ProceduralTextures.TargetFace(256), false);

            MakeMaterial("Floor", Color.white, 0.05f, grid, new Vector2(RoomW, len), false);
            MakeMaterial("Ceiling", new Color(0.90f, 0.90f, 0.91f), 0.05f, null, null, false);
            MakeMaterial("Wall", RoomWhite, 0.05f, null, null, false);
            MakeMaterial("Skirting", new Color(0.80f, 0.80f, 0.82f), 0.1f, null, null, false);
            MakeMaterial("LightPanel", Color.white, 0.1f, null, null, true);
            MakeMaterial("Ink", Ink, 0.1f, null, null, false);
            MakeMaterial("Marker", new Color(0.62f, 0.63f, 0.65f), 0.1f, null, null, false);
            MakeMaterial("Graphite", new Color(0.16f, 0.16f, 0.17f), 0.1f, null, null, false);
            MakeMaterial("TargetFace", Color.white, 0.05f, face, null, false);
            MakeMaterial("Hole", new Color(0.07f, 0.07f, 0.07f), 0.1f, null, null, false);
            MakeMaterial("RifleGraphite", new Color(0.13f, 0.13f, 0.14f), 0.3f, null, null, false);
            MakeMaterial("RifleDark", new Color(0.07f, 0.07f, 0.075f), 0.3f, null, null, false);
            MakeMaterial("RifleFurniture", new Color(0.21f, 0.21f, 0.22f), 0.3f, null, null, false);
            MakeMaterial("RifleAccent", Accent, 0.3f, null, null, false);
            MakeMaterial("Muzzle", new Color(1f, 0.8f, 0.4f), 0.1f, null, null, false);
        }

        static WeaponStatsConfig BuildConfig()
        {
            string path = DataDir + "/DefaultWeaponStats.asset";
            WeaponStatsConfig existing = AssetDatabase.LoadAssetAtPath<WeaponStatsConfig>(path);
            if (existing != null) return existing;   // keep any balance edits you made

            WeaponStatsConfig cfg = ScriptableObject.CreateInstance<WeaponStatsConfig>();
            AssetDatabase.CreateAsset(cfg, path);
            return cfg;
        }

        // ------------------------------------------------------------------
        //  Helpers
        // ------------------------------------------------------------------
        static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale,
                               Material mat, Vector3? euler = null, bool keepCollider = false, bool castShadow = true)
        {
            GameObject g = GameObject.CreatePrimitive(type);
            g.name = name;
            if (parent != null) g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            if (euler.HasValue) g.transform.localRotation = Quaternion.Euler(euler.Value);

            Renderer r = g.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            if (!castShadow) r.shadowCastingMode = ShadowCastingMode.Off;

            if (!keepCollider)
            {
                Collider c = g.GetComponent<Collider>();
                if (c != null) Object.DestroyImmediate(c);
            }
            return g;
        }

        static GameObject Surface(Transform parent, string name, Vector3 pos, Vector3 euler, Vector2 size, Material mat)
        {
            return Part(PrimitiveType.Quad, name, parent, pos, new Vector3(size.x, size.y, 1f), mat, euler, true, false);
        }

        static GameObject SavePrefab(GameObject root, string name)
        {
            string path = PrefabDir + "/" + name + ".prefab";
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return asset;
        }

        static void SetRef(Object target, string field, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogWarning("Firing Range builder: field '" + field + "' not found on " + target.GetType().Name);
                return;
            }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Font LabelFont()
        {
#if UNITY_2022_2_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }

        static void AddWallLabel(Transform parent, string text, Vector3 pos, float yRot)
        {
            Font font = LabelFont();
            if (font == null) return;
            GameObject go = new GameObject("Label " + text);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.font = font;
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = 0.07f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(0.55f, 0.56f, 0.58f);
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = font.material;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        // ------------------------------------------------------------------
        //  Prefabs
        // ------------------------------------------------------------------
        static GameObject BuildBulletHole()
        {
            GameObject hole = Part(PrimitiveType.Cylinder, "BulletHole", null, Vector3.zero,
                                   new Vector3(0.05f, 0.002f, 0.05f), M["Hole"], null, false, false);
            return SavePrefab(hole, "BulletHole");
        }

        static GameObject BuildTarget()
        {
            GameObject root = new GameObject("Target");
            Transform t = root.transform;
            Material dark = M["Graphite"];

            Part(PrimitiveType.Cube, "Base", t, new Vector3(0f, 0.01f, 0.1f), new Vector3(0.4f, 0.02f, 0.4f), dark);
            Part(PrimitiveType.Cube, "Post", t, new Vector3(0f, 0.675f, 0.05f), new Vector3(0.04f, 1.35f, 0.04f), dark);

            // the plate is scaled per target distance by RangeTarget.Setup
            Transform plate = new GameObject("Plate").transform;
            plate.SetParent(t, false);
            plate.localPosition = new Vector3(0f, 1.35f, 0f);

            GameObject board = Part(PrimitiveType.Cube, "Board", plate, Vector3.zero, new Vector3(1f, 1f, 0.04f), dark, null, true);
            GameObject face = Part(PrimitiveType.Quad, "Face", plate, new Vector3(0f, 0f, -0.0205f), Vector3.one,
                                   M["TargetFace"], null, false, false);

            RangeTarget target = root.AddComponent<RangeTarget>();
            SetRef(target, "plate", plate);
            SetRef(target, "hitCollider", board.GetComponent<Collider>());
            SetRef(target, "faceRenderer", face.GetComponent<Renderer>());
            return SavePrefab(root, "Target");
        }

        static GameObject BuildRifle()
        {
            GameObject root = new GameObject("Rifle");
            Transform t = root.transform;
            Vector3 along = new Vector3(90f, 0f, 0f);   // cylinders run along Z

            Material graphite = M["RifleGraphite"];
            Material dark = M["RifleDark"];
            Material furniture = M["RifleFurniture"];

            // body
            Part(PrimitiveType.Cube, "Receiver", t, new Vector3(0f, 0f, 0.18f), new Vector3(0.05f, 0.075f, 0.42f), graphite, null, false, false);
            Part(PrimitiveType.Cube, "Stock", t, new Vector3(0f, -0.02f, -0.165f), new Vector3(0.045f, 0.095f, 0.27f), furniture, null, false, false);
            Part(PrimitiveType.Cube, "Cheek Rest", t, new Vector3(0f, 0.045f, -0.14f), new Vector3(0.04f, 0.03f, 0.15f), furniture, null, false, false);
            Part(PrimitiveType.Cube, "Butt Pad", t, new Vector3(0f, -0.02f, -0.305f), new Vector3(0.047f, 0.105f, 0.02f), dark, null, false, false);
            Part(PrimitiveType.Cube, "Grip", t, new Vector3(0f, -0.085f, 0f), new Vector3(0.035f, 0.09f, 0.04f), furniture, new Vector3(-18f, 0f, 0f), false, false);
            Part(PrimitiveType.Cube, "Magazine", t, new Vector3(0f, -0.07f, 0.2f), new Vector3(0.035f, 0.065f, 0.08f), dark, null, false, false);
            Part(PrimitiveType.Cube, "Fore-end", t, new Vector3(0f, -0.005f, 0.555f), new Vector3(0.045f, 0.06f, 0.33f), furniture, null, false, false);

            // barrel
            Part(PrimitiveType.Cylinder, "Barrel", t, new Vector3(0f, 0.01f, 0.77f), new Vector3(0.026f, 0.38f, 0.026f), dark, along, false, false);
            Part(PrimitiveType.Cylinder, "Muzzle Brake", t, new Vector3(0f, 0.01f, 1.185f), new Vector3(0.04f, 0.035f, 0.04f), dark, along, false, false);

            // bolt
            Part(PrimitiveType.Cube, "Bolt Handle", t, new Vector3(0.04f, 0.01f, 0.1f), new Vector3(0.05f, 0.012f, 0.012f), dark, null, false, false);
            Part(PrimitiveType.Sphere, "Bolt Knob", t, new Vector3(0.068f, 0.01f, 0.1f), Vector3.one * 0.02f, dark, null, false, false);

            // scope
            Part(PrimitiveType.Cylinder, "Scope Tube", t, new Vector3(0f, 0.085f, 0.2f), new Vector3(0.034f, 0.15f, 0.034f), dark, along, false, false);
            Part(PrimitiveType.Cylinder, "Scope Objective", t, new Vector3(0f, 0.085f, 0.37f), new Vector3(0.05f, 0.03f, 0.05f), dark, along, false, false);
            Part(PrimitiveType.Cylinder, "Scope Eyepiece", t, new Vector3(0f, 0.085f, 0.03f), new Vector3(0.042f, 0.025f, 0.042f), dark, along, false, false);
            Part(PrimitiveType.Cylinder, "Scope Band", t, new Vector3(0f, 0.085f, 0.335f), new Vector3(0.0505f, 0.006f, 0.0505f), M["RifleAccent"], along, false, false);
            Part(PrimitiveType.Cube, "Mount Front", t, new Vector3(0f, 0.05f, 0.28f), new Vector3(0.02f, 0.04f, 0.02f), dark, null, false, false);
            Part(PrimitiveType.Cube, "Mount Rear", t, new Vector3(0f, 0.05f, 0.12f), new Vector3(0.02f, 0.04f, 0.02f), dark, null, false, false);

            GameObject flash = Part(PrimitiveType.Sphere, "MuzzleFlash", t, new Vector3(0f, 0.01f, 1.25f), Vector3.one * 0.1f, M["Muzzle"], null, false, false);
            flash.SetActive(false);

            return SavePrefab(root, "Rifle");
        }

        static GameObject BuildRoom()
        {
            GameObject root = new GameObject("RangeRoom");
            Transform t = root.transform;
            float len = RoomZ1 - RoomZ0;
            float mid = (RoomZ0 + RoomZ1) * 0.5f;

            Surface(t, "Floor", new Vector3(0f, 0f, mid), new Vector3(90f, 0f, 0f), new Vector2(RoomW, len), M["Floor"]);
            Surface(t, "Ceiling", new Vector3(0f, RoomH, mid), new Vector3(-90f, 0f, 0f), new Vector2(RoomW, len), M["Ceiling"]);
            Surface(t, "Wall Left", new Vector3(-RoomW / 2f, RoomH / 2f, mid), new Vector3(0f, -90f, 0f), new Vector2(len, RoomH), M["Wall"]);
            Surface(t, "Wall Right", new Vector3(RoomW / 2f, RoomH / 2f, mid), new Vector3(0f, 90f, 0f), new Vector2(len, RoomH), M["Wall"]);
            Surface(t, "Wall Back", new Vector3(0f, RoomH / 2f, RoomZ0), new Vector3(0f, 180f, 0f), new Vector2(RoomW, RoomH), M["Wall"]);
            Surface(t, "Wall End", new Vector3(0f, RoomH / 2f, RoomZ1), Vector3.zero, new Vector2(RoomW, RoomH), M["Wall"]);

            // skirting
            Part(PrimitiveType.Cube, "Skirting Left", t, new Vector3(-RoomW / 2f + 0.02f, 0.06f, mid), new Vector3(0.04f, 0.12f, len), M["Skirting"], null, false, false);
            Part(PrimitiveType.Cube, "Skirting Right", t, new Vector3(RoomW / 2f - 0.02f, 0.06f, mid), new Vector3(0.04f, 0.12f, len), M["Skirting"], null, false, false);

            // ceiling light panels
            for (float z = 6f; z < RoomZ1; z += 14f)
            {
                Part(PrimitiveType.Cube, "Light Panel", t, new Vector3(-2.5f, RoomH - 0.015f, z), new Vector3(1.6f, 0.03f, 5f), M["LightPanel"], null, false, false);
                Part(PrimitiveType.Cube, "Light Panel", t, new Vector3(2.5f, RoomH - 0.015f, z), new Vector3(1.6f, 0.03f, 5f), M["LightPanel"], null, false, false);
            }

            // firing line, distance markers and wall signage
            Part(PrimitiveType.Cube, "Firing Line", t, new Vector3(0f, 0.003f, 1.4f), new Vector3(RoomW, 0.004f, 0.05f), M["Ink"], null, false, false);
            foreach (float d in MarkerDistances)
            {
                Part(PrimitiveType.Cube, "Marker " + d + "m", t, new Vector3(0f, 0.003f, d), new Vector3(RoomW, 0.004f, 0.04f), M["Marker"], null, false, false);
                AddWallLabel(t, d.ToString("0") + " m", new Vector3(-RoomW / 2f + 0.03f, 2.1f, d), -90f);
                AddWallLabel(t, d.ToString("0") + " m", new Vector3(RoomW / 2f - 0.03f, 2.1f, d), 90f);
            }

            // key light
            GameObject lightGo = new GameObject("Key Light");
            lightGo.transform.SetParent(t, false);
            lightGo.transform.rotation = Quaternion.Euler(58f, 12f, 0f);
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.98f, 0.95f);
            light.intensity = 0.85f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.45f;

            root.AddComponent<RoomAtmosphere>();
            return SavePrefab(root, "RangeRoom");
        }

        static GameObject BuildPlayer(GameObject riflePrefab, GameObject holePrefab, WeaponStatsConfig config)
        {
            GameObject root = new GameObject("Player");
            WeaponStats stats = root.AddComponent<WeaponStats>();
            SetRef(stats, "config", config);

            GameObject camGo = new GameObject("CameraRig");
            camGo.transform.SetParent(root.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RoomWhite;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 300f;
            cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();

            PlayerAim aim = camGo.AddComponent<PlayerAim>();
            WeaponController weapon = camGo.AddComponent<WeaponController>();

            GameObject holder = new GameObject("RifleHolder");
            holder.transform.SetParent(camGo.transform, false);
            RifleViewModel viewModel = holder.AddComponent<RifleViewModel>();

            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(riflePrefab);
            model.transform.SetParent(holder.transform, false);
            Transform flash = model.transform.Find("MuzzleFlash");

            SetRef(viewModel, "weapon", weapon);
            SetRef(viewModel, "model", model);
            if (flash != null) SetRef(viewModel, "muzzleFlash", flash.gameObject);

            SetRef(weapon, "stats", stats);
            SetRef(weapon, "aim", aim);
            SetRef(weapon, "viewModel", viewModel);
            SetRef(weapon, "bulletHolePrefab", holePrefab);

            SetRef(aim, "stats", stats);
            SetRef(aim, "weapon", weapon);

            return SavePrefab(root, "Player");
        }

        static GameObject BuildUi()
        {
            GameObject root = new GameObject("GameUI");
            root.AddComponent<ScopeOverlay>();
            root.AddComponent<HudView>();
            root.AddComponent<TuningMenu>();
            return SavePrefab(root, "GameUI");
        }

        // ------------------------------------------------------------------
        //  Scene
        // ------------------------------------------------------------------
        static void BuildScene(UnityEngine.SceneManagement.Scene scene, GameObject room, GameObject player, GameObject ui, GameObject targetPrefab)
        {
            GameObject roomGo = (GameObject)PrefabUtility.InstantiatePrefab(room);
            roomGo.GetComponent<RoomAtmosphere>().Apply();   // bakes fog and ambient into the scene

            GameObject playerGo = (GameObject)PrefabUtility.InstantiatePrefab(player);
            GameObject uiGo = (GameObject)PrefabUtility.InstantiatePrefab(ui);

            GameObject rangeGo = new GameObject("RangeManager");
            RangeManager manager = rangeGo.AddComponent<RangeManager>();
            WeaponController weapon = playerGo.GetComponentInChildren<WeaponController>();
            SetRef(manager, "targetPrefab", targetPrefab.GetComponent<RangeTarget>());
            SetRef(manager, "weapon", weapon);

            SetRef(uiGo.GetComponent<HudView>(), "weapon", weapon);
            SetRef(uiGo.GetComponent<HudView>(), "range", manager);
            SetRef(uiGo.GetComponent<HudView>(), "scope", uiGo.GetComponent<ScopeOverlay>());
            SetRef(uiGo.GetComponent<TuningMenu>(), "stats", playerGo.GetComponent<WeaponStats>());

            EditorSceneManager.SaveScene(scene, ScenePath);

            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool present = false;
            foreach (EditorBuildSettingsScene s in scenes) if (s.path == ScenePath) present = true;
            if (!present)
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }
    }

    /// <summary>On the first import, offers to build everything automatically.</summary>
    [InitializeOnLoad]
    static class FiringRangeAutoSetup
    {
        const string AskedKey = "FiringRange.AskedToBuild";

        static FiringRangeAutoSetup()
        {
            EditorApplication.delayCall += Check;
        }

        static void Check()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (File.Exists(FiringRangeBuilder.ScenePath)) return;
            if (SessionState.GetBool(AskedKey, false)) return;
            SessionState.SetBool(AskedKey, true);

            if (EditorUtility.DisplayDialog("Firing Range",
                "Build the prefabs, materials and playable scene now?\n\n(You can do this later from the menu: Firing Range > Build Prefabs and Scene.)",
                "Build now", "Later"))
            {
                FiringRangeBuilder.BuildAll();
            }
        }
    }
}

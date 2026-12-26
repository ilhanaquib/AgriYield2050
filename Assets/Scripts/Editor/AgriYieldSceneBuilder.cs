#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Builds the whole AgriYield 2050 scene from code (rig, field, hub, drone, harvester, steps).
/// Runs automatically the first time the project is opened, or via the menu  AgriYield > Build Scene.
/// </summary>
public static class AgriYieldSceneBuilder
{
    const string ScenePath = "Assets/Scenes/AgriYield2050.unity";

    static readonly Vector3 PlayerPos = new Vector3(0f, 0f, -0.5f);
    static readonly Vector3 HubPos = new Vector3(0f, 1.25f, 1.0f);
    static readonly Color SkyColor = new Color(0.62f, 0.8f, 0.93f);

    [InitializeOnLoadMethod]
    static void AutoBuildOnFirstOpen()
    {
        if (File.Exists(ScenePath) || Application.isBatchMode) return;
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(ScenePath)) return;
            Build(false);
        };
    }

    [MenuItem("AgriYield/Build Scene (overwrites)")]
    static void BuildFromMenu() { Build(true); }

    [MenuItem("AgriYield/Apply Quest-friendly Player Settings")]
    static void ApplySettingsFromMenu() { ApplyPlayerSettings(); Debug.Log("[AgriYield] Player settings applied."); }

    // ------------------------------------------------------------------ build

    static void Build(bool dialog)
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---- materials
        var mGround = SaveMat("Ground", Mats.Lit(new Color(0.36f, 0.52f, 0.28f), 0.05f));
        var mSoil = SaveMat("PaddySoil", Mats.Lit(new Color(0.24f, 0.17f, 0.11f), 0.05f));
        var mBund = SaveMat("Bund", Mats.Lit(new Color(0.55f, 0.45f, 0.3f), 0.05f));
        var mWater = SaveMat("Water", Mats.Transparent(new Color(0.25f, 0.55f, 0.8f, 0.65f)));
        var mConcrete = SaveMat("Platform", Mats.Lit(new Color(0.72f, 0.76f, 0.8f), 0.3f));
        var mConsole = SaveMat("Console", Mats.Lit(new Color(0.12f, 0.2f, 0.3f), 0.5f));
        var mHill = SaveMat("Hills", Mats.Lit(new Color(0.45f, 0.6f, 0.5f), 0.0f));
        var mDrone = SaveMat("Drone", Mats.Lit(new Color(0.9f, 0.9f, 0.92f), 0.4f));
        var mRotor = SaveMat("Rotor", Mats.Lit(new Color(0.15f, 0.15f, 0.18f), 0.2f));
        var mHarvGreen = SaveMat("HarvesterBody", Mats.Lit(new Color(0.15f, 0.5f, 0.2f), 0.3f));
        var mHarvYellow = SaveMat("HarvesterHeader", Mats.Lit(new Color(0.95f, 0.75f, 0.1f), 0.3f));
        var mHarvGlass = SaveMat("HarvesterCab", Mats.Lit(new Color(0.7f, 0.85f, 0.95f), 0.8f));
        var mTyre = SaveMat("Tyre", Mats.Lit(new Color(0.08f, 0.08f, 0.08f), 0.1f));
        var mController = SaveMat("Controller", Mats.Lit(new Color(0.2f, 0.2f, 0.25f), 0.3f));
        var mWheel = SaveMat("ValveWheel", Mats.Lit(new Color(0.8f, 0.15f, 0.12f), 0.4f));

        // ---- environment
        var sunGO = new GameObject("Sun");
        var sun = sunGO.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.color = new Color(1f, 0.96f, 0.88f);
        sun.shadows = LightShadows.None; // keep it light for standalone headsets
        sunGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.7f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = SkyColor;
        RenderSettings.fogDensity = 0.004f;

        var env = new GameObject("Environment").transform;
        var ground = Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(60f, 1f, 60f), mGround, true);
        for (int i = 0; i < 7; i++)
        {
            float x = -90f + i * 30f;
            Prim(PrimitiveType.Sphere, "Hill" + i, env, new Vector3(x, -6f, 150f + (i % 2) * 20f),
                new Vector3(70f + (i * 13 % 25), 34f + (i * 7 % 18), 50f), mHill, false);
        }

        // ---- platform + console (Agritech hub)
        var hub = new GameObject("AgritechHub").transform;
        Prim(PrimitiveType.Cube, "Platform", hub, new Vector3(0f, -0.15f, 0.5f), new Vector3(8f, 0.3f, 6f), mConcrete, true);
        Prim(PrimitiveType.Cube, "Console", hub, new Vector3(0f, 0.45f, 1.55f), new Vector3(2.6f, 0.9f, 0.7f), mConsole, true);
        Prim(PrimitiveType.Cube, "RailBar", hub, new Vector3(0f, 1.0f, 3.4f), new Vector3(8f, 0.05f, 0.05f), mConcrete, false);
        Prim(PrimitiveType.Cube, "RailPostL", hub, new Vector3(-3.9f, 0.5f, 3.4f), new Vector3(0.06f, 1.0f, 0.06f), mConcrete, false);
        Prim(PrimitiveType.Cube, "RailPostR", hub, new Vector3(3.9f, 0.5f, 3.4f), new Vector3(0.06f, 1.0f, 0.06f), mConcrete, false);

        // valve wheel (decorative, spins while the valve button is held)
        var wheel = new GameObject("ValveWheel").transform;
        wheel.SetParent(hub, false);
        wheel.position = new Vector3(-1.45f, 1.15f, 1.55f);
        var rim = Prim(PrimitiveType.Cylinder, "Rim", wheel, Vector3.zero, new Vector3(0.5f, 0.02f, 0.5f), mWheel, false);
        rim.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        for (int i = 0; i < 3; i++)
        {
            var spoke = Prim(PrimitiveType.Cube, "Spoke" + i, wheel, Vector3.zero, new Vector3(0.5f, 0.04f, 0.03f), mWheel, false);
            spoke.transform.localRotation = Quaternion.Euler(0f, 0f, i * 60f);
        }

        // ---- field
        var fieldGO = new GameObject("Field");
        var fieldState = fieldGO.AddComponent<FieldState>();
        float[] rowZ = { 9f, 18.5f, 28f };
        float[] colX = { -4.75f, 4.75f };
        foreach (float z in rowZ)
        {
            foreach (float x in colX)
            {
                var pg = new GameObject("Paddy_" + (fieldState.paddies.Count + 1));
                pg.transform.SetParent(fieldGO.transform, false);
                pg.transform.position = new Vector3(x, 0f, z);
                Prim(PrimitiveType.Cube, "Soil", pg.transform, new Vector3(0f, 0.01f, 0f), new Vector3(8f, 0.04f, 8f), mSoil, false);
                var water = Prim(PrimitiveType.Cube, "Water", pg.transform, new Vector3(0f, 0.05f, 0f), new Vector3(8f, 0.01f, 8f), mWater, false);
                var paddy = pg.AddComponent<Paddy>();
                paddy.water = water.transform;
                fieldState.paddies.Add(paddy);
            }
        }
        // bunds / walkways between plots
        var bunds = new GameObject("Bunds").transform;
        bunds.SetParent(fieldGO.transform, false);
        foreach (float bx in new[] { -9.5f, 0f, 9.5f })
            Prim(PrimitiveType.Cube, "BundV", bunds, new Vector3(bx, 0.1f, 18.5f), new Vector3(1.5f, 0.2f, 30f), mBund, true);
        foreach (float bz in new[] { 4.25f, 13.75f, 23.25f, 32.75f })
            Prim(PrimitiveType.Cube, "BundH", bunds, new Vector3(0f, 0.1f, bz), new Vector3(20.5f, 0.2f, 1.5f), mBund, true);

        // ---- XR rig
        var rig = new GameObject("XR Rig");
        rig.transform.position = PlayerPos;

        var camGO = new GameObject("Head");
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(rig.transform, false);
        camGO.transform.localPosition = new Vector3(0f, 1.7f, 0f);
        var cam = camGO.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 400f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = SkyColor;
        camGO.AddComponent<AudioListener>();
        var camPointer = camGO.AddComponent<PointerRaycaster>();
        camPointer.enabled = false;

        var left = MakeController("LeftController", XRNode.LeftHand, rig.transform, mController);
        var right = MakeController("RightController", XRNode.RightHand, rig.transform, mController);

        var desktop = rig.AddComponent<DesktopController>();
        desktop.rig = rig.transform;
        desktop.head = camGO.transform;
        desktop.pointer = camPointer;
        desktop.enabled = false;

        var setup = rig.AddComponent<XRRigSetup>();
        setup.head = camGO.transform;
        setup.leftController = left;
        setup.rightController = right;
        setup.desktop = desktop;

        // ---- labels
        var ui = new GameObject("UI").transform;
        var hud = Label(ui, "HUD", new Vector3(0f, 1.3f, 1.2f), new Vector2(1.5f, 0.62f),
            new Color(0.03f, 0.1f, 0.18f, 0.88f), Color.white, "", true);
        hud.followHead = true;
        hud.followDistance = 1.8f;
        hud.followHeight = -0.4f;

        var panel = Label(ui, "HologramPanel", new Vector3(0f, 2.3f, 4f), new Vector2(3.0f, 1.8f),
            new Color(0.04f, 0.14f, 0.26f, 0.9f), Color.white, "", true);
        var alert = Label(ui, "PestAlert", new Vector3(0f, 3.4f, 7f), new Vector2(2.6f, 0.7f),
            new Color(0.6f, 0f, 0f, 0.9f), Color.white, "!!  PEST ALERT  !!", false);
        var iotStatus = Label(ui, "IoTStatus", new Vector3(1.9f, 1.55f, 1.7f), new Vector2(1.1f, 0.55f),
            new Color(0.2f, 0.2f, 0.22f, 0.9f), Color.white, "IoT HARDWARE LINK\nIrrigation: OFF", false);

        // ---- buttons (all stacked at the hub, shown one step at a time)
        var buttons = new GameObject("Buttons").transform;
        var bStart = Button(buttons, "StartButton", "START MISSION", new Color(0.1f, 0.6f, 0.35f), new Vector2(0.8f, 0.24f), HubPos);
        var bScan = Button(buttons, "ScanButton", "SCAN FIELD", new Color(0.1f, 0.5f, 0.75f), new Vector2(0.8f, 0.24f), HubPos);
        var bDeploy = Button(buttons, "DeployButton", "DEPLOY DRONE", new Color(0.25f, 0.4f, 0.85f), new Vector2(0.8f, 0.24f), HubPos);
        var bValve = Button(buttons, "ValveButton", "HOLD: OPEN VALVE", new Color(0.1f, 0.55f, 0.7f), new Vector2(0.9f, 0.24f), HubPos);
        var bIrrig = Button(buttons, "IrrigationButton", "IRRIGATION ON", new Color(0.12f, 0.65f, 0.25f), new Vector2(0.8f, 0.28f), HubPos);
        var bSpray = Button(buttons, "SprayButton", "DEPLOY PEST CONTROL", new Color(0.9f, 0.45f, 0.1f), new Vector2(1.0f, 0.24f), HubPos);
        var bHarvest = Button(buttons, "HarvestButton", "START HARVEST", new Color(0.85f, 0.6f, 0.05f), new Vector2(0.8f, 0.24f), HubPos);
        var bRestart = Button(buttons, "RestartButton", "RESTART", new Color(0.4f, 0.45f, 0.5f), new Vector2(0.6f, 0.24f), HubPos);

        // ---- actors
        var drone = BuildDrone(mDrone, mRotor);
        var harvester = BuildHarvester(mHarvGreen, mHarvYellow, mHarvGlass, mTyre);

        var swarmGO = new GameObject("PestSwarm");
        swarmGO.transform.position = new Vector3(0f, 3f, 18.5f);
        var swarm = swarmGO.AddComponent<PestSwarm>();

        var iotGO = new GameObject("IoTBridge");
        var iot = iotGO.AddComponent<IoTBridge>();

        // ---- game + steps
        var gameGO = new GameObject("Game");
        var gm = gameGO.AddComponent<GameManager>();
        gm.field = fieldState;
        gm.hud = hud;
        gm.panel = panel;

        var s1 = Step<BriefingStep>(gameGO.transform, "1_Briefing"); s1.startButton = bStart;
        var s2 = Step<InspectionStep>(gameGO.transform, "2_Inspection"); s2.scanButton = bScan;
        var s3 = Step<PlantingStep>(gameGO.transform, "3_Planting"); s3.deployButton = bDeploy; s3.drone = drone;
        var s4 = Step<WaterStep>(gameGO.transform, "4_Water"); s4.valveButton = bValve; s4.wheel = wheel;
        var s5 = Step<IoTStep>(gameGO.transform, "5_IoT"); s5.irrigationButton = bIrrig; s5.bridge = iot; s5.statusLabel = iotStatus;
        var s6 = Step<PestStep>(gameGO.transform, "6_Pest"); s6.swarm = swarm; s6.alert = alert; s6.sprayButton = bSpray; s6.drone = drone; s6.sun = sun;
        var s7 = Step<HarvestStep>(gameGO.transform, "7_Harvest"); s7.harvestButton = bHarvest; s7.harvester = harvester;
        var s8 = Step<SummaryStep>(gameGO.transform, "8_Summary"); s8.restartButton = bRestart;

        // ---- save
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ApplyPlayerSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AgriYield] Scene built: " + ScenePath + ". Enable OpenXR in Project Settings > XR Plug-in Management, then press Play.");
        if (dialog)
            EditorUtility.DisplayDialog("AgriYield 2050", "Scene rebuilt at\n" + ScenePath, "OK");
    }

    // ------------------------------------------------------------------ helpers

    static Material SaveMat(string name, Material m)
    {
        string path = "Assets/Materials/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider)
    {
        var g = GameObject.CreatePrimitive(t);
        g.name = name;
        if (parent) g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider)
        {
            var c = g.GetComponent<Collider>();
            if (c) Object.DestroyImmediate(c);
        }
        return g;
    }

    static GameObject MakeController(string name, XRNode node, Transform rig, Material mat)
    {
        var g = new GameObject(name);
        g.transform.SetParent(rig, false);
        var pointer = g.AddComponent<PointerRaycaster>();
        var pose = g.AddComponent<ControllerPose>();
        pose.node = node;
        Prim(PrimitiveType.Cube, "Visual", g.transform, new Vector3(0f, 0f, 0.04f), new Vector3(0.04f, 0.04f, 0.12f), mat, false);
        return g;
    }

    static WorldLabel Label(Transform parent, string name, Vector3 pos, Vector2 size, Color bg, Color fg, string text, bool active)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        var l = g.AddComponent<WorldLabel>();
        l.panelSize = size;
        l.background = bg;
        l.foreground = fg;
        l.text = text;
        g.SetActive(active);
        return l;
    }

    static HoloButton Button(Transform parent, string name, string label, Color color, Vector2 size, Vector3 pos)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        Vector3 dir = pos - PlayerPos;
        dir.y = 0f;
        g.transform.rotation = Quaternion.LookRotation(dir);
        var b = g.AddComponent<HoloButton>();
        b.label = label;
        b.color = color;
        b.size = new Vector3(size.x, size.y, 0.05f);
        g.SetActive(false);
        return b;
    }

    static T Step<T>(Transform parent, string name) where T : StepBase
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        return g.AddComponent<T>();
    }

    static SeedDrone BuildDrone(Material body, Material rotor)
    {
        var d = new GameObject("SeedDrone");
        d.transform.position = new Vector3(-2.5f, 1.8f, 2.5f);
        Prim(PrimitiveType.Cube, "Body", d.transform, Vector3.zero, new Vector3(0.5f, 0.12f, 0.5f), body, false);
        Prim(PrimitiveType.Cylinder, "Hopper", d.transform, new Vector3(0f, -0.12f, 0f), new Vector3(0.22f, 0.06f, 0.22f), body, false);
        int n = 0;
        foreach (float sx in new[] { -0.38f, 0.38f })
            foreach (float sz in new[] { -0.38f, 0.38f })
            {
                Prim(PrimitiveType.Cube, "Arm" + n, d.transform, new Vector3(sx * 0.5f, 0f, sz * 0.5f), new Vector3(0.05f, 0.04f, 0.05f), body, false);
                Prim(PrimitiveType.Cylinder, "Rotor" + n, d.transform, new Vector3(sx, 0.08f, sz), new Vector3(0.32f, 0.005f, 0.32f), rotor, false);
                n++;
            }
        return d.AddComponent<SeedDrone>();
    }

    static Harvester BuildHarvester(Material green, Material yellow, Material glass, Material tyre)
    {
        var h = new GameObject("Harvester");
        h.transform.position = new Vector3(-14f, 0f, 18.5f);
        h.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        Prim(PrimitiveType.Cube, "Body", h.transform, new Vector3(0f, 1.1f, 0f), new Vector3(2.4f, 1.2f, 3.6f), green, false);
        Prim(PrimitiveType.Cube, "Cab", h.transform, new Vector3(0f, 2.15f, 0.6f), new Vector3(1.6f, 1.0f, 1.4f), glass, false);
        Prim(PrimitiveType.Cube, "Header", h.transform, new Vector3(0f, 0.5f, 2.3f), new Vector3(4.2f, 0.5f, 0.9f), yellow, false);
        var reel = Prim(PrimitiveType.Cylinder, "Reel", h.transform, new Vector3(0f, 0.95f, 2.3f), new Vector3(0.5f, 2.0f, 0.5f), yellow, false);
        reel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        foreach (float sx in new[] { -1.3f, 1.3f })
        {
            var w = Prim(PrimitiveType.Cylinder, "Wheel", h.transform, new Vector3(sx, 0.55f, -0.3f), new Vector3(1.1f, 0.15f, 1.1f), tyre, false);
            w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        var comp = h.AddComponent<Harvester>();
        comp.reel = reel.transform;
        return comp;
    }

    // ------------------------------------------------------------------ player settings

    static void ApplyPlayerSettings()
    {
        PlayerSettings.productName = "AgriYield 2050";
        // the ESP32 sketch speaks plain HTTP
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
        // Meta Quest (Android) defaults
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
    }
}
#endif

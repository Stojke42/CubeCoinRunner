using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class CubeCoinRunnerSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Main.unity";

    static CubeCoinRunnerSceneBuilder()
    {
        EditorApplication.delayCall += BuildSceneIfMissing;
    }

    [MenuItem("Tools/Cube Coin Runner/Build Demo Scene")]
    public static void BuildDemoScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Main";

        Material groundMaterial = CreateMaterial("Ground", new Color(0.48f, 0.32f, 0.18f));
        Material playerMaterial = CreateMaterial("Player", new Color(0.15f, 0.55f, 1f));
        Material coinMaterial = CreateMaterial("Coin", new Color(0.2f, 0.95f, 0.28f));
        Material hazardMaterial = CreateMaterial("Hazard", new Color(0.95f, 0.25f, 0.2f));
        Material roadMaterial = CreateMaterial("Road", new Color(0.08f, 0.08f, 0.085f));
        Material lineMaterial = CreateMaterial("RoadLine", new Color(0.92f, 0.82f, 0.18f));
        Material carMaterial = CreateMaterial("Car", new Color(0.85f, 0.08f, 0.06f));

        GameObject gameManager = new GameObject("Game Manager");
        GameManager manager = gameManager.AddComponent<GameManager>();

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(72f, 0.5f, 72f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.1f, -24f);
        player.GetComponent<Renderer>().sharedMaterial = playerMaterial;
        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.drag = 0.5f;
        player.AddComponent<PlayerController>();

        CreateCoinRing(coinMaterial);
        CreateRoadAndTraffic(roadMaterial, lineMaterial, carMaterial);
        CreateHazardWall(hazardMaterial);
        CreateLight();
        CreateCamera(player.transform);
        CreateUi(manager);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(ScenePath);
    }

    private static void BuildSceneIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        if (!File.Exists(ScenePath))
        {
            BuildDemoScene();
        }
    }

    private static Material CreateMaterial(string name, Color color)
    {
        string path = $"Assets/Materials/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        material.mainTexture = null;
        material.mainTextureScale = Vector2.one;
        return material;
    }

    private static void CreateCoinRing(Material coinMaterial)
    {
        Vector3[] positions =
        {
            new Vector3(-28f, 1f, -24f),
            new Vector3(12f, 1f, -22f),
            new Vector3(12f, 1f, 0f),
            new Vector3(12f, 1f, 14f),
            new Vector3(-30f, 1f, 10f),
            new Vector3(-18f, 1f, 10f),
            new Vector3(6f, 1f, 10f),
            new Vector3(22f, 1f, 10f),
            new Vector3(-18f, 1f, 18f),
            new Vector3(30f, 1f, -30f)
        };

        foreach (Vector3 position in positions)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Coin";
            coin.transform.position = position;
            coin.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
            coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            coin.GetComponent<Renderer>().sharedMaterial = coinMaterial;

            Collider collider = coin.GetComponent<Collider>();
            collider.isTrigger = true;

            coin.AddComponent<Coin>();
            coin.AddComponent<Rotator>();
        }
    }

    private static void CreateHazardWall(Material hazardMaterial)
    {
        GameObject hazard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hazard.name = "Fall Gap Marker";
        hazard.transform.position = new Vector3(0f, 0.03f, 8.7f);
        hazard.transform.localScale = new Vector3(18f, 0.08f, 0.35f);
        hazard.GetComponent<Renderer>().sharedMaterial = hazardMaterial;
        hazard.GetComponent<Collider>().isTrigger = true;
        hazard.AddComponent<Hazard>();
    }

    private static void CreateRoadAndTraffic(Material roadMaterial, Material lineMaterial, Material carMaterial)
    {
        CreateRoad("GeneratedRoad North South", new Vector3(12f, 0.31f, 0f), new Vector3(8f, 0.12f, 70f), roadMaterial, lineMaterial, true);
        CreateRoad("GeneratedRoad East West", new Vector3(0f, 0.32f, 10f), new Vector3(70f, 0.12f, 7f), roadMaterial, lineMaterial, false);
        CreateRoad("GeneratedRoad Left Strip", new Vector3(-18f, 0.33f, -5f), new Vector3(6f, 0.12f, 54f), roadMaterial, lineMaterial, true);

        CreateTrafficCar("Traffic Car A", new Vector3(9.6f, 0.95f, -28f), new Vector3(9.6f, 0.95f, -31f), new Vector3(9.6f, 0.95f, 31f), 7.5f, carMaterial);
        CreateTrafficCar("Traffic Car B", new Vector3(14.4f, 0.95f, 28f), new Vector3(14.4f, 0.95f, 31f), new Vector3(14.4f, 0.95f, -31f), 6.2f, carMaterial);
        CreateTrafficCar("Traffic Car C", new Vector3(-28f, 0.95f, 8.4f), new Vector3(-31f, 0.95f, 8.4f), new Vector3(31f, 0.95f, 8.4f), 8.4f, carMaterial);
        CreateTrafficCar("Traffic Car D", new Vector3(30f, 0.95f, 11.8f), new Vector3(31f, 0.95f, 11.8f), new Vector3(-31f, 0.95f, 11.8f), 7.1f, carMaterial);
        CreateTrafficCar("Traffic Car E", new Vector3(-19.6f, 0.95f, -29f), new Vector3(-19.6f, 0.95f, -31f), new Vector3(-19.6f, 0.95f, 22f), 5.8f, carMaterial);
        CreateTrafficCar("Traffic Car F", new Vector3(-16.4f, 0.95f, 20f), new Vector3(-16.4f, 0.95f, 22f), new Vector3(-16.4f, 0.95f, -31f), 6.7f, carMaterial);
    }

    private static void CreateRoad(string roadName, Vector3 position, Vector3 scale, Material roadMaterial, Material lineMaterial, bool northSouth)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = roadName;
        road.transform.position = position;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().sharedMaterial = roadMaterial;
        Object.DestroyImmediate(road.GetComponent<Collider>());

        int stripeCount = northSouth ? Mathf.FloorToInt(scale.z / 6f) : Mathf.FloorToInt(scale.x / 6f);

        for (int i = -stripeCount / 2; i <= stripeCount / 2; i++)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = "GeneratedRoadLine";
            line.transform.position = northSouth
                ? new Vector3(position.x, position.y + 0.08f, i * 6f)
                : new Vector3(i * 6f, position.y + 0.08f, position.z);
            line.transform.localScale = northSouth ? new Vector3(0.28f, 0.04f, 2.8f) : new Vector3(2.8f, 0.04f, 0.28f);
            line.GetComponent<Renderer>().sharedMaterial = lineMaterial;
            Object.DestroyImmediate(line.GetComponent<Collider>());
        }
    }

    private static void CreateTrafficCar(string carName, Vector3 position, Vector3 start, Vector3 end, float speed, Material carMaterial)
    {
        GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = carName;
        car.transform.position = position;
        car.transform.localScale = new Vector3(2.2f, 0.8f, 3.4f);
        car.GetComponent<Renderer>().sharedMaterial = carMaterial;
        car.GetComponent<Collider>().isTrigger = true;

        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        TrafficCar trafficCar = car.AddComponent<TrafficCar>();
        trafficCar.Configure(start, end, speed);
    }

    private static void CreateLight()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
    }

    private static void CreateCamera(Transform target)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 60f;
        cameraObject.transform.position = new Vector3(0f, 8f, -13f);
        cameraObject.transform.LookAt(target.position);

        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        SerializedObject serializedFollow = new SerializedObject(follow);
        serializedFollow.FindProperty("target").objectReferenceValue = target;
        serializedFollow.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateUi(GameManager manager)
    {
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        Text scoreText = CreateText(canvasObject.transform, "Score Text", "Score: 0", 28, TextAnchor.UpperLeft);
        RectTransform scoreRect = scoreText.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0f, 1f);
        scoreRect.anchorMax = new Vector2(0f, 1f);
        scoreRect.pivot = new Vector2(0f, 1f);
        scoreRect.anchoredPosition = new Vector2(24f, -20f);
        scoreRect.sizeDelta = new Vector2(260f, 48f);

        Button exitButton = CreateButton(canvasObject.transform, "Exit Button", "Exit");
        Image exitImage = exitButton.GetComponent<Image>();
        exitImage.color = new Color(0.86f, 0.08f, 0.06f);
        ColorBlock exitColors = exitButton.colors;
        exitColors.highlightedColor = new Color(1f, 0.18f, 0.16f);
        exitColors.pressedColor = new Color(0.55f, 0.03f, 0.03f);
        exitButton.colors = exitColors;
        RectTransform exitRect = exitButton.GetComponent<RectTransform>();
        exitRect.anchorMin = new Vector2(0.5f, 1f);
        exitRect.anchorMax = new Vector2(0.5f, 1f);
        exitRect.pivot = new Vector2(0.5f, 1f);
        exitRect.anchoredPosition = new Vector2(0f, -18f);
        exitRect.sizeDelta = new Vector2(120f, 42f);
        UnityEventTools.AddPersistentListener(exitButton.onClick, manager.ExitGame);

        GameObject panel = new GameObject("Game Over Panel");
        panel.transform.SetParent(canvasObject.transform, false);
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.72f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Text title = CreateText(panel.transform, "Game Over Title", "Game Over", 54, TextAnchor.MiddleCenter);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0f, 80f);
        titleRect.sizeDelta = new Vector2(520f, 80f);

        Text finalScore = CreateText(panel.transform, "Final Score Text", "Final score: 0", 30, TextAnchor.MiddleCenter);
        RectTransform finalRect = finalScore.GetComponent<RectTransform>();
        finalRect.anchorMin = new Vector2(0.5f, 0.5f);
        finalRect.anchorMax = new Vector2(0.5f, 0.5f);
        finalRect.anchoredPosition = new Vector2(0f, 15f);
        finalRect.sizeDelta = new Vector2(520f, 60f);

        Button restartButton = CreateButton(panel.transform, "Restart Button", "Restart");
        RectTransform buttonRect = restartButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, -70f);
        buttonRect.sizeDelta = new Vector2(180f, 52f);
        UnityEventTools.AddPersistentListener(restartButton.onClick, manager.Restart);

        SerializedObject serializedManager = new SerializedObject(manager);
        serializedManager.FindProperty("scoreText").objectReferenceValue = scoreText;
        serializedManager.FindProperty("gameOverPanel").objectReferenceValue = panel;
        serializedManager.FindProperty("resultTitleText").objectReferenceValue = title;
        serializedManager.FindProperty("finalScoreText").objectReferenceValue = finalScore;
        serializedManager.ApplyModifiedPropertiesWithoutUndo();

        panel.SetActive(false);
    }

    private static Text CreateText(Transform parent, string name, string text, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        Text uiText = textObject.AddComponent<Text>();
        uiText.text = text;
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = fontSize;
        uiText.alignment = alignment;
        uiText.color = Color.white;
        return uiText;
    }

    private static Button CreateButton(Transform parent, string name, string label)
    {
        GameObject buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.15f, 0.55f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.28f, 0.67f, 1f);
        colors.pressedColor = new Color(0.08f, 0.38f, 0.78f);
        button.colors = colors;

        Text text = CreateText(buttonObject.transform, "Text", label, 24, TextAnchor.MiddleCenter);
        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text resultTitleText;
    [SerializeField] private Text finalScoreText;

    private int score;
    private int totalCoins;
    private bool gameEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        score = 0;
        gameEnded = false;
        ApplyBrownGroundMaterial();
        totalCoins = RebuildGameplayObjects();
        FindResultUiIfMissing();
        EnsureExitButton();
        UpdateScoreText();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void CollectCoin(int amount)
    {
        if (gameEnded)
        {
            return;
        }

        score += amount;
        UpdateScoreText();

        if (totalCoins > 0 && score >= totalCoins)
        {
            Victory();
        }
    }

    public void GameOver()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        ShowEndPanel("Game Over", $"Final score: {score} / {totalCoins}");
    }

    public void Victory()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        ShowEndPanel("Victory!", $"You collected every coin: {score} / {totalCoins}");
    }

    private void ShowEndPanel(string title, string message)
    {
        if (resultTitleText != null)
        {
            resultTitleText.text = title;
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = message;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = totalCoins > 0 ? $"Coins: {score} / {totalCoins}" : $"Coins: {score}";
        }
    }

    private void ApplyBrownGroundMaterial()
    {
        GameObject ground = GameObject.Find("Ground");

        if (ground == null || !ground.TryGetComponent(out Renderer renderer))
        {
            return;
        }

        ground.transform.localScale = new Vector3(72f, 0.5f, 72f);

        Material groundMaterial = new Material(Shader.Find("Standard"));
        groundMaterial.name = "Runtime Brown Ground Material";
        groundMaterial.color = new Color(0.48f, 0.32f, 0.18f);
        groundMaterial.mainTexture = null;
        groundMaterial.SetFloat("_Glossiness", 0.08f);

        renderer.material = groundMaterial;
    }

    private void FindResultUiIfMissing()
    {
        if (resultTitleText == null)
        {
            GameObject titleObject = GameObject.Find("Game Over Title");

            if (titleObject != null)
            {
                resultTitleText = titleObject.GetComponent<Text>();
            }
        }
    }

    private int RebuildGameplayObjects()
    {
        DestroyExistingCoins();
        DestroyObjectsWithTagName("GeneratedRoad");
        DestroyObjectsWithTagName("GeneratedRoadLine");
        DestroyObjectsWithTagName("Road");
        DestroyObjectsWithTagName("Road Center Line");
        DestroyObjectsWithTagName("TrafficCar");
        DestroyObjectsWithTagName("Traffic Car");
        DestroyObjectsWithTagName("GeneratedCoin");

        Material roadMaterial = CreateRuntimeMaterial("Road Material", new Color(0.08f, 0.08f, 0.085f), 0.02f);
        Material lineMaterial = CreateRuntimeMaterial("Road Line Material", new Color(0.92f, 0.82f, 0.18f), 0.02f);
        Material carMaterial = CreateRuntimeMaterial("Car Material", new Color(0.85f, 0.08f, 0.06f), 0.2f);
        Material coinMaterial = CreateRuntimeMaterial("Coin Material", new Color(0.2f, 0.95f, 0.28f), 0.18f);

        CreateRoad("Road North South", new Vector3(12f, 0.31f, 0f), new Vector3(8f, 0.12f, 70f), roadMaterial, lineMaterial, true);
        CreateRoad("Road East West", new Vector3(0f, 0.32f, 10f), new Vector3(70f, 0.12f, 7f), roadMaterial, lineMaterial, false);
        CreateRoad("Road Left Strip", new Vector3(-18f, 0.33f, -5f), new Vector3(6f, 0.12f, 54f), roadMaterial, lineMaterial, true);

        CreateTrafficCar("Traffic Car A", new Vector3(9.6f, 0.95f, -28f), new Vector3(9.6f, 0.95f, -31f), new Vector3(9.6f, 0.95f, 31f), 7.5f, carMaterial);
        CreateTrafficCar("Traffic Car B", new Vector3(14.4f, 0.95f, 28f), new Vector3(14.4f, 0.95f, 31f), new Vector3(14.4f, 0.95f, -31f), 6.2f, carMaterial);
        CreateTrafficCar("Traffic Car C", new Vector3(-28f, 0.95f, 8.4f), new Vector3(-31f, 0.95f, 8.4f), new Vector3(31f, 0.95f, 8.4f), 8.4f, carMaterial);
        CreateTrafficCar("Traffic Car D", new Vector3(30f, 0.95f, 11.8f), new Vector3(31f, 0.95f, 11.8f), new Vector3(-31f, 0.95f, 11.8f), 7.1f, carMaterial);
        CreateTrafficCar("Traffic Car E", new Vector3(-19.6f, 0.95f, -29f), new Vector3(-19.6f, 0.95f, -31f), new Vector3(-19.6f, 0.95f, 22f), 5.8f, carMaterial);
        CreateTrafficCar("Traffic Car F", new Vector3(-16.4f, 0.95f, 20f), new Vector3(-16.4f, 0.95f, 22f), new Vector3(-16.4f, 0.95f, -31f), 6.7f, carMaterial);

        return CreateCoinSet(coinMaterial);
    }

    private void CreateRoad(string roadName, Vector3 position, Vector3 scale, Material roadMaterial, Material lineMaterial, bool northSouth)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "GeneratedRoad " + roadName;
        road.transform.position = position;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().material = roadMaterial;
        Destroy(road.GetComponent<Collider>());

        int stripeCount = northSouth ? Mathf.FloorToInt(scale.z / 6f) : Mathf.FloorToInt(scale.x / 6f);

        for (int i = -stripeCount / 2; i <= stripeCount / 2; i++)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = "GeneratedRoadLine";
            line.transform.position = northSouth
                ? new Vector3(position.x, position.y + 0.08f, i * 6f)
                : new Vector3(i * 6f, position.y + 0.08f, position.z);
            line.transform.localScale = northSouth ? new Vector3(0.28f, 0.04f, 2.8f) : new Vector3(2.8f, 0.04f, 0.28f);
            line.GetComponent<Renderer>().material = lineMaterial;
            Destroy(line.GetComponent<Collider>());
        }
    }

    private void CreateTrafficCar(string carName, Vector3 position, Vector3 start, Vector3 end, float speed, Material carMaterial)
    {
        GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = carName;
        car.transform.position = position;
        car.transform.localScale = new Vector3(2.2f, 0.8f, 3.4f);
        car.GetComponent<Renderer>().material = carMaterial;

        Collider carCollider = car.GetComponent<Collider>();
        carCollider.isTrigger = true;

        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        TrafficCar trafficCar = car.AddComponent<TrafficCar>();
        trafficCar.Configure(start, end, speed);
    }

    private int CreateCoinSet(Material coinMaterial)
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
            coin.name = "GeneratedCoin";
            coin.transform.position = position;
            coin.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
            coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            coin.GetComponent<Renderer>().material = coinMaterial;
            coin.GetComponent<Collider>().isTrigger = true;
            coin.AddComponent<Coin>();
            coin.AddComponent<Rotator>();
        }

        return positions.Length;
    }

    private void DestroyExistingCoins()
    {
        Coin[] coins = FindObjectsOfType<Coin>();

        foreach (Coin coin in coins)
        {
            coin.gameObject.SetActive(false);
            Destroy(coin.gameObject);
        }
    }

    private void EnsureExitButton()
    {
        if (GameObject.Find("Exit Button") != null)
        {
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();

        if (canvas == null)
        {
            return;
        }

        GameObject buttonObject = new GameObject("Exit Button");
        buttonObject.transform.SetParent(canvas.transform, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.86f, 0.08f, 0.06f);

        Button button = buttonObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.18f, 0.16f);
        colors.pressedColor = new Color(0.55f, 0.03f, 0.03f);
        button.colors = colors;
        button.onClick.AddListener(ExitGame);

        RectTransform buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 1f);
        buttonRect.anchorMax = new Vector2(0.5f, 1f);
        buttonRect.pivot = new Vector2(0.5f, 1f);
        buttonRect.anchoredPosition = new Vector2(0f, -18f);
        buttonRect.sizeDelta = new Vector2(120f, 42f);

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(buttonObject.transform, false);

        Text text = textObject.AddComponent<Text>();
        text.text = "Exit";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 22;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    private void DestroyObjectsWithTagName(string namePrefix)
    {
        GameObject[] objects = FindObjectsOfType<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name.StartsWith(namePrefix))
            {
                Destroy(obj);
            }
        }
    }

    private Material CreateRuntimeMaterial(string materialName, Color color, float glossiness)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = materialName;
        material.color = color;
        material.SetFloat("_Glossiness", glossiness);
        return material;
    }
}

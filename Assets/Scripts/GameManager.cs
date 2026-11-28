using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverScoreText;

    [Header("Game State")]
    public int score = 0;
    public bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        EnsureUIReferences();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        score = 0;
        isGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateScoreUI();
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                RestartGame();
            }
        }
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateScoreUI();
        Debug.Log("Score: " + score);
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log("Game Over! Final Score: " + score);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = "Final Score: " + score;
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void EnsureUIReferences()
    {
        if (scoreText == null)
        {
            // Search existing TMP_Text in scene
            TMP_Text[] texts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
            foreach (var t in texts)
            {
                if (t.gameObject.name.ToLower().Contains("score"))
                {
                    scoreText = t;
                    break;
                }
            }
        }

        if (gameOverPanel == null)
        {
            GameObject go = GameObject.Find("GameOverPanel");
            if (go != null)
            {
                gameOverPanel = go;
            }
        }

        if (gameOverPanel != null && gameOverScoreText == null)
        {
            TMP_Text[] panelTexts = gameOverPanel.GetComponentsInChildren<TMP_Text>(true);
            foreach (var pt in panelTexts)
            {
                if (pt.gameObject.name.ToLower().Contains("final") || pt.gameObject.name.ToLower().Contains("score"))
                {
                    gameOverScoreText = pt;
                    break;
                }
            }
        }

        // If UI still doesn't exist at all, build a runtime Canvas with Score and Game Over UI
        if (scoreText == null)
        {
            CreateRuntimeUI();
        }
    }

    private void CreateRuntimeUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        GameObject canvasGo;

        if (canvas == null)
        {
            canvasGo = new GameObject("Canvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        else
        {
            canvasGo = canvas.gameObject;
        }

        // Ensure EventSystem
        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // Score Text at Top
        GameObject scoreGo = new GameObject("ScoreText");
        scoreGo.transform.SetParent(canvasGo.transform, false);

        RectTransform scoreRect = scoreGo.AddComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.5f, 1f);
        scoreRect.anchorMax = new Vector2(0.5f, 1f);
        scoreRect.pivot = new Vector2(0.5f, 1f);
        scoreRect.anchoredPosition = new Vector2(0f, -30f);
        scoreRect.sizeDelta = new Vector2(400f, 60f);

        scoreText = scoreGo.AddComponent<TextMeshProUGUI>();
        scoreText.fontSize = 42f;
        scoreText.fontStyle = FontStyles.Bold;
        scoreText.alignment = TextAlignmentOptions.Center;
        scoreText.color = new Color(1f, 0.92f, 0.23f); // Golden yellow
        scoreText.text = "Score: 0";

        // Game Over Panel
        GameObject panelGo = new GameObject("GameOverPanel");
        panelGo.transform.SetParent(canvasGo.transform, false);

        RectTransform panelRect = panelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(450f, 260f);

        UnityEngine.UI.Image bgImage = panelGo.AddComponent<UnityEngine.UI.Image>();
        bgImage.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

        // Title "GAME OVER"
        GameObject titleGo = new GameObject("TitleText");
        titleGo.transform.SetParent(panelGo.transform, false);
        RectTransform titleRect = titleGo.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -25f);
        titleRect.sizeDelta = new Vector2(400f, 50f);
        TextMeshProUGUI titleTMP = titleGo.AddComponent<TextMeshProUGUI>();
        titleTMP.fontSize = 38f;
        titleTMP.fontStyle = FontStyles.Bold;
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.color = new Color(1f, 0.25f, 0.25f);
        titleTMP.text = "GAME OVER";

        // Final score text
        GameObject finalScoreGo = new GameObject("FinalScoreText");
        finalScoreGo.transform.SetParent(panelGo.transform, false);
        RectTransform finalScoreRect = finalScoreGo.AddComponent<RectTransform>();
        finalScoreRect.anchorMin = new Vector2(0.5f, 0.5f);
        finalScoreRect.anchorMax = new Vector2(0.5f, 0.5f);
        finalScoreRect.pivot = new Vector2(0.5f, 0.5f);
        finalScoreRect.anchoredPosition = new Vector2(0f, 5f);
        finalScoreRect.sizeDelta = new Vector2(400f, 40f);
        gameOverScoreText = finalScoreGo.AddComponent<TextMeshProUGUI>();
        gameOverScoreText.fontSize = 28f;
        gameOverScoreText.alignment = TextAlignmentOptions.Center;
        gameOverScoreText.color = Color.white;
        gameOverScoreText.text = "Final Score: 0";

        // Restart Prompt
        GameObject restartGo = new GameObject("RestartPrompt");
        restartGo.transform.SetParent(panelGo.transform, false);
        RectTransform restartRect = restartGo.AddComponent<RectTransform>();
        restartRect.anchorMin = new Vector2(0.5f, 0f);
        restartRect.anchorMax = new Vector2(0.5f, 0f);
        restartRect.pivot = new Vector2(0.5f, 0f);
        restartRect.anchoredPosition = new Vector2(0f, 25f);
        restartRect.sizeDelta = new Vector2(400f, 40f);
        TextMeshProUGUI restartTMP = restartGo.AddComponent<TextMeshProUGUI>();
        restartTMP.fontSize = 22f;
        restartTMP.alignment = TextAlignmentOptions.Center;
        restartTMP.color = new Color(0.85f, 0.85f, 0.85f);
        restartTMP.text = "Press [R] to Restart";

        gameOverPanel = panelGo;
        gameOverPanel.SetActive(false);
    }

    private void OnGUI()
    {
        // Safe fallback GUI text at top center in case UI canvas isn't rendering
        if (scoreText == null)
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 32;
            style.fontStyle = UnityEngine.FontStyle.Bold;
            style.normal.textColor = Color.yellow;
            style.alignment = TextAnchor.UpperCenter;

            GUI.Label(new Rect(0, 20, Screen.width, 50), "Score: " + score, style);

            if (isGameOver)
            {
                GUIStyle goStyle = new GUIStyle(style);
                goStyle.fontSize = 40;
                goStyle.normal.textColor = Color.red;
                GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, 60), "GAME OVER", goStyle);

                GUIStyle subStyle = new GUIStyle(style);
                subStyle.fontSize = 24;
                subStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(0, Screen.height * 0.4f + 60, Screen.width, 40), "Final Score: " + score + "\nPress [R] to Restart", subStyle);
            }
        }
    }
}

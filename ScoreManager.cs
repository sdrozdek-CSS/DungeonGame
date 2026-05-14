using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int currentScore = 0;
    public int startingScore = 0;
    
    [Header("UI Toolkit")]
    public UIDocument uiDocument;
    public string scoreLabelName = "ScoreLabel";
    
    [Header("Events")]
    public System.Action<int> OnScoreChanged;
    
    private Label scoreLabel;
    private static ScoreManager instance;
    
    public static ScoreManager Instance
    {
        get { return instance; }
    }
    
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void Start()
    {
        currentScore = startingScore;
        FindScoreLabel();
        
        // Re-find UI after scene loads
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindScoreLabel();
        UpdateScoreDisplay();
    }
    
    void FindScoreLabel()
    {
        // Try to find UIDocument in the scene
        if (uiDocument == null)
            uiDocument = FindObjectOfType<UIDocument>();
        
        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            scoreLabel = root.Q<Label>(scoreLabelName);
        }
    }
    
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreDisplay();
        OnScoreChanged?.Invoke(currentScore);
        Debug.Log($"Score increased by {points}. Total: {currentScore}");
    }
    
    public void SubtractScore(int points)
    {
        currentScore -= points;
        currentScore = Mathf.Max(0, currentScore);
        UpdateScoreDisplay();
        OnScoreChanged?.Invoke(currentScore);
    }
    
    public void ResetScore()
    {
        currentScore = startingScore;
        UpdateScoreDisplay();
    }
    
    void UpdateScoreDisplay()
    {
        if (scoreLabel != null)
            scoreLabel.text = $"Score: {currentScore}";
        else
            Debug.LogWarning("ScoreLabel not found - can't update display");
    }

    public char GetScoreRank()
    {
        switch (currentScore)
        {
            case < 150:
                return 'F';
            case < 250:
                return 'D';
            case < 350:
                return 'C';
            case < 450:
                return 'B';
            case < 500:
                return 'A';
            default:
                return '?';
        }
    }
}
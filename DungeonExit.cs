using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Cursor = UnityEngine.Cursor;

public class DungeonExit : MonoBehaviour
{
    [Header("UI")]
    public UIDocument uiDocument;
    
    [Header("Scene to Load")]
    public string mainMenuSceneName = "MainMenu";
    
    private VisualElement scorePanel;
    private Label scoreLabel;
    private Label rankingLabel;
    private Button mainMenuButton;
    
    private bool isExiting = false;
    
    void Start()
    {
        SetupUI();
        HideScorePanel();
    }
    
    private void SetupUI()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        if (uiDocument == null) return;
        
        var root = uiDocument.rootVisualElement;
        
        // Find UI elements
        scorePanel = root.Q<VisualElement>("ScorePanel");
        scoreLabel = root.Q<Label>("TotalScoreLabel");
        rankingLabel = root.Q<Label>("RankingLabel");
        mainMenuButton = root.Q<Button>("MainMenuButton");
        
        if (mainMenuButton != null)
            mainMenuButton.clicked += OnMainMenuClicked;
    }
    
    private void HideScorePanel()
    {
        if (scorePanel != null)
            scorePanel.style.display = DisplayStyle.None;
    }
    
    private void ShowScorePanel()
    {
        if (scorePanel != null)
            scorePanel.style.display = DisplayStyle.Flex;
        
        // Update score display
        if (ScoreManager.Instance != null)
        {
            int totalScore = ScoreManager.Instance.currentScore;
            char ranking = ScoreManager.Instance.GetScoreRank();
            
            if (scoreLabel != null)
                scoreLabel.text = $"Total Score: {totalScore}";
            
            if (rankingLabel != null)
                rankingLabel.text = $"Ranking: {ranking}";
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isExiting)
        {
            ShowDungeonExit();
        }
    }
    
    void ShowDungeonExit()
    {
        isExiting = true;
        
        // Find player and disable movement
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
            PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();
            
            if (playerMovement != null)
                playerMovement.enabled = false;
            if (playerCombat != null)
                playerCombat.enabled = false;
        }
        
        // Unlock cursor for UI interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // Pause game time
        Time.timeScale = 0f;
        
        int hudLayer = LayerMask.NameToLayer("HUD_UI");
        GameObject[] hudElements = FindObjectsOfType<GameObject>();
    
        foreach (GameObject obj in hudElements)
        {
            if (obj.layer == hudLayer)
                obj.SetActive(false);
        }
        
        // Show score panel
        ShowScorePanel();
        
        Debug.Log("Dungeon exit triggered!");
    }
    
    private void OnMainMenuClicked()
    {
        // Resume time
        Time.timeScale = 1f;
        
        // Reset cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // Load main menu
        SceneManager.LoadScene(mainMenuSceneName);
    }
    
    void OnDestroy()
    {
        if (mainMenuButton != null)
            mainMenuButton.clicked -= OnMainMenuClicked;
    }
}
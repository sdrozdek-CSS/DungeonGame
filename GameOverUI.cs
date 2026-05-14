using UnityEngine;
using UnityEngine.UIElements;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;
    public PlayerHealth playerHealth;
    
    private VisualElement gameOverPanel;
    private Label gameOverLabel;
    
    void Start()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerHealth = player.GetComponent<PlayerHealth>();
        }
        
        SetupUI();
    }
    
    void SetupUI()
    {
        if (uiDocument == null) return;
        
        var root = uiDocument.rootVisualElement;
        
        // Find elements
        gameOverPanel = root.Q<VisualElement>("GameOverPanel");
        gameOverLabel = root.Q<Label>("GameOverLabel");
        
        // Hide initially
        if (gameOverPanel != null)
            gameOverPanel.style.display = DisplayStyle.None;
    }
    
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.style.display = DisplayStyle.Flex;
        }
    }
    
}

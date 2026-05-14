using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Names")]
    public string gameSceneName = "Dungeon";
    public string storySceneName = "StoryScene";
    
    [Header("UI")]
    public UIDocument uiDocument;
    private VisualElement mainMenuPanel;
    private VisualElement assetsPanel;
    private VisualElement controlsPanel;
    
    private void Start()
    {
        // Unlock cursor for menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        SetupUI();
    }
    
    private void SetupUI()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        if (uiDocument == null) return;
        
        var root = uiDocument.rootVisualElement;
        
        // Find panels
        mainMenuPanel = root.Q<VisualElement>("MainMenuPanel");
        assetsPanel = root.Q<VisualElement>("AssetsPanel");
        controlsPanel = root.Q<VisualElement>("ControlsPanel");
        
        // Find buttons
        Button newGameButton = root.Q<Button>("NewGameButton");
        Button assetsButton = root.Q<Button>("AssetsButton");
        Button controlsButton = root.Q<Button>("ControlsButton");
        Button quitButton = root.Q<Button>("QuitButton");
        Button backButton = root.Q<Button>("BackButton");
        Button backButton2 = root.Q<Button>("BackButton2");
        
        // Add click handlers
        if (newGameButton != null)
            newGameButton.clicked += OnStartNewGame;

        if (assetsButton != null)
            assetsButton.clicked += ShowAssets;
        
        if (controlsButton != null) 
            controlsButton.clicked += ShowControls;
        
        if (quitButton != null)
            quitButton.clicked += OnQuit;

        if (backButton != null)
        {
            backButton.clicked += ShowMainMenu;
            //Debug.Log("back button clicked");
        }

        if (backButton2 != null)
            backButton2.clicked += ShowMainMenu;

        ShowMainMenu();
    }
    
    private void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.style.display = DisplayStyle.Flex;
        
        if (assetsPanel != null)
            assetsPanel.style.display = DisplayStyle.None;
        
        if (controlsPanel != null)
            controlsPanel.style.display = DisplayStyle.None;
    }

    private void ShowAssets()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.style.display = DisplayStyle.None;

        if (assetsPanel != null)
            assetsPanel.style.display = DisplayStyle.Flex;
        
        if (controlsPanel != null)
            controlsPanel.style.display = DisplayStyle.None;
    }
    
    private void ShowControls()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.style.display = DisplayStyle.None;

        if (controlsPanel != null)
            controlsPanel.style.display = DisplayStyle.Flex;
        
        if (assetsPanel != null)
            assetsPanel.style.display = DisplayStyle.None;
    }
    
    private void OnStartNewGame()
    {
        // Reset all player progress
        PlayerPrefs.DeleteKey("PermanentHealthBonus");
        
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();
        
        // Load game scene
        SceneManager.LoadScene(storySceneName);
    }
    
    private void OnQuit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

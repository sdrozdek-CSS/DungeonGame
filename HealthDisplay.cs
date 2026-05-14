using UnityEngine;
using UnityEngine.UIElements; 

public class HealthDisplay : MonoBehaviour
{
    public PlayerHealth playerHealth;  
    private Label healthLabel;

    private void Start()
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument != null)
            healthLabel = uiDocument.rootVisualElement.Q<Label>("HealthLabel");
        
        // Find player health on scene load
        FindPlayerHealth();
        
        // re-find player
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Re-find player health after scene reload
        FindPlayerHealth();
        UpdateHealthLabel();
    }
    
    void FindPlayerHealth()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                // Subscribe to health changes
                playerHealth.OnHealthChanged += UpdateHealthLabel;
                UpdateHealthLabel();
            }
        }
    }

    private void Update()
    {
        // update regularly as backup
        UpdateHealthLabel();
    }

    private void UpdateHealthLabel()
    {
        if (playerHealth == null)
        {
            FindPlayerHealth();
            return;
        }
        
        if (healthLabel != null)
        {
            int totalMaxHealth = playerHealth.GetTotalMaxHealth();
            healthLabel.text = $"Health: {playerHealth.currentHealth} / {totalMaxHealth}";
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int baseMaxHealth = 100;
    public int currentHealth;
    public int permanentHealthBonus = 0;
    
    [Header("Difficulty Reduction")]
    public int healthBonusPerDeath = 10;
    public int maxBonusHealth = 100;
    
    [Header("UI")]
    public GameObject gameOverPanel;
    public System.Action OnHealthChanged;  // triggers label updates
    
    [Header("Feedback")]
    public AudioClip hurtSound;
    public AudioClip deathSound;
    
    private Animator animator;
    private AudioSource audioSource;
    private bool isDead = false;
    private static int globalHealthBonus = 0;
    private GameOverUI gameOverUI;
    
    public int GetTotalMaxHealth()
    {
        return baseMaxHealth + permanentHealthBonus;
    }
    
    void Start()
    {
        LoadBonusHealth();
        ResetHealth();
        
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        gameOverUI = FindObjectOfType<GameOverUI>();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetHealth();
    }
    
    void LoadBonusHealth()
    {
        if (PlayerPrefs.HasKey("PermanentHealthBonus"))
            globalHealthBonus = PlayerPrefs.GetInt("PermanentHealthBonus");
        
        permanentHealthBonus = globalHealthBonus;
        permanentHealthBonus = Mathf.Min(permanentHealthBonus, maxBonusHealth);
    }
    
    void SaveBonusHealth()
    {
        PlayerPrefs.SetInt("PermanentHealthBonus", globalHealthBonus);
        PlayerPrefs.Save();
    }
    
    public void ResetHealth()
    {
        int totalMaxHealth = GetTotalMaxHealth();
        currentHealth = totalMaxHealth;
        
        // Trigger UI update
        OnHealthChanged?.Invoke();
        
        Debug.Log($"Health reset to {currentHealth}/{totalMaxHealth}");
    }
    
    public void Heal(int amount)
    {
        int totalMaxHealth = GetTotalMaxHealth();
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, totalMaxHealth);
        
        OnHealthChanged?.Invoke();
        Debug.Log($"Healed! Health: {currentHealth}/{totalMaxHealth}");
    }
    
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        OnHealthChanged?.Invoke();
        
        if (animator != null)
            animator.SetTrigger("Hurt");
        
        if (hurtSound != null && audioSource != null)
            audioSource.PlayOneShot(hurtSound);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void ApplyDeathBonus()
    {
        if (permanentHealthBonus < maxBonusHealth)
        {
            permanentHealthBonus += healthBonusPerDeath;
            permanentHealthBonus = Mathf.Min(permanentHealthBonus, maxBonusHealth);
            globalHealthBonus = permanentHealthBonus;
            SaveBonusHealth();
            
            Debug.Log($"Death bonus - Permanent health +{permanentHealthBonus}");
        }
    }
    
    void Die()
    {
        if (isDead) return;
        isDead = true;
        
        ApplyDeathBonus();
        
        if (deathSound != null && audioSource != null)
            audioSource.PlayOneShot(deathSound);
        
        if (animator != null)
            animator.SetTrigger("Death");
        
        PlayerMovement movement = GetComponent<PlayerMovement>();
        PlayerCombat combat = GetComponent<PlayerCombat>();
        if (movement != null) movement.enabled = false;
        if (combat != null) combat.enabled = false;
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        
        Invoke(nameof(RestartGame), 3f);
    }
    
    void RestartGame()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

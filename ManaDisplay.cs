using UnityEngine;
using UnityEngine.UIElements; 

public class ManaDisplay : MonoBehaviour
{
    public PlayerMana playerMana;
    private Label manaLabel;

    private void Start()
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument != null)
            manaLabel = uiDocument.rootVisualElement.Q<Label>("ManaLabel");
        
        FindPlayerMana();
        
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        FindPlayerMana();
        UpdateManaLabel();
    }
    
    void FindPlayerMana()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerMana = player.GetComponent<PlayerMana>();
            if (playerMana != null)
            {
                playerMana.OnManaChanged += UpdateManaLabel;
                UpdateManaLabel();
            }
        }
    }

    private void Update()
    {
        UpdateManaLabel();
    }

    private void UpdateManaLabel()
    {
        if (playerMana == null)
        {
            FindPlayerMana();
            return;
        }
        
        if (manaLabel != null)
        {
            manaLabel.text = $"Mana: {playerMana.currentMana} / {playerMana.maxMana}";
        }
    }
}

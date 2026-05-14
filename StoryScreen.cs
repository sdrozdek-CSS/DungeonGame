using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using UnityEngine.SceneManagement;

public class StoryScene : MonoBehaviour
{
    [Header("Splash Settings")]
    public float displayDuration = 4f;
    public string nextSceneName = "Dungeon";
    
    [Header("UI")]
    public UIDocument uiDocument;
    
    [Header("Story Text")]
    [TextArea(5, 10)]
    public string storyText = "After an arduous journey you located the infamous mad wizard...\n\n" +
                               "Victory was near but your foe cast you into his deadly dungeon.\n\n" +
                               "The only way out is to fight your way upwards.\n\n" +
                               "Each death makes you stronger... but the dungeon never forgets.\n\n" +
                               "Press any key to begin.";
    
    private Label storyLabel;
    
    void Start()
    {
        SetupUI();
        StartCoroutine(WaitForInput());
    }
    
    void SetupUI()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            storyLabel = root.Q<Label>("StoryLabel");
            
            if (storyLabel != null)
                storyLabel.text = storyText;
        }
    }
    
    IEnumerator WaitForInput()
    {
        // Wait for minimum display time
        yield return new WaitForSeconds(displayDuration);
        
        // Wait for any key press
        while (!Input.anyKeyDown)
        {
            yield return null;
        }
        
        // Load the game
        SceneManager.LoadScene(nextSceneName);
    }
}

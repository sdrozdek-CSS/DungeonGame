using UnityEngine;
using System.Collections;

public class ScreenFade : MonoBehaviour
{
    public float fadeDuration = 1f;
    public Color fadeColor = Color.black;
    
    private Texture2D fadeTexture;
    private bool isFading = false;
    
    void Start()
    {
        fadeTexture = new Texture2D(1, 1);
        fadeTexture.SetPixel(0, 0, fadeColor);
        fadeTexture.Apply();
        
        // Start faded in
        StartCoroutine(FadeIn());
    }
    
    void OnGUI()
    {
        if (isFading)
        {
            GUI.depth = -1000;  // Draw on top
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fadeTexture);
        }
    }
    
    public IEnumerator FadeOut()
    {
        isFading = true;
        float elapsed = 0;
        
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            fadeTexture.SetPixel(0, 0, new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha));
            fadeTexture.Apply();
            yield return null;
        }
    }
    
    public IEnumerator FadeIn()
    {
        isFading = true;
        float elapsed = fadeDuration;
        
        while (elapsed > 0)
        {
            elapsed -= Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            fadeTexture.SetPixel(0, 0, new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha));
            fadeTexture.Apply();
            yield return null;
        }
        
        isFading = false;
    }
    
    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }
    
    IEnumerator FadeOutAndLoad(string sceneName)
    {
        yield return StartCoroutine(FadeOut());
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        yield return StartCoroutine(FadeIn());
    }
}

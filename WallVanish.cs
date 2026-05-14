using UnityEngine;

public class WallVanish : MonoBehaviour
{
    public GameObject controllingEnemy;  // boss prefab
    public GameObject wallToDisappear;
    public Camera camera;
    public AudioClip openSound;
    
    private bool isOpen = false;
    
    void Update()
    {
        if (isOpen) return;
        
        if (controllingEnemy == null)
        {
            // boss died
            OpenWall();
        }
    }
    
    void OpenWall()
    {
        isOpen = true;
        
        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, camera.transform.position, 5f);
        
        Destroy(wallToDisappear);
        Debug.Log("Wall disappeared!");
    }
}
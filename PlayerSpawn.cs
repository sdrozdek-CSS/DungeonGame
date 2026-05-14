using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public AudioClip spawnSound;
    public GameObject spawnParticleEffect;
    
    // Start is called once 
    void Start()
    {
        if (spawnParticleEffect != null)
            Instantiate(spawnParticleEffect, transform.position, Quaternion.identity);
        
        if (spawnSound != null)
            AudioSource.PlayClipAtPoint(spawnSound, transform.position);
    }
    
}

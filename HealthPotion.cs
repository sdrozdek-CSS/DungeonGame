using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [Header("Healing Settings")]
    public int healAmount = 20;
    public int maxHealAmount = 50;  // Max this potion can heal to
    
    [Header("Effects")]
    public GameObject pickupEffect;  // Particle effect on pickup
    public AudioClip pickupSound;    // Sound when picked up
    
    [Header("Destruction")]
    public bool destroyOnPickup = true;
    public float destroyDelay = 0.1f;
    
    private AudioSource audioSource;
    
    void Start()
    {
        // Add AudioSource if needed
        if (pickupSound != null && GetComponent<AudioSource>() == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        else
            audioSource = GetComponent<AudioSource>();
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                // Check if player needs healing
                if (playerHealth.currentHealth < playerHealth.baseMaxHealth)
                {
                    // Calculate actual heal amount (can't exceed max health)
                    int actualHeal = Mathf.Min(healAmount, playerHealth.baseMaxHealth - playerHealth.currentHealth);
                    actualHeal = Mathf.Min(actualHeal, maxHealAmount);
                    
                    // Heal the player
                    playerHealth.Heal(actualHeal);
                    
                    Debug.Log($"Potion healed player for {actualHeal} health!");
                    
                    // Play effects
                    PlayPickupEffects();
                    
                    // Destroy or disable potion
                    if (destroyOnPickup)
                        Destroy(gameObject, destroyDelay);
                    else
                        gameObject.SetActive(false);
                }
                else
                {
                    Debug.Log("Player already at full health - potion not consumed");
                    // Optional: Show "Health Full" message or play different sound
                }
            }
        }
    }
    
    void PlayPickupEffects()
    {
        // Spawn particle effect
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        
        // Play sound
        if (pickupSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(pickupSound);
            else
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
    }
}

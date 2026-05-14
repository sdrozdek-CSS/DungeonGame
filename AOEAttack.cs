using UnityEngine;
using System.Collections;

public class AOEAttack : MonoBehaviour
{
    [Header("Spell Settings")]
    public float cooldown = 2f;
    public float radius = 3f;
    public int damage = 25;
    public int manaCost = 35;
    
    [Header("Visual Effects")]
    public GameObject spellEffectPrefab;  // Ground spell.
    public AudioClip castSound;
    
    [Header("Animation")]
    public Animator animator;
    public string castTriggerName = "Cast";
    
    private float lastCastTime = -Mathf.Infinity;
    private bool isCasting = false;
    private AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        if (animator == null)
            animator = GetComponent<Animator>();
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && !isCasting && Time.time >= lastCastTime + cooldown)
        {
            StartCoroutine(CastSpell());
        }
    }
    
    IEnumerator CastSpell()
    {
        PlayerMana playerMana = FindFirstObjectByType<PlayerMana>();

        if (playerMana != null)
        {
            // Small delay before damage (matches animation)
            yield return new WaitForSeconds(0.2f);
            
            if (playerMana.CastSpell(manaCost))
            {
                isCasting = true;
                lastCastTime = Time.time;
        
                // Play animation
                if (animator != null)
                    animator.SetTrigger(castTriggerName);
        
                // Play sound
                if (castSound != null)
                    audioSource.PlayOneShot(castSound);
                
                Debug.Log("Casting spell");
                // Damage all enemies in radius
                DealAoeDamage();
        
                // Spawn visual effect
                if (spellEffectPrefab != null)
                {
                    GameObject effect = Instantiate(spellEffectPrefab, transform.position, Quaternion.identity);
                    Destroy(effect, 1f);
                }
        
                yield return new WaitForSeconds(0.3f);
        
                isCasting = false;
            }
            else
            {
                Debug.Log("Not enough mana");
            }
        }
        else
        {
            Debug.Log("PlayerMana is Null!!");
        }

    }
    
    void DealAoeDamage()
    {
        // Find all colliders in radius
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);
        int enemiesHit = 0;
        
        foreach (Collider col in hitColliders)
        {
            // Check for enemies using tag or component
            if (col.CompareTag("Enemy"))
            {
                DungeonEnemy enemy = col.GetComponent<DungeonEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    enemiesHit++;
                }
            }
            
        }
        
        Debug.Log($"AOE spell hit {enemiesHit} enemies for {damage} damage!");
    }
    
    // Visualize radius in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
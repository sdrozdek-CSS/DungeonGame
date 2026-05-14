using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage = 15;
    public float attackRange = 10f;
    public float attackCooldown = 0.8f;
    public float attackDuration = 0.4f;
    
    [Header("References")]
    public Animator animator;
    public Transform attackPoint;  // Empty GameObject in front of player
    public LayerMask enemyLayers;
    
    [Header("Visual Feedback")]
    public GameObject hitEffectPrefab;  // Optional 
    public AudioClip attackSound;       // Optional 
    public AudioClip hitSound;          // Optional 
    
    private float lastAttackTime;
    private bool isAttacking = false;
    private AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        if (attackPoint == null)
        {
            // Create attack point if not assigned
            attackPoint = new GameObject("AttackPoint").transform;
            attackPoint.SetParent(transform);
            attackPoint.localPosition = new Vector3(0, 1f, 0.8f);
        }
    }
    
    void Update()
    {
        // Attack on left click or mouse button 0
        if (Input.GetMouseButtonDown(0) && !isAttacking && Time.time - lastAttackTime >= attackCooldown)
        {
            Attack();
			//Debug.Log("ATTACK CLICKED");
        }
    }
    
    void Attack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;
        
        // Play attack animation
        animator.SetTrigger("Attack");
        
        // Play attack sound
        if (attackSound != null)
            audioSource.PlayOneShot(attackSound);
        
        // Detect enemies in range
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);
        
        // Damage each enemy
        foreach (Collider enemy in hitEnemies)
        {
			//Debug.Log($"Hit object: {enemy.name}");
            DungeonEnemy dungeonEnemy = enemy.GetComponent<DungeonEnemy>();
            if (dungeonEnemy != null)
            {
                dungeonEnemy.TakeDamage(damage);
                
                // Play hit effect
                if (hitEffectPrefab != null)
                    Instantiate(hitEffectPrefab, enemy.transform.position, Quaternion.identity);
                
                if (hitSound != null)
                    audioSource.PlayOneShot(hitSound);
            }
        }
        
        // Reset attack after duration
        Invoke(nameof(ResetAttack), attackDuration);
    }
    
    void ResetAttack()
    {
        isAttacking = false;
        animator.SetBool("IsAttacking", false);
    }
    
    // Visualize attack range in editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}

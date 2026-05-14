using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class DungeonEnemy : MonoBehaviour
{
    [Header("Enemy Identity")]
    public string enemyName = "Enemy";
    public EnemyType enemyType = EnemyType.Normal;
    
    [Header("Movement")]
    public float chaseRange = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3.5f;
    public float rotationSpeed = 5f;
    
    [Header("Combat")]
    public int damage = 10;
    public float attackCooldown = 1.5f;
    public float attackDuration = 0.5f;
	private bool hasDamagedThisAttack = false;
    
    [Header("Health")]
    public int maxHealth = 30;
    private int currentHealth;
	
	[Header("Score")]
	public int enemyScore = 5;
    
    [Header("References")]
    public Animator animator;
    public Transform player;
    public GameObject attackHitbox;
	
    [Header("Death Effects")]
    public bool simulateDeathAnimation = true;
    public float deathShrinkSpeed = 2f;
    public float deathFadeSpeed = 2f;
    
    private Material[] enemyMaterials;
    private bool isDying = false;
    
    [Header("Death")]
    public GameObject deathParticleEffect;
    public AudioClip deathSound;
    public float destroyDelay = 3f;
    
    private NavMeshAgent agent;
    private float lastAttackTime;
    private bool isAttacking = false;
    private bool isDead = false;
    
    public enum EnemyType
    {
        Normal,      // Standard behavior
        Fast,        // Higher speed and lower health
        Tank,        // Slower and higher health
        Ranged       // Attack from distance 
    }
    
	void Start()
	{
		// Setup based on enemy type 
		switch (enemyType)
		{
				case EnemyType.Normal:
				moveSpeed *= 1.0f;
				maxHealth = (int)(maxHealth * 1.0f);
				attackCooldown *= 1.0f;
				break;
			case EnemyType.Fast:
				moveSpeed *= 1.5f;
				maxHealth = (int)(maxHealth * 0.7f);
				attackCooldown *= 0.7f;
				break;
			case EnemyType.Tank:
				moveSpeed *= 0.6f;
				maxHealth = (int)(maxHealth * 2f);
				attackCooldown *= 1.3f;
				break;
		}
		
		Renderer[] renderers = GetComponentsInChildren<Renderer>();
        enemyMaterials = new Material[renderers.Length];
		
        for (int i = 0; i < renderers.Length; i++)
        {
            enemyMaterials[i] = renderers[i].material;
        }
		
		// Setup NavMeshAgent with improved settings
		agent = GetComponent<NavMeshAgent>();
		if (agent == null)
			agent = gameObject.AddComponent<NavMeshAgent>();
		
		agent.speed = moveSpeed;
		agent.angularSpeed = 360f;
		agent.acceleration = 12f;        
		agent.stoppingDistance = attackRange - 0.5f;  // Stop before reaching player
		agent.autoBraking = true;
		agent.radius = 0.5f;             
		agent.height = 2f;
		agent.updateRotation = false;   
		agent.height = 1.8f;  
		agent.baseOffset = 0.5f;  
		
		currentHealth = maxHealth;
		
		if (player == null)
			player = GameObject.FindGameObjectWithTag("Player")?.transform;
		
		if (attackHitbox != null)
			attackHitbox.SetActive(false);
		
	}
    
    void Update()
    {
        if (isDead || player == null) return;
        if (!agent.isOnNavMesh) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
		
		if (isAttacking && distanceToPlayer > attackRange + 1f)  // +1f gives a buffer
		{
			CancelAttack();
		}
        
        if (distanceToPlayer <= attackRange && !isAttacking)
        {
            Attack();
        }
        else if (distanceToPlayer <= chaseRange && !isAttacking)
        {
            ChasePlayer();
        }
        else if (!isAttacking)
        {
            agent.isStopped = true;
            animator.SetBool("IsMoving", false);
        }
        
        if (!isAttacking && !isDead && distanceToPlayer <= chaseRange)
        {
            RotateTowardsPlayer();
        }
		
		if (distanceToPlayer <= attackRange)
		{
			RotateTowardsPlayer();
		}
	}
	
		void CancelAttack()
	{
		// Cancel all pending invokes
		CancelInvoke();
		
		// Reset attack state
		isAttacking = false;
		hasDamagedThisAttack = false;
		
		// Reset animator
		animator.SetBool("IsAttacking", false);
		animator.SetBool("IsMoving", true);
		
		// Resume chasing
		agent.isStopped = false;
		agent.SetDestination(player.position);
		
		Debug.Log("Attack cancelled - player moved away");
	}
    
    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
        animator.SetBool("IsMoving", true);
        animator.SetBool("IsAttacking", false);
    }
    
    void Attack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            isAttacking = true;
            lastAttackTime = Time.time;
			hasDamagedThisAttack = false;
            agent.isStopped = true;
            
            animator.SetTrigger("Attack");
            animator.SetBool("IsAttacking", true);
            animator.SetBool("IsMoving", false);
            
            Invoke(nameof(EnableHitbox), 0.3f);
            Invoke(nameof(DisableHitbox), 0.5f);
            Invoke(nameof(ResetAttack), attackDuration);
        }
    }
    
	void EnableHitbox()
	{
		if (attackHitbox != null)
		{
			attackHitbox.SetActive(true);
			Debug.Log("Attack hitbox ENABLED");
		}
	}
    
    void DisableHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.SetActive(false);
    }
    
    void ResetAttack()
    {
        isAttacking = false;
		hasDamagedThisAttack = false;
        animator.SetBool("IsAttacking", false);
    }
    
    void RotateTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        animator.SetTrigger("Hurt");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isDead = true;
        agent.isStopped = true;
        
        if (deathParticleEffect != null)
            Instantiate(deathParticleEffect, transform.position, Quaternion.identity);
        
        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        
        GetComponent<Collider>().enabled = false;
        agent.enabled = false;
		
        // add to score upon death
		ScoreManager.Instance?.AddScore(enemyScore);
		
		if (simulateDeathAnimation)
        {
            StartCoroutine(DeathAnimation());
        }
        else
        {
			animator.SetTrigger("Death");
            Destroy(gameObject, destroyDelay);
        }
		
    }
	
	 IEnumerator DeathAnimation()
    {
        isDying = true;
        float elapsed = 0;
        float duration = 1f;
        Vector3 originalScale = transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Shrink the enemy
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            
            // Fade out materials
            foreach (Material mat in enemyMaterials)
            {
                Color color = mat.color;
                color.a = Mathf.Lerp(1, 0, t);
                mat.color = color;
            }
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
    
    void OnTriggerEnter(Collider other)
    {
		//Debug.Log("Entered and not attacking!");
        if (isAttacking && other.CompareTag("Player") && !hasDamagedThisAttack)
        {
			hasDamagedThisAttack = true;
			//Debug.Log("Entered and attacking!");
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
	

	// debugging collisions
	void OnCollisionEnter(Collision collision)
	{
		Debug.Log($"ANY COLLISION: {collision.gameObject.name}");
	}

	// Also check staying triggers
	void OnTriggerStay(Collider other)
	{
		Debug.Log($"TRIGGER STAY: {other.name}");
	}
}
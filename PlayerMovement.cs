using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    
    private CharacterController controller;
    private Vector3 velocity;
    private Animator animator;
	private Vector3 moveDirection;
    private bool canMove = true;
	private float lastUpdateTime = 0f;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
        // CharacterController settings for RPG
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = new Vector3(0, 1f, 0);
    }
    
    void Update()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;
        bool isMoving = moveDirection.magnitude > 0.1f;
		lastUpdateTime = Time.time;
        
        // Movement
        if (isMoving)
        {
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
            transform.forward = moveDirection;
        }
        
        // Animation
        if (animator != null)
            animator.SetBool("IsMoving", isMoving);
        
        // Gravity
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
		
		//Debug.Log($"WASD Input - H: {Input.GetAxisRaw("Horizontal")}, V: {Input.GetAxisRaw("Vertical")}");
    }
	
    public void ForceStopMovement()
    {
        // Clear input direction
        moveDirection = Vector3.zero;
        
        // Reset velocity
        velocity = Vector3.zero;
        
        // Stop any active movement
        if (controller != null)
        {
            controller.Move(Vector3.zero);
        }
        
        // Reset animation
        if (animator != null)
            animator.SetBool("IsMoving", false);
        
        //Debug.Log("Movement force stopped after teleport");
    }
    
    // Optional: Temporarily disable movement
    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
        
        if (!canMove)
        {
            // Stop all movement immediately
            moveDirection = Vector3.zero;
            if (controller != null)
                controller.Move(Vector3.zero);
        }
    }
}
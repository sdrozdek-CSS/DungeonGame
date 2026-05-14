using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [Header("Collision Settings")]
    public LayerMask wallLayer = 1;  // Layer for walls
    public float pushBackForce = 5f;  // How hard to push back when hitting walls
    
    private Rigidbody rb;
    private Vector3 lastValidPosition;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastValidPosition = transform.position;
    }
    
    void OnCollisionEnter(Collision collision)
    {
        // Check if we hit a wall
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.layer == wallLayer)
        {
            //Debug.Log("Hit a wall!");
            
            // Option 1: Prevent movement by pushing back
            Vector3 pushDirection = (transform.position - collision.contacts[0].point).normalized;
            if (rb != null)
                rb.AddForce(pushDirection * pushBackForce, ForceMode.Impulse);
        }
    }
    
    void OnCollisionStay(Collision collision)
    {
        // While touching a wall, prevent moving into it
        if (collision.gameObject.CompareTag("Wall"))
        {
            // Snap back to last valid position
            transform.position = lastValidPosition;
        }
    }
    
    void OnCollisionExit(Collision collision)
    {
        // Save position when not colliding
        if (collision.gameObject.CompareTag("Wall"))
        {
            lastValidPosition = transform.position;
        }
    }
}
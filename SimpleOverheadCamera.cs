using UnityEngine;

public class SimpleOverheadCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;  // player character
    
    [Header("Camera Position")]
    public Vector3 offset = new Vector3(0f, 12f, -8f);  // Fixed offset from character
    public float followSpeed = 5f;  // How smoothly camera follows
    
    [Header("Zoom")]
    public float minZoom = 5f;
    public float maxZoom = 15f;
    public float zoomSpeed = 2f;
    private float currentZoom;
    
    void Start()
    {
        if (target == null)
            target = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        currentZoom = (maxZoom + minZoom) / 2;
        
        transform.rotation = Quaternion.Euler(45f, 0f, 0f);  // 45-degree down angle
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        // Handle zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }
        
        // Calculate desired position
        Vector3 desiredPosition = target.position + offset.normalized * currentZoom;
        
        // Smoothly move camera to position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        
        // The camera always looks down at a fixed angle
        transform.LookAt(target.position + Vector3.up * 1f);
        
        // keep world-aligned
        Vector3 euler = transform.eulerAngles;
        euler.y = 0f;  // Lock Y-axis rotation
        transform.eulerAngles = euler;
    }
}
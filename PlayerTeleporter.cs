using UnityEngine;
using System.Collections;

public class PlayerTeleporter : MonoBehaviour
{
    public Transform teleportDestination;
    public bool teleportOnTouch = true;
    public KeyCode activationKey = KeyCode.E;
    public GameObject teleportEffect;
    public AudioClip teleportSound;
    
    private bool playerInRange = false;
    private bool isTeleporting = false;  // Prevent multiple teleports
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }
    
    void Update()
    {
        if (!isTeleporting && playerInRange && (teleportOnTouch || Input.GetKeyDown(activationKey)))
        {
            StartCoroutine(TeleportPlayer());
        }
    }
    
    IEnumerator TeleportPlayer()
    {
        isTeleporting = true;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) yield break;
		
		ScreenFade fade = FindObjectOfType<ScreenFade>();
		
		if (fade != null)
			yield return StartCoroutine(fade.FadeOut());
        
        // Get components
        CharacterController controller = player.GetComponent<CharacterController>();
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        
        // Play effects
        if (teleportEffect != null)
            Instantiate(teleportEffect, player.transform.position, Quaternion.identity);
        
        if (teleportSound != null)
            AudioSource.PlayClipAtPoint(teleportSound, player.transform.position);
        
        // Store original state
        bool wasMovementEnabled = movement != null && movement.enabled;
        
        // Teleport without disabling movement (better method)
        if (controller != null)
        {
            controller.enabled = false;
            player.transform.position = teleportDestination.position;
            player.transform.rotation = teleportDestination.rotation;
            controller.enabled = true;
        }
        else
        {
            player.transform.position = teleportDestination.position;
        }
        
        // Wait one frame for physics to settle
        yield return null;
        
        // Ensure movement is still enabled
        if (movement != null && !movement.enabled)
        {
            movement.enabled = true;
            Debug.Log("Movement was disabled - re-enabled!");
        }
        
        isTeleporting = false;
        
        Debug.Log($"Teleported to {teleportDestination.position}");
        
        // arrival effect
        if (teleportEffect != null)
            Instantiate(teleportEffect, teleportDestination.position, Quaternion.identity);
		
	   if (fade != null)
			yield return StartCoroutine(fade.FadeIn());
		
		Destroy(gameObject, 0.5f);
    }
}
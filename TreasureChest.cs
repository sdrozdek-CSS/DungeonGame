using System;
using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    public int treasureScore = 50;
    public Animator animator;
    private bool isOpen = false;
    private bool playerNearby = false;
    
    [Header("Effects")]
    public AudioClip openSound;    // Sound when picked up
    private AudioSource audioSource;

    void Start()
    {
        // Add AudioSource if needed
        if (openSound != null && GetComponent<AudioSource>() == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        else
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (playerNearby && !isOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenChest();
        }
    }
    
    void OpenChest()
    {
        isOpen = true;
        animator.SetTrigger("Open");
        PlayOpenEffects();
        ScoreManager.Instance?.AddScore(treasureScore);
    }
    
    void PlayOpenEffects()
    {
        // Play sound
        if (openSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(openSound);
            else
                AudioSource.PlayClipAtPoint(openSound, transform.position);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}

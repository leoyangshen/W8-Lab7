/* using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
} */

using UnityEngine;
using UnityEngine.UI; // Required for the UI Slider

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public int playerNumber; // Set this to 1 or 2 in the Inspector
    public float moveSpeed = 5f;
    public float rotationSpeed = 180f;

    [Header("Health Settings")]
    public int maxHealth = 5;
    private int currentHealth;
    public Slider healthSlider; // Drag the player's health slider here

    [Header("Combat Settings")]
    public GameObject projectilePrefab; // Drag your sphere projectile prefab here
    public Transform firePoint; // An empty GameObject in front of the player where projectiles spawn

    private CharacterController characterController;
    private GameManager gameManager; // To call the restart menu

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        gameManager = FindObjectOfType<GameManager>(); // Finds the GameManager in the scene

        // Initialize health and UI
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        // Don't allow movement or firing if the player is defeated
        if (currentHealth <= 0)
        {
            return;
        }

        // --- Player-specific input handling ---
        if (playerNumber == 1)
        {
            HandleMovement("Vertical_P1", "Horizontal_P1");
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                Fire();
            }
        }
        else if (playerNumber == 2)
        {
            HandleMovement("Vertical_P2", "Horizontal_P2");
            if (Input.GetKeyDown(KeyCode.RightControl))
            {
                Fire();
            }
        }
    }

    void HandleMovement(string verticalAxis, string horizontalAxis)
    {
        // Rotation
        float horizontalInput = Input.GetAxis(horizontalAxis);
        transform.Rotate(0, horizontalInput * rotationSpeed * Time.deltaTime, 0);

        // Forward/Backward Movement
        float verticalInput = Input.GetAxis(verticalAxis);
        Vector3 moveDirection = transform.forward * verticalInput;
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    void Fire()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            // Create a new projectile at the firePoint's position and rotation
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (healthSlider != null)
        {
            //[cite_start]// Update the health slider to reflect the new health value [cite: 36]
            healthSlider.value = currentHealth;
        }

        //[cite_start]// Check if the player has run out of health [cite: 37]
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        //[cite_start]// Show the restart menu [cite: 37]
        if (gameManager != null)
        {
            gameManager.ShowRestartMenu();
        }

        //[cite_start]// Destroy the player object [cite: 35]
        Destroy(gameObject);
    }
}

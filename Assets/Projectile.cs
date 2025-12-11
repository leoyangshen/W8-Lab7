/* using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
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

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 20f; // The speed at which the projectile travels
    public float lifeTime = 3f; // How long the projectile exists before being destroyed
    public int damage = 1;      // The amount of damage the projectile deals

    void Start()
    {
        // Destroy the projectile after its lifetime expires to clean up the scene
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Move the projectile forward
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    // This function is called when the projectile collides with another object
    private void OnCollisionEnter(Collision collision)
    {
        // Try to get the PlayerController component from the object we hit
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        // Check if the object we hit actually has a PlayerController component
        if (player != null)
        {
            // If it does, call the TakeDamage function on that player's script
            player.TakeDamage(damage);
        }

        // Destroy the projectile regardless of what it hit
        Destroy(gameObject);
    }
}

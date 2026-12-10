using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX; // Reference to the particle system

    private void OnParticleCollision(GameObject other) // This method is called when a particle collides with the enemy ship
    {
        Instantiate(destroyedVFX, transform.position, Quaternion.identity); // Instantiate the particle system at the enemy ship's position
        Destroy(this.gameObject);
    }  
}

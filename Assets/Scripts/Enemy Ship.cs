using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX; // Reference to the particle system
    [SerializeField] int hitPoints = 3;

    private void OnParticleCollision(GameObject other) // This method is called when a particle collides with the enemy ship
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX; // Reference to the particle system
    [SerializeField] int hitPoints = 3;
    [SerializeField] int scoreValue = 10;

    Scoreboard scoreboard; // Reference to the Scoreboard script

    private void Start()
    {
        scoreboard = FindFirstObjectByType<Scoreboard>();
    }

    private void OnParticleCollision(GameObject other) // This method is called when a particle collides with the enemy ship
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            scoreboard.IncreaseScore(scoreValue); // Update the score when the enemy ship is destroyed
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
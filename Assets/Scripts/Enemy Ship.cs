using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    private void OnParticleCollision(GameObject other) // This method is called when a particle collides with the enemy ship
    {
        Destroy(this.gameObject);
    }  
}

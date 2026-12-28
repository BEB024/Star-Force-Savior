using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;

    GameSceneManager gameSceneManager;

    private void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        gameSceneManager.ReloadLevel(); // Call the ReloadLevel method from the GameSceneManager script
        Instantiate(destroyedVFX, transform.position, Quaternion.identity); // Instantiate the particle system at the enemy ship's position
        Destroy(this.gameObject);
    }
}

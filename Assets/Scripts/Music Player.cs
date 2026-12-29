using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    void Start()
    {
        int numOfMusicPlayers = FindObjectsByType<MusicPlayer>(FindObjectsSortMode.None).Length;

        if (numOfMusicPlayers > 1) // If there is more than one MusicPlayer in the scene, destroy this one
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}

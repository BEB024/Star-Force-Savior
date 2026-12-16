using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    int score = 0;

    public void IncreaseScore(int amount) // Update the score by a specified amount, and is public so that other scripts can call it
    {
        score += amount;
        Debug.Log(score);
    }
}

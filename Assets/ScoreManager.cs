using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int score;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Method to get the current score
    public int GetScore()
    {
        return score;
    }

    // Method to add score for a correct answer
    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
    }

    // Method to reset the score, if needed
    public void ResetScore()
    {
        score = 0;
    }
}

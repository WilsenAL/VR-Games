using UnityEngine;
using UnityEngine.UI;

public class CorrectAnswerButton : MonoBehaviour
{
    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
        Button button = GetComponent<Button>();
        button.onClick.AddListener(AddScore);
    }

    void AddScore()
    {
        scoreManager.AddScore(10);  // Add 10 points for a correct answer
    }
}

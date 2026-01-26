using TMPro;
using UnityEngine;

public class ScoreOverTime : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public int scorePerSecond = 1;

    private int score = 0;
    private float timer = 0f;

    void Start()
    {
        UpdateScoreText();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            score += scorePerSecond;
            timer = 0f;
            UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}

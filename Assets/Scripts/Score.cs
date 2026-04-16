using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private float score = 0f;

    void Update()
    {
        if (Time.timeScale > 0f)
        {
            score += Time.deltaTime * 10f;
            scoreText.text = "Score: " + Mathf.FloorToInt(score);
        }
    }
}
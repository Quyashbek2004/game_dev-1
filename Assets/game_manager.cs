using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Ball ball;
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;

    int leftScore = 0;
    int rightScore = 0;

    public void LeftScores()
    {
        leftScore++;
        leftScoreText.text = leftScore.ToString();
        ball.ResetBall();
    }

    public void RightScores()
    {
        rightScore++;
        rightScoreText.text = rightScore.ToString();
        ball.ResetBall();
    }
}

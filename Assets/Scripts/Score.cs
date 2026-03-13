using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI")]
    public Text scoreText;
    public Text resultText;

    [Header("Score Settings")]
    public int score = 0;
    public int winScore = 10;
    public int loseScore = -5;
}

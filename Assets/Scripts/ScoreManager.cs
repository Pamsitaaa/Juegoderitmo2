using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI Texts (Legacy UI Text)")]
    public Text scoreText;
    public Text comboText;
    public Text missesText;
    public Text ratingText;

    public string scorePrefix = "Score: ";
    public string missesPrefix = "Misses: ";

    [Header("Hit Windows & Points")]
    public float crushingDistance = 0.2f;
    public float chunkyDistance = 0.4f;

    public int crushingPoints = 1000;
    public int chunkyPoints = 700;
    public int almostPoints = 300;

    public Color missColor = new Color(1f, 0.08f, 0.28f);

    private int score = 0;
    private int combo = 0;
    private int missesCount = 0;
    private string currentRating = "";
    private Color currentRatingColor = Color.white;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        UpdateAllUI();
    }

    public void EvaluateHit(float distanceToTarget)
    {
        if (distanceToTarget < crushingDistance)
        {
            // Rosa Neón brillante y saturado
            RegisterHit(crushingPoints, "CRUSHING IT!", new Color(1f, 0.07f, 0.57f));
        }
        else if (distanceToTarget < chunkyDistance)
        {
            // Azul Cian Neón
            RegisterHit(chunkyPoints, "CHUNKY!", new Color(0f, 1f, 1f));
        }
        else
        {
            // Amarillo Neón eléctrico
            RegisterHit(almostPoints, "ALMOST...", new Color(0.9f, 1f, 0f));
        }
    }

    public void RegisterHit(int points, string ratingLabel, Color ratingColor)
    {
        combo++;
        score += points;
        currentRating = ratingLabel;
        currentRatingColor = ratingColor;
        UpdateAllUI();
    }

    public void RegisterMiss()
    {
        missesCount++;
        combo = 0;
        currentRating = "MISSFIRE!";
        currentRatingColor = missColor;
        UpdateAllUI();
    }

    public void RegisterGhostMiss()
    {
        missesCount++;
        combo = 0;
        currentRating = "MISSFIRE!";
        currentRatingColor = missColor;
        UpdateAllUI();
    }

    public void UpdateAllUI()
    {
        if (scoreText != null)
        {
            scoreText.text = scorePrefix + score;
        }

        if (comboText != null)
        {
            comboText.text = combo > 0 ? $"x{combo}" : "";
        }

        if (missesText != null)
        {
            missesText.text = missesPrefix + missesCount;
        }

        if (ratingText != null)
        {
            ratingText.text = currentRating;
            ratingText.color = currentRatingColor;
        }
    }
}
using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TMP_Text scoreText;
    public TMP_Text gameOverText;
    public static int score;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        score = 0;
        gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        Debug.Log("GameOver called!");
        gameOverText.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
}
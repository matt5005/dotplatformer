using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSession : MonoBehaviour
{
    [Range(0.01f, 3f)]
    [SerializeField]
    public float GameSpeed = 1f;
    
    [Header("HUB")]
    [SerializeField]
    private Text TextScore = null;

    [SerializeField]
    private Text TextLives = null;

    [Header("Player")]
    [Range(1, 6)]
    [SerializeField]
    private int PlayerLifes = 3;

    private int _playerScore = 0;

    private void Awake()
    {
        var gameSessionsCount = FindObjectsOfType<GameSession>().Length;
        if (gameSessionsCount > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        TextLives.text = PlayerLifes.ToString();
        TextScore.text = _playerScore.ToString();
    }

    public void GainScore(int score)
    {
        Debug.Log($"Score: {_playerScore}");
        _playerScore += score;
        Debug.Log($"New score: {_playerScore}");
        TextScore.text = _playerScore.ToString();
    }

    private void Update()
    {
        Time.timeScale = GameSpeed;
    }
}

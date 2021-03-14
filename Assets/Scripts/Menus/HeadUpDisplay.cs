using Common;
using TMPro;
using UnityEngine;

public class HeadUpDisplay : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI TextLives;

    [SerializeField]
    private TextMeshProUGUI TextScore;

    private void Start()
    {
        var session = FindObjectOfType<GameSession>();
        TextLives.text = session.GetLifes().ToString();
        TextScore.text = session.GetScore().ToString();
    }
}
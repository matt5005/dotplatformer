using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField]
    private AudioClip SoundEffect = null;

    [SerializeField]
    private int Amount = 100;

    private void OnTriggerEnter2D(Collider2D other)
    {
        AudioSource.PlayClipAtPoint(SoundEffect, Camera.main.transform.position);

        var gameSession = FindObjectOfType<GameSession>();
        gameSession.GainScore(Amount);

        Destroy(gameObject);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField]
    private AudioClip SoundEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        AudioSource.PlayClipAtPoint(SoundEffect, Camera.main.transform.position);
        Destroy(gameObject);
    }
}

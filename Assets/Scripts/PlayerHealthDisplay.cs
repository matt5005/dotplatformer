using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthDisplay : MonoBehaviour
{
    private Text _healthText;
    private Player _player;

    void Start()
    {
        _healthText = GetComponent<Text>();
        _player = FindObjectOfType<Player>();
    }

    void Update()
    {
        if (_player != null)
        {
            var health = _player.GetHealthPoints();
            var displayHealth = health < 0 ? 0 : health;
            _healthText.text = displayHealth.ToString();
        }
    }
}

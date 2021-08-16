using Assets.Scripts.Audio;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Scripts.Pickups
{
    public class CoinPickup : Pickup
    {
        private CircleCollider2D _collider = null;

        [FormerlySerializedAs("Amount")]
        [SerializeField]
        private int amount = 100;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var isTouchingPlayer = _collider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Player));
            if (!isTouchingPlayer)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.PickupCoin);

            var gameSession = FindObjectOfType<GameSession>();
            gameSession.GainScore(amount);
            base.Pick();
        }

        private void Start()
        {
            _collider = GetComponent<CircleCollider2D>();
        }
    }
}
using Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace Pickups
{
    public class HeartPickup : Pickup
    {
        [FormerlySerializedAs("LifeGranted")]
        [SerializeField]
        private int lifeGranted = 1;

        private CircleCollider2D _collider = null;

        private void Start()
        {
            _collider = GetComponent<CircleCollider2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var isTouchingPlayer = _collider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Player));
            if (!isTouchingPlayer)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.PickupHeart);

            var gameSession = FindObjectOfType<GameSession>();
            gameSession.GainLife(lifeGranted);
            base.Pick();
        }
    }
}
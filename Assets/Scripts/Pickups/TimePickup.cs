using Audio;
using Entities.Player;
using UnityEngine;

namespace Pickups
{
    /// <summary>
    /// A visible recovery pickup used by early difficulty profiles. It is added
    /// to an existing coin instance by LevelGenerator so no new scene wiring is
    /// required for generated levels.
    /// </summary>
    public class TimePickup : Pickup
    {
        private CircleCollider2D _collider;
        private int _seconds = 5;

        public void Configure(int seconds)
        {
            _seconds = Mathf.Max(1, seconds);
        }

        private void Awake()
        {
            _collider = GetComponent<CircleCollider2D>();
            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.25f, 0.95f, 1f, 1f);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collider == null || !_collider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Player)))
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.PickupCoin);
            var gameSession = FindAnyObjectByType<GameSession>();
            gameSession?.AddTime(_seconds);
            base.Pick();
        }
    }
}

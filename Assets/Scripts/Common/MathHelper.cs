using UnityEngine;

namespace Assets.Scripts.Common
{
    public static class MathHelper
    {
        public static Vector2 Rotate(Vector2 vector, float rotation)
        {
            return new Vector2(
                vector.x * Mathf.Cos(rotation) - vector.y * Mathf.Sin(rotation),
                vector.x * Mathf.Sin(rotation) + vector.y * Mathf.Cos(rotation)
            );
        }
    }
}
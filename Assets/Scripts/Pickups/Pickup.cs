using UnityEngine;

namespace Assets.Scripts.Pickups
{
    public class Pickup : MonoBehaviour
    {
        protected virtual void Pick()
        {
            Destroy(gameObject);
        }
    }
}
using UnityEngine;

namespace Pickups
{
    public class Pickup : MonoBehaviour
    {
        protected virtual void Pick()
        {
            Destroy(gameObject);
        }
    }
}

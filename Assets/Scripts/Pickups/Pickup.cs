using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    protected virtual void Pick()
    {
        Destroy(gameObject);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalScroller : MonoBehaviour
{
    [Tooltip("Rate in units per second")]
    [SerializeField]
    private float ScrollRate = 1f;

    private void Update()
    {
        var increaseValue = ScrollRate * Time.deltaTime;
        transform.Translate(new Vector2(0f, increaseValue));
    }
}

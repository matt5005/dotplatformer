using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Range(0.01f, 2f)]
    [SerializeField]
    private float ScrollSpeed = 0.5f;

    private Material _material;
    private Vector2 _offset;

    private void Start()
    {
        _material = GetComponent<Renderer>().material;
        _offset = new Vector2(0f, ScrollSpeed);
    }

    private void Update()
    {
        _material.mainTextureOffset += _offset * Time.deltaTime;
    }
}
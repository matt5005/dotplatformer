using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private const string AxisHorizontal = "Horizontal";
    private const string AxisVertical = "Vertical";

    [Range(1f, 20f)]
    [SerializeField]
    float Speed = 10f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        var deltaX = Input.GetAxis(AxisHorizontal) * Time.deltaTime * Speed;
        var nextXPosition = transform.position.x + deltaX;

        var deltaY = Input.GetAxis(AxisVertical) * Time.deltaTime * Speed;
        var nextYPosition = transform.position.y + deltaY;

        transform.position = new Vector2(nextXPosition, nextYPosition);
    }
}

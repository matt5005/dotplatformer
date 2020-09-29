using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : MonoBehaviour
{
    [SerializeField]
    private float Speed = 1f;

    Rigidbody2D _rigidbody;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var isMovingRight = IsMovingRight();
        _rigidbody.velocity = new Vector2(isMovingRight ? Speed : -Speed, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        transform.localScale = new Vector2(-(Mathf.Sign(_rigidbody.velocity.x)), 1f);
    }

    private bool IsMovingRight()
    {
        return transform.localScale.x > 0;
    }
}

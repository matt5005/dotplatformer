using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : MonoBehaviour
{
    [SerializeField]
    private float Speed = 1f;

    private Rigidbody2D _rigidbody;
    private CircleCollider2D _groundScannerCollider;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundScannerCollider = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        var isMovingRight = IsMovingRight();
        _rigidbody.velocity = new Vector2(isMovingRight ? Speed : -Speed, 0f);

        AdjustDirection();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Flip();
    }

    private bool IsMovingRight()
    {
        return transform.localScale.x > 0;
    }

    private void Flip()
    {
        transform.localScale = new Vector2(-(Mathf.Sign(_rigidbody.velocity.x)), 1f);
    }

    private void AdjustDirection()
    {
        var isGroundInFront = _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        if (!isGroundInFront)
        {
            Flip();
        }
    }
}

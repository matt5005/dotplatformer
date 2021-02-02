using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFlying : Enemy
{
    [SerializeField]
    private GameObject FumesParticleSystem = null;

    [SerializeField]
    private float DistanceToFlyHorizontally = 1f;

    [SerializeField]
    private float DistanceToFlyVertically = 0.5f;

    [SerializeField]
    private int TiltAngleOnMove = 5;

    [SerializeField]
    private bool MoveHorizontally = false;

    [SerializeField]
    private bool MoveVertically = false;

    private int _horizontalMovementSign = 1;
    private int _verticalMovementSign = 1;
    private Vector3 _initialPosition;

    private void Start()
    {
        base.Initialize();
        _initialPosition = transform.position;
    }

    private void Update()
    {
        if (Mathf.Abs((_initialPosition - transform.position).x) > DistanceToFlyHorizontally)
        {
            var distance = Mathf.Abs((_initialPosition - transform.position).x) - DistanceToFlyHorizontally;
            transform.position -= new Vector3(_horizontalMovementSign * distance, 0f, 0f);
            _horizontalMovementSign = -_horizontalMovementSign;
        }

        if (Mathf.Abs((_initialPosition - transform.position).y) > DistanceToFlyVertically)
        {
            var distance = Mathf.Abs((_initialPosition - transform.position).y) - DistanceToFlyVertically;
            transform.position -= new Vector3(0f, _verticalMovementSign * distance, 0f);
            _verticalMovementSign = -_verticalMovementSign;
        }

        Move(MoveHorizontally ? _horizontalMovementSign : 0, MoveVertically ? _verticalMovementSign : 0);

        CleanupAfterDeath();
    }

    private void Move(int horizontalMovementSign, int verticalMovementSign)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, horizontalMovementSign * -TiltAngleOnMove);
        var horizontalMovement = horizontalMovementSign * Speed;
        var verticalMovement = verticalMovementSign * JumpPower;

        Rigidbody.velocity = new Vector2(horizontalMovement, verticalMovement);
    }

    private void CleanupAfterDeath()
    {
        if (IsAlixe)
        {
            return;
        }

        Destroy(FumesParticleSystem);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFlying : Enemy
{
    [SerializeField]
    private GameObject FumesParticleSystem = null;

    [SerializeField]
    private float TimeToFlyHorizontally = 1f;

    [SerializeField]
    private float TimeToFlyVertically = 0.5f;

    [SerializeField]
    private int TiltAngleOnMove = 5;

    [SerializeField]
    private bool MoveHorizontally = false;

    [SerializeField]
    private bool MoveVertically = false;

    private float _timeSpentFlyingHorizontally = 0f;
    private float _timeSpentFlyingVertically = 0f;
    private int _horizontalMovementSign = -1;
    private int _verticalMovementSign = -1;

    private void Start()
    {
        base.Initialize();
    }

    private void Update()
    {
        _timeSpentFlyingHorizontally += Time.deltaTime;
        _timeSpentFlyingVertically += Time.deltaTime;
        
        if (_timeSpentFlyingHorizontally > TimeToFlyHorizontally)
        {
            _horizontalMovementSign = -_horizontalMovementSign;
            _timeSpentFlyingHorizontally = 0f;
        }
        
        if (_timeSpentFlyingVertically > TimeToFlyVertically)
        {
            _verticalMovementSign = -_verticalMovementSign;
            _timeSpentFlyingVertically = 0f;
        }

        Move(MoveHorizontally ? _horizontalMovementSign : 0, MoveVertically ? _verticalMovementSign : 0);
    }

    private void Move(int horizontalMovementSign, int verticalMovementSign)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, horizontalMovementSign * -TiltAngleOnMove);
        var horizontalMovement = horizontalMovementSign * Speed;
        var verticalMovement = verticalMovementSign * JumpPower;

        Rigidbody.velocity = new Vector2(horizontalMovement, verticalMovement);
    }
}

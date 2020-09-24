using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float RunSpeed = 5f;

    [SerializeField]
    private float JumpPower = 6f;

    private Rigidbody2D _playerRigidbody;
    private Vector2 _movementVelocity = Vector2.zero;

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementVelocity = new Vector2(velocity.x, _movementVelocity.y);
    }

    public void OnFire()
    {
        _movementVelocity = new Vector2(_movementVelocity.x, JumpPower);
    }

    private void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Run(_movementVelocity);
        Jump(_movementVelocity);
    }

    private void Run(Vector2 movementVelocity)
    {
        var speed = movementVelocity.x * RunSpeed;
        var totalVelocity = new Vector2(speed, _playerRigidbody.velocity.y);

        _playerRigidbody.velocity = totalVelocity;
    }

    private void Jump(Vector2 movementVelocity)
    {
        _playerRigidbody.velocity += new Vector2(0, movementVelocity.y);
        _movementVelocity = new Vector2(_movementVelocity.x, 0f);
    }
}
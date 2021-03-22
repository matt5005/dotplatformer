using Entities.Player;
using UnityEngine;

public class TouchControls : MonoBehaviour
{
    private const float MovementSpeed = 1f;

    private int _movementDirectionCoefficient = 0;

    public void Attack()
    {
        var player = FindObjectOfType<Player>();
        if (player == null)
        {
            return;
        }

        player.Attack();
    }

    public void Jump()
    {
        var player = FindObjectOfType<Player>();
        if (player == null)
        {
            return;
        }

        player.Jump();
    }

    public void Move(bool isMovingRight)
    {
        Debug.Log($"Start moving character to the {(isMovingRight ? "right" : "left")}");
        _movementDirectionCoefficient = isMovingRight ? 1 : -1;
    }

    public void StopMovement()
    {
        Debug.Log("Stopped character movement");
        _movementDirectionCoefficient = 0;
    }

    public void Pause()
    {
        var assistant = FindObjectOfType<PauseAssistant>();
        if (assistant == null)
        {
            return;
        }

        assistant.PauseGame();
    }

    private void Update()
    {
        if (_movementDirectionCoefficient == 0)
        {
            return;
        }

        var player = FindObjectOfType<Player>();
        if (player == null)
        {
            return;
        }

        player.Move(new Vector2(_movementDirectionCoefficient * MovementSpeed, 0f));
    }
}
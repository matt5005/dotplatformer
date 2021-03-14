using Entities.Player;
using UnityEngine;

public class TouchControls : MonoBehaviour
{
    private const float MovementSpeed = 1f;

    private bool _isMovingLeft;
    private bool _isMovingRight;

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

    public void MoveLeftDown()
    {
        _isMovingLeft = true;
    }

    public void MoveLeftUp()
    {
        _isMovingLeft = false;
    }

    public void MoveRightDown()
    {
        _isMovingRight = true;
    }

    public void MoveRightUp()
    {
        _isMovingRight = false;
    }

    public void Pause()
    {
        var assistant = FindObjectOfType<PauseAssistant>();
        if (assistant != null)
        {
            assistant.PauseGame();
        }
    }

    private void Start()
    {
        _isMovingLeft = _isMovingRight = false;
    }

    private void Update()
    {
        var player = FindObjectOfType<Player>();
        if (player == null)
        {
            return;
        }

        if (_isMovingLeft)
        {
            player.Move(new Vector2(-MovementSpeed, 0f));
        }

        if (_isMovingRight)
        {
            player.Move(new Vector2(MovementSpeed, 0f));
        }
    }
}
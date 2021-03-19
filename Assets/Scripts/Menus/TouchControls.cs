using Entities.Player;
using UnityEngine;

public class TouchControls : MonoBehaviour
{
    private Joystick _joystick;
    private PauseAssistant _pauseAssistant;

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

    public void Pause()
    {
        if (_pauseAssistant == null)
        {
            return;
        }

        _pauseAssistant.PauseGame();
    }

    private void Start()
    {
        _joystick = FindObjectOfType<Joystick>();
        _pauseAssistant = FindObjectOfType<PauseAssistant>();
    }

    private void Update()
    {
        var player = FindObjectOfType<Player>();
        if (player == null || _joystick == null)
        {
            return;
        }

        if (_joystick.Horizontal != 0f)
        {
            var speed = Mathf.Clamp(_joystick.Horizontal * Time.deltaTime, -1f, 1f);
            player.Move(new Vector2(speed, 0f));
        }
    }
}
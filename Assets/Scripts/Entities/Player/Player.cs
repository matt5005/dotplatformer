using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Player : MonoBehaviour
{
    public void OnMove(InputValue value)
    {
        var movement = value.Get<Vector2>();
    }

    private void Start()
    {

    }

    private void Update()
    {

    }
}
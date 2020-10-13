using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AnimationManager
{
    public static void AnimatePlayerCharacter(Animator animator, Rigidbody2D rigidbody, Collider2D bodyCollider, Collider2D feetCollider = null)
    {
        var SpeedThreshold = 0.025f;
        var velocity = rigidbody.velocity;

        if (feetCollider == null)
        {
            feetCollider = bodyCollider;
        }

        var isTouchingClimbing = bodyCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
        var isTouchingGround = feetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));

        var movementState = MovementState.Idle;

        if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            movementState = isTouchingClimbing && !isTouchingGround ? MovementState.Climbing : MovementState.Idle;
        }
        else if (velocity.y < 0 && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            movementState = isTouchingClimbing ?
                                MovementState.Climbing :
                                isTouchingGround ?
                                    MovementState.Running :
                                    MovementState.Falling;
        }
        else if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.y) < Mathf.Abs(velocity.x))
        {
            movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Running;
        }
        else
        {
            movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Jumping;
        }

        animator.SetBool(PlayerStateNames.Running, movementState == MovementState.Running);
        animator.SetBool(PlayerStateNames.Jumping, movementState == MovementState.Jumping);
        animator.SetBool(PlayerStateNames.Falling, movementState == MovementState.Falling);
        animator.SetBool(PlayerStateNames.Climbing, movementState == MovementState.Climbing);
    }
}

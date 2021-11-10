using System;
using System.Collections;
using System.Collections.Generic;
using Entities.Player;
using UnityEngine;

public class Spring : MonoBehaviour
{
    [SerializeField] private CapsuleCollider2D jumpCollider2D;
    [SerializeField] private Animator animator;

    [Range(5f, 25f)]
    [SerializeField] private float springPower = 15f;

    [Range(1f, 5f)]
    [SerializeField] private float springReloadTime = 2f;
    
    private static readonly int ReleaseState = Animator.StringToHash("Release");
    private static readonly int ReloadState = Animator.StringToHash("Reload");

    private void Update()
    {
        var isTouchingPlayer = jumpCollider2D.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Player));
        if (isTouchingPlayer)
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                animator.SetTrigger(ReleaseState);
                StartCoroutine(ReloadSpringAfterTime(TimeSpan.FromSeconds(springReloadTime)));
            }

            var player = FindObjectOfType<Player>();
            if (player != null)
            {
                var playerBody = player.GetComponent<Rigidbody2D>();
                if (playerBody != null)
                {
                    playerBody.velocity = new Vector2(playerBody.velocity.x, springPower);
                }
            }
        }
    }
    
    private IEnumerator ReloadSpringAfterTime(TimeSpan reloadTime)
    {
        yield return new WaitForSeconds((float)reloadTime.TotalSeconds);
        animator.SetTrigger(ReloadState);
    }
}

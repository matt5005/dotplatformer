using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyWalker : Entity
{
    [Header("Enemy Walker parameters")]
    [Range(0.2f, 5f)]
    [SerializeField]
    private float SeeingPlayerRange = 1.25f;

    private Collider2D _groundScannerCollider;
    private Collider2D _wallScannerCollider;

    #region Engine

    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        _groundScannerCollider = GetComponent<BoxCollider2D>();
        _wallScannerCollider = GetComponent<CircleCollider2D>();
    }

    private void Update()
    {
        if (!IsAlixe)
        {
            return;
        }

        Move();
        AdjustDirection();
        UpdateEffects();

        if (IsAnyPlayersInRange())
        {
            if (IsDisplayingEmoji)
            {
                return;
            }
            IsDisplayingEmoji = true;

            EmojiManager.Display(EmojiType.AngerRed, transform, () => { IsDisplayingEmoji = false; });
            this.ApplyEffect(new SpeedUpEffect(0.5f));
        }
    }

    #endregion

    #region Entity overrides

    protected override void Flip()
    {
        transform.localScale = new Vector2(-(Mathf.Sign(transform.localScale.x)), 1f);
        Rigidbody.velocity = new Vector2(0f, Rigidbody.velocity.y);
    }

    protected override void Move()
    {
        var directionSign = Mathf.Sign(transform.localScale.x);
        var speed = directionSign * RunSpeedTotal;

        Rigidbody.velocity = new Vector2(speed, Rigidbody.velocity.y);
    }

    #endregion

    private bool IsMovingRight()
    {
        return transform.localScale.x > 0;
    }

    private void AdjustDirection()
    {
        var isWallOrEnemyInFront =
            _wallScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground, LayerNames.Enemy, LayerNames.Player));
        var isGroundInFront =
            _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));

        if (!isGroundInFront || isWallOrEnemyInFront)
        {
            Flip();
        }
    }

    private bool IsAnyPlayersInRange()
    {
        return FindObjectsOfType<Player>()
            .Where(x => Vector2.Distance(gameObject.transform.position, x.transform.position) <= SeeingPlayerRange)
            .Any();
    }

    #region Damage handling

    protected override void Die()
    {
        IsAlixe = false;
        Animator.SetTrigger("Dying");
        this.gameObject.layer = 0;

        Rigidbody.velocity = new Vector2(0f, DeathKickUp);

        var randomDeathRotation = Random.Range(-90f, 90f);
        Rigidbody.SetRotation(randomDeathRotation);

        Destroy(gameObject, 3f);
    }

    public override void GetDamage(float damage)
    {
        base.GetDamage(damage);
        if (IsAlixe)
        {
            Rigidbody.velocity = new Vector2(0f, 3f);
        }
    }

    #endregion
}

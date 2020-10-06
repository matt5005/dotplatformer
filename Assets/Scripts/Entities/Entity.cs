using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    #region Serialized

    [Header("Movement attributes")]
    [SerializeField]
    protected float RunSpeed = 3.2f;

    [SerializeField]
    protected float ClimbSpeed = 0.2f;

    [SerializeField]
    protected float JumpPower = 12f;

    [Header("Physics interactions")]
    [Range(0.01f, 1f)]
    [SerializeField]
    protected float GravityOnLadderScale = 0.1f;

    #endregion

    protected Animator Animator;
    protected Rigidbody2D Rigidbody;

    protected bool IsAlixe = true;

    protected abstract void Flip();

    protected abstract void Move();
}
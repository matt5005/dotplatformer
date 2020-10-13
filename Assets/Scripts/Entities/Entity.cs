using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    #region Serialized

    [Header("Movement attributes")]
    [SerializeField]
    protected float RunSpeed = 3.2f;

    [SerializeField]
    protected float JumpPower = 12f;

    [SerializeField]
    protected float ClimbSpeedVertical = 1f;

    [SerializeField]
    protected float ClimbSpeedHorizontal = 1f;

    [Header("Physics interactions")]
    [Range(0f, 1f)]
    [SerializeField]
    protected float GravityOnLadderScale = 0.005f;

    #endregion

    protected Animator Animator;
    protected Rigidbody2D Rigidbody;

    protected bool IsAlixe = true;

    protected abstract void Flip();

    protected abstract void Move();
}
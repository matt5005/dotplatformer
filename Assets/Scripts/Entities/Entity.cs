using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    #region Serialized

    [Header("Movement attributes")]
    [SerializeField]
    protected float RunSpeed = 3.2f;

    public float RunSpeedBoost = 0f;

    public float RunSpeedTotal => (RunSpeed + RunSpeedBoost);

    [SerializeField]
    protected float JumpPower = 12f;

    public float JumpPowerBoost = 0f;

    public float JumpPowerBoostTotal => (JumpPower + JumpPowerBoost);

    [SerializeField]
    protected float ClimbSpeedVertical = 1f;

    public float ClimbSpeedVerticalBoost = 0f;

    public float ClimbSpeedVerticalTotal => (ClimbSpeedVertical + ClimbSpeedVerticalBoost);

    [SerializeField]
    protected float ClimbSpeedHorizontal = 1f;

    public float ClimbSpeedHorizontalBoost = 0f;

    public float ClimbSpeedHorizontalTotal => (ClimbSpeedHorizontal + ClimbSpeedHorizontalBoost);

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
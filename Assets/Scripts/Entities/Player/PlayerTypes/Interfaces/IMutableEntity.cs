using UnityEditor.Animations;
using UnityEngine;

public interface IMutableEntity
{
    RuntimeAnimatorController GetAnimatorController(PlayerType type);

    PassiveAttributesModifiers GetModifiers(PlayerType type);

    void Transform(PlayerType type);
}
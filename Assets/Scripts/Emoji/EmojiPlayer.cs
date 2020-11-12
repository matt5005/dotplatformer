using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmojiPlayer : MonoBehaviour
{
    [SerializeField]
    private GameObject Emoji = null;

    [Range(0.5f, 5f)]
    [SerializeField]
    private float DestroyTime = 2f;

    [Range(0.1f, 1f)]
    [SerializeField]
    private float TopPadding = 0.5f;

    public void Display(EmojiType type, Transform transform, Action callback = null)
    {
        var emoji = Instantiate(Emoji, new Vector3(0f, TopPadding, 0f), Quaternion.identity);
        emoji.transform.parent = transform;
        emoji.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        emoji.GetComponent<EmojiInstance>().OnDestroyCallback = callback;

        HandleAnimation(type, emoji);
        Destroy(emoji, DestroyTime);
    }

    private void HandleAnimation(EmojiType type, GameObject emojiInstance)
    {
        var animator = emojiInstance?.GetComponent<Animator>();
        if (animator == null)
        {
            return;
        }

        animator.Rebind();

        switch (type)
        {
            case EmojiType.Anger:
                {
                    animator.SetTrigger("Anger");
                    break;
                }
            case EmojiType.AngerRed:
                {
                    animator.SetTrigger("AngerRed");
                    break;
                }
            case EmojiType.Dots:
                {
                    animator.SetTrigger("Dots");
                    break;
                }
            case EmojiType.ExclamationMark:
                {
                    animator.SetTrigger("ExclamationMark");
                    break;
                }
            case EmojiType.Happy:
                {
                    animator.SetTrigger("Happy");
                    break;
                }
            case EmojiType.Laugh:
                {
                    animator.SetTrigger("Laugh");
                    break;
                }
            case EmojiType.Question:
                {
                    animator.SetTrigger("Question");
                    break;
                }
            case EmojiType.Sad:
                {
                    animator.SetTrigger("Sad");
                    break;
                }
            case EmojiType.Sleep:
                {
                    animator.SetTrigger("Sleep");
                    break;
                }
            case EmojiType.Star:
                {
                    animator.SetTrigger("Star");
                    break;
                }
        }
    }
}

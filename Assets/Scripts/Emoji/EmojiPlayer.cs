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

    public void Display(EmojiType type, Transform transform)
    {
        var emoji = Instantiate(Emoji, transform.position, Quaternion.identity);
        emoji.transform.parent = transform;
        emoji.transform.position = new Vector3(emoji.transform.position.x, emoji.transform.position.y + TopPadding, emoji.transform.position.z);
        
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

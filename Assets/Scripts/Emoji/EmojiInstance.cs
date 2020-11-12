using System;
using UnityEngine;

public class EmojiInstance : MonoBehaviour
{
    public Action OnDestroyCallback = null;
    
    private void OnDestroy()
    {
        if (OnDestroyCallback == null)
        {
            return;
        }

        OnDestroyCallback();
    }
}

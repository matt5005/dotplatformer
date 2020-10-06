using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField]
    private AudioClip SoundEffect = null;

    protected virtual void Pick()
    {
        if (SoundEffect != null)
        {
            AudioSource.PlayClipAtPoint(SoundEffect, Camera.main.transform.position);
        }
        
        Destroy(gameObject);
    }
}
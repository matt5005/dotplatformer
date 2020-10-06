using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField]
    private AudioClip[] SoundEffects = null;

    protected virtual void Pick()
    {
        PlaySoundEffect();
        Destroy(gameObject);
    }

    private void PlaySoundEffect()
    {
        if (SoundEffects != null && SoundEffects.Length > 0)
        {
            var clipIndex = Random.Range(0, SoundEffects.Length - 1);
            var clip = SoundEffects[clipIndex];

            if (clip != null)
            {
                AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
            }
        }
    }
}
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
        var gameSession = FindObjectOfType<GameSession>();
        var isMute = gameSession?.AreSoundEffectsMute ?? false;

        if (isMute || SoundEffects == null || SoundEffects.Length == 0)
        {
            return;
        }
        
        var clipIndex = Random.Range(0, SoundEffects.Length - 1);
        var clip = SoundEffects[clipIndex];

        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }
    }
}
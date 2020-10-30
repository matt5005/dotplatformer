using System.Diagnostics;
using UnityEngine;

public class FrostEffect : IEffect
{
    private const float SpeedDecrease = 2f;
    private const float EffectDurationInMilliseconds = 5000f;

    private readonly Stopwatch _stopWatch = new Stopwatch();

    private readonly Color _effectHue;
    private readonly Color _initialHue = Color.white;

    public FrostEffect()
    {
        _effectHue = new Color(0.7f, 0.83f, 1f);
    }

    public void Affect(Entity entity)
    {
        entity.RunSpeedBoost -= SpeedDecrease;
        _stopWatch.Start();
    }

    public void CleanUp(Entity entity)
    {
        entity.RunSpeedBoost += SpeedDecrease;
        _stopWatch.Stop();

        var renderer = entity.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = _initialHue;
        }
    }

    public void Decorate(Entity entity)
    {
        var renderer = entity.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = _effectHue;
        }
    }

    public bool IsValid()
    {
        return _stopWatch.ElapsedMilliseconds < EffectDurationInMilliseconds;
    }
}
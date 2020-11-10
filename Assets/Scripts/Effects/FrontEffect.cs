using System.Diagnostics;
using UnityEngine;

public class FrostEffect : IEffect
{
    private readonly Stopwatch _stopWatch = new Stopwatch();
    private readonly Color _effectHue;
    private readonly Color _initialHue = Color.white;
    private readonly float _speedDecrease;
    private readonly float _effectDurationInMilliseconds;

    public FrostEffect(float speedDecrease = 1.2f, float effectDuration = 5f)
    {
        _effectHue = new Color(0.7f, 0.83f, 1f);
        _speedDecrease = speedDecrease;
        _effectDurationInMilliseconds = effectDuration * 1000;
    }

    public void Affect(Entity entity)
    {
        entity.RunSpeedBoost -= _speedDecrease;
        _stopWatch.Start();
    }

    public void CleanUp(Entity entity)
    {
        entity.RunSpeedBoost += _speedDecrease;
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
        return _stopWatch.ElapsedMilliseconds < _effectDurationInMilliseconds;
    }
}
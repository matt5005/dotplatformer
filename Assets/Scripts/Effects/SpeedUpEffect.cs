using System.Diagnostics;
using UnityEngine;

public class SpeedUpEffect : IEffect
{
    private readonly Stopwatch _stopWatch = new Stopwatch();
    private readonly Color _effectHue;
    private readonly Color _initialHue = Color.white;
    private readonly float _speedIncrease;
    private readonly float _effectDurationInMilliseconds;

    public SpeedUpEffect(float speedIncrease = 1.2f, float effectDuration = 5f)
    {
        _effectHue = new Color(1f, 0.8f, 0.7f);
        _speedIncrease = speedIncrease;
        _effectDurationInMilliseconds = effectDuration * 1000;
    }

    public void Affect(Entity entity)
    {
        entity.RunSpeedBoost += _speedIncrease;
        _stopWatch.Start();
    }

    public void CleanUp(Entity entity)
    {
        entity.RunSpeedBoost -= _speedIncrease;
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
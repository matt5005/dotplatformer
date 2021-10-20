using UnityEngine;
using UnityEngine.Serialization;

public class FloatingItem : MonoBehaviour
{
    [FormerlySerializedAs("VerticalAmplitude")]
    [SerializeField]
    private float verticalAmplitude = 0.2f;

    [FormerlySerializedAs("Step")]
    [SerializeField]
    private float step = 0.5f;

    private float _currentDisplacement;
    private bool _isRising = true;
    private Vector3 _initialPosition;

    protected void Initialize()
    {
        _initialPosition = transform.position;
    }

    private void Update()
    {
        _currentDisplacement += (_isRising ? step : -step) * Time.deltaTime;
        if (Mathf.Abs(_currentDisplacement) > verticalAmplitude)
        {
            _isRising = !_isRising;
        }

        transform.position = new Vector3(_initialPosition.x, _initialPosition.y + _currentDisplacement, _initialPosition.z);
    }
}
using UnityEngine;

namespace Assets.Scripts
{
    public class FloatingItem : MonoBehaviour
    {
        [SerializeField]
        private float VerticalAmplitude = 0.2f;

        [SerializeField]
        private float Step = 0.5f;

        private float _currentDisplacement;
        private bool _isRising = true;
        private Vector3 _initialPosition;

        protected void Initialize()
        {
            _initialPosition = transform.position;
        }

        private void Update()
        {
            _currentDisplacement += (_isRising ? Step : -Step) * Time.deltaTime;
            if (Mathf.Abs(_currentDisplacement) > VerticalAmplitude)
            {
                _isRising = !_isRising;
            }

            transform.position = new Vector3(_initialPosition.x, _initialPosition.y + _currentDisplacement, _initialPosition.z);
        }
    }
}
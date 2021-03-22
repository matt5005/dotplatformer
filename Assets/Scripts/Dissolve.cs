using UnityEngine;

namespace Assets.Scripts
{
    public class Dissolve : MonoBehaviour
    {
        private Material _material = null;
        private float _fade = 1f;
        private bool _isDissolving = false;
        public bool IsDissolved => _fade <= 0f;

        public void StartToDissolve()
        {
            _isDissolving = true;
        }

        private void Start()
        {
            _material = GetComponent<SpriteRenderer>().material;
        }

        private void Update()
        {
            if (!_isDissolving)
            {
                return;
            }

            _fade -= Time.deltaTime;

            if (_fade <= 0f)
            {
                _fade = 0f;
                _isDissolving = false;
            }

            _material.SetFloat("_Fade", _fade);
        }
    }
}
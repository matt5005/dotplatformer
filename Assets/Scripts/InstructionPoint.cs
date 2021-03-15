using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InstructionPoint : MonoBehaviour
{
    [SerializeField]
    private float VerticalAmplitude = 0.2f;

    [SerializeField]
    private float Step = 0.5f;

    [SerializeField]
    private Text Instructions;

    [SerializeField]
    private CapsuleCollider2D Collider;

    private float _currentDisplacement;
    private bool _isRising = true;
    private Vector3 _initialPosition;
    private InstructionsAssistant _instructionsAssistant;
    private SpriteRenderer _spriteRenderer;
    private Color _defaultColor;

    private void Start()
    {
        _initialPosition = transform.position;
        _instructionsAssistant = FindObjectOfType<InstructionsAssistant>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _defaultColor = _spriteRenderer.color;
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_instructionsAssistant == null)
        {
            return;
        }

        _instructionsAssistant.ShowInstuction(Instructions.text, Instructions.fontSize);
        StartCoroutine(DisableInstructionsForTwentySeconds());
    }

    private IEnumerator DisableInstructionsForTwentySeconds()
    {
        Collider.enabled = false;
        _spriteRenderer.color = Color.grey;

        yield return new WaitForSeconds(20);

        _spriteRenderer.color = _defaultColor;
        Collider.enabled = true;
    }
}
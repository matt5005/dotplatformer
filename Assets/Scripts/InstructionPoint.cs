using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InstructionPoint : FloatingItem
{
    [SerializeField]
    private Text instructions;

    [SerializeField]
    private CapsuleCollider2D capsuleCollider;

    [SerializeField]
    private float timeToReload = 20f;

    [SerializeField]
    private Color disabledColor = Color.grey;

    [SerializeField]
    private bool isEnabled = true;

    [SerializeField]
    private InstructionPoint instructionPointToActivate = null;

    private InstructionsAssistant _instructionsAssistant;
    private SpriteRenderer _spriteRenderer;
    private Color _defaultColor;

    public void Activate()
    {
        capsuleCollider.enabled = true;
        _spriteRenderer.color = _defaultColor;
    }

    private void Start()
    {
        Initialize();

        _instructionsAssistant = FindObjectOfType<InstructionsAssistant>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _defaultColor = _spriteRenderer.color;

        if (!isEnabled)
        {
            _spriteRenderer.color = disabledColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_instructionsAssistant == null)
        {
            return;
        }

        _instructionsAssistant.ShowInstuction(instructions.text, instructions.fontSize);
        StartCoroutine(DisableInstructionsForTwentySeconds());
    }

    private IEnumerator DisableInstructionsForTwentySeconds()
    {
        capsuleCollider.enabled = false;
        _spriteRenderer.color = Color.grey;

        if (instructionPointToActivate != null)
        {
            instructionPointToActivate.Activate();
        }

        yield return new WaitForSeconds(timeToReload);

        _spriteRenderer.color = _defaultColor;
        capsuleCollider.enabled = true;
    }
}
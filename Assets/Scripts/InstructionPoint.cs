using Menus;
using UnityEngine;
using UnityEngine.UI;

public class InstructionPoint : FloatingItem
{
    [SerializeField]
    private Text instructions;

    [SerializeField]
    private CapsuleCollider2D capsuleCollider;

    [SerializeField]
    private InstructionPoint instructionPointToActivate;

    private InstructionsAssistant _instructionsAssistant;

    private void Start()
    {
        Initialize();

            _instructionsAssistant = FindAnyObjectByType<InstructionsAssistant>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_instructionsAssistant == null)
        {
            Debug.LogWarning($"No {nameof(InstructionsAssistant)} assigned");
            return;
        }

        _instructionsAssistant.ShowInstuction(instructions.text, instructions.fontSize);

        if (instructionPointToActivate != null)
        {
            instructionPointToActivate.Activate();
        }

        Destroy(gameObject);
    }

    private void Activate()
    {
        capsuleCollider.enabled = true;
    }
}

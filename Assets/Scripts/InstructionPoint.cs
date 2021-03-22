using Assets.Scripts.Menus;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class InstructionPoint : FloatingItem
    {
        [SerializeField]
        private Text instructions;

        [SerializeField]
        private CapsuleCollider2D capsuleCollider;

        [SerializeField]
        private InstructionPoint instructionPointToActivate = null;

        private InstructionsAssistant _instructionsAssistant;

        public void Activate()
        {
            capsuleCollider.enabled = true;
        }

        private void Start()
        {
            Initialize();

            _instructionsAssistant = FindObjectOfType<InstructionsAssistant>();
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
    }
}
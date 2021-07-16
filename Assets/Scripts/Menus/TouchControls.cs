using Assets.Scripts.Entities.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Menus
{
    public class TouchControls : MonoBehaviour
    {
        private const float MovementSpeed = 1f;

        private int _movementDirectionCoefficient = 0;

        public void Attack()
        {
            var player = FindObjectOfType<Player>();
            if (player == null)
            {
                return;
            }

            player.Attack();
        }

        public void Jump()
        {
            EventSystem.current.SetSelectedGameObject(null);

            var player = FindObjectOfType<Player>();
            if (player == null)
            {
                return;
            }

            player.Jump();
        }

        public void Move(bool isMovingRight)
        {
            EventSystem.current.SetSelectedGameObject(null);

            Debug.Log($"Start moving character to the {(isMovingRight ? "right" : "left")}");
            _movementDirectionCoefficient = isMovingRight ? 1 : -1;
        }

        public void Pause()
        {
            var assistant = FindObjectOfType<PauseAssistant>();
            if (assistant == null)
            {
                return;
            }

            assistant.PauseGame();
        }

        public void StopMovement()
        {
            Debug.Log("Stopped character movement");
            _movementDirectionCoefficient = 0;

            EventSystem.current.SetSelectedGameObject(null);
        }

        private void Awake()
        {
            if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Debug.Log($"Non-mobile platform detected ({Application.platform}), touch controls will be disabled.");
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_movementDirectionCoefficient == 0)
            {
                return;
            }

            var player = FindObjectOfType<Player>();
            if (player == null)
            {
                return;
            }

            player.Move(new Vector2(_movementDirectionCoefficient * MovementSpeed, 0f));
        }
    }
}
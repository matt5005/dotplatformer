using Entities.Player;
using UnityEngine;

namespace Menus
{
    public class TouchControls : MonoBehaviour
    {
        private const float MovementSpeed = 1f;

        private int _movementDirectionCoefficient;

        [SerializeField]
        private bool hideControlsWhenOnDesktop;

        public void Attack()
        {
            var player = FindAnyObjectByType<Player>();
            if (player == null)
            {
                return;
            }

            player.Attack();
        }

        public void Jump()
        {
            var player = FindAnyObjectByType<Player>();
            if (player == null)
            {
                return;
            }

            player.Jump();
        }

        public void Move(bool isMovingRight)
        {
            Debug.Log($"Start moving character to the {(isMovingRight ? "right" : "left")}");
            _movementDirectionCoefficient = isMovingRight ? 1 : -1;
        }

        public void Pause()
        {
            var assistant = FindAnyObjectByType<PauseAssistant>();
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

            var player = FindAnyObjectByType<Player>();
            player?.StopHorizontalMovement();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                StopMovement();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                StopMovement();
            }
        }

        private void OnDisable()
        {
            StopMovement();
        }

        private void Awake()
        {
            if (hideControlsWhenOnDesktop &&
                Application.platform != RuntimePlatform.Android &&
                Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Debug.Log($"Non-mobile platform detected ({Application.platform}), touch controls will be disabled.");
                gameObject.SetActive(false);
            }
        }

        private void ManageOldInputFromKeyboard()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                Move(false);
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                Move(true);
            }

            if (Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow))
            {
                StopMovement();
            }

            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                Attack();
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Pause();
            }
        }

        private void Update()
        {
            ManageOldInputFromKeyboard();

            // A mobile touch can be cancelled without Unity delivering the
            // EventTrigger PointerUp callback (for example when another touch
            // takes over or the OS interrupts the gesture). Do not leave the
            // movement state latched in that case.
            if (Application.isMobilePlatform &&
                _movementDirectionCoefficient != 0 &&
                Input.touchCount == 0)
            {
                StopMovement();
            }

            if (_movementDirectionCoefficient == 0)
            {
                return;
            }

            var player = FindAnyObjectByType<Player>();
            if (player == null)
            {
                return;
            }

            player.Move(new Vector2(_movementDirectionCoefficient * MovementSpeed, 0f));
        }
    }
}

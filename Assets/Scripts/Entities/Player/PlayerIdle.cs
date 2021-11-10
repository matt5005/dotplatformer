using Menus;
using UnityEngine;

namespace Entities.Player
{
    public class PlayerIdle : MonoBehaviour
    {
        [Header("Skins")]
        [SerializeField]
        protected RuntimeAnimatorController[] animatorControllers;

        private void Start()
        {
            UpdateSkin();
        }

        private void UpdateSkin()
        {
            var animator = GetComponent<Animator>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }
    }
}
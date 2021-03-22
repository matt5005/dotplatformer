using Assets.Scripts.Menus;
using UnityEngine;

namespace Assets.Scripts.Entities.Player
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

        public void UpdateSkin()
        {
            var animator = GetComponent<Animator>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }
    }
}
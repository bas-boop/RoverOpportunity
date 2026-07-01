using UnityEngine;

using Environment.LevelGeneration;
using Framework.Score;

namespace UI.Canvas.Menus.Levels
{
    public sealed class LevelButtons : MonoBehaviour
    {
        [SerializeField] private int levelUnlocked;
        [SerializeField] private GameObject[] buttons;

        private void OnEnable()
        {
            levelUnlocked = Points.Instance.GetLevelProgress();
            SetLevelButtonsActive();
        }

        [ContextMenu("SetLevelButtonsActive")]
        private void SetLevelButtonsActive()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].SetActive(i == 0 || i <= levelUnlocked);
            }

            Points.Instance.SetLevelProgress(levelUnlocked);
            LevelHolder.Instance.CurrentLevel = levelUnlocked;
        }
    }
}
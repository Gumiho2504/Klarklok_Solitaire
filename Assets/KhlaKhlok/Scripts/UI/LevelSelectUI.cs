using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KhlaKhlok.UI
{
    /// <summary>
    /// Populates the Level Select scroll view with one button per level.
    /// Locked levels show a padlock; unlocked levels show the level number.
    /// </summary>
    public class LevelSelectUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform       buttonContainer;
        [SerializeField] private GameObject      levelButtonPrefab;

        [Header("Assets")]
        [SerializeField] private Sprite lockIcon;
        [SerializeField] private Sprite starIcon;

        private void Start() => BuildGrid();

        private void BuildGrid()
        {
            var lm = Managers.LevelManager.Instance;
            if (lm == null) return;

            // Clear existing buttons
            foreach (Transform child in buttonContainer)
                Destroy(child.gameObject);

            for (int i = 0; i < lm.TotalLevels; i++)
            {
                int idx       = i;   // capture for lambda
                var go        = Instantiate(levelButtonPrefab, buttonContainer);
                var btn       = go.GetComponent<Button>();
                var numText   = go.transform.Find("NumberText")?.GetComponent<TextMeshProUGUI>();
                var lockImg   = go.transform.Find("LockIcon")?.GetComponent<Image>();
                bool unlocked = lm.IsUnlocked(idx);

                if (numText != null)
                    numText.SetText(unlocked ? (idx + 1).ToString() : "");

                if (lockImg != null)
                {
                    lockImg.gameObject.SetActive(!unlocked);
                    if (lockIcon != null) lockImg.sprite = lockIcon;
                }

                btn.interactable = unlocked;
                btn.onClick.AddListener(() =>
                {
                    Managers.AudioManager.Instance?.PlayButton();
                    Managers.GameManager.Instance?.StartLevel(idx);
                });
            }
        }
    }
}

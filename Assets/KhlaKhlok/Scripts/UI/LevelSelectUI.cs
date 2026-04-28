using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KhlaKhlok.UI
{
    public class LevelSelectUI : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField] private Transform buttonContainer;
        [SerializeField] private GameObject levelButtonPrefab;

        [Header("Assets")]
        [SerializeField] private Sprite lockSprite;
        [SerializeField] private Sprite checkSprite;

        private void Start() => BuildGrid();

        private void BuildGrid()
        {
            var lm = Managers.LevelManager.Instance;
            if (lm == null) return;

            foreach (Transform c in buttonContainer) Destroy(c.gameObject);

            for (int i = 0; i < lm.TotalLevels; i++)
            {
                int idx = i;
                var go = Instantiate(levelButtonPrefab, buttonContainer);
                var btn = go.GetComponent<Button>();

                var numText = go.transform.Find("NumberText")?.GetComponent<Text>();
                var lockImg = go.transform.Find("LockIcon")?.GetComponent<Image>();
                var checkImg = go.transform.Find("CheckIcon")?.GetComponent<Image>();

                bool done = idx < lm.MaxUnlockedIndex;
                bool unlocked = lm.IsUnlocked(idx);

                // Number or lock
                if (numText != null) numText.text = unlocked ? (idx + 1).ToString() : "";
                if (lockImg != null) { lockImg.gameObject.SetActive(!unlocked); if (lockSprite) lockImg.sprite = lockSprite; }
                if (checkImg != null) { checkImg.gameObject.SetActive(done); if (checkSprite) checkImg.sprite = checkSprite; }

                // Color tinting
                var img = go.GetComponent<Image>();
                // if (img != null)
                //     img.color = done ? new Color(0.18f, 0.49f, 0.20f) :
                //                 unlocked ? new Color(0.63f, 0.47f, 0.13f) :
                //                            new Color(0.10f, 0.17f, 0.10f);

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

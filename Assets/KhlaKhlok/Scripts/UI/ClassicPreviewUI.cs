using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KhlaKhlok.Data;
using KhlaKhlok.Managers;

namespace KhlaKhlok.UI
{
    public class ClassicPreviewUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject classicPreviewPanel;

        [Header("Layout Info")]
        [SerializeField] private Text layoutNameText;
        [SerializeField] private Text tileCountText;
        [SerializeField] private Text seedText;

        [Header("Buttons")]
        [SerializeField] private Button randomizeButton;
        [SerializeField] private Button playButton;
        [SerializeField] private Button backButton;

        private void Start()
        {
            randomizeButton?.onClick.AddListener(OnRandomize);
            playButton?.onClick.AddListener(OnPlay);
            backButton?.onClick.AddListener(OnBack);

            ClassicModeManager.OnPreviewUpdated += UpdatePreview;
        }

        private void OnDestroy()
        {
            ClassicModeManager.OnPreviewUpdated -= UpdatePreview;
        }

        public void Show()
        {
            classicPreviewPanel?.SetActive(true);
            Debug.Log("[ClassicPreviewUI] Show called, calling Randomise");
            ClassicModeManager.Instance?.Randomise();
        }

        public void Hide()
        {
            classicPreviewPanel?.SetActive(false);
        }

        public void UpdatePreview(string name, int tileCount, int seed)
        {
            if (layoutNameText != null) layoutNameText.text = name;
            if (tileCountText != null) tileCountText.text = $"{tileCount} tiles";
            if (seedText != null) seedText.text = $"Seed #{seed}";
        }

        private void OnRandomize()
        {
            ClassicModeManager.Instance?.Randomise();
        }

        private void OnPlay()
        {
            Debug.Log("[ClassicPreviewUI] OnPlay clicked");
            Hide();
            Debug.Log("[ClassicPreviewUI] Calling StartClassic");
            GameManager.Instance?.StartClassic();
        }

        private void OnBack()
        {
            Hide();
        }
    }
}
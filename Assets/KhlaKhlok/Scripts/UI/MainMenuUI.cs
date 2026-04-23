using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KhlaKhlok.UI
{
    /// <summary>Main menu — Play, Settings, Credits buttons.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;

        [Header("Settings Panel")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button sfxToggleButton;
        [SerializeField] private Button musicToggleButton;
        [SerializeField] private Text sfxLabel;
        [SerializeField] private Text musicLabel;

        private void Start()
        {
            playButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                Managers.GameManager.Instance?.LoadLevelSelect();
            });

            settingsButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                settingsPanel?.SetActive(true);
                RefreshSettingsLabels();
            });

            sfxToggleButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.ToggleSfx();
                RefreshSettingsLabels();
            });

            musicToggleButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.ToggleMusic();
                RefreshSettingsLabels();
            });
        }

        private void RefreshSettingsLabels()
        {
            var am = Managers.AudioManager.Instance;
            if (am == null) return;
            sfxLabel.text = am.SfxEnabled ? "SFX: ON" : "SFX: OFF";
            musicLabel.text = am.MusicEnabled ? "Music: ON" : "Music: OFF";
        }
    }
}

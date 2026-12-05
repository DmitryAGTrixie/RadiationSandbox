using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Radiation.Core.Events;
using Radiation.Simulation;
using UnityEngine.SceneManagement;

namespace Radiation.UI
{
    public class DebugPanelUI : MonoBehaviour
    {
        [Header("UI Elements")]
        public TextMeshProUGUI StatsText;
        public Button PauseButton;
        public Slider SpeedSlider;
        public TMP_Dropdown SceneDropdown;

        [Header("Emitter Modes Buttons")]
        public Button ModeOmniButton;
        public Button ModeConeButton;
        public Button ModeBeamButton;

        [Header("References")]
        public SimulationDriver Driver;

        void OnEnable()
        {
            if (Driver == null) Driver = FindObjectOfType<SimulationDriver>();

            SimulationEvents.OnStatsUpdated += UpdateStatsUI;

            if (PauseButton != null) PauseButton.onClick.AddListener(() => Driver.TogglePause());
            if (SpeedSlider != null) SpeedSlider.onValueChanged.AddListener((val) => Driver.TimeScale = val);

            if (ModeOmniButton != null) ModeOmniButton.onClick.AddListener(() => Driver.SetEmitterMode(0));
            if (ModeConeButton != null) ModeConeButton.onClick.AddListener(() => Driver.SetEmitterMode(1));
            if (ModeBeamButton != null) ModeBeamButton.onClick.AddListener(() => Driver.SetEmitterMode(2));

            if (SceneDropdown != null)
            {
                SceneDropdown.ClearOptions();
                SceneDropdown.AddOptions(new System.Collections.Generic.List<string>
                {
                    "Сцена 1: Бетон",
                    "Сцена 2: Зеркала",
                    "Сцена 3: Графит"
                });

                
                SceneDropdown.onValueChanged.RemoveListener(OnSceneChanged);

                
                SceneDropdown.SetValueWithoutNotify(SceneManager.GetActiveScene().buildIndex);

                
                SceneDropdown.onValueChanged.AddListener(OnSceneChanged);
            }
        }

        void OnDisable()
        {
            SimulationEvents.OnStatsUpdated -= UpdateStatsUI;
            if (SceneDropdown != null) SceneDropdown.onValueChanged.RemoveListener(OnSceneChanged);
        }

        private void OnSceneChanged(int index)
        {
            SceneManager.LoadScene(index);
        }

        private void UpdateStatsUI(float fps, float cpu, float gpu, int particles, int objects)
        {
            if (StatsText != null)
                StatsText.text = $"FPS: {fps:F0}\nCPU: {cpu:F1}%\nGPU: {gpu:F1}%\n\nParticles: {particles}\nObjects: {objects}";
        }
    }
}
// GraphicsQuality.cs
// Low / Medium / High graphics settings, switchable at runtime and remembered between sessions.
//
// It works on a runtime COPY of the active URP asset, so changing quality while testing in the
// Editor never edits the project's real settings files.

using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IndianCityBuilder.Settings
{
    public enum QualityLevel { Low = 0, Medium = 1, High = 2 }

    public class GraphicsQuality : MonoBehaviour
    {
        private const string PrefKey = "IndianCityBuilder.GraphicsQuality";

        [Tooltip("The main sun light (shadows are switched per level).")]
        [SerializeField] private Light sun;
        [Tooltip("Optional label showing the current level, e.g. on the quality button.")]
        [SerializeField] private TMP_Text label;
        [SerializeField] private QualityLevel defaultLevel = QualityLevel.Medium;

        private RenderPipelineAsset _originalAsset;
        private UniversalRenderPipelineAsset _runtimeAsset;

        public QualityLevel Current { get; private set; }

        private void Awake()
        {
            _originalAsset = QualitySettings.renderPipeline;
            var source = (_originalAsset ?? GraphicsSettings.defaultRenderPipeline) as UniversalRenderPipelineAsset;
            if (source != null)
            {
                _runtimeAsset = Instantiate(source);
                _runtimeAsset.name = source.name + " (Runtime)";
                QualitySettings.renderPipeline = _runtimeAsset;
            }

            Apply((QualityLevel)PlayerPrefs.GetInt(PrefKey, (int)defaultLevel));
        }

        private void OnDestroy()
        {
            // Put the project's own asset back (important in the Editor)
            if (_runtimeAsset != null)
            {
                QualitySettings.renderPipeline = _originalAsset;
                Destroy(_runtimeAsset);
            }
        }

        /// <summary>Low -> Medium -> High -> Low. Wired to the quality button.</summary>
        public void CycleQuality()
        {
            Apply((QualityLevel)(((int)Current + 1) % 3));
        }

        public void Apply(QualityLevel level)
        {
            Current = level;

            float renderScale;
            float shadowDistance;
            int msaa;
            int targetFps;
            LightShadows shadows;

            switch (level)
            {
                case QualityLevel.Low:
                    renderScale = 0.7f; shadowDistance = 0f; msaa = 1; targetFps = 30; shadows = LightShadows.None;
                    break;
                case QualityLevel.High:
                    renderScale = 1.0f; shadowDistance = 150f; msaa = 2; targetFps = 60; shadows = LightShadows.Soft;
                    break;
                default: // Medium
                    renderScale = 0.85f; shadowDistance = 80f; msaa = 1; targetFps = 30; shadows = LightShadows.Hard;
                    break;
            }

            if (_runtimeAsset != null)
            {
                _runtimeAsset.renderScale = renderScale;
                _runtimeAsset.shadowDistance = Mathf.Max(shadowDistance, 1f);
                _runtimeAsset.msaaSampleCount = msaa;
            }
            if (sun != null) sun.shadows = shadows;

            QualitySettings.vSyncCount = 0;          // let targetFrameRate decide (also saves battery)
            Application.targetFrameRate = targetFps;

            PlayerPrefs.SetInt(PrefKey, (int)level);
            if (label != null) label.text = "Graphics: " + level;
        }
    }
}

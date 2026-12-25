// FpsCounter.cs
// Shows frames per second, frame time, graphics API and quality level in a corner of the screen.
// Updates twice a second so it costs almost nothing.

using IndianCityBuilder.Settings;
using TMPro;
using UnityEngine;

namespace IndianCityBuilder.UI
{
    public class FpsCounter : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private GraphicsQuality quality;
        [SerializeField] private float updateInterval = 0.5f;

        private int _frames;
        private float _elapsed;
        private string _api;

        private void Awake()
        {
            if (label == null) label = GetComponent<TMP_Text>();
            _api = SystemInfo.graphicsDeviceType.ToString();
        }

        private void Update()
        {
            _frames++;
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < updateInterval) return;

            float fps = _frames / _elapsed;
            float ms = 1000f * _elapsed / _frames;
            string level = quality != null ? quality.Current.ToString() : "-";
            label.text = $"{fps:0} FPS  ({ms:0.0} ms)\n{_api} | {level}";

            label.color = fps >= 28f ? new Color(0.6f, 1f, 0.6f) : fps >= 20f ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.45f, 0.4f);

            _frames = 0;
            _elapsed = 0f;
        }
    }
}

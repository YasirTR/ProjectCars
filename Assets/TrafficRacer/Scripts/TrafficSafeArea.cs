using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class TrafficSafeArea : MonoBehaviour
    {
        Rect lastSafeArea;
        Vector2Int lastSize;
        void OnEnable() => Apply();
        void Update()
        {
            if (lastSafeArea != Screen.safeArea || lastSize != new Vector2Int(Screen.width, Screen.height)) Apply();
        }
        void Apply()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            lastSafeArea = Screen.safeArea;
            lastSize = new Vector2Int(Screen.width, Screen.height);
            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
            rect.anchorMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}

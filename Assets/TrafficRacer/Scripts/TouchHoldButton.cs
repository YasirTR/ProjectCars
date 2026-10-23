using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CarsTrainer.TrafficRacer
{
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    public sealed class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IPointerExitHandler, ICancelHandler
    {
        public Color idleColor = new Color(0.04f, 0.12f, 0.18f, 0.85f);
        public Color pressedColor = new Color(0.1f, 0.65f, 0.9f, 1f);
        public bool IsPressed => pointers.Count > 0;
        readonly HashSet<int> pointers = new HashSet<int>();
        UnityEngine.UI.Image graphic;

        void Awake() => graphic = GetComponent<UnityEngine.UI.Image>();
        void OnEnable() => ReleaseAll();
        void OnDisable() => ReleaseAll();
        void OnApplicationFocus(bool focused) { if (!focused) ReleaseAll(); }
        void OnApplicationPause(bool paused) { if (paused) ReleaseAll(); }

        public void OnPointerDown(PointerEventData data)
        {
            if (!isActiveAndEnabled || data.button != PointerEventData.InputButton.Left) return;
            pointers.Add(data.pointerId);
            RefreshColor();
        }
        public void OnPointerUp(PointerEventData data) => ReleasePointer(data.pointerId);
        public void OnPointerExit(PointerEventData data) => ReleasePointer(data.pointerId);
        public void OnCancel(BaseEventData data) => ReleaseAll();
        void ReleasePointer(int id) { pointers.Remove(id); RefreshColor(); }
        public void ReleaseAll() { pointers.Clear(); RefreshColor(); }
        void RefreshColor()
        {
            if (graphic == null) graphic = GetComponent<UnityEngine.UI.Image>();
            graphic.color = IsPressed ? pressedColor : idleColor;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackPonchik.Input
{
    public sealed class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;

        public Vector2 Value { get; private set; }

        private Canvas canvas;

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
            ResetHandle();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null)
                return;

            Camera eventCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, eventData.position, eventCamera, out Vector2 localPoint))
                return;

            Vector2 halfSize = background.rect.size * 0.5f;
            if (halfSize.x <= 0f || halfSize.y <= 0f)
                return;

            Vector2 normalized = new Vector2(localPoint.x / halfSize.x, localPoint.y / halfSize.y);
            Value = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = new Vector2(
                Value.x * halfSize.x * handleRange,
                Value.y * halfSize.y * handleRange);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            ResetHandle();
        }

        private void ResetHandle()
        {
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }
    }
}

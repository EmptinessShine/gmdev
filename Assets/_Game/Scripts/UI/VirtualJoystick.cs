using UnityEngine;
using UnityEngine.EventSystems;

namespace TD.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform touchZone;
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private CanvasGroup ringCanvasGroup;
        [SerializeField] private float handleRange = 0.78f;
        [SerializeField] private bool floating = true;
        [SerializeField] private bool dynamicFollow = true;
        [SerializeField] private float idleAlpha = 0.45f;
        [SerializeField] private float activeAlpha = 0.92f;

        private Vector2 restingPosition;

        public Vector2 Direction { get; private set; }

        private void Awake()
        {
            if (touchZone == null)
            {
                touchZone = GetComponent<RectTransform>();
            }

            if (background != null)
            {
                restingPosition = background.anchoredPosition;
            }

            SetRingAlpha(idleAlpha);
        }

        private void OnDisable()
        {
            ResetJoystick();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (touchZone == null || background == null) return;

            if (floating && TryGetTouchLocalPos(eventData, out Vector2 localTouch))
            {
                background.anchoredPosition = ClampToTouchZone(localTouch);
            }

            Direction = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            SetRingAlpha(activeAlpha);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (touchZone == null || background == null) return;
            if (!TryGetTouchLocalPos(eventData, out Vector2 localTouch)) return;

            float radius = background.sizeDelta.x * 0.5f;
            if (radius <= 0.001f) return;

            Vector2 delta = localTouch - background.anchoredPosition;
            if (dynamicFollow && delta.magnitude > radius)
            {
                Vector2 shift = delta.normalized * (delta.magnitude - radius);
                background.anchoredPosition = ClampToTouchZone(background.anchoredPosition + shift);
                delta = localTouch - background.anchoredPosition;
            }

            Vector2 normalized = Vector2.ClampMagnitude(delta / radius, 1f);
            Direction = normalized;

            if (handle != null)
            {
                handle.anchoredPosition = normalized * (radius * handleRange);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetJoystick();
        }

        private bool TryGetTouchLocalPos(PointerEventData eventData, out Vector2 localPos)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                touchZone, eventData.position, eventData.pressEventCamera, out localPos);
        }

        private Vector2 ClampToTouchZone(Vector2 pos)
        {
            if (touchZone == null || background == null) return pos;
            Rect r = touchZone.rect;
            float margin = background.sizeDelta.x * 0.35f;
            float minX = r.xMin + margin;
            float maxX = Mathf.Max(minX, r.xMax - margin);
            float minY = r.yMin + margin;
            float maxY = Mathf.Max(minY, r.yMax - margin);
            return new Vector2(Mathf.Clamp(pos.x, minX, maxX), Mathf.Clamp(pos.y, minY, maxY));
        }

        private void ResetJoystick()
        {
            Direction = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (background != null && floating) background.anchoredPosition = restingPosition;
            SetRingAlpha(idleAlpha);
        }

        private void SetRingAlpha(float alpha)
        {
            if (ringCanvasGroup != null)
            {
                ringCanvasGroup.alpha = alpha;
            }
        }
    }
}

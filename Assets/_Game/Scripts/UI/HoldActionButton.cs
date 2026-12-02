using UnityEngine;
using UnityEngine.EventSystems;

namespace TD.UI
{
    public class HoldActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool IsHeld { get; private set; }

        private void OnDisable()
        {
            IsHeld = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsHeld = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            IsHeld = false;
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackPonchik.Input
{
    public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public event Action Pressed;
        public event Action Released;

        private bool isPressed;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isPressed)
                return;

            isPressed = true;
            Pressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (!isPressed)
                return;

            isPressed = false;
            Released?.Invoke();
        }
    }
}

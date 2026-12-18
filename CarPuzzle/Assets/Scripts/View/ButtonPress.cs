using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private float target = 1;
        private Button button;

        private void Awake() => button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData e)
        {
            if (button.IsInteractable()) target = .95f;
        }

        public void OnPointerUp(PointerEventData e) => target = 1;
        public void OnPointerExit(PointerEventData e) => target = 1;

        private void Update()
        {
            float scale = transform.localScale.x;
            if (scale != target)
                transform.localScale = Vector3.one * Mathf.MoveTowards(scale, target, Time.unscaledDeltaTime);
        }
    }
}

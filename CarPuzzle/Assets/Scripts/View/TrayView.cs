using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class TrayView : MonoBehaviour
    {
        public const float SlideTime = 0.18f;

        private readonly List<CarView> cars = new List<CarView>();
        private Image[] slots;
        private Vector2 center;
        private float slotSize;
        private float originalSlotSize;

        public int Count => cars.Count;
        public float CarScale => slotSize / CarView.HitSize;

        public void Build(int capacity, Vector2 center, float slotSize)
        {
            this.center = center;
            this.slotSize = originalSlotSize = slotSize;
            var root = (RectTransform)transform;
            Ui.Image("Border", root, Shapes.Rounded, Palette.Curb, new Vector2(slotSize * capacity + 42f, slotSize + 42f))
                .rectTransform.anchoredPosition = center;
            var frame = Ui.Image("Frame", root, Shapes.Gloss, Palette.TrayFrame,
                                 new Vector2(slotSize * capacity + 36f, slotSize + 36f));
            frame.rectTransform.anchoredPosition = center;
            slots = new Image[capacity];
            for (int i = 0; i < capacity; i++)
            {
                slots[i] = Ui.Image("Slot" + i, root, Shapes.Gloss, Palette.TraySlot, Vector2.one * (slotSize - 8f));
                slots[i].rectTransform.anchoredPosition = SlotPos(i);
            }
        }

        public void Layout(float y, float slot)
        {
            var rt = (RectTransform)transform;
            center = rt.anchoredPosition = Vector2.up * y;
            rt.localScale = Vector3.one * (slot / originalSlotSize);
            slotSize = slot;
            for (int i = 0; i < cars.Count; i++)
                cars[i].Place(SlotPos(i), CarScale);
        }

        public Vector2 SlotPos(int index) =>
            center + new Vector2((index - (slots.Length - 1) / 2f) * slotSize, 0f);

        public void Insert(int index, CarView view, float travelTime)
        {
            index = Mathf.Clamp(index, 0, cars.Count);
            cars.Insert(index, view);
            view.SetEyes(true);
            // Only cars whose slot changed move; a car still flying in is steered to its new slot without stopping.
            for (int i = 0; i < cars.Count; i++)
                cars[i].MoveTo(SlotPos(i), CarScale, cars[i] == view ? travelTime : SlideTime);
            UpdateWarning();
        }

        public float ClearTriple(CarColor color)
        {
            const float vanishTime = 0.22f;
            int start = -1;
            for (int i = 0; i + 2 < cars.Count; i++)
                if (cars[i].Car.color == color && cars[i + 1].Car.color == color && cars[i + 2].Car.color == color)
                {
                    start = i;
                    break;
                }
            if (start < 0)
            {
                Debug.LogError($"TrayView: no triple of {color} to clear");
                return 0f;
            }
            for (int i = start; i < start + 3; i++) cars[i].Vanish(vanishTime);
            cars.RemoveRange(start, 3);
            // Only cars whose slot changed move; a car still flying in is steered to its new slot without stopping.
            for (int i = 0; i < cars.Count; i++) cars[i].MoveTo(SlotPos(i), CarScale, SlideTime + vanishTime * 0.5f);
            UpdateWarning();
            return vanishTime;
        }

        public void UpdateWarning()
        {
            for (int i = 0; i < slots.Length; i++)
                slots[i].color = cars.Count == slots.Length - 1 && i == slots.Length - 1 ? Palette.TrayWarning : Palette.TraySlot;
        }
    }
}

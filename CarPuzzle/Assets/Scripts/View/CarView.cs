using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class CarView : MonoBehaviour, IPointerClickHandler
    {
        public const float UnitSize = 100f;

        public Car Car { get; private set; }
        public RectTransform Rect { get; private set; }
        public Vector2 Home { get; private set; }

        private Image body;
        private GameObject eyes;
        private Color baseColor;
        private Action<CarView> onTap;
        private Coroutine motion;

        public static CarView Create(Transform parent, Car car, Action<CarView> onTap)
        {
            var rt = Ui.Rect("Car" + car.id, parent);
            rt.sizeDelta = Vector2.one * UnitSize;
            var view = rt.gameObject.AddComponent<CarView>();
            view.Rect = rt;
            view.Car = car;
            view.onTap = onTap;
            view.baseColor = Palette.Of(car.color);
            view.Build();
            return view;
        }

        private void Build()
        {
            Ui.Image("Shadow", Rect, Shapes.Rounded, new Color(0f, 0f, 0f, 0.25f), new Vector2(86f, 86f))
              .rectTransform.anchoredPosition = new Vector2(0f, -5f);
            body = Ui.Image("Body", Rect, Shapes.Rounded, baseColor, new Vector2(84f, 88f));
            body.raycastTarget = true;
            var roof = Ui.Image("Roof", Rect, Shapes.Rounded, Color.Lerp(baseColor, Color.white, 0.35f), new Vector2(60f, 40f));
            roof.rectTransform.anchoredPosition = new Vector2(0f, 14f);
            var glass = Ui.Image("Glass", Rect, Shapes.Rounded, new Color(0.75f, 0.92f, 1f), new Vector2(56f, 18f));
            glass.rectTransform.anchoredPosition = new Vector2(0f, -10f);

            var eyesRt = Ui.Rect("Eyes", Rect);
            eyesRt.anchoredPosition = new Vector2(0f, -22f);
            eyes = eyesRt.gameObject;
            for (int side = -1; side <= 1; side += 2)
            {
                var white = Ui.Image("Eye", eyesRt, Shapes.Circle, Color.white, new Vector2(26f, 26f));
                white.rectTransform.anchoredPosition = new Vector2(side * 15f, 0f);
                var pupil = Ui.Image("Pupil", white.transform, Shapes.Circle, new Color(0.1f, 0.1f, 0.15f), new Vector2(13f, 13f));
                pupil.rectTransform.anchoredPosition = new Vector2(0f, -4f);
            }
        }

        public bool Interactable
        {
            set => body.raycastTarget = value;
        }

        public void SetEyes(bool open)
        {
            eyes.SetActive(open);
            body.color = open ? baseColor : Color.Lerp(baseColor, new Color(0.25f, 0.25f, 0.3f), 0.3f);
        }

        public void Place(Vector2 position, float scale)
        {
            StopMotion();
            Home = position;
            Rect.anchoredPosition = position;
            Rect.localScale = Vector3.one * scale;
            Rect.localRotation = Quaternion.identity;
        }

        public void OnPointerClick(PointerEventData eventData) => onTap?.Invoke(this);

        public void Shake()
        {
            StopMotion();
            motion = StartCoroutine(ShakeRoutine());
        }

        public void MoveTo(Vector2 position, float scale, float duration)
        {
            StopMotion();
            Home = position;
            motion = StartCoroutine(MoveRoutine(position, scale, duration));
        }

        public Coroutine Drive(List<Vector2> points, float unitsPerSecond)
        {
            StopMotion();
            motion = StartCoroutine(DriveRoutine(points, unitsPerSecond));
            return motion;
        }

        public Coroutine Vanish(float duration)
        {
            StopMotion();
            motion = StartCoroutine(VanishRoutine(duration));
            return motion;
        }

        private void StopMotion()
        {
            if (motion != null) StopCoroutine(motion);
            motion = null;
        }

        private IEnumerator ShakeRoutine()
        {
            const float duration = 0.3f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float offset = Mathf.Sin(t * 60f) * 9f * (1f - t / duration);
                Rect.anchoredPosition = Home + new Vector2(offset, 0f);
                yield return null;
            }
            Rect.anchoredPosition = Home;
            motion = null;
        }

        private IEnumerator MoveRoutine(Vector2 to, float scale, float duration)
        {
            Vector2 from = Rect.anchoredPosition;
            float fromScale = Rect.localScale.x;
            Quaternion fromRot = Rect.localRotation;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                Rect.anchoredPosition = Vector2.Lerp(from, to, k);
                Rect.localScale = Vector3.one * Mathf.Lerp(fromScale, scale, k);
                Rect.localRotation = Quaternion.Slerp(fromRot, Quaternion.identity, k);
                yield return null;
            }
            Rect.anchoredPosition = to;
            Rect.localScale = Vector3.one * scale;
            Rect.localRotation = Quaternion.identity;
            motion = null;
        }

        private IEnumerator DriveRoutine(List<Vector2> points, float unitsPerSecond)
        {
            foreach (var target in points)
            {
                Vector2 from = Rect.anchoredPosition;
                Vector2 delta = target - from;
                float length = delta.magnitude;
                if (length < 0.01f) continue;
                Rect.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, delta));
                float duration = length / unitsPerSecond;
                for (float t = 0f; t < duration; t += Time.deltaTime)
                {
                    Rect.anchoredPosition = Vector2.Lerp(from, target, t / duration);
                    yield return null;
                }
                Rect.anchoredPosition = target;
            }
            Home = Rect.anchoredPosition;
            motion = null;
        }

        private IEnumerator VanishRoutine(float duration)
        {
            float from = Rect.localScale.x;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                Rect.localScale = Vector3.one * from * (k < 0.3f ? 1f + k : 1.3f * (1f - (k - 0.3f) / 0.7f));
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}

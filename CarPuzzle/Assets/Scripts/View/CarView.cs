using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class CarView : MonoBehaviour, IPointerDownHandler
    {
        public const float UnitSize = 100f;
        /// <summary>The car is drawn at 92% of a cell, so a hit area this big covers the whole cell.</summary>
        public const float HitSize = UnitSize / 0.92f;
        /// <summary>A flight never starts faster than this, so a fast car swings into the tray instead of overshooting.</summary>
        private const float MaxLaunchSpeed = 3000f;

        public Car Car { get; private set; }
        public RectTransform Rect { get; private set; }
        public Vector2 Home { get; private set; }

        private Image body;
        private Image hit;
        private GameObject eyes;
        private Color baseColor;
        private Action<CarView> onTap;
        private Coroutine motion;
        private Vector2 velocity;
        private bool flying;
        private Vector2 flyTarget;

        /// <summary>True while the car is driving, flying, shaking or vanishing.</summary>
        public bool IsMoving => motion != null;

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
            // Invisible, covers the whole cell: a tap on the rim or the gap between cars still counts.
            hit = Ui.Image("Hit", Rect, null, Color.clear, Vector2.one * HitSize);
            hit.raycastTarget = true;
            Ui.Image("Shadow", Rect, Shapes.Rounded, new Color(0f, 0f, 0f, 0.25f), new Vector2(86f, 86f))
              .rectTransform.anchoredPosition = new Vector2(0f, -5f);
            body = Ui.Image("Body", Rect, Shapes.Rounded, baseColor, new Vector2(84f, 88f));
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
            set => hit.raycastTarget = value;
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

        /// <summary>Reacts on press, not release: a finger that slides off the car before lifting still counts.</summary>
        public void OnPointerDown(PointerEventData eventData) => onTap?.Invoke(this);

        public void Shake()
        {
            StopMotion();
            motion = StartCoroutine(ShakeRoutine());
        }

        /// <summary>
        /// Flies to <paramref name="position"/>, ending at rest. It starts with the speed the car already has,
        /// so a car coming off the road or retargeted mid-flight never stops and restarts.
        /// Asking again for the place it is already flying to changes nothing.
        /// </summary>
        public void MoveTo(Vector2 position, float scale, float duration)
        {
            Home = position;
            if (flying && (flyTarget - position).sqrMagnitude < 0.25f) return;
            if (motion == null && (Rect.anchoredPosition - position).sqrMagnitude < 0.25f
                && Mathf.Abs(Rect.localScale.x - scale) < 0.001f) return;
            StopMotion();
            flying = true;
            flyTarget = position;
            motion = StartCoroutine(FlyRoutine(position, scale, duration));
        }

        /// <summary>Drives along <paramref name="points"/> at a steady speed, then flies on to <paramref name="flyTo"/> without stopping.</summary>
        public Coroutine Drive(List<Vector2> points, float unitsPerSecond, Vector2 flyTo, float flyScale, float flyTime, Action onRoadEnd)
        {
            StopMotion();
            motion = StartCoroutine(DriveRoutine(points, unitsPerSecond, flyTo, flyScale, flyTime, onRoadEnd));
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
            flying = false;
        }

        private void EndMotion()
        {
            motion = null;
            flying = false;
            velocity = Vector2.zero;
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
            EndMotion();
        }

        /// <summary>
        /// Cubic Hermite curve from the current place and speed to <paramref name="to"/> at rest:
        /// the speed is continuous where the flight begins, and eases out where it lands.
        /// </summary>
        private IEnumerator FlyRoutine(Vector2 to, float scale, float duration, float startTime = -1f)
        {
            Vector2 from = Rect.anchoredPosition;
            Vector2 v0 = Vector2.ClampMagnitude(velocity, MaxLaunchSpeed);
            float fromScale = Rect.localScale.x;
            Quaternion fromRot = Rect.localRotation;
            for (float t = startTime >= 0f ? startTime : Time.deltaTime; t < duration; t += Time.deltaTime)
            {
                float s = t / duration, s2 = s * s, s3 = s2 * s;
                Rect.anchoredPosition = (2f * s3 - 3f * s2 + 1f) * from + (s3 - 2f * s2 + s) * duration * v0
                                        + (-2f * s3 + 3f * s2) * to;
                velocity = ((6f * s2 - 6f * s) * from + (3f * s2 - 4f * s + 1f) * duration * v0
                            + (-6f * s2 + 6f * s) * to) / duration;
                float k = 1f - (1f - s) * (1f - s);
                Rect.localScale = Vector3.one * Mathf.Lerp(fromScale, scale, k);
                Rect.localRotation = Quaternion.Slerp(fromRot, Quaternion.identity, k);
                yield return null;
            }
            Rect.anchoredPosition = to;
            Rect.localScale = Vector3.one * scale;
            Rect.localRotation = Quaternion.identity;
            EndMotion();
        }

        /// <summary>
        /// Moves a fixed distance per frame along the whole path, carrying what is left over past each corner,
        /// so the speed is the same every frame. Then flies straight on into the tray.
        /// </summary>
        private IEnumerator DriveRoutine(List<Vector2> points, float unitsPerSecond, Vector2 flyTo, float flyScale,
                                         float flyTime, Action onRoadEnd)
        {
            Vector2 pos = Rect.anchoredPosition;
            Vector2 heading = Vector2.down;
            int next = 0;
            float leftover = 0f;
            while (next < points.Count)
            {
                yield return null;
                float step = unitsPerSecond * Time.deltaTime;
                while (step > 0f && next < points.Count)
                {
                    Vector2 delta = points[next] - pos;
                    float length = delta.magnitude;
                    if (length > 0.001f) heading = delta / length;
                    if (length <= step)
                    {
                        pos = points[next++];
                        step -= length;
                    }
                    else
                    {
                        pos += heading * step;
                        step = 0f;
                    }
                }
                Rect.anchoredPosition = pos;
                Rect.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, heading));
                velocity = heading * unitsPerSecond;
                leftover = step / unitsPerSecond;
            }
            onRoadEnd?.Invoke();
            Home = flyTo;
            flying = true;
            flyTarget = flyTo;
            // Run the flight inline, starting this very frame with the time the road did not use.
            var fly = FlyRoutine(flyTo, flyScale, flyTime, leftover);
            while (fly.MoveNext()) yield return fly.Current;
        }

        private IEnumerator VanishRoutine(float duration)
        {
            float from = Rect.localScale.x;
            Vector2 fromPos = Rect.anchoredPosition;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                // A car cleared while still flying in finishes the trip to its slot as it pops.
                Rect.anchoredPosition = Vector2.Lerp(fromPos, Home, Mathf.Min(1f, k * 3f));
                Rect.localScale = Vector3.one * from * (k < 0.3f ? 1f + k : 1.3f * (1f - (k - 0.3f) / 0.7f));
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class BoardView : MonoBehaviour
    {
        public event Action<CarView> CarTapped;

        public int Rows { get; private set; }
        public int Cols { get; private set; }
        public float CellSize { get; private set; }
        public float CarScale => CellSize * 0.92f / CarView.UnitSize;

        private RectTransform tiles;
        private RectTransform carLayer;
        private RectTransform propLayer;
        private Vector2 roadCenter;
        private readonly Dictionary<Car, CarView> cars = new Dictionary<Car, CarView>();
        private readonly Dictionary<(int, int), RectTransform> boxes = new Dictionary<(int, int), RectTransform>();
        private readonly Dictionary<int, TunnelSign> tunnels = new Dictionary<int, TunnelSign>();

        private sealed class TunnelSign
        {
            public RectTransform rect;
            public Text count;
            public int remaining;
        }

        public void Build(GameSession session, RectTransform carLayer, float cellSize, Vector2 roadCenter, float roadWidth)
        {
            this.carLayer = carLayer;
            CellSize = cellSize;
            this.roadCenter = roadCenter;
            var board = session.board;
            Rows = board.Rows;
            Cols = board.Cols;

            var root = (RectTransform)transform;
            tiles = Ui.Stretch(Ui.Rect("Tiles", root));
            propLayer = Ui.Stretch(Ui.Rect("Props", root));

            Ui.Image("RoadCurb", tiles, null, Palette.Curb, new Vector2(roadWidth, cellSize + 24f))
              .rectTransform.anchoredPosition = roadCenter;
            for (int pass = 0; pass < 2; pass++)
                for (int r = 0; r < Rows; r++)
                    for (int c = 0; c < Cols; c++)
                    {
                        if (board[r, c].type == CellType.Outside) continue;
                        float size = pass == 0 ? cellSize + 24f : cellSize + 1f;
                        var tile = Ui.Image(pass == 0 ? "Curb" : "Floor", tiles, null,
                                            pass == 0 ? Palette.Curb : Palette.Asphalt, new Vector2(size, size));
                        tile.rectTransform.anchoredPosition = CellPos(r, c);
                    }
            Ui.Image("Road", tiles, null, Palette.Asphalt, new Vector2(roadWidth, cellSize))
              .rectTransform.anchoredPosition = roadCenter;
            for (int c = 0; c < Cols; c++)
                if (board[Rows - 1, c].type != CellType.Outside)
                {
                    var joint = Ui.Image("Joint", tiles, null, Palette.Asphalt, new Vector2(cellSize + 1f, cellSize));
                    joint.rectTransform.anchoredPosition = (CellPos(Rows - 1, c) + ExitPos(c)) / 2f;
                }
            for (float x = -roadWidth / 2f + 40f; x < roadWidth / 2f; x += 90f)
                Ui.Image("Dash", tiles, null, new Color(1f, 1f, 1f, 0.5f), new Vector2(44f, 8f))
                  .rectTransform.anchoredPosition = new Vector2(x, roadCenter.y);

            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    var cell = board[r, c];
                    switch (cell.type)
                    {
                        case CellType.Car:
                            SpawnCar(cell.car, CellPos(r, c));
                            break;
                        case CellType.Box:
                            boxes[(r, c)] = MakeBox(r, c);
                            break;
                        case CellType.Tunnel:
                            tunnels[cell.tunnel.index] = MakeTunnel(r, c, cell.tunnel, session.TunnelRemaining(cell.tunnel.index));
                            break;
                    }
                }
        }

        public Vector2 CellPos(int row, int col)
        {
            float x = (col - (Cols - 1) / 2f) * CellSize;
            float y = roadCenter.y + (Rows - row) * CellSize;
            return new Vector2(x, y);
        }

        public Vector2 ExitPos(int col) => new Vector2(CellPos(Rows - 1, col).x, roadCenter.y);

        public CarView TakeCar(Car car)
        {
            if (!cars.TryGetValue(car, out var view)) return null;
            cars.Remove(car);
            view.Interactable = false;
            view.transform.SetAsLastSibling();
            return view;
        }

        public void ApplyEyes(HashSet<Car> withEyes)
        {
            foreach (var pair in cars) pair.Value.SetEyes(withEyes.Contains(pair.Key));
        }

        public void OpenBox(int row, int col, Car car)
        {
            if (boxes.TryGetValue((row, col), out var box))
            {
                boxes.Remove((row, col));
                StartCoroutine(PopAway(box));
            }
            var view = SpawnCar(car, CellPos(row, col));
            view.SetEyes(false);
            StartCoroutine(PopIn(view.Rect, CarScale));
        }

        public void ReleaseFromTunnel(Tunnel tunnel, Car car, int row, int col)
        {
            var view = SpawnCar(car, CellPos(row, col));
            view.SetEyes(false);
            if (tunnels.TryGetValue(tunnel.index, out var sign))
            {
                sign.remaining = Mathf.Max(0, sign.remaining - 1);
                sign.count.text = sign.remaining.ToString();
                view.Rect.anchoredPosition = sign.rect.anchoredPosition;
                view.Rect.SetAsFirstSibling();
                view.MoveTo(CellPos(row, col), CarScale, 0.2f);
            }
        }

        private CarView SpawnCar(Car car, Vector2 position)
        {
            var view = CarView.Create(carLayer, car, v => CarTapped?.Invoke(v));
            view.Place(position, CarScale);
            cars[car] = view;
            return view;
        }

        private RectTransform MakeBox(int r, int c)
        {
            var img = Ui.Image("Box", propLayer, Shapes.Rounded, Palette.Box, Vector2.one * CellSize * 0.88f);
            img.rectTransform.anchoredPosition = CellPos(r, c);
            Ui.Image("Inner", img.transform, Shapes.Rounded, Color.Lerp(Palette.Box, Color.white, 0.25f), Vector2.one * CellSize * 0.66f);
            Ui.Text("Mark", img.transform, "?", Mathf.RoundToInt(CellSize * 0.5f), Color.white, Vector2.one * CellSize);
            return img.rectTransform;
        }

        private TunnelSign MakeTunnel(int r, int c, Tunnel tunnel, int remaining)
        {
            var img = Ui.Image("Tunnel", propLayer, Shapes.Rounded, Palette.Tunnel, Vector2.one * CellSize * 0.92f);
            img.rectTransform.anchoredPosition = CellPos(r, c);
            var mouth = Ui.Image("Mouth", img.transform, Shapes.Rounded, new Color(0.15f, 0.12f, 0.25f), Vector2.one * CellSize * 0.55f);
            float angle = tunnel.dir switch { Dir.Up => 0f, Dir.Down => 180f, Dir.Left => 90f, _ => -90f };
            var arrowHolder = Ui.Rect("ArrowHolder", img.transform);
            arrowHolder.localRotation = Quaternion.Euler(0f, 0f, angle);
            var arrow = Ui.Image("Arrow", arrowHolder, Shapes.Triangle, Color.white, Vector2.one * CellSize * 0.3f);
            arrow.rectTransform.anchoredPosition = new Vector2(0f, CellSize * 0.3f);
            var count = Ui.Text("Count", mouth.transform, remaining.ToString(), Mathf.RoundToInt(CellSize * 0.36f),
                                Color.white, Vector2.one * CellSize);
            return new TunnelSign { rect = img.rectTransform, count = count, remaining = remaining };
        }

        private static IEnumerator PopIn(RectTransform rt, float scale)
        {
            const float duration = 0.2f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                if (rt == null) yield break;
                float k = t / duration;
                rt.localScale = Vector3.one * scale * (0.4f + 0.6f * k + Mathf.Sin(k * Mathf.PI) * 0.2f);
                yield return null;
            }
            if (rt != null) rt.localScale = Vector3.one * scale;
        }

        private static IEnumerator PopAway(RectTransform rt)
        {
            const float duration = 0.2f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                rt.localScale = Vector3.one * (1f + t / duration * 0.5f);
                foreach (var g in rt.GetComponentsInChildren<Graphic>())
                {
                    var color = g.color;
                    color.a = 1f - t / duration;
                    g.color = color;
                }
                yield return null;
            }
            Destroy(rt.gameObject);
        }
    }
}

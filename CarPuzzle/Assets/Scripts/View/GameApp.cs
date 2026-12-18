using System;
using System.Collections;
using CarMatch.Core;
using CarMatch.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class GameApp : MonoBehaviour
    {
        public const float ReferenceWidth = 1080f;

        public event Action<int> LevelStarted;
        public event Action<int> LevelWon;
        public event Action<int> LevelLost;

        public int LevelIndex { get; private set; } = -1;
        public SessionController Current { get; private set; }
        public LevelLadder Ladder => ladder;

        private LevelLadder ladder;
        private GameConfig config;
        private RectTransform root;
        private GameObject screen;
        private float width, height;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            ladder = LevelLadder.Load();
            config = GameConfig.Load();
            BuildCanvas();
        }

        private IEnumerator Start()
        {
            yield return null;
            ShowMenu();
        }

        private void BuildCanvas()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var bg = Ui.Image("Background", canvasGo.transform, null, Palette.Background, Vector2.zero);
            Ui.Stretch(bg.rectTransform);
            root = Ui.Stretch(Ui.Rect("Root", canvasGo.transform));
        }

        private void MeasureCanvas()
        {
            Canvas.ForceUpdateCanvases();
            var size = root.rect.size;
            width = size.x > 1f ? size.x : ReferenceWidth;
            height = size.y > 1f ? size.y : ReferenceWidth * Screen.height / Mathf.Max(1f, Screen.width);
            var safe = Screen.safeArea;
            topInset = (Screen.height - safe.yMax) * width / Mathf.Max(1f, Screen.width);
        }

        private float topInset;

        private void ClearScreen()
        {
            if (screen != null) Destroy(screen);
            screen = null;
            Current = null;
        }

        public void ShowMenu()
        {
            ClearScreen();
            MeasureCanvas();
            LevelIndex = -1;
            var rt = Ui.Stretch(Ui.Rect("LevelSelect", root));
            screen = rt.gameObject;

            var title = Ui.Text("Title", rt, "Car Match", 120, Color.white, new Vector2(width, 200f));
            title.rectTransform.anchoredPosition = new Vector2(0f, height / 2f - topInset - 260f);
            var sub = Ui.Text("Subtitle", rt, "Traffic Puzzle", 60, new Color(1f, 0.9f, 0.4f), new Vector2(width, 100f));
            sub.rectTransform.anchoredPosition = new Vector2(0f, height / 2f - topInset - 380f);

            // The level list scrolls, so any number of levels in the ladder fits on any screen.
            const float rowStep = 190f, buttonHeight = 150f;
            float listTop = height / 2f - topInset - 450f;
            float listBottom = -height / 2f + 60f;
            var viewport = Ui.Rect("LevelList", rt);
            viewport.sizeDelta = new Vector2(width, listTop - listBottom);
            viewport.anchoredPosition = new Vector2(0f, (listTop + listBottom) / 2f);
            viewport.gameObject.AddComponent<RectMask2D>();
            var hitArea = viewport.gameObject.AddComponent<Image>();
            hitArea.color = Color.clear;

            int count = ladder != null ? ladder.Count : 0;
            var content = Ui.Rect("Content", viewport);
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(width, Mathf.Max(0f, count * rowStep - (rowStep - buttonHeight)) + 40f);
            content.anchoredPosition = Vector2.zero;

            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 40f;

            for (int i = 0; i < count; i++)
            {
                int index = i;
                var entry = ladder[i];
                string label = $"Level {i + 1}";
                var button = Ui.Button("Level" + (i + 1), content, label, new Vector2(620f, buttonHeight), Palette.ButtonGreen, 60,
                                       () => StartLevel(index));
                var buttonRt = (RectTransform)button.transform;
                buttonRt.anchorMin = buttonRt.anchorMax = new Vector2(0.5f, 1f);
                buttonRt.anchoredPosition = new Vector2(0f, -20f - buttonHeight / 2f - i * rowStep);
                var info = Ui.Text("Info", button.transform, $"{entry.colorCount} colors", 30, new Color(1f, 1f, 1f, 0.85f),
                                   new Vector2(300f, 40f));
                info.rectTransform.anchoredPosition = new Vector2(220f, -52f);
            }
        }

        public void StartLevel(int index)
        {
            if (ladder == null || config == null || index < 0 || index >= ladder.Count)
            {
                Debug.LogError($"Cannot start level index {index}");
                ShowMenu();
                return;
            }
            var level = ladder[index].level;
            var errors = level != null ? level.Validate() : null;
            if (level == null || errors.Count > 0)
            {
                Debug.LogError($"Level {index + 1} is invalid: {(level == null ? "missing LevelData" : string.Join("; ", errors))}");
                ShowMenu();
                return;
            }

            ClearScreen();
            MeasureCanvas();
            LevelIndex = index;
            var session = level.CreateSession(config.trayCapacity);

            var rt = Ui.Stretch(Ui.Rect("Play", root));
            screen = rt.gameObject;

            float top = height / 2f - topInset - 30f;
            var hud = Hud.Create(rt, width, top, ShowMenu, () => StartLevel(LevelIndex));
            hud.SetLevel(index + 1);

            int capacity = session.tray.capacity;
            float slot = Mathf.Min(140f, (width - 100f) / capacity);
            float trayY = -height / 2f + 230f;
            float trayTop = trayY + slot / 2f + 18f;

            int rows = session.board.Rows, cols = session.board.Cols;
            float regionBottom = trayTop + 50f;
            float regionTop = top - Hud.Height - 40f;
            float available = regionTop - regionBottom;
            float cell = Mathf.Min(150f, (width - 80f) / cols, available / (rows + 1));
            float spare = available - (rows + 1) * cell;
            float roadY = regionBottom + cell / 2f + spare * 0.5f;

            var boardRt = Ui.Stretch(Ui.Rect("Board", rt));
            var trayRt = Ui.Stretch(Ui.Rect("Tray", rt));
            var carLayer = Ui.Stretch(Ui.Rect("Cars", rt));
            hud.transform.SetAsLastSibling();

            var board = boardRt.gameObject.AddComponent<BoardView>();
            board.Build(session, carLayer, cell, new Vector2(0f, roadY), width);
            var tray = trayRt.gameObject.AddComponent<TrayView>();
            tray.Build(capacity, new Vector2(0f, trayY), slot);

            Current = rt.gameObject.AddComponent<SessionController>();
            Current.Finished += phase => OnFinished(rt, phase);
            Current.Begin(session, board, tray);
            LevelStarted?.Invoke(index);
        }

        private void OnFinished(RectTransform playRoot, GamePhase phase)
        {
            int index = LevelIndex;
            if (phase == GamePhase.Won)
            {
                LevelWon?.Invoke(index);
                bool hasNext = index + 1 < ladder.Count;
                ResultPanel.ShowWin(playRoot, index + 1, hasNext, () => StartLevel(index + 1), ShowMenu);
            }
            else
            {
                LevelLost?.Invoke(index);
                ResultPanel.ShowLose(playRoot, index + 1, () => StartLevel(index), ShowMenu);
            }
        }
    }
}

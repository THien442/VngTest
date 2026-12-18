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
        private Canvas canvas;
        private RectTransform safeRoot, logo, viewport, world;
        private Hud hud;
        private BoardView board;
        private TrayView tray;
        private GameObject result;
        private Rect lastSafe;
        private Vector2 lastSize;
        private float lastScale;
        private int rows, maxRows, maxCols, capacity;
        private const float Cell = 150;
        private const float Row = 244;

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
            canvas = canvasGo.AddComponent<Canvas>();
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

        private void LateUpdate()
        {
            if (!screen) return;
            var size = root.rect.size;
            var safe = Screen.safeArea;
            float scale = canvas.scaleFactor;
            if (size != lastSize || safe != lastSafe || scale != lastScale) RefreshLayout();
        }

        private void RefreshLayout()
        {
            Canvas.ForceUpdateCanvases();
            lastSize = root.rect.size;
            lastSafe = Screen.safeArea;
            lastScale = canvas.scaleFactor;
            var pixels = canvas.pixelRect;
            if (pixels.width <= 0 || pixels.height <= 0 || lastSafe.width <= 0 || lastSafe.height <= 0) return;
            var low = Vector2.Max(Vector2.zero, lastSafe.min - pixels.min);
            var high = Vector2.Min(pixels.size, lastSafe.max - pixels.min);
            if (high.x <= low.x || high.y <= low.y) return;
            var factor = lastSize / pixels.size;
            Layout(Rect.MinMaxRect(low.x * factor.x, low.y * factor.y, high.x * factor.x, high.y * factor.y),
                   48 * Density() * factor.x);
        }

        private static float Density()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            using var resources = activity.Call<AndroidJavaObject>("getResources");
            using var metrics = resources.Call<AndroidJavaObject>("getDisplayMetrics");
            return metrics.Get<float>("density");
#else
            return Screen.dpi >= 120 ? Screen.dpi / 160f : Screen.width / 360f;
#endif
        }

        private void Layout(Rect safe, float touch)
        {
            float w = safe.width, h = safe.height;
            safeRoot.sizeDelta = safe.size;
            safeRoot.anchoredPosition = safe.center - root.rect.size / 2;
            if (LevelIndex < 0)
            {
                float logoH = Mathf.Min(663 * w / ReferenceWidth, h * .36f);
                logo.sizeDelta = new Vector2(logoH * ReferenceWidth / 663, logoH);
                logo.anchoredPosition = Vector2.up * ((h - logoH) / 2);
                float scale = Mathf.Min(w / ReferenceWidth, Mathf.Max(h / 1720, touch / Row));
                float fitAll = (h - logoH - 12) / (viewport.GetComponent<ScrollRect>().content.sizeDelta.y);
                if (fitAll >= .95f * scale && fitAll * Row >= touch) scale = Mathf.Min(scale, fitAll);
                viewport.localScale = Vector3.one * scale;
                viewport.sizeDelta = new Vector2(ReferenceWidth, (h - logoH - 12) / scale);
                viewport.anchoredPosition = Vector2.up * (6 - logoH / 2);
                return;
            }

            float top = h / 2 - hud.Layout(w, h, touch);
            bool compact = h < 1250;
            // One pitch for the entire ladder, including the road and the tray.
            float gap = compact ? 16 : 28;
            float margin = Mathf.Clamp((h - 1350) * .17f, compact ? 10 : 18, 135);
            float cell = Mathf.Min(Cell, (w - 48) / maxCols, (w - 24) / (capacity + .30f),
                                   (top + h / 2 - margin - 2 * gap) / (maxRows + 1 + 1.32f));
            float trayY = -h / 2 + cell * .66f + margin;
            float bottom = trayY + cell * .66f + gap;
            float zoom = Mathf.Max(.01f, cell / Cell);
            float road = (bottom + top - rows * cell) * .5f;
            world.localScale = Vector3.one * zoom;
            world.anchoredPosition = Vector2.up * road;
            board.SetTouchSize(touch / zoom);
            tray.Layout((trayY - road) / zoom, Cell);
            if (result)
            {
                var fit = (RectTransform)result.transform.Find("Fit");
                fit.anchoredPosition = safeRoot.anchoredPosition;
                fit.localScale = Vector3.one * Mathf.Min(w / 960, h / 880, 1);
            }
        }

        [SerializeField] private bool unlockAllLevelsForTesting = true;
        private const string UnlockedKey = "CarMatch.UnlockedCount";
        private static int UnlockedCount => Mathf.Max(3, PlayerPrefs.GetInt(UnlockedKey, 3));

        private void ClearScreen()
        {
            if (screen != null)
            {
                screen.SetActive(false);
                Destroy(screen);
            }
            result = null;
            screen = null;
            Current = null;
        }

        public void ShowMenu()
        {
            ClearScreen();
            LevelIndex = -1;
            var rt = Ui.Stretch(Ui.Rect("LevelSelect", root));
            screen = rt.gameObject;

            safeRoot = Ui.Rect("Safe", rt);
            logo = Ui.Image("Logo", safeRoot, ArcadeArt.Slice("Home", 1, 1, 1078, 662), Color.white, Vector2.zero).rectTransform;
            viewport = Ui.Rect("LevelList", safeRoot);
            viewport.gameObject.AddComponent<RectMask2D>();
            var hitArea = viewport.gameObject.AddComponent<Image>();
            hitArea.color = Color.clear;

            int count = ladder != null ? ladder.Count : 0;
            var content = Ui.Rect("Content", viewport);
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(ReferenceWidth, count * Row + 20f);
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
                bool open = unlockAllLevelsForTesting || i < UnlockedCount;
                var row = Ui.Image("Level" + (i + 1), content, null, Color.clear, new Vector2(ReferenceWidth, Row));
                row.rectTransform.anchorMin = row.rectTransform.anchorMax = new Vector2(.5f, 1f);
                row.rectTransform.anchoredPosition = new Vector2(0, -(i + .5f) * Row);
                ArcadeArt.HomeRow(row.transform, i + 1, open);
                var button = Ui.Bind(row, () => StartLevel(index));
                button.interactable = open;
                if (!open) button.onClick.RemoveAllListeners();
            }
            RefreshLayout();
            StartCoroutine(Ui.Reveal(rt.gameObject.AddComponent<CanvasGroup>()));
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
            LevelIndex = index;
            var session = level.CreateSession(config.trayCapacity);

            var rt = Ui.Stretch(Ui.Rect("Play", root));
            screen = rt.gameObject;
            Ui.Stretch(Ui.Image("Backdrop", rt, Shapes.Checkers, Color.white, Vector2.zero).rectTransform);

            safeRoot = Ui.Rect("Safe", rt);
            rows = session.board.Rows;
            maxRows = rows;
            maxCols = session.board.Cols;
            for (int i = 0; i < ladder.Count; i++)
            {
                var grid = ladder[i].level?.grid;
                if (grid == null || grid.Length == 0) continue;
                maxRows = Mathf.Max(maxRows, grid.Length);
                maxCols = Mathf.Max(maxCols, grid[0]?.Length ?? 0);
            }
            capacity = session.tray.capacity;
            // Drive paths and car positions stay in board coordinates across resizes.
            world = Ui.Rect("World", safeRoot);
            var boardRt = Ui.Stretch(Ui.Rect("Board", world));
            var trayRt = Ui.Rect("Tray", world);
            var carLayer = Ui.Stretch(Ui.Rect("Cars", world));
            hud = Hud.Create(safeRoot, index + 1, ShowMenu, () => StartLevel(LevelIndex));
            board = boardRt.gameObject.AddComponent<BoardView>();
            board.Build(session, carLayer, Cell, Vector2.zero, 3240);
            tray = trayRt.gameObject.AddComponent<TrayView>();
            tray.Build(capacity, Vector2.zero, 140);
            RefreshLayout();
            StartCoroutine(Ui.Reveal(rt.gameObject.AddComponent<CanvasGroup>()));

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
                if (!unlockAllLevelsForTesting && index + 1 == UnlockedCount && index + 1 < ladder.Count)
                {
                    PlayerPrefs.SetInt(UnlockedKey, index + 2);
                    PlayerPrefs.Save();
                }
                LevelWon?.Invoke(index);
                bool hasNext = index + 1 < ladder.Count;
                result = ResultPanel.ShowWin(playRoot, index + 1, hasNext, () => StartLevel(hasNext ? index + 1 : index), ShowMenu);
            }
            else
            {
                LevelLost?.Invoke(index);
                result = ResultPanel.ShowLose(playRoot, index + 1, () => StartLevel(index), ShowMenu);
            }
            RefreshLayout();
        }
    }
}

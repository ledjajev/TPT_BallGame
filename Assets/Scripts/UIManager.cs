using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Builds all UI panels at runtime and responds to GameManager events.
/// Supports infinite levels — no TotalLevels reference anywhere.
/// </summary>
public class UIManager : MonoBehaviour
{
    GameManager gm;

    TMP_Text coinsHUD;
    TMP_Text levelHUD;
    TMP_Text levelCompleteTitle;
    TMP_Text goalHint;

    GameObject pausePanel;
    GameObject levelCompletePanel;
    GameObject gameOverPanel;

    void Start()
    {
        gm = GameManager.Instance;
        BuildCanvas();
        gm.OnStateChanged += HandleStateChanged;
        gm.OnCoinsChanged += HandleCoinsChanged;
        RefreshCoins(gm.CoinsCollected, gm.CoinsTotal);
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.OnStateChanged -= HandleStateChanged;
        gm.OnCoinsChanged -= HandleCoinsChanged;
    }

    // ── Event handlers ─────────────────────────────────────────────────────

    void HandleStateChanged(GameManager.GameState state)
    {
        pausePanel.SetActive(state        == GameManager.GameState.Paused);
        levelCompletePanel.SetActive(state == GameManager.GameState.LevelComplete);
        gameOverPanel.SetActive(state      == GameManager.GameState.GameOver);

        if (state == GameManager.GameState.LevelComplete)
            levelCompleteTitle.text = $"LEVEL {gm.CurrentLevel}\nCOMPLETE!";
    }

    void HandleCoinsChanged(int collected, int total)
    {
        RefreshCoins(collected, total);
    }

    void RefreshCoins(int collected, int total)
    {
        if (coinsHUD  != null) coinsHUD.text = $"Coins: {collected} / {total}";
        if (goalHint  != null) goalHint.gameObject.SetActive(collected >= total);
    }

    // ── Canvas ─────────────────────────────────────────────────────────────

    void BuildCanvas()
    {
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasGO.AddComponent<GraphicRaycaster>();

        BuildHUD(canvasGO);
        pausePanel         = BuildPausePanel(canvasGO);
        levelCompletePanel = BuildLevelCompletePanel(canvasGO);
        gameOverPanel      = BuildGameOverPanel(canvasGO);

        pausePanel.SetActive(false);
        levelCompletePanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    // ── HUD ────────────────────────────────────────────────────────────────

    void BuildHUD(GameObject canvas)
    {
        var hud = Panel(canvas, "HUD", Color.clear);
        Stretch(hud);

        // Level – top-left
        levelHUD = Txt(hud, $"LEVEL {gm.CurrentLevel}", 30, Color.white,
            new Vector2(0,1), new Vector2(0,1), new Vector2(14,-14), new Vector2(220,44));

        // Coins – top-right
        coinsHUD = Txt(hud, "Coins: 0 / 0", 28, new Color(1f,0.9f,0.2f),
            new Vector2(1,1), new Vector2(1,1), new Vector2(-14,-14), new Vector2(240,44));
        coinsHUD.alignment = TextAlignmentOptions.Right;

        // "Reach the portal" hint – top-centre, hidden until all coins done
        goalHint = Txt(hud, "REACH THE PORTAL!", 26, new Color(0.2f,1f,0.5f),
            new Vector2(0.5f,1), new Vector2(0.5f,1), new Vector2(0,-14), new Vector2(400,44));
        goalHint.alignment = TextAlignmentOptions.Center;
        goalHint.fontStyle = FontStyles.Bold;
        goalHint.gameObject.SetActive(false);

        // Controls – bottom-centre
        Txt(hud, "WASD: Move   |   ESC: Pause   |   R: Restart", 18,
            new Color(0.75f,0.75f,0.75f,0.7f),
            new Vector2(0.5f,0), new Vector2(0.5f,0), new Vector2(0,18), new Vector2(640,30));
    }

    // ── Pause panel ────────────────────────────────────────────────────────

    GameObject BuildPausePanel(GameObject canvas)
    {
        var overlay = Overlay(canvas, "PausePanel", new Color(0,0,0,0.72f));
        var box     = Box(overlay, 320, 300);

        Txt(box, "PAUSED", 52, Color.white,
            new Vector2(0.5f,1), new Vector2(0.5f,1),
            new Vector2(0,-28), new Vector2(280,64))
            .alignment = TextAlignmentOptions.Center;

        Btn(box, "Resume",       "RESUME",        new Vector2(0,-130), () => gm.TogglePause());
        Btn(box, "RestartLevel", "RESTART LEVEL", new Vector2(0,-192), () => gm.RestartLevel());
        Btn(box, "Quit",         "QUIT",          new Vector2(0,-254), () => gm.QuitGame(),
            new Color(0.45f,0.1f,0.1f));

        return overlay;
    }

    // ── Level complete panel ───────────────────────────────────────────────

    GameObject BuildLevelCompletePanel(GameObject canvas)
    {
        var overlay = Overlay(canvas, "LevelCompletePanel", new Color(0,0.15f,0.06f,0.80f));
        var box     = Box(overlay, 360, 300);

        levelCompleteTitle = Txt(box, "LEVEL COMPLETE!", 42, new Color(0.2f,1f,0.45f),
            new Vector2(0.5f,1), new Vector2(0.5f,1),
            new Vector2(0,-28), new Vector2(340,80));
        levelCompleteTitle.alignment = TextAlignmentOptions.Center;

        Btn(box, "NextLevel", "NEXT LEVEL →", new Vector2(0,-148),
            () => gm.NextLevel(), new Color(0.08f,0.5f,0.18f));
        Btn(box, "MainMenu",  "RESTART GAME", new Vector2(0,-210),
            () => gm.RestartGame());

        return overlay;
    }

    // ── Game over panel ────────────────────────────────────────────────────

    GameObject BuildGameOverPanel(GameObject canvas)
    {
        var overlay = Overlay(canvas, "GameOverPanel", new Color(0.2f,0,0,0.78f));
        var box     = Box(overlay, 320, 290);

        Txt(box, "GAME OVER", 52, new Color(1f,0.2f,0.1f),
            new Vector2(0.5f,1), new Vector2(0.5f,1),
            new Vector2(0,-28), new Vector2(290,64))
            .alignment = TextAlignmentOptions.Center;

        Txt(box, "You hit a danger zone!", 20, new Color(1f,0.55f,0.5f),
            new Vector2(0.5f,1), new Vector2(0.5f,1),
            new Vector2(0,-102), new Vector2(280,30))
            .alignment = TextAlignmentOptions.Center;

        Btn(box, "Retry", "TRY AGAIN", new Vector2(0,-160),
            () => gm.RestartLevel(), new Color(0.55f,0.08f,0.05f));
        Btn(box, "Quit",  "QUIT",      new Vector2(0,-222),
            () => gm.QuitGame());

        return overlay;
    }

    // ── UI helpers ─────────────────────────────────────────────────────────

    GameObject Panel(GameObject parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<Image>().color = color;
        return go;
    }

    GameObject Overlay(GameObject parent, string name, Color color)
    {
        var p = Panel(parent, name, color);
        Stretch(p);
        return p;
    }

    GameObject Box(GameObject parent, float w, float h)
    {
        var go = new GameObject("Box");
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<Image>().color = new Color(0.04f, 0.04f, 0.10f, 0.92f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin      = new Vector2(0.5f, 0.5f);
        rt.anchorMax      = new Vector2(0.5f, 0.5f);
        rt.pivot          = new Vector2(0.5f, 0.5f);
        rt.sizeDelta      = new Vector2(w, h);
        rt.anchoredPosition = Vector2.zero;
        return go;
    }

    TMP_Text Txt(GameObject parent, string text, int fontSize, Color color,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent.transform, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text     = text;
        t.fontSize = fontSize;
        t.color    = color;
        var rt = t.GetComponent<RectTransform>();
        rt.anchorMin      = anchor;
        rt.anchorMax      = anchor;
        rt.pivot          = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta      = size;
        return t;
    }

    void Btn(GameObject parent, string name, string label, Vector2 pos,
        System.Action action, Color? bg = null)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = bg ?? new Color(0.12f, 0.12f, 0.30f, 1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var cols = btn.colors;
        cols.highlightedColor = new Color(0.25f, 0.25f, 0.55f);
        cols.pressedColor     = new Color(0.05f, 0.05f, 0.12f);
        btn.colors = cols;

        btn.onClick.AddListener(() => action());

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin      = new Vector2(0.5f, 0.5f);
        rt.anchorMax      = new Vector2(0.5f, 0.5f);
        rt.pivot          = new Vector2(0.5f, 0.5f);
        rt.sizeDelta      = new Vector2(230, 46);
        rt.anchoredPosition = pos;

        var lGO = new GameObject("Label");
        lGO.transform.SetParent(go.transform, false);
        var lt  = lGO.AddComponent<TextMeshProUGUI>();
        lt.text      = label;
        lt.fontSize  = 22;
        lt.color     = Color.white;
        lt.fontStyle = FontStyles.Bold;
        lt.alignment = TextAlignmentOptions.Center;
        var lrt = lt.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.sizeDelta = Vector2.zero;
    }

    void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin      = Vector2.zero;
        rt.anchorMax      = Vector2.one;
        rt.sizeDelta      = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }
}

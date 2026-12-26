using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameObject menu, hud, gameOver;
    Text hudText, finalText;
    Font font;

    public void Build(GameManager gm)
    {
        font = Resources.GetBuiltinResource<Font>(
#if UNITY_2022_2_OR_NEWER
            "LegacyRuntime.ttf");
#else
            "Arial.ttf");
#endif
        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        if (EventSystem.current == null && GameObject.Find("EventSystem") == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_LEGACY_INPUT_MANAGER
            es.AddComponent<StandaloneInputModule>();
#else
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
#endif
        }

        menu = Panel(canvas.transform, new Color(0, 0, 0, 0.55f));
        Label(menu, "ZOMBIE TSUNAMI 3D", 72, 160, Color.green);
        Label(menu, "A/D atau panah: gerak   |   Spasi/W: lompat", 26, 70, Color.white);
        Button(menu, "PLAY", -30, gm.StartGame);
        Button(menu, "EXIT", -120, gm.ExitGame);

        hud = Panel(canvas.transform, Color.clear);
        hudText = Label(hud, "", 34, 310, Color.white);

        gameOver = Panel(canvas.transform, new Color(0.2f, 0, 0, 0.7f));
        Label(gameOver, "GAME OVER", 72, 160, Color.red);
        finalText = Label(gameOver, "", 36, 60, Color.white);
        Button(gameOver, "RESTART", -40, gm.Restart);
        Button(gameOver, "MAIN MENU", -130, gm.ShowMenu);
    }

    public void Show(GameState state)
    {
        menu.SetActive(state == GameState.Menu);
        hud.SetActive(state == GameState.Playing);
        gameOver.SetActive(state == GameState.GameOver);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    public void UpdateHud(int score, int zombies)
    {
        hudText.text = "Skor: " + score + "     Zombie: " + zombies;
        finalText.text = "Skor Akhir: " + score;
    }

    RectTransform Rect(string name, Transform parent, Vector2 size, float y)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.sizeDelta = size;
        r.anchoredPosition = new Vector2(0, y);
        return r;
    }

    GameObject Panel(Transform parent, Color color)
    {
        var r = Rect("Panel", parent, Vector2.zero, 0);
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        var img = r.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return r.gameObject;
    }

    Text Label(GameObject parent, string value, int size, float y, Color color)
    {
        var t = Rect("Text", parent.transform, new Vector2(1100, 100), y).gameObject.AddComponent<Text>();
        t.font = font;
        t.text = value;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        return t;
    }

    void Button(GameObject parent, string caption, float y, UnityAction action)
    {
        var r = Rect(caption, parent.transform, new Vector2(300, 70), y);
        var img = r.gameObject.AddComponent<Image>();
        img.color = new Color(0.2f, 0.65f, 0.2f);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(action);
        Label(r.gameObject, caption, 32, 0, Color.white);
    }
}

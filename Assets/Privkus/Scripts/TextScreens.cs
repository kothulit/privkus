using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public enum TextScreenKind
{
    None,
    Warning,
    Title,
    Quote,
    Hint,
    Tablet,
    Console
}

public class TextScreens : MonoBehaviour
{
    [SerializeField] GameObject consoleRoot;

    public TextScreenKind Current { get; private set; }
    public string Message { get; private set; }
    public bool HasPicture { get; private set; }

    GameObject fullScreen;
    Text fullScreenText;
    GameObject confirmButton;
    GameObject exitButton;
    GameObject hintRoot;
    Text hintText;
    GameObject tabletRoot;
    Text tabletText;
    Image tabletImage;
    Text consoleText;
    bool built;
    float hintLeft;

    public const string ControlHint = "AWSD - перемещение. E - использовать";
    const float HintSeconds = 5f;

    public void Build(UnityEngine.Events.UnityAction confirm, UnityEngine.Events.UnityAction exit)
    {
        if (built)
            return;

        built = true;
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        var font = Font.CreateDynamicFontFromOSFont("Arial", 64);
        BuildWarning(font, confirm, exit);
        BuildHint(font);
        BuildTablet(font);
        PrepareConsole(font);
        Hide();
    }

    void Update()
    {
        AdvanceHint(Time.deltaTime);
    }

    void AdvanceHint(float seconds)
    {
        if (hintLeft <= 0f)
            return;

        hintLeft -= seconds;
        if (hintLeft > 0f)
            return;

        hintLeft = 0f;
        if (hintRoot != null && hintText != null && hintText.text == ControlHint)
        {
            hintRoot.SetActive(false);
            if (Current == TextScreenKind.Hint)
            {
                Current = TextScreenKind.None;
                Message = "";
            }
        }
    }

    public void ShowControlHint()
    {
        ShowHint(ControlHint);
        hintLeft = HintSeconds;
    }

    public void ShowWarning(string message)
    {
        HideOverlays();
        Current = TextScreenKind.Warning;
        Message = message;
        HasPicture = false;
        fullScreen.SetActive(true);
        fullScreenText.text = message;
        confirmButton.SetActive(true);
        exitButton.SetActive(true);
    }

    public void ShowTitle(string message)
    {
        ShowCentered(TextScreenKind.Title, message);
    }

    public void ShowQuote(string message)
    {
        ShowCentered(TextScreenKind.Quote, message);
    }

    public void ShowHint(string message)
    {
        fullScreen.SetActive(false);
        Current = TextScreenKind.Hint;
        Message = message;
        HasPicture = false;
        hintRoot.SetActive(true);
        hintText.text = message;
    }

    public void ShowTablet(string message, Sprite picture)
    {
        fullScreen.SetActive(false);
        Current = TextScreenKind.Tablet;
        Message = message;
        HasPicture = picture != null;
        tabletRoot.SetActive(true);
        tabletText.text = message;
        tabletImage.sprite = picture;
        tabletImage.gameObject.SetActive(picture != null);
    }

    public void ShowConsole(string message)
    {
        if (consoleRoot == null)
            return;

        Current = TextScreenKind.Console;
        Message = message;
        HasPicture = false;
        consoleRoot.SetActive(true);
        consoleText.text = message;
    }

    public void HideTablet()
    {
        if (tabletRoot != null)
            tabletRoot.SetActive(false);
        if (Current == TextScreenKind.Tablet)
        {
            Current = TextScreenKind.None;
            Message = "";
            HasPicture = false;
        }
    }

    public void Hide()
    {
        Current = TextScreenKind.None;
        Message = "";
        HasPicture = false;
        hintLeft = 0f;
        if (fullScreen != null)
            fullScreen.SetActive(false);
        HideOverlays();
    }

    void ShowCentered(TextScreenKind kind, string message)
    {
        HideOverlays();
        Current = kind;
        Message = message;
        HasPicture = false;
        fullScreen.SetActive(true);
        fullScreenText.text = message;
        confirmButton.SetActive(false);
        exitButton.SetActive(false);
    }

    void HideOverlays()
    {
        if (hintRoot != null)
            hintRoot.SetActive(false);
        if (tabletRoot != null)
            tabletRoot.SetActive(false);
        if (consoleRoot != null)
            consoleRoot.SetActive(false);
    }

    void BuildWarning(Font font, UnityEngine.Events.UnityAction confirm, UnityEngine.Events.UnityAction exit)
    {
        var canvas = CreateOverlay("WarningCanvas", 20);
        fullScreen = CreateStretch("Warning", canvas.transform);
        var background = fullScreen.AddComponent<Image>();
        background.color = Color.black;

        var labelObject = CreateStretch("Label", fullScreen.transform);
        var labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.offsetMin = new Vector2(160f, 280f);
        labelRect.offsetMax = new Vector2(-160f, -160f);
        fullScreenText = labelObject.AddComponent<Text>();
        fullScreenText.font = font;
        fullScreenText.fontSize = 64;
        fullScreenText.alignment = TextAnchor.MiddleCenter;
        fullScreenText.color = Color.white;
        fullScreenText.horizontalOverflow = HorizontalWrapMode.Wrap;
        fullScreenText.verticalOverflow = VerticalWrapMode.Overflow;

        confirmButton = CreateButton("Мне есть 18", font, new Vector2(0f, 220f), confirm);
        exitButton = CreateButton("Выйти", font, new Vector2(0f, 100f), exit);
        fullScreen.SetActive(false);
    }

    void BuildHint(Font font)
    {
        var canvas = CreateOverlay("HintCanvas", 10);
        hintRoot = new GameObject("Hint");
        hintRoot.transform.SetParent(canvas.transform, false);
        var rect = hintRoot.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(1400f, 64f);
        rect.anchoredPosition = new Vector2(0f, 72f);
        hintText = hintRoot.AddComponent<Text>();
        hintText.font = font;
        hintText.fontSize = 32;
        hintText.alignment = TextAnchor.MiddleCenter;
        hintText.color = Color.white;
        hintText.horizontalOverflow = HorizontalWrapMode.Wrap;
        hintText.raycastTarget = false;
        hintRoot.SetActive(false);
    }

    void BuildTablet(Font font)
    {
        var canvas = CreateOverlay("TabletCanvas", 10);
        tabletRoot = CreateStretch("Tablet", canvas.transform);
        var pictureObject = new GameObject("Picture");
        pictureObject.transform.SetParent(tabletRoot.transform, false);
        var pictureRect = pictureObject.AddComponent<RectTransform>();
        pictureRect.anchorMin = new Vector2(0.5f, 0.5f);
        pictureRect.anchorMax = new Vector2(0.5f, 0.5f);
        pictureRect.pivot = new Vector2(0.5f, 0f);
        pictureRect.sizeDelta = new Vector2(420f, 240f);
        pictureRect.anchoredPosition = new Vector2(0f, 24f);
        tabletImage = pictureObject.AddComponent<Image>();
        tabletImage.color = Color.white;
        tabletImage.preserveAspect = true;
        tabletImage.raycastTarget = false;
        pictureObject.SetActive(false);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(tabletRoot.transform, false);
        var labelRect = labelObject.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0.5f);
        labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.sizeDelta = new Vector2(900f, 180f);
        labelRect.anchoredPosition = new Vector2(0f, -8f);
        tabletText = labelObject.AddComponent<Text>();
        tabletText.font = font;
        tabletText.fontSize = 36;
        tabletText.alignment = TextAnchor.MiddleCenter;
        tabletText.color = Color.white;
        tabletText.horizontalOverflow = HorizontalWrapMode.Wrap;
        tabletText.verticalOverflow = VerticalWrapMode.Overflow;
        tabletText.raycastTarget = false;
        tabletRoot.SetActive(false);
    }

    void PrepareConsole(Font font)
    {
        if (consoleRoot == null)
            return;

        consoleText = consoleRoot.GetComponentInChildren<Text>(true);
        if (consoleText == null)
            return;

        consoleText.font = font;
        consoleText.fontSize = 36;
        consoleText.alignment = TextAnchor.MiddleCenter;
        consoleText.color = Color.white;
        consoleText.horizontalOverflow = HorizontalWrapMode.Wrap;
        consoleText.verticalOverflow = VerticalWrapMode.Overflow;
        consoleText.raycastTarget = false;
    }

    GameObject CreateButton(string caption, Font font, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var buttonObject = new GameObject(caption);
        buttonObject.transform.SetParent(fullScreen.transform, false);
        var rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(520f, 80f);
        rect.anchoredPosition = position;
        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.15f, 0.15f, 0.15f);
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        var textObject = CreateStretch("Text", buttonObject.transform);
        var text = textObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 36;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = caption;
        return buttonObject;
    }

    static Canvas CreateOverlay(string name, int order)
    {
        var canvasObject = new GameObject(name);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    static GameObject CreateStretch(string name, Transform parent)
    {
        var item = new GameObject(name);
        item.transform.SetParent(parent, false);
        var rect = item.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return item;
    }
}

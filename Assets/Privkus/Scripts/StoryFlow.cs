using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public enum StoryBlock
{
    AgeGate,
    FirstStation,
    Title,
    Kitchen,
    Hangar,
    SecondStation,
    Quotes
}

public class StoryFlow : MonoBehaviour
{
    const float StationSeconds = 3f;
    const float TitleSeconds = 3f;
    const float QuoteSeconds = 5f;
    const float FadeSeconds = 1f;

    [SerializeField] bool showStory;
    [SerializeField] Camera playerCamera;
    [SerializeField] Camera stationCamera;

    public StoryBlock Current { get; private set; }

    PlayerController controller;
    PlayerInteractor interactor;
    GameObject panel;
    Image cover;
    Text label;
    GameObject confirmButton;
    GameObject exitButton;
    Coroutine timer;
    StoryBlock nextBlock;
    float fadeFrom;
    float fadeElapsed;
    bool closing;
    bool opening;

    void Awake()
    {
        var player = GameObject.Find("Player");
        if (player == null)
            return;

        controller = player.GetComponent<PlayerController>();
        interactor = player.GetComponent<PlayerInteractor>();
        BuildUi();
    }

    void Start()
    {
        if (showStory)
            Enter(StoryBlock.AgeGate);
        else
            Enter(StoryBlock.Kitchen);
    }

    public void CompleteCurrent()
    {
        if (Current == StoryBlock.Quotes || closing || opening)
            return;

        BeginTransition(Current + 1);
    }

    public void ConfirmAge()
    {
        if (Current == StoryBlock.AgeGate && !closing && !opening)
            BeginTransition(StoryBlock.FirstStation);
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void BeginTransition(StoryBlock block)
    {
        nextBlock = block;
        fadeFrom = cover.color.a;
        fadeElapsed = 0f;
        closing = true;
        opening = false;
        SetGameplay(false);
        cover.raycastTarget = true;
    }

    void Update()
    {
        if (!closing && !opening)
            return;

        fadeElapsed += Time.deltaTime;
        var t = Mathf.Clamp01(fadeElapsed / FadeSeconds);
        if (closing)
        {
            SetCoverAlpha(Mathf.Lerp(fadeFrom, 1f, t));
            if (t < 1f)
                return;

            Apply(nextBlock, false);
            fadeElapsed = 0f;
            closing = false;
            opening = true;
            return;
        }

        SetCoverAlpha(Mathf.Lerp(1f, 0f, t));
        if (t < 1f)
            return;

        cover.raycastTarget = false;
        opening = false;
        if (nextBlock == StoryBlock.Kitchen || nextBlock == StoryBlock.Hangar)
            SetGameplay(true);
        StartBlockTimer(nextBlock);
    }

    void Apply(StoryBlock block, bool startTimer)
    {
        if (timer != null)
        {
            StopCoroutine(timer);
            timer = null;
        }

        Current = block;
        switch (block)
        {
            case StoryBlock.AgeGate:
                Present("Игра предназначена для лиц старше 18 лет", true);
                SetGameplay(false);
                GameCursor.UseAgeGate();
                break;
            case StoryBlock.FirstStation:
            case StoryBlock.SecondStation:
                panel.SetActive(false);
                SetGameplay(false);
                GameCursor.UseGameplay();
                UseCamera(stationCamera);
                break;
            case StoryBlock.Title:
                Present("Привкус", false);
                SetGameplay(false);
                GameCursor.UseGameplay();
                break;
            case StoryBlock.Kitchen:
            case StoryBlock.Hangar:
                panel.SetActive(false);
                SetGameplay(cover.color.a <= 0f);
                GameCursor.UseGameplay();
                UseCamera(playerCamera);
                break;
            case StoryBlock.Quotes:
                Present("Человек не станет дойной коровой.", false);
                SetGameplay(false);
                GameCursor.UseGameplay();
                break;
        }

        if (startTimer)
            StartBlockTimer(block);
    }

    void Enter(StoryBlock block)
    {
        Apply(block, true);
    }

    void StartBlockTimer(StoryBlock block)
    {
        if (timer != null)
            return;

        switch (block)
        {
            case StoryBlock.FirstStation:
            case StoryBlock.SecondStation:
                timer = StartCoroutine(AdvanceAfter(StationSeconds));
                break;
            case StoryBlock.Title:
                timer = StartCoroutine(AdvanceAfter(TitleSeconds));
                break;
            case StoryBlock.Quotes:
                timer = StartCoroutine(PlayQuotes());
                break;
        }
    }

    IEnumerator AdvanceAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        timer = null;
        CompleteCurrent();
    }

    IEnumerator PlayQuotes()
    {
        yield return new WaitForSeconds(QuoteSeconds);
        Present("Когда человек становится товаром, у него не спрашивают, чего он хочет.", false);
        yield return new WaitForSeconds(QuoteSeconds);
        timer = null;
    }

    void SetCoverAlpha(float alpha)
    {
        var color = cover.color;
        color.a = alpha;
        cover.color = color;
    }

    void Present(string message, bool ageChoices)
    {
        panel.SetActive(true);
        label.text = message;
        confirmButton.SetActive(ageChoices);
        exitButton.SetActive(ageChoices);
    }

    void UseCamera(Camera active)
    {
        SetCameraActive(playerCamera, active == playerCamera);
        SetCameraActive(stationCamera, active == stationCamera);
    }

    void SetCameraActive(Camera camera, bool active)
    {
        if (camera == null)
            return;

        if (camera == playerCamera)
        {
            camera.enabled = active;
            var listener = camera.GetComponent<AudioListener>();
            if (listener != null)
                listener.enabled = active;
            return;
        }

        camera.gameObject.SetActive(active);
    }

    void SetGameplay(bool enabled)
    {
        if (controller != null)
            controller.enabled = enabled;
        if (interactor != null)
            interactor.enabled = enabled;
    }

    void BuildUi()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        var canvasObject = new GameObject("StoryCanvas");
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        panel = CreateStretch("Panel", canvasObject.transform);
        var background = panel.AddComponent<Image>();
        background.color = Color.black;

        var font = Font.CreateDynamicFontFromOSFont("Arial", 64);
        var labelObject = CreateStretch("Label", panel.transform);
        var labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.offsetMin = new Vector2(160f, 280f);
        labelRect.offsetMax = new Vector2(-160f, -160f);
        label = labelObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = 64;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;

        confirmButton = CreateButton("Мне есть 18", font, new Vector2(0f, 220f), ConfirmAge);
        exitButton = CreateButton("Выйти", font, new Vector2(0f, 100f), ExitGame);
        panel.SetActive(false);

        var fadeObject = CreateStretch("Fade", canvasObject.transform);
        cover = fadeObject.AddComponent<Image>();
        cover.color = new Color(0f, 0f, 0f, 0f);
        cover.raycastTarget = false;
    }

    GameObject CreateButton(string caption, Font font, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var buttonObject = new GameObject(caption);
        buttonObject.transform.SetParent(panel.transform, false);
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

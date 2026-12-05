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

    [SerializeField] bool showStory;

    public StoryBlock Current { get; private set; }

    PlayerController controller;
    PlayerInteractor interactor;
    GameObject panel;
    Text label;
    GameObject confirmButton;
    GameObject exitButton;
    Coroutine routine;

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
            Show(StoryBlock.AgeGate);
        else
            Show(StoryBlock.Kitchen);
    }

    public void CompleteCurrent()
    {
        if (Current == StoryBlock.Quotes)
            return;

        Show(Current + 1);
    }

    public void ConfirmAge()
    {
        if (Current == StoryBlock.AgeGate)
            Show(StoryBlock.FirstStation);
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void Show(StoryBlock block)
    {
        if (routine != null)
            StopCoroutine(routine);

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
                Present("", false);
                SetGameplay(false);
                GameCursor.UseGameplay();
                routine = StartCoroutine(AdvanceAfter(StationSeconds));
                break;
            case StoryBlock.Title:
                Present("Привкус", false);
                SetGameplay(false);
                GameCursor.UseGameplay();
                routine = StartCoroutine(AdvanceAfter(TitleSeconds));
                break;
            case StoryBlock.Kitchen:
            case StoryBlock.Hangar:
                panel.SetActive(false);
                SetGameplay(true);
                GameCursor.UseGameplay();
                break;
            case StoryBlock.Quotes:
                SetGameplay(false);
                GameCursor.UseGameplay();
                routine = StartCoroutine(PlayQuotes());
                break;
        }
    }

    IEnumerator AdvanceAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        routine = null;
        CompleteCurrent();
    }

    IEnumerator PlayQuotes()
    {
        Present("Человек не станет дойной коровой.", false);
        yield return new WaitForSeconds(QuoteSeconds);
        Present("Когда человек становится товаром, у него не спрашивают, чего он хочет.", false);
        yield return new WaitForSeconds(QuoteSeconds);
        routine = null;
    }

    void Present(string message, bool ageChoices)
    {
        panel.SetActive(true);
        label.text = message;
        confirmButton.SetActive(ageChoices);
        exitButton.SetActive(ageChoices);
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

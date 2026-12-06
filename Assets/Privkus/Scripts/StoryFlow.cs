using System.Collections;
using UnityEngine;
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

public partial class StoryFlow : MonoBehaviour
{
    const float StationSeconds = 3f;
    const float TitleSeconds = 3f;
    const float QuoteSeconds = 5f;
    const float FadeSeconds = 1f;
    const float IdleSeconds = 15f;
    const string HotDogTitle = "Женщина 40–60 лет — Хот-дог";
    const string HotDogCard =
        "1. Взять булочку. Булочка на столе.\n" +
        "2. Положить её на поднос.\n" +
        "3. Положить сосиску на булочку. Готовая сосиска в микроволновке.\n" +
        "4. Добавить соус. Кетчуп в холодильнике. Горчица в шкафу.\n" +
        "5. Залить масло во фритюр. Подсолнечное масло в нижнем шкафчике.\n" +
        "6. Бросить картошку во фритюр и забрать через 5 секунд на поднос. Замороженная картошка в холодильнике.";
    const string CakeTitle = "Мужчина 20–40 лет: Пирожное с кремом и вишенкой";
    const string CakeCard =
        "1. Основа на поднос. Кекс в шкафу.\n" +
        "2. Крем. Взбитые сливки в холодильнике.\n" +
        "3. Вишенка сверху. Вишня в холодильнике.";

    [SerializeField] bool showStory;
    [SerializeField] Camera playerCamera;
    [SerializeField] Camera stationCamera;
    [SerializeField] OrderScreen orderScreen;
    [SerializeField] VoiceLine grigoryStart;

    public StoryBlock Current { get; private set; }

    public void SetOrder(string title, string card)
    {
        if (orderScreen != null)
            orderScreen.Show(title, card);
    }

    public void ShowHotDogOrder()
    {
        SetOrder(HotDogTitle, HotDogCard);
    }

    public void NotifyOrderAction()
    {
        if (!watchIdle || barks >= 2)
            return;

        idle = 0f;
    }

    void BeginFirstOrder()
    {
        PrepareSpareTray();
        var kitchen = GameObject.Find("Kitchen");
        if (kitchen == null)
            return;

        var root = kitchen.transform.Find("Ingredients");
        if (root == null)
            return;

        ResetHotDog(root);

        foreach (var item in root.GetComponentsInChildren<Interactable>(true))
        {
            if (item.GetComponent<CarriableItem>() == null)
                continue;
            item.SetAvailable(item.name == "Bun" || item.name == "MoldyBun");
        }

        var tray = root.Find("Tray");
        if (tray != null)
        {
            var trayPoint = tray.GetComponent<PlacePoint>();
            if (trayPoint != null)
            {
                tray.GetComponent<Interactable>().SetAvailable(true);
                trayPoint.SetAllowed(true);
            }
        }

        if (grigoryStart != null)
            grigoryStart.Play();
    }

    public void ResetHotDog()
    {
        var root = GameObject.Find("Kitchen").transform.Find("Ingredients");
        if (root != null)
            ResetHotDog(root);
    }

    void ResetHotDog(Transform root)
    {
        fillingOpen = false;
        fillingDone = false;
        darkDone = false;
        lightDone = false;
        oilDone = false;
        garnishLoaded = false;
        potatoCooked = false;
        maggotsCooked = false;
        hotDogReady = false;

        var tray = root.Find("Tray");
        if (tray == null)
            return;

        SetFillingPoint(tray, "Sausage", false);
        SetFillingPoint(tray, "Finger", false);
        SetFillingPoint(tray, "Ketchup", false);
        SetFillingPoint(tray, "Glue", false);
        SetFillingPoint(tray, "Mustard", false);
        SetFillingPoint(tray, "Toothpaste", false);
        SetFillingPoint(tray, "Potato", false);
        SetFillingPoint(tray, "Maggots", false);
        SetFillingPoint(tray, "Cake", false);
        SetFillingPoint(tray, "Cream", false);
        SetFillingPoint(tray, "Top", false);
        SetFillingPoint(tray, "Pill", false);
        SetAppliance(Appliance.Kind.Microwave, false);
        SetAppliance(Appliance.Kind.Fryer, false);
        foreach (var appliance in FindObjectsByType<Appliance>(FindObjectsSortMode.None))
            appliance.Clear();
    }

    public bool IsOil(string itemName)
    {
        return itemName == "SunflowerOil" || itemName == "MachineOil";
    }

    public bool CanLoad(Appliance.Kind kind, string itemName)
    {
        if (kind == Appliance.Kind.Microwave)
            return fillingOpen && !fillingDone && itemName == "FrozenSausage";

        if (IsOil(itemName))
            return darkDone && lightDone && !oilDone;

        if (itemName == "FrozenPotato" || itemName == "Maggots")
            return oilDone && !garnishLoaded;

        return false;
    }

    public bool AllowOutput(Appliance.Kind kind)
    {
        if (kind == Appliance.Kind.Microwave)
            return fillingOpen && !fillingDone;

        return oilDone && garnishLoaded;
    }

    public void NoteCooked(string itemName)
    {
        if (itemName == "FrozenPotato")
        {
            potatoCooked = true;
            OpenGarnishPoint("Potato");
        }
        if (itemName == "Maggots")
        {
            maggotsCooked = true;
            OpenGarnishPoint("Maggots");
        }
    }

    void OpenGarnishPoint(string slot)
    {
        var root = Ingredients();
        var tray = root != null ? root.Find("Tray") : null;
        if (tray != null)
            SetFillingPoint(tray, slot, true);
    }

    public void NotifyLoaded(Appliance.Kind kind, CarriableItem item)
    {
        var root = Ingredients();
        if (root == null || item == null)
            return;

        if (kind == Appliance.Kind.Fryer && IsOil(item.name))
        {
            oilDone = true;
            SetCarriables(root, false, "SunflowerOil", "MachineOil");
            SetCarriables(root, true, "FrozenPotato", "Maggots");
            return;
        }

        if (kind == Appliance.Kind.Fryer)
        {
            garnishLoaded = true;
            SetCarriables(root, false, "FrozenPotato", "Maggots");
        }
    }

    public void CommitBunChoice()
    {
        var root = Ingredients();
        if (root == null)
            return;

        fillingOpen = true;
        SetCarriables(root, false, "Bun", "MoldyBun");
        var tray = root.Find("Tray");
        if (tray != null)
        {
            var trayPoint = tray.GetComponent<PlacePoint>();
            if (trayPoint != null)
                trayPoint.SetAllowed(false);
            var trayItem = tray.GetComponent<Interactable>();
            if (trayItem != null)
                trayItem.SetAvailable(false);
            SetFillingPoint(tray, "Sausage", true);
            SetFillingPoint(tray, "Finger", true);
        }

        SetCarriables(root, true, "FrozenSausage", "Finger");
        SetAppliance(Appliance.Kind.Microwave, true);
    }

    public void CommitFilling()
    {
        var root = Ingredients();
        if (root == null)
            return;

        fillingDone = true;
        fillingOpen = false;
        SetCarriables(root, false, "FrozenSausage", "Finger");
        var tray = root.Find("Tray");
        if (tray != null)
        {
            SetFillingPoint(tray, "Sausage", false);
            SetFillingPoint(tray, "Finger", false);
            SetFillingPoint(tray, "Ketchup", true);
            SetFillingPoint(tray, "Glue", true);
            SetFillingPoint(tray, "Mustard", true);
            SetFillingPoint(tray, "Toothpaste", true);
        }

        foreach (var appliance in FindObjectsByType<Appliance>(FindObjectsSortMode.None))
        {
            if (appliance.ApplianceKind == Appliance.Kind.Microwave)
                appliance.SuppressOutput();
        }

        SetAppliance(Appliance.Kind.Microwave, false);
        SetCarriables(root, true, "Ketchup", "Glue", "Mustard", "Toothpaste");
    }

    public void CommitDarkSauce()
    {
        var root = Ingredients();
        if (root == null)
            return;

        darkDone = true;
        SetCarriables(root, false, "Ketchup", "Glue");
        var tray = root.Find("Tray");
        if (tray != null)
        {
            SetFillingPoint(tray, "Ketchup", false);
            SetFillingPoint(tray, "Glue", false);
        }

        TryOpenOil(root);
    }

    public void CommitLightSauce()
    {
        var root = Ingredients();
        if (root == null)
            return;

        lightDone = true;
        SetCarriables(root, false, "Mustard", "Toothpaste");
        var tray = root.Find("Tray");
        if (tray != null)
        {
            SetFillingPoint(tray, "Mustard", false);
            SetFillingPoint(tray, "Toothpaste", false);
        }

        TryOpenOil(root);
    }

    public void CommitGarnish()
    {
        var root = Ingredients();
        if (root == null || (!potatoCooked && !maggotsCooked))
            return;

        SetCarriables(root, false, "FrozenPotato", "Maggots");
        var tray = root.Find("Tray");
        if (tray != null)
        {
            SetFillingPoint(tray, "Potato", false);
            SetFillingPoint(tray, "Maggots", false);
        }

        hotDogReady = fillingDone && darkDone && lightDone;
        if (hotDogReady)
            BeginServe();
    }

    void TryOpenOil(Transform root)
    {
        if (!darkDone || !lightDone)
            return;

        SetCarriables(root, true, "SunflowerOil", "MachineOil");
        SetAppliance(Appliance.Kind.Fryer, true);
    }

    public void ArmFillingPoint(string heldName)
    {
        var tray = GameObject.Find("Kitchen").transform.Find("Ingredients/Tray");
        if (tray == null)
            return;

        ArmSlot(tray, "Sausage", fillingOpen && !fillingDone && heldName == "FrozenSausage");
        ArmSlot(tray, "Finger", fillingOpen && !fillingDone && heldName == "Finger");
        ArmSlot(tray, "Ketchup", !darkDone && heldName == "Ketchup");
        ArmSlot(tray, "Glue", !darkDone && heldName == "Glue");
        ArmSlot(tray, "Mustard", !lightDone && heldName == "Mustard");
        ArmSlot(tray, "Toothpaste", !lightDone && heldName == "Toothpaste");
        ArmSlot(tray, "Potato", potatoCooked && heldName == "FrozenPotato");
        ArmSlot(tray, "Maggots", maggotsCooked && heldName == "Maggots");
        ArmCakeSlots(heldName);
    }

    static Transform Ingredients()
    {
        var kitchen = GameObject.Find("Kitchen");
        if (kitchen == null)
            return null;

        return kitchen.transform.Find("Ingredients");
    }

    static void SetCarriables(Transform root, bool available, params string[] names)
    {
        foreach (var item in root.GetComponentsInChildren<Interactable>(true))
        {
            if (item.GetComponent<CarriableItem>() == null)
                continue;

            foreach (var itemName in names)
            {
                if (item.name == itemName)
                    item.SetAvailable(available);
            }
        }
    }

    static void SetAppliance(Appliance.Kind kind, bool allowed)
    {
        foreach (var appliance in FindObjectsByType<Appliance>(FindObjectsSortMode.None))
        {
            if (appliance.ApplianceKind != kind)
                continue;

            var point = appliance.GetComponent<PlacePoint>();
            if (point != null)
                point.SetAllowed(allowed);
        }
    }

    static void SetFillingPoint(Transform tray, string slot, bool open)
    {
        var point = tray.Find("Slots/" + slot);
        if (point == null)
            return;

        var interactable = point.GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetAvailable(open);

        var place = point.GetComponent<PlacePoint>();
        if (place != null)
            place.SetAllowed(open);

        var collider = point.GetComponent<Collider>();
        if (collider != null)
            collider.enabled = false;
    }

    static void ArmSlot(Transform tray, string slot, bool on)
    {
        var point = tray.Find("Slots/" + slot);
        if (point == null)
            return;

        var place = point.GetComponent<PlacePoint>();
        var collider = point.GetComponent<Collider>();
        if (collider != null)
            collider.enabled = on && place != null && place.CanPlace;
    }

    void BeginHotDogHints()
    {
        if (screens == null)
            screens = GetComponent<TextScreens>();

        barks = 0;
        idle = 0f;
        watchIdle = true;
        screens.ShowControlHint();
    }

    void AdvanceIdle(float seconds)
    {
        if (!watchIdle || barks >= 2)
            return;

        idle += seconds;
        if (idle < IdleSeconds)
            return;

        idle = 0f;
        barks++;
        PlayBark(barks);
        screens.ShowControlHint();
        if (barks >= 2)
            watchIdle = false;
    }

    public void ShowCakeOrder()
    {
        SetOrder(CakeTitle, CakeCard);
    }

    PlayerController controller;
    PlayerInteractor interactor;
    TextScreens screens;
    Image cover;
    Coroutine timer;
    StoryBlock nextBlock;
    float fadeFrom;
    float fadeElapsed;
    bool closing;
    bool opening;
    int barks;
    float idle;
    bool watchIdle;
    bool fillingOpen;
    bool fillingDone;
    bool darkDone;
    bool lightDone;
    bool oilDone;
    bool garnishLoaded;
    bool potatoCooked;
    bool maggotsCooked;
    bool hotDogReady;

    public bool HotDogReady => hotDogReady;

    void Awake()
    {
        var player = GameObject.Find("Player");
        if (player == null)
            return;

        controller = player.GetComponent<PlayerController>();
        interactor = player.GetComponent<PlayerInteractor>();
        screens = GetComponent<TextScreens>();
        if (screens == null)
            screens = gameObject.AddComponent<TextScreens>();
        screens.Build(ConfirmAge, ExitGame);
        BuildFade();
        ResolveProps();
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
        AdvanceFade();
        AdvanceIdle(Time.deltaTime);
        AdvanceService();
    }

    void AdvanceFade()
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
        watchIdle = false;
        switch (block)
        {
            case StoryBlock.AgeGate:
                screens.ShowWarning("Игра предназначена для лиц старше 18 лет");
                SetGameplay(false);
                GameCursor.UseAgeGate();
                break;
            case StoryBlock.FirstStation:
            case StoryBlock.SecondStation:
                screens.Hide();
                SetGameplay(false);
                GameCursor.UseGameplay();
                UseCamera(stationCamera);
                break;
            case StoryBlock.Title:
                screens.ShowTitle("Привкус");
                SetGameplay(false);
                GameCursor.UseGameplay();
                break;
            case StoryBlock.Kitchen:
                screens.Hide();
                ShowHotDogOrder();
                BeginFirstOrder();
                BeginHotDogHints();
                LockKitchen();
                SetGameplay(cover.color.a <= 0f);
                GameCursor.UseGameplay();
                UseCamera(playerCamera);
                break;
            case StoryBlock.Hangar:
                screens.Hide();
                SetGameplay(cover.color.a <= 0f);
                GameCursor.UseGameplay();
                UseCamera(playerCamera);
                break;
            case StoryBlock.Quotes:
                screens.ShowQuote("Человек не станет дойной коровой.");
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
                timer = StartCoroutine(PlayFirstStation());
                break;
            case StoryBlock.SecondStation:
                timer = StartCoroutine(PlaySecondStation());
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
        screens.ShowQuote("Когда человек становится товаром, у него не спрашивают, чего он хочет.");
        yield return new WaitForSeconds(QuoteSeconds);
        timer = null;
    }

    void SetCoverAlpha(float alpha)
    {
        var color = cover.color;
        color.a = alpha;
        cover.color = color;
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

    void BuildFade()
    {
        var canvasObject = new GameObject("FadeCanvas");
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        var fadeObject = new GameObject("Fade");
        fadeObject.transform.SetParent(canvasObject.transform, false);
        var rect = fadeObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        cover = fadeObject.AddComponent<Image>();
        cover.color = new Color(0f, 0f, 0f, 0f);
        cover.raycastTarget = false;
    }
}

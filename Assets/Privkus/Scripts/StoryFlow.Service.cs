using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class StoryFlow
{
    const string TabletMessage = "Мне нужно отвезти заказы, покорми собачку сам. Нужная собачка в четвертом. И не забудь про таблетку.";
    const string IceCreamMessage = "Новый заказ. Девочка 5–10 лет: клубничное мороженое";
    const string ReportText = "В последнее время участились случаи неадекватного поведения. Люди испытывают ужас и другие негативные эмоции без причины. Почему так происходит — неизвестно.";
    const string AdvertText = "Невероятные гастрономические впечатления доступные всем!";
    const string Report2Text = "NeuroVault объявила о вознаграждении, за любую информацию о похищенном оборудовании. Подробнее расскажет глава экспериментальной лаборатории NeuroVault, доктор технических наук Амур Цветай...";

    VoiceLine bark1;
    VoiceLine bark2;
    VoiceLine serveVoice;
    VoiceLine tabletVoice;
    CutsceneAudio reels;
    AudioSource stationBus;
    AudioSource consoleBus;
    AudioSource screamBus;
    AudioSource cryBus;
    AudioSource shockBus;
    AudioSource retchBus;
    AudioSource playerBus;
    Text stationCaption;
    Hinge kitchenDoor;
    Hinge checkout;
    Hinge feeding;
    Prisoner prisoner;
    GameObject beam;
    Renderer crystalRenderer;
    Renderer buttonRenderer;
    GameObject traySpare;
    Transform trayParent;
    Vector3 trayLocalPos;
    Quaternion trayLocalRot;
    Transform[] crowd;
    Vector3[] crowdHome;
    Transform trains;
    Vector3 trainHome;
    bool serveStarted;
    bool windowReady;
    bool hotDogServed;
    bool cakeOpen;
    bool cakeBase;
    bool cakeCream;
    bool cakeTop;
    bool cakeReady;
    bool cakeOutside;
    bool trayInCell;
    bool doorOpened;
    bool crystalPlaced;
    bool feedOpened;
    bool mealReady;
    bool authStarted;
    bool buttonReady;
    bool shocked;
    bool pillOnCake;
    bool playerSpoke;
    bool crowdReady;

    public bool WindowReady => windowReady;

    void ResolveProps()
    {
        var grigory = GameObject.Find("Grigory");
        bark1 = Voice(grigory, "Idle 1");
        bark2 = Voice(grigory, "Idle 2");
        serveVoice = Voice(grigory, "Serve");
        tabletVoice = Voice(grigory, "Tablet");
        reels = GetComponent<CutsceneAudio>();
        stationCaption = GameObject.Find("StationCaption")?.GetComponent<Text>();
        foreach (var hinge in FindObjectsByType<Hinge>(FindObjectsSortMode.None))
        {
            var cursor = hinge.transform;
            while (cursor != null)
            {
                if (cursor.name == "DoorToTheHangar")
                    kitchenDoor = hinge;
                if (cursor.name == "CheckoutWindow")
                    checkout = hinge;
                if (cursor.name == "FeedingWindow")
                    feeding = hinge;
                cursor = cursor.parent;
            }
        }
        prisoner = FindAnyObjectByType<Prisoner>();
        beam = null;
        foreach (var candidate in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate.name == "ShockBeam")
                beam = candidate.gameObject;
        }
        var crystal = GameObject.Find("Crystal");
        if (crystal != null)
            crystalRenderer = crystal.GetComponentInChildren<Renderer>();
        var button = GameObject.Find("Button");
        if (button != null)
            buttonRenderer = button.GetComponent<Renderer>();
        var feed = GameObject.Find("FeedingWindow");
        if (prisoner != null && feed != null)
            prisoner.SetEatPoint(feed.transform.position + Vector3.up * 0.2f);
        RememberCrowd();
        stationBus = Bus("StationBus", GameObject.Find("Station Camera"), false);
        screamBus = Bus("ScreamBus", GameObject.Find("Hangar"), true);
        cryBus = Bus("CryBus", GameObject.Find("Cell 1"), true);
        var cell = GameObject.Find("Cell 4");
        shockBus = Bus("ShockBus", cell, true);
        retchBus = Bus("RetchBus", cell, true);
        consoleBus = Bus("ConsoleBus", cell, true);
        playerBus = Bus("PlayerBus", playerCamera != null ? playerCamera.gameObject : null, false);
    }

    static VoiceLine Voice(GameObject root, string child)
    {
        if (root == null)
            return null;

        var found = root.transform.Find(child);
        return found != null ? found.GetComponent<VoiceLine>() : null;
    }

    AudioSource Bus(string name, GameObject host, bool spatial)
    {
        if (host == null)
            return null;

        var child = host.transform.Find(name);
        var go = child != null ? child.gameObject : new GameObject(name);
        if (child == null)
            go.transform.SetParent(host.transform, false);

        var source = go.GetComponent<AudioSource>();
        if (source == null)
            source = go.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = spatial ? 1f : 0f;
        source.dopplerLevel = 0f;
        source.minDistance = spatial ? 8f : 1f;
        source.maxDistance = 40f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        return source;
    }

    void RememberCrowd()
    {
        var station = GameObject.Find("Station");
        if (station == null)
            return;

        var list = new List<Transform>();
        foreach (Transform child in station.transform)
        {
            if (child.name.StartsWith("StationPerson"))
                list.Add(child);
        }

        crowd = list.ToArray();
        crowdHome = new Vector3[crowd.Length];
        for (var i = 0; i < crowd.Length; i++)
            crowdHome[i] = crowd[i].localPosition;

        trains = station.transform.Find("StationPassingTrainLights");
        if (trains != null)
            trainHome = trains.localPosition;
        crowdReady = true;
    }

    void LockKitchen()
    {
        if (kitchenDoor != null)
            kitchenDoor.SnapClosed();
        if (checkout != null)
            checkout.SnapClosed();
        if (feeding != null)
            feeding.SnapClosed();
        SetNamed(false, "Crystal", "Pill");
    }

    void PrepareSpareTray()
    {
        if (traySpare != null)
            return;

        var root = Ingredients();
        var tray = root != null ? root.Find("Tray") : null;
        if (tray == null)
            return;

        trayParent = tray.parent;
        trayLocalPos = tray.localPosition;
        trayLocalRot = tray.localRotation;
        traySpare = Instantiate(tray.gameObject, tray.parent);
        traySpare.name = "TraySpare";
        traySpare.SetActive(false);
    }

    void PlayBark(int index)
    {
        var line = index == 1 ? bark1 : bark2;
        if (line != null)
            line.Play();
    }

    public void BeginServe()
    {
        if (serveStarted || !hotDogReady)
            return;

        serveStarted = true;
        watchIdle = false;
        StartCoroutine(OpenServe());
    }

    IEnumerator OpenServe()
    {
        if (serveVoice != null)
            serveVoice.Play();

        var wait = serveVoice != null ? serveVoice.MainLength : 0.5f;
        if (wait < 0.5f)
            wait = 0.5f;
        yield return new WaitForSeconds(wait);
        if (checkout != null)
            checkout.Open();
        windowReady = true;
        AllowPoint("serve", true);
        var tray = ActiveTray();
        var interactable = tray != null ? tray.GetComponent<Interactable>() : null;
        if (interactable != null)
            interactable.SetAvailable(true);
    }

    public bool CanCarry(CarriableItem item)
    {
        if (item == null || item.name != "Tray")
            return false;

        if (hotDogReady && windowReady && !hotDogServed)
            return true;
        if (cakeReady && !cakeOutside)
            return true;
        if (cakeOutside && !trayInCell)
            return true;
        return false;
    }

    public bool CanPerform(string id)
    {
        if (id == "feed")
            return crystalPlaced && !feedOpened;
        if (id == "console")
            return mealReady && !authStarted;
        if (id == "button")
            return buttonReady && !shocked;
        return false;
    }

    public void Perform(string id)
    {
        if (!CanPerform(id))
            return;

        if (id == "feed")
            StartCoroutine(Feed());
        else if (id == "console")
            StartCoroutine(Authorize());
        else if (id == "button")
            StartCoroutine(Shock());
    }

    public void NotifyPropPlaced(CarriableItem item, PlacePoint point)
    {
        var act = point != null ? point.GetComponent<StoryAct>() : null;
        if (act == null || item == null)
            return;

        if (act.ActId == "serve" && item.name == "Tray" && windowReady && !hotDogServed)
            StartCoroutine(TakeHotDog(item));
        else if (act.ActId == "outside" && item.name == "Tray" && cakeReady && !cakeOutside)
            PlaceOutside();
        else if (act.ActId == "cell-table" && item.name == "Tray" && cakeOutside && !trayInCell)
            trayInCell = true;
        else if (act.ActId == "socket" && item.name == "Crystal" && doorOpened && !crystalPlaced)
        {
            crystalPlaced = true;
            var interactable = item.GetComponent<Interactable>();
            if (interactable != null)
                interactable.SetAvailable(false);
            AllowPoint("socket", false);
        }
    }

    public void CommitCakeBase()
    {
        if (cakeBase || !cakeOpen)
            return;

        cakeBase = true;
        SetNamed(false, "Cupcake", "BreadHeel");
        var tray = ActiveTray();
        if (tray != null)
        {
            SetFillingPoint(tray, "Cake", false);
            SetFillingPoint(tray, "Cream", true);
        }

        SetNamed(true, "WhippedCream", "Foam");
    }

    public void CommitCakeCream()
    {
        if (cakeCream || !cakeBase)
            return;

        cakeCream = true;
        SetNamed(false, "WhippedCream", "Foam");
        var tray = ActiveTray();
        if (tray != null)
        {
            SetFillingPoint(tray, "Cream", false);
            SetFillingPoint(tray, "Top", true);
        }

        SetNamed(true, "Cherry", "GlassMarble");
    }

    public void CommitCakeTop()
    {
        if (cakeTop || !cakeCream)
            return;

        cakeTop = true;
        cakeReady = cakeBase && cakeCream;
        SetNamed(false, "Cherry", "GlassMarble");
        var tray = ActiveTray();
        if (tray != null)
        {
            SetFillingPoint(tray, "Top", false);
            var interactable = tray.GetComponent<Interactable>();
            if (interactable != null)
                interactable.SetAvailable(true);
        }

        AllowPoint("outside", true);
        StartCoroutine(TabletThenDoor());
    }

    public void CommitPill()
    {
        if (pillOnCake)
            return;

        pillOnCake = true;
        SetNamed(false, "Pill");
    }

    void PlaceOutside()
    {
        cakeOutside = true;
        AllowPoint("outside", false);
        AllowPoint("cell-table", true);
        SetNamed(true, "Pill");
        var tray = ActiveTray();
        if (tray != null)
            SetFillingPoint(tray, "Pill", true);
    }

    IEnumerator TakeHotDog(CarriableItem tray)
    {
        hotDogServed = true;
        windowReady = false;
        AllowPoint("serve", false);
        var body = tray.transform;
        var goal = body.position + new Vector3(0f, 0.15f, 1.3f);
        var elapsed = 0f;
        while (elapsed < 1.5f)
        {
            elapsed += Time.deltaTime;
            body.position = Vector3.MoveTowards(body.position, goal, 1.1f * Time.deltaTime);
            yield return null;
        }

        body.gameObject.name = "ServedTray";
        body.SetParent(null, true);
        body.gameObject.SetActive(false);
        if (checkout != null)
            checkout.Close();
        ActivateSpare();
        StartCoroutine(ScreamInAMinute());
    }

    void ActivateSpare()
    {
        if (traySpare == null)
            return;

        traySpare.transform.SetParent(trayParent, false);
        traySpare.transform.localPosition = trayLocalPos;
        traySpare.transform.localRotation = trayLocalRot;
        traySpare.name = "Tray";
        traySpare.SetActive(true);
        var point = traySpare.GetComponent<PlacePoint>();
        if (point != null)
            point.SetAllowed(false);
        var interactable = traySpare.GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetAvailable(false);
        cakeOpen = true;
        SetFillingPoint(traySpare.transform, "Cake", true);
        SetNamed(true, "Cupcake", "BreadHeel");
        ShowCakeOrder();
    }

    IEnumerator ScreamInAMinute()
    {
        yield return new WaitForSeconds(60f);
        Play(screamBus, reels != null ? reels.scream : null, false);
    }

    IEnumerator TabletThenDoor()
    {
        if (screens != null)
            screens.ShowTablet(TabletMessage, null);
        if (tabletVoice != null)
            tabletVoice.Play();

        var wait = tabletVoice != null ? tabletVoice.MainLength : 4f;
        if (wait < 0.5f)
            wait = 4f;
        yield return new WaitForSeconds(wait);
        if (screens != null)
            screens.HideTablet();
        if (kitchenDoor != null)
            kitchenDoor.Open();
        doorOpened = true;
        SetNamed(true, "Crystal");
        AllowPoint("socket", true);
        Play(cryBus, reels != null ? reels.cry : null, true);
    }

    IEnumerator Feed()
    {
        feedOpened = true;
        if (feeding != null)
            feeding.Open();
        if (prisoner != null)
            prisoner.SetPose(Prisoner.Pose.Rush);
        yield return new WaitForSeconds(2.5f);
        mealReady = true;
    }

    IEnumerator Authorize()
    {
        authStarted = true;
        if (screens != null)
            screens.ShowConsole("Авторизуйтесь!");
        Play(consoleBus, reels != null ? reels.authorize : null, false);
        var authorizeWait = reels != null && reels.authorize != null ? reels.authorize.length : 1.2f;
        yield return new WaitForSeconds(authorizeWait);

        var name = "Амур Цветай";
        var typed = "";
        foreach (var letter in name)
        {
            typed += letter;
            if (screens != null)
                screens.ShowConsole(typed);
            yield return new WaitForSeconds(0.12f);
        }

        if (screens != null)
            screens.ShowConsole(name + "\n********");
        yield return new WaitForSeconds(0.8f);
        if (screens != null)
            screens.ShowConsole("Добрый день, доктор Амур Цветай");
        Play(consoleBus, reels != null ? reels.greeting : null, false);
        var greet = reels != null && reels.greeting != null ? reels.greeting.length : 2f;
        yield return new WaitForSeconds(greet);
        buttonReady = true;
        Paint(buttonRenderer, new Color(1f, 0.15f, 0.1f));
    }

    IEnumerator Shock()
    {
        shocked = true;
        if (beam != null)
            beam.SetActive(true);
        if (prisoner != null)
            prisoner.SetPose(Prisoner.Pose.Shock);
        Play(shockBus, reels != null ? reels.shock : null, false);
        Paint(crystalRenderer, new Color(0.6f, 0.95f, 1f));
        yield return new WaitForSeconds(4.5f);
        if (beam != null)
            beam.SetActive(false);
        if (shockBus != null)
            shockBus.Stop();
        if (prisoner != null)
        {
            prisoner.SetPose(Prisoner.Pose.Down);
            if (pillOnCake)
                prisoner.SetSick(true);
        }

        if (pillOnCake)
        {
            Play(retchBus, reels != null ? reels.retch : null, false);
            var retchWait = reels != null && reels.retch != null ? reels.retch.length : 2f;
            yield return new WaitForSeconds(retchWait);
        }

        if (screens != null)
            screens.ShowTablet(IceCreamMessage, null);
        yield return new WaitForSeconds(4f);
        if (screens != null)
            screens.HideTablet();
        if (interactor != null)
            interactor.DropHeldItem();
        BeginTransition(StoryBlock.SecondStation);
    }

    public IEnumerator PlayFirstStation()
    {
        ResetCrowd();
        yield return Speak(reels != null ? reels.report1 : null, ReportText);
        yield return Speak(reels != null ? reels.advert : null, AdvertText);
        ClearCaption();
        timer = null;
        CompleteCurrent();
    }

    public IEnumerator PlaySecondStation()
    {
        ResetCrowd();
        yield return Speak(reels != null ? reels.report2 : null, Report2Text);
        yield return Speak(reels != null ? reels.panic : null, "");
        ClearCaption();
        timer = null;
        CompleteCurrent();
    }

    IEnumerator Speak(AudioClip clip, string text)
    {
        if (stationCaption != null)
            stationCaption.text = text ?? "";

        var wait = 3f;
        if (clip != null && stationBus != null)
        {
            stationBus.loop = false;
            stationBus.clip = clip;
            stationBus.Play();
            wait = clip.length;
        }

        yield return new WaitForSeconds(wait);
    }

    void ClearCaption()
    {
        if (stationCaption != null)
            stationCaption.text = "";
    }

    void AdvanceService()
    {
        if (Current == StoryBlock.FirstStation)
            MoveCrowd(1.1f, false);
        else if (Current == StoryBlock.SecondStation)
            MoveCrowd(4.2f, true);

        if (!playerSpoke && doorOpened && controller != null)
        {
            var cell = GameObject.Find("Cell 4");
            if (cell != null && Vector3.Distance(controller.transform.position, cell.transform.position) < 4.5f)
            {
                playerSpoke = true;
                Play(playerBus, reels != null ? reels.playerCell : null, false);
            }
        }
    }

    void MoveCrowd(float speed, bool run)
    {
        if (!crowdReady || crowd == null)
            return;

        for (var i = 0; i < crowd.Length; i++)
        {
            var direction = !run || i % 2 == 0 ? 1f : -1f;
            var pos = crowd[i].localPosition;
            pos.z += direction * speed * Time.deltaTime;
            if (pos.z > crowdHome[i].z + 18f)
                pos.z = crowdHome[i].z - 18f;
            if (pos.z < crowdHome[i].z - 18f)
                pos.z = crowdHome[i].z + 18f;
            crowd[i].localPosition = pos;
        }

        if (trains == null)
            return;

        var train = trains.localPosition;
        train.z = trainHome.z + Mathf.Sin(Time.time * (run ? 1.4f : 0.45f)) * 6f;
        trains.localPosition = train;
    }

    void ResetCrowd()
    {
        if (!crowdReady || crowd == null)
            return;

        for (var i = 0; i < crowd.Length; i++)
            crowd[i].localPosition = crowdHome[i];
        if (trains != null)
            trains.localPosition = trainHome;
    }

    void ArmCakeSlots(string heldName)
    {
        var tray = ActiveTray();
        if (tray == null)
            return;

        ArmSlot(tray, "Cake", cakeOpen && !cakeBase && (heldName == "Cupcake" || heldName == "BreadHeel"));
        ArmSlot(tray, "Cream", cakeBase && !cakeCream && (heldName == "WhippedCream" || heldName == "Foam"));
        ArmSlot(tray, "Top", cakeCream && !cakeTop && (heldName == "Cherry" || heldName == "GlassMarble"));
        ArmSlot(tray, "Pill", cakeOutside && !pillOnCake && heldName == "Pill");
    }

    static Transform ActiveTray()
    {
        var root = Ingredients();
        return root != null ? root.Find("Tray") : null;
    }

    void AllowPoint(string id, bool on)
    {
        foreach (var act in FindObjectsByType<StoryAct>(FindObjectsSortMode.None))
        {
            if (act.ActId != id)
                continue;

            var point = act.GetComponent<PlacePoint>();
            if (point != null)
                point.SetAllowed(on);
            var collider = act.GetComponent<Collider>();
            if (collider != null)
                collider.enabled = on;
            var interactable = act.GetComponent<Interactable>();
            if (interactable != null)
                interactable.SetAvailable(on);
        }
    }

    static void SetNamed(bool available, params string[] names)
    {
        foreach (var item in FindObjectsByType<CarriableItem>(FindObjectsSortMode.None))
        {
            foreach (var itemName in names)
            {
                if (item.name != itemName)
                    continue;

                var interactable = item.GetComponent<Interactable>();
                if (interactable != null)
                    interactable.SetAvailable(available);
            }
        }
    }

    static void Play(AudioSource source, AudioClip clip, bool loop)
    {
        if (source == null || clip == null)
            return;

        source.loop = loop;
        source.clip = clip;
        source.Play();
    }

    static void Paint(Renderer renderer, Color color)
    {
        if (renderer == null)
            return;

        var block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetColor("_BaseColor", color);
        renderer.SetPropertyBlock(block);
    }
}

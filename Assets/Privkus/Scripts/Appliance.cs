using UnityEngine;

public class Appliance : MonoBehaviour
{
    public enum Kind
    {
        Microwave,
        Fryer
    }

    const float CookSeconds = 5f;

    [SerializeField] Kind kind;

    CarriableItem oil;
    CarriableItem contents;
    float remaining;
    bool cooking;
    bool ready;

    public Kind ApplianceKind => kind;
    public bool CanStart => kind == Kind.Microwave && contents != null && !cooking && !ready;

    public bool CanAccept(CarriableItem item)
    {
        if (item == null)
            return false;

        var story = FindAnyObjectByType<StoryFlow>();
        if (story == null || !story.CanLoad(kind, item.name))
            return false;

        if (kind == Kind.Microwave)
            return contents == null;

        if (story.IsOil(item.name))
            return oil == null;

        return contents == null;
    }

    public void Load(CarriableItem item)
    {
        item.SetColliders(false);
        var interactable = item.GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetAvailable(false);

        var story = FindAnyObjectByType<StoryFlow>();
        if (kind == Kind.Fryer && story != null && story.IsOil(item.name))
        {
            oil = item;
            return;
        }

        contents = item;
        ready = false;
        cooking = false;
        if (kind == Kind.Fryer)
            Begin();
    }

    public void StartCooking()
    {
        if (!CanStart)
            return;

        Begin();
    }

    public void Clear()
    {
        cooking = false;
        ready = false;
        remaining = 0f;
        oil = null;
        contents = null;
        SetBlocker(true);
    }

    public void SuppressOutput()
    {
        cooking = false;
        ready = false;
        Hide(contents);
        contents = null;
        SetBlocker(true);
    }

    public void NotifyTaken(CarriableItem item)
    {
        if (contents != item)
            return;

        contents = null;
        ready = false;
        cooking = false;
        SetBlocker(true);
    }

    void Begin()
    {
        cooking = true;
        ready = false;
        remaining = CookSeconds;
    }

    void Update()
    {
        Tick(Time.deltaTime);
    }

    public void Tick(float seconds)
    {
        if (!cooking || ready)
            return;

        remaining -= seconds;
        if (remaining > 0f)
            return;

        cooking = false;
        var story = FindAnyObjectByType<StoryFlow>();
        if (contents == null || story == null || !story.AllowOutput(kind))
        {
            SuppressOutput();
            return;
        }

        ready = true;
        story.NoteCooked(contents.name);
        contents.SetColliders(true);
        var interactable = contents.GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetAvailable(true);
        SetBlocker(false);
    }

    static void Hide(CarriableItem item)
    {
        if (item == null)
            return;

        item.SetColliders(false);
        var interactable = item.GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetAvailable(false);
    }

    void SetBlocker(bool enabled)
    {
        var blocker = GetComponent<Collider>();
        if (blocker != null)
            blocker.enabled = enabled;
    }
}

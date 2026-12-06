using UnityEngine;

public class Hinge : MonoBehaviour
{
    [SerializeField] Vector3 closedAngles;
    [SerializeField] Vector3 openAngles;
    [SerializeField] float seconds = 0.9f;

    float progress = 1f;
    float target = 1f;
    bool moving;

    public bool IsOpen => target >= 1f && !moving;

    public void Configure(Vector3 closed, Vector3 open)
    {
        closedAngles = closed;
        openAngles = open;
    }

    public void SnapClosed()
    {
        target = 0f;
        progress = 0f;
        moving = false;
        transform.localEulerAngles = closedAngles;
    }

    public void Open()
    {
        target = 1f;
        moving = true;
    }

    public void Close()
    {
        target = 0f;
        moving = true;
    }

    void Update()
    {
        if (!moving)
            return;

        var step = seconds <= 0.01f ? 1f : Time.deltaTime / seconds;
        progress = Mathf.MoveTowards(progress, target, step);
        transform.localEulerAngles = Vector3.Lerp(closedAngles, openAngles, progress);
        if (Mathf.Abs(progress - target) < 0.001f)
            moving = false;
    }
}

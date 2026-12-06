using UnityEngine;

public class Prisoner : MonoBehaviour
{
    public enum Pose
    {
        Wait,
        Rush,
        Shock,
        Down
    }

    Pose pose = Pose.Wait;
    Vector3 home;
    Quaternion homeRotation;
    Vector3 eatPoint;
    bool sick;

    void Awake()
    {
        home = transform.position;
        homeRotation = transform.rotation;
    }

    public void SetEatPoint(Vector3 point)
    {
        eatPoint = point;
    }

    public void SetPose(Pose next)
    {
        pose = next;
        if (next == Pose.Wait)
        {
            transform.SetPositionAndRotation(home, homeRotation);
            return;
        }

        if (next == Pose.Down)
            transform.rotation = Quaternion.Euler(78f, homeRotation.eulerAngles.y, 0f);
    }

    public void SetSick(bool value)
    {
        sick = value;
    }

    void Update()
    {
        if (pose == Pose.Rush)
            transform.position = Vector3.MoveTowards(transform.position, eatPoint, 1.6f * Time.deltaTime);
        else if (pose == Pose.Shock)
            transform.rotation = homeRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 28f) * 14f);
        else if (pose == Pose.Down && sick)
            transform.rotation = Quaternion.Euler(78f, homeRotation.eulerAngles.y, Mathf.Sin(Time.time * 6f) * 8f);
    }
}

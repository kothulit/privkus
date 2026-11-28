using UnityEngine;

public sealed class GameCursor : MonoBehaviour
{
    public enum Mode
    {
        Gameplay,
        AgeGate
    }

    static Mode mode = Mode.Gameplay;

    void Awake()
    {
        UseGameplay();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            Apply();
    }

    public static void UseGameplay()
    {
        mode = Mode.Gameplay;
        Apply();
    }

    public static void UseAgeGate()
    {
        mode = Mode.AgeGate;
        Apply();
    }

    static void Apply()
    {
        var gameplay = mode == Mode.Gameplay;
        Cursor.lockState = gameplay ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !gameplay;
    }
}

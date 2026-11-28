using UnityEngine;

public class Interactable : MonoBehaviour
{
    public void Interact()
    {
        Debug.Log($"Взаимодействие с:{name}");
    }
}

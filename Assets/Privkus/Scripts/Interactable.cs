using UnityEngine;

public class Interactable : MonoBehaviour
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly Color HighlightColor = new Color(1f, 0.85f, 0.2f);

    private Renderer[] renderers;
    private MaterialPropertyBlock block;

    private bool hilighted;
    bool available = true;

    public bool Available => available;

    public void SetAvailable(bool value)
    {
        if (available == value)
            return;

        available = value;
        if (!value)
            SetHighlighted(false);
    }

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        hilighted = false;
    }

    public void SetHighlighted(bool value)
    {
        if (hilighted == value) return;

        hilighted = value;
        foreach (Renderer renderer in renderers)
        {
            if (value)
            {
                renderer.GetPropertyBlock(block);
                block.SetColor(BaseColorId, HighlightColor);
                renderer.SetPropertyBlock(block);

            }
            else
            {
                renderer.SetPropertyBlock(null);
            }
        }
    }

    public void Interact()
    {
        Debug.Log($"Взаимодействие с:{name}");
    }
}

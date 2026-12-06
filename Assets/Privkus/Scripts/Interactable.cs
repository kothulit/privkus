using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly Color HighlightColor = new Color(1f, 0.85f, 0.2f);

    [SerializeField] string caption;
    [SerializeField] Material sparkMaterial;

    private Renderer[] renderers;
    private MaterialPropertyBlock block;

    private bool hilighted;
    bool available = true;
    bool carried;
    Appliance appliance;
    ParticleSystem sparks;
    GameObject captionRoot;

    public bool Available => available;

    public void SetAvailable(bool value)
    {
        if (available == value)
            return;

        available = value;
        if (!value)
            SetHighlighted(false);
        RefreshSparks();
    }

    public void SetCarried(bool value)
    {
        carried = value;
        if (value)
            SetHighlighted(false);
        RefreshSparks();
    }

    private void Awake()
    {
        renderers = GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length == 0)
            renderers = TrayRenderers();
        if (renderers.Length == 0 && transform.parent != null)
        {
            var parentRenderer = transform.parent.GetComponent<MeshRenderer>();
            if (parentRenderer != null)
                renderers = new[] { parentRenderer };
        }
        block = new MaterialPropertyBlock();
        hilighted = false;
        appliance = GetComponent<Appliance>();
        EnsureCue();
        if (appliance != null && sparks == null)
            CreateSparks();
    }

    Renderer[] TrayRenderers()
    {
        var cursor = transform.parent;
        while (cursor != null)
        {
            var mesh = cursor.Find("Mesh");
            if (mesh != null)
            {
                var found = mesh.GetComponents<MeshRenderer>();
                if (found.Length > 0)
                    return found;
            }

            cursor = cursor.parent;
        }

        return System.Array.Empty<Renderer>();
    }

    private void LateUpdate()
    {
        if (appliance != null)
            RefreshSparks();

        if (sparks != null)
        {
            var bounds = ItemBounds();
            sparks.transform.position = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
        }

        if (captionRoot == null || !captionRoot.activeSelf)
            return;

        var camera = Camera.main;
        if (camera == null)
            return;

        var above = ItemBounds();
        captionRoot.transform.position = new Vector3(above.center.x, above.max.y + 0.055f, above.center.z);
        captionRoot.transform.rotation = Quaternion.LookRotation(captionRoot.transform.position - camera.transform.position);
    }

    public void EnsureCue()
    {
        if (string.IsNullOrEmpty(caption) || captionRoot != null)
            return;

        if (GetComponent<PlacePoint>() == null)
            CreateSparks();

        captionRoot = new GameObject("Caption");
        captionRoot.transform.SetParent(transform, false);
        var canvas = captionRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = captionRoot.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(520f, 48f);
        rect.localScale = Vector3.one * 0.0012f;
        var textObject = new GameObject("Text");
        textObject.transform.SetParent(captionRoot.transform, false);
        var textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var text = textObject.AddComponent<Text>();
        text.font = Font.CreateDynamicFontFromOSFont("Arial", 32);
        text.fontSize = 32;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.text = caption;
        var outline = textObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        captionRoot.SetActive(false);
        RefreshSparks();
    }

    void CreateSparks()
    {
        var sparkObject = new GameObject("Sparks");
        sparkObject.transform.SetParent(transform, false);
        sparks = sparkObject.AddComponent<ParticleSystem>();
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = sparks.main;
        main.playOnAwake = false;
        main.loop = true;
        main.duration = 2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 1.05f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 1.15f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.028f);
        main.startColor = new Color(4f, 4f, 4f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;
        main.maxParticles = 40;
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var emission = sparks.emission;
        emission.rateOverTime = 14f;

        var shape = sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 16f;
        shape.radius = 0.035f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var noise = sparks.noise;
        noise.enabled = true;
        noise.strength = 0.18f;
        noise.frequency = 0.7f;
        noise.scrollSpeed = 0.35f;
        noise.quality = ParticleSystemNoiseQuality.Low;

        var colorOverLifetime = sparks.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.35f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = sparks.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f));

        var renderer = sparkObject.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = SparkMaterial();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.enableGPUInstancing = false;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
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

        if (captionRoot != null)
            captionRoot.SetActive(value);
    }

    public void Interact()
    {
        Debug.Log($"Взаимодействие с:{name}");
    }

    void RefreshSparks()
    {
        if (sparks == null)
            return;

        var show = appliance != null ? appliance.WantsCue : available && !carried;
        if (show)
        {
            if (!sparks.isPlaying)
                sparks.Play();
        }
        else
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    Material SparkMaterial()
    {
        if (sparkMaterial != null)
            return sparkMaterial;

        sparkMaterial = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        sparkMaterial.SetColor("_BaseColor", Color.white);
        sparkMaterial.SetFloat("_Surface", 1f);
        sparkMaterial.SetFloat("_Blend", 2f);
        sparkMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        sparkMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
        sparkMaterial.SetInt("_ZWrite", 0);
        sparkMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        sparkMaterial.SetOverrideTag("RenderType", "Transparent");
        sparkMaterial.renderQueue = 3000;
        return sparkMaterial;
    }

    Bounds ItemBounds()
    {
        var found = false;
        var bounds = new Bounds(transform.position, Vector3.zero);
        foreach (var renderer in renderers)
        {
            if (!found)
            {
                bounds = renderer.bounds;
                found = true;
            }
            else
                bounds.Encapsulate(renderer.bounds);
        }

        return bounds;
    }
}

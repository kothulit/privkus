using UnityEngine;
using UnityEngine.UI;

public class OrderScreen : MonoBehaviour
{
    [SerializeField] Text title;
    [SerializeField] Text card;

    void Awake()
    {
        var font = Font.CreateDynamicFontFromOSFont("Arial", 56);
        Prepare(title, font, 56);
        Prepare(card, font, 34);
    }

    public void Show(string nextTitle, string nextCard)
    {
        if (title != null)
            title.text = nextTitle ?? "";
        if (card != null)
            card.text = nextCard ?? "";
    }

    static void Prepare(Text text, Font font, int size)
    {
        if (text == null)
            return;

        text.font = font;
        text.fontSize = size;
        text.color = Color.white;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
    }
}

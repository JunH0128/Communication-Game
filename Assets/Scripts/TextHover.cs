using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TextHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Text textComponent;

    private readonly Color normalColor = Color.white;
    private readonly Color hoverColor = new Color(0.75f, 0.75f, 0.75f);

    private void Awake()
    {
        textComponent = GetComponent<Text>();
        textComponent.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        textComponent.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        textComponent.color = normalColor;
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonTextHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private TMP_Text buttonText; // Reference to the TextMeshProUGUI component of the button

    [Header("Font Sizes")]
    [SerializeField] private float normalFontSize = 64f;
    [SerializeField] private float hoverFontSize = 72f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.fontSize = hoverFontSize;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.fontSize = normalFontSize;
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class HoverOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject hoverPanel;
    public TextMeshProUGUI text1Text;
    public TextMeshProUGUI text2Text;
    public string text1;
    public string text2;
    public bool trackX; // sets the x position of hoverPanel the same as this object's

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GetComponent<SpawnButton>()?.unitPrefab != null)
            text1 = GetComponent<SpawnButton>().unitPrefab.GetComponent<Unit>().cost.ToString();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (trackX)
        {
            RectTransform rectTransform = GetComponent<RectTransform>();

            // Get the world position of the RectTransform
            hoverPanel.GetComponent<RectTransform>().SetParent(rectTransform);
            hoverPanel.GetComponent<RectTransform>().anchoredPosition =
                new Vector2(0f, hoverPanel.GetComponent<RectTransform>().anchoredPosition.y);
        }
        if (text1Text != null) text1Text.text = text1;
        if (text2Text != null) text2Text.text = text2;

        hoverPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverPanel.SetActive(false);
    }
}
